# Installation guide
Use Ubuntu Server 24.04 LTS (22.04 remains supported). Install Git, PostgreSQL/Redis clients, OpenSSL, curl and jq from Ubuntu; .NET 10 from Microsoft's Ubuntu feed; Node.js 24 from the NodeSource 24.x feed; and Docker Engine plus the Compose plugin from Docker's official Ubuntu repository. Do not use the distribution's legacy `docker.io` or `docker-compose` packages for release validation.

Record versions before validation:

```bash
lsb_release -ds
dotnet --info
node --version && npm --version
docker version && docker compose version
git --version && psql --version && redis-cli --version
openssl version && curl --version | head -1 && jq --version
```

Clone the repository, generate `src/NextZen.Web/package-lock.json` with Node 24 using `npm --prefix src/NextZen.Web install --package-lock-only`, review and commit it, copy `.env.example` to `.env`, and populate secrets using a secret manager. Run `scripts/validate-release.sh`. Never use example credentials in production.

Production startup after every validation gate passes:

```bash
install -d -m 0750 /opt/nextzen
cd /opt/nextzen
git clone --branch v1.0.0 --depth 1 <approved-repository-url> NextZen-HRMS
cd NextZen-HRMS
cp .env.example .env
chmod 0600 .env
# Populate .env from the production secret manager.
docker compose config --quiet
docker compose pull
docker compose build --pull
docker compose up -d --wait
curl --fail --retry 20 --retry-delay 3 http://localhost:${WEB_PORT:-8080}/health/ready
```
