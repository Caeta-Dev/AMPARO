# Etapa 1 - Compilacao
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY src/DeployLab/DeployLab.csproj src/DeployLab/

RUN dotnet restore src/DeployLab/DeployLab.csproj

COPY . .

RUN dotnet publish src/DeployLab/DeployLab.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Etapa 2 - Execucao
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

USER $APP_UID

ENTRYPOINT ["dotnet", "DeployLab.dll"]