FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY ArsenalPlayersApi/ArsenalPlayerApi.csproj ArsenalPlayersApi/
RUN dotnet restore ArsenalPlayersApi/ArsenalPlayerApi.csproj
COPY ArsenalPlayersApi/ ArsenalPlayersApi/
RUN dotnet publish ArsenalPlayersApi/ArsenalPlayerApi.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=10000
EXPOSE 10000
ENTRYPOINT ["dotnet", "ArsenalPlayerApi.dll"]