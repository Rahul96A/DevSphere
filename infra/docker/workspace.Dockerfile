FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]
COPY ["src/shared/DevSphere.Shared.Contracts/DevSphere.Shared.Contracts.csproj", "src/shared/DevSphere.Shared.Contracts/"]
COPY ["src/shared/DevSphere.Shared.Infrastructure/DevSphere.Shared.Infrastructure.csproj", "src/shared/DevSphere.Shared.Infrastructure/"]
COPY ["src/services/workspace/DevSphere.Workspace.Api/DevSphere.Workspace.Api.csproj", "src/services/workspace/DevSphere.Workspace.Api/"]
RUN dotnet restore "src/services/workspace/DevSphere.Workspace.Api/DevSphere.Workspace.Api.csproj"
COPY . .
WORKDIR "/src/src/services/workspace/DevSphere.Workspace.Api"
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DevSphere.Workspace.Api.dll"]
