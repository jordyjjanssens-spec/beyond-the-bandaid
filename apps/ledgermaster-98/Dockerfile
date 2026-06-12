FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY Directory.Build.props ./
COPY apps/ledgermaster-98/ apps/ledgermaster-98/
RUN dotnet publish apps/ledgermaster-98/LedgerMaster98.Web.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "LedgerMaster98.Web.dll"]
