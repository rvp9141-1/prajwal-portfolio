FROM node:24-bookworm-slim AS frontend
WORKDIR /src/ClientApp
RUN npm install --global pnpm@11.25.0
COPY ClientApp/package.json ClientApp/pnpm-lock.yaml ClientApp/pnpm-workspace.yaml ./
RUN pnpm install --frozen-lockfile
COPY ClientApp/ ./
RUN pnpm build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY PrajwalPortfolio.csproj ./
RUN dotnet restore

COPY . ./
COPY --from=frontend /src/wwwroot/portfolio/ ./wwwroot/portfolio/
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish ./
USER app
ENTRYPOINT ["dotnet", "PrajwalPortfolio.dll"]
