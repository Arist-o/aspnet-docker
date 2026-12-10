FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY EntryPoint/EntryPoint.csproj ./EntryPoint/
RUN dotnet restore EntryPoint/EntryPoint.csproj
COPY EntryPoint/ ./EntryPoint/
RUN dotnet publish EntryPoint/EntryPoint.csproj -c Release -o /app/out --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
RUN apt-get update && apt-get upgrade -y && rm -rf /var/lib/apt/lists/*
COPY --from=build /app/out ./out
USER $APP_UID
EXPOSE 8080
CMD ["dotnet", "out/EntryPoint.dll"]
