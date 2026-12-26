# Production image: docker build -t discordsoundboard .

# --- build ---
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1
RUN apt-get update && apt-get install -y --no-install-recommends unzip && rm -rf /var/lib/apt/lists/*
WORKDIR /src
# Restore first (cached until the project file changes), then publish.
COPY Bot.csproj .
RUN dotnet restore
COPY . .
# libdave (Discord's voice encryption), copied to the output by Bot.csproj.
# https://github.com/discord/libdave/releases
RUN curl -fsSL -o /tmp/libdave.zip https://github.com/discord/libdave/releases/download/v1.1.1/cpp/libdave-Linux-X64-boringssl.zip \
    && unzip -j /tmp/libdave.zip lib/libdave.so -d native
RUN dotnet publish --no-restore -c Release -o /out

# --- final: runtime only ---
FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final
# ffmpeg decodes the sounds. NetCord loads opus and libsodium by their unversioned names
# (libopus.so, libsodium.so), which only the -dev packages provide.
RUN apt-get update \
    && apt-get install -y --no-install-recommends ffmpeg libopus-dev libsodium-dev \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /out .
USER $APP_UID
ENTRYPOINT ["dotnet", "Bot.dll"]
