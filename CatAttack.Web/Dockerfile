# Production image: Node build stage -> Nginx serving the static Vite output.
FROM node:24-alpine AS build
WORKDIR /app
COPY package.json package-lock.json ./
RUN npm ci
COPY . ./
COPY --from=artwork Background-image.png CATTACK-logo.png Header-lanterns-long.png /Assets/
COPY --from=artwork Heros/Robin-cathood/ /Assets/Heros/Robin-cathood/
# Vite inlines VITE_* variables at build time.
ARG VITE_API_BASE_URL=http://localhost:5080
ENV VITE_API_BASE_URL=$VITE_API_BASE_URL
RUN npm run build

FROM nginx:stable-alpine AS runtime
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist /usr/share/nginx/html
EXPOSE 80
