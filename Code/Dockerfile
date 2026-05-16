# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy props
COPY Directory.Build.props .
COPY Directory.Packages.props .

# Copy csproj files
COPY MyProject.Api/MyProject.Api.csproj MyProject.Api/
COPY MyProject.Application/MyProject.Application.csproj MyProject.Application/
COPY MyProject.Infrastructure/MyProject.Infrastructure.csproj MyProject.Infrastructure/
COPY MyProject.Domain/MyProject.Domain.csproj MyProject.Domain/

# Restore
RUN dotnet restore MyProject.Api/MyProject.Api.csproj

# Copy everything
COPY . .

# Publish
RUN dotnet publish MyProject.Api/MyProject.Api.csproj -c Release -o /app/publish

# Final Stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final

# Timezone
ENV TZ=Africa/Cairo

WORKDIR /app

COPY --from=build /app/publish .
RUN cp -r /app/wwwroot /app/wwwroot_backup
COPY docker-entrypoint.sh /docker-entrypoint.sh

RUN chmod +x /docker-entrypoint.sh


ENTRYPOINT ["/docker-entrypoint.sh"]
