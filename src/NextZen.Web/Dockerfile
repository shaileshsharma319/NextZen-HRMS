FROM node:24-alpine AS build
WORKDIR /source
COPY src/NextZen.Web/package*.json ./
RUN npm ci
COPY src/NextZen.Web/ .
RUN npm run build

FROM nginxinc/nginx-unprivileged:1.29-alpine AS final
COPY deployment/nginx/default.conf /etc/nginx/conf.d/default.conf
COPY --from=build /source/dist /usr/share/nginx/html
EXPOSE 8080
HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=3 \
    CMD wget --quiet --tries=1 --spider http://localhost:8080/health/live || exit 1
