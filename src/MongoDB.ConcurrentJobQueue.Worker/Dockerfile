FROM mcr.microsoft.com/dotnet/runtime:11.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/MongoDB.ConcurrentJobQueue.Worker/MongoDB.ConcurrentJobQueue.Worker.csproj", "src/MongoDB.ConcurrentJobQueue.Worker/"]
RUN dotnet restore "src/MongoDB.ConcurrentJobQueue.Worker/MongoDB.ConcurrentJobQueue.Worker.csproj"
COPY . .
WORKDIR "/src/src/MongoDB.ConcurrentJobQueue.Worker"
RUN dotnet build "./MongoDB.ConcurrentJobQueue.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./MongoDB.ConcurrentJobQueue.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MongoDB.ConcurrentJobQueue.Worker.dll"]
