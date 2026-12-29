FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

COPY FFStore.csproj .
RUN dotnet restore FFStore.csproj

COPY . .

RUN dotnet publish FFStore.csproj \
    -c Release \
    --no-restore \
    -o /app/publish


FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

WORKDIR /app

RUN apt-get update \
    && apt-get install -y --no-install-recommends \
        ffmpeg \
        python3 \
        ca-certificates \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .
COPY --from=build /src/build_trailer /app/build_trailer

RUN chmod +x /app/build_trailer

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

ENTRYPOINT ["dotnet", "FFStore.dll"]
