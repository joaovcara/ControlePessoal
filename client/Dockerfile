FROM node:20-alpine AS build
WORKDIR /app

COPY client/package.json client/package-lock.json ./
COPY client/tsconfig.json client/tsconfig.app.json client/tsconfig.node.json ./
COPY client/index.html client/vite.config.ts ./
COPY client/src ./src
COPY client/public ./public

ARG VITE_APP_BASE_PATH=/controlepessoal/
ARG VITE_API_URL=/controlepessoal/api
ENV VITE_APP_BASE_PATH=$VITE_APP_BASE_PATH
ENV VITE_API_URL=$VITE_API_URL

RUN npm ci

# Muda a cada deploy para invalidar o cache desta camada e regenerar version.json.
ARG CACHEBUST=local
ARG BUILD_TIME
ENV BUILD_TIME=$BUILD_TIME
RUN echo "cachebust=$CACHEBUST build_time=${BUILD_TIME:-unset}" \
  && npm run build

FROM node:20-alpine AS production
LABEL org.opencontainers.image.title="ControlePessoal.Web"
WORKDIR /app

RUN npm install -g serve@14

COPY --from=build /app/dist ./dist

EXPOSE 8080

CMD ["serve", "-s", "dist", "-l", "8080"]
