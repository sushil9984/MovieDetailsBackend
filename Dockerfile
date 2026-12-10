# syntax=docker/dockerfile:1

# ---- build ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore first, on its own layer, so code changes don't re-download packages.
COPY MovieDetailsBackend/MovieDetailsBackend.csproj MovieDetailsBackend/
RUN dotnet restore MovieDetailsBackend/MovieDetailsBackend.csproj

COPY MovieDetailsBackend/ MovieDetailsBackend/
RUN dotnet publish MovieDetailsBackend/MovieDetailsBackend.csproj \
    --configuration Release --no-restore --output /app/publish /p:UseAppHost=false

# ---- runtime ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Plain HTTP on 8000, like the DataManagement apps; TLS ends before the pod.
# No HTTPS port is set on purpose: UseHttpsRedirection then logs one warning and never redirects.
# Workstation GC keeps memory low on small pods (1 vCPU / few hundred MiB).
ENV ASPNETCORE_HTTP_PORTS=8000 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_gcServer=0
EXPOSE 8000

COPY --from=build /app/publish .

# Built-in non-root user of the .NET images (uid 1654).
USER $APP_UID

ENTRYPOINT ["dotnet", "MovieDetailsBackend.dll"]
