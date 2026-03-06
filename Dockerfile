# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["ECommerce.sln", "./"]
COPY ["src/API/ECommerce.API.csproj", "src/API/"]
COPY ["src/Application/ECommerce.Application.csproj", "src/Application/"]
COPY ["src/Domain/ECommerce.Domain.csproj", "src/Domain/"]
COPY ["src/Infrastructure/ECommerce.Infrastructure.csproj", "src/Infrastructure/"]

# Restore dependencies
RUN dotnet restore "ECommerce.sln"

# Copy all source files
COPY . .

# Build the project
WORKDIR "/src/src/API"
RUN dotnet build "ECommerce.API.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "ECommerce.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ECommerce.API.dll"]
