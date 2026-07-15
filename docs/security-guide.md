# Security validation guide

Test tenant/object authorization using two tenants and identifiers captured from each. Exercise JWT signature/audience/issuer/lifetime validation, refresh-token rotation/reuse, password reset enumeration, rate limits, CORS, headers, upload signatures/sizes/traversal, CSV/formula neutralization, XSS/SQL injection, mass assignment, webhook HMAC, API-client secret hashing, backup permissions and production Swagger suppression. Capture dependency and image scans. Never put tokens, payload secrets, protected documents or reset links in logs or test artifacts.
