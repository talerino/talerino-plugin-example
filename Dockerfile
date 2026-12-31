# The plugin's container. Talerino's stack file starts it, locked in: deploy/docker-compose.yml there.
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
ARG BUILD=dev
RUN dotnet publish src/Talerino.Example -c Release -o /out /p:UseAppHost=false "/p:CtrackBuild=${BUILD}"

FROM mcr.microsoft.com/dotnet/aspnet:10.0
ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_gcServer=0
LABEL org.opencontainers.image.source="https://github.com/talerino/talerino-plugin-example" \
      org.opencontainers.image.licenses="MIT" \
      org.opencontainers.image.title="Talerino: Example" \
      org.opencontainers.image.description="The pattern for a plugin of Talerino"
WORKDIR /app
COPY --from=build /out .
USER $APP_UID
ENTRYPOINT ["dotnet", "Talerino.Example.dll"]
