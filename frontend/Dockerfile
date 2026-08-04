# ---------- Build stage ----------
# Node toolchain is only used to produce the static bundle; it is not
# carried into the final image.
FROM node:22-alpine AS build

WORKDIR /app

# Install dependencies first so the layer is cached and only invalidated
# when the lockfile changes.
COPY package.json package-lock.json ./
RUN npm ci

# Copy the rest of the source and build the production bundle.
COPY . .
RUN npm run build

# ---------- Runtime stage ----------
# A minimal nginx image serves the static SPA. The result is much smaller
# than a Node-based runtime image.
FROM nginx:1.27-alpine AS runtime

# Static production bundle.
COPY --from=build /app/dist /usr/share/nginx/html

# nginx config template for SPA fallback + /api reverse proxy.
# The official image renders /etc/nginx/templates/*.template with envsubst
# on startup, replacing ${BACKEND_UPSTREAM} (see default.conf.template).
COPY nginx/default.conf.template /etc/nginx/templates/default.conf.template

# Hostname of the backend service on the Docker network.
# Override at runtime with `docker run -e BACKEND_UPSTREAM=http://...`.
ENV BACKEND_UPSTREAM=http://delivery-web:8080

EXPOSE 80

# nginx runs in the foreground by default (required for the container).
