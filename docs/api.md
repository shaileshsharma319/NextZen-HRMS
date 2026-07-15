# API documentation
Interactive OpenAPI is available at `/swagger` in development and the document at `/swagger/v1/swagger.json`. Stage 10 public-contract routes use `/api/v1/enterprise` and `/api/v1/platform`. Authenticate with bearer tokens or provisioned API clients and grant minimum scopes. Webhook endpoints must use HTTPS and validate the HMAC-SHA256 signature before processing.
