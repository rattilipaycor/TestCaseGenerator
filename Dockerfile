# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files for layer caching
COPY TestCaseGenerator.slnx ./
COPY src/TestCaseGenerator.Domain/TestCaseGenerator.Domain.csproj src/TestCaseGenerator.Domain/
COPY src/TestCaseGenerator.Infrastructure/TestCaseGenerator.Infrastructure.csproj src/TestCaseGenerator.Infrastructure/
COPY src/TestCaseGenerator.Application/TestCaseGenerator.Application.csproj src/TestCaseGenerator.Application/
COPY src/TestCaseGenerator.API/TestCaseGenerator.API.csproj src/TestCaseGenerator.API/

# Restore
COPY nuget.config ./
RUN dotnet restore TestCaseGenerator.slnx

# Copy source and build
COPY src/ src/
RUN dotnet publish src/TestCaseGenerator.API/TestCaseGenerator.API.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

# Frontend build stage
FROM node:20-alpine AS frontend-build
WORKDIR /frontend
COPY frontend/package*.json ./
RUN npm ci
COPY frontend/ ./
RUN npm run build

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Copy published API
COPY --from=build /app/publish ./

# Copy frontend build output
COPY --from=frontend-build /frontend/dist ./wwwroot

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "TestCaseGenerator.API.dll"]
