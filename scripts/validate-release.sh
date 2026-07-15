#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
mkdir -p artifacts/validation
exec > >(tee "artifacts/validation/runtime-validation.log") 2>&1

echo "Ubuntu: $(lsb_release -ds)"
dotnet --info
node --version
npm --version
docker version
docker compose version
git --version
psql --version
redis-cli --version
openssl version
curl --version | head -1
jq --version

git status --short
git diff --check
git ls-files > artifacts/validation/tracked-files.txt
if git ls-files | grep -E '(^|/)(\.env|bin|obj|node_modules|dist|storage|\.keys|backups|postgres-data|redis-data)(/|$)|\.(dump|bak|pfx|pem|key)$'; then
  echo "Forbidden generated or sensitive tracked files found" >&2; exit 1
fi
test -f .github/workflows/ci.yml
test -f src/NextZen.Web/package-lock.json

dotnet restore NextZen-HRMS.sln
dotnet build NextZen-HRMS.sln --configuration Release --no-restore --warnaserror
dotnet tool restore
dotnet ef migrations list --project src/NextZen.Infrastructure --startup-project src/NextZen.Api
dotnet ef migrations has-pending-model-changes --project src/NextZen.Infrastructure --startup-project src/NextZen.Api
dotnet test NextZen-HRMS.sln --configuration Release --no-build --logger "trx;LogFileName=tests.trx" --collect:"XPlat Code Coverage" --results-directory artifacts/validation/tests
dotnet list NextZen-HRMS.sln package --vulnerable --include-transitive | tee artifacts/validation/dotnet-vulnerabilities.txt

npm --prefix src/NextZen.Web ci
npm --prefix src/NextZen.Web run build
npm --prefix src/NextZen.Web test -- --run --reporter=verbose
npm --prefix src/NextZen.Web audit --audit-level=high | tee artifacts/validation/npm-audit.txt

test -f .env
docker compose config --quiet
docker compose build --pull
docker compose up -d --wait
docker compose ps
curl --fail --retry 10 --retry-delay 3 http://localhost:${WEB_PORT:-8080}/health/ready
curl --fail http://localhost:${WEB_PORT:-8080}/
if curl --fail http://localhost:${WEB_PORT:-8080}/swagger/v1/swagger.json; then
  echo "Swagger must not be exposed in Production" >&2; exit 1
fi
docker compose logs --since=15m > artifacts/validation/docker.log
