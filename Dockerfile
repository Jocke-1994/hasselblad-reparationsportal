# En image med både API:t och den byggda frontenden: .NET serverar React-filerna från wwwroot,
# så att allt har samma adress och ingen CORS behövs, precis som med Vites proxy lokalt.

# 1. Bygg frontenden.
FROM node:24-alpine AS frontend
WORKDIR /src/frontend
COPY frontend/package.json frontend/package-lock.json ./
RUN npm ci
COPY frontend/ ./
RUN npm run build

# 2. Bygg och publicera API:t. Projektfilerna kopieras först, så att restore cachas mellan byggen.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend
WORKDIR /src
COPY global.json Reparationsportal.slnx ./
COPY src/Reparationsportal.Domain/*.csproj src/Reparationsportal.Domain/
COPY src/Reparationsportal.Application/*.csproj src/Reparationsportal.Application/
COPY src/Reparationsportal.Infrastructure/*.csproj src/Reparationsportal.Infrastructure/
COPY src/Reparationsportal.Api/*.csproj src/Reparationsportal.Api/
RUN dotnet restore src/Reparationsportal.Api/Reparationsportal.Api.csproj
COPY src/ src/
RUN dotnet publish src/Reparationsportal.Api/Reparationsportal.Api.csproj -c Release -o /app --no-restore

# 3. Kör med bara runtime, som användaren app (inte root).
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=backend /app ./
COPY --from=frontend /src/frontend/dist ./wwwroot
RUN mkdir -p /app/data && chown app:app /app/data
USER app
# Render skickar trafik till port 10000. Databasen är en SQLite-fil i /app/data.
ENV ASPNETCORE_HTTP_PORTS=10000 \
    ConnectionStrings__Databas="Data Source=/app/data/reparationsportal.db"
EXPOSE 10000
ENTRYPOINT ["dotnet", "Reparationsportal.Api.dll"]
