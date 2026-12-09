FROM mcr.microsoft.com/dotnet/sdk:10.0
WORKDIR /app
COPY EntryPoint/EntryPoint.csproj ./EntryPoint/
RUN dotnet restore EntryPoint/EntryPoint.csproj
COPY EntryPoint/ ./EntryPoint/
RUN dotnet publish EntryPoint/EntryPoint.csproj -c Release -o out --no-restore
USER $APP_UID
EXPOSE 8080
CMD ["dotnet", "out/EntryPoint.dll"]
