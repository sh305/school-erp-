FROM node:22-alpine AS web-build
WORKDIR /workspace
COPY package.json package-lock.json ./
RUN npm ci
COPY index.html vite.config.js ./
COPY src ./src
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS api-build
WORKDIR /source
COPY backend/SchoolErp.Api/SchoolErp.Api.csproj backend/SchoolErp.Api/
RUN dotnet restore backend/SchoolErp.Api/SchoolErp.Api.csproj
COPY backend/SchoolErp.Api/ backend/SchoolErp.Api/
RUN dotnet publish backend/SchoolErp.Api/SchoolErp.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=api-build /app/publish .
COPY --from=web-build /workspace/dist ./wwwroot
ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000
ENTRYPOINT ["dotnet", "SchoolErp.Api.dll"]
