# Multi-stage Dockerfile aligned with Entekhab guidelines
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["NuGet.config", "Entekhab.DefaultTemplate1/"]
COPY ["Entekhab.DefaultTemplate1/Entekhab.DefaultTemplate1.csproj", "Entekhab.DefaultTemplate1/"]
RUN dotnet restore "./Entekhab.DefaultTemplate1/Entekhab.DefaultTemplate1.csproj"
COPY . .
WORKDIR "/src/Entekhab.DefaultTemplate1"
RUN dotnet build "./Entekhab.DefaultTemplate1.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Entekhab.DefaultTemplate1.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Entekhab.DefaultTemplate1.dll"]
