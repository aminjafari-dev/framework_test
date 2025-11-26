# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["NuGet.config", "./"]
COPY ["Entekhab.UserAccess/Entekhab.UserAccess.csproj", "Entekhab.UserAccess/"]
RUN dotnet restore "./Entekhab.UserAccess/Entekhab.UserAccess.csproj"
COPY . .
WORKDIR "/src/Entekhab.UserAccess"
RUN dotnet build "./Entekhab.UserAccess.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Entekhab.UserAccess.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Entekhab.UserAccess.dll"]

