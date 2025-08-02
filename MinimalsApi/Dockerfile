FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["MinimalsApi.csproj", "."]
RUN dotnet restore "MinimalsApi.csproj"
COPY . .
RUN dotnet build "MinimalsApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "MinimalsApi.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MinimalsApi.dll"]