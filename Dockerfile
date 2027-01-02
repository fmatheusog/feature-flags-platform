# Image of the API (ADR 0002). Base images are pinned by digest, like the actions of CI.

# Build with the SDK of global.json.
FROM mcr.microsoft.com/dotnet/sdk:11.0.101@sha256:d50f6bd1a60bcc7a16eb0ea542e5663a7ddba5308a35f106c53e5c4465873831 AS build
WORKDIR /source
# The settings that every project inherits. .editorconfig holds analyzer severities, so the
# image is built with the same rules as everywhere else.
COPY .editorconfig Directory.Build.props Directory.Packages.props global.json ./
COPY src/ src/
# Fails if a lock file is outdated, instead of resolving other versions.
RUN dotnet restore src/Api --locked-mode
RUN dotnet publish src/Api --configuration Release --no-restore --output /out

# Only the ASP.NET Core runtime and the published files, without SDK or sources.
FROM mcr.microsoft.com/dotnet/aspnet:11.0.1@sha256:7307feb1b08419ff3d001b9f0280fbc090f5ec31f8de3caddac5b460e9e284a9
WORKDIR /app
COPY --from=build /out/ ./
ENV ASPNETCORE_HTTP_PORTS=4331
EXPOSE 4331
# The unprivileged user that the base image provides.
USER app
ENTRYPOINT ["dotnet", "FeatureFlags.Api.dll"]
