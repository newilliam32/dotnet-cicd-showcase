# ---------- Estágio 1: build ----------
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copia só o csproj primeiro (aproveita cache do Docker no restore)
COPY ["DotnetCicdShowcase.Api/DotnetCicdShowcase.Api.csproj", "DotnetCicdShowcase.Api/"]
RUN dotnet restore "DotnetCicdShowcase.Api/DotnetCicdShowcase.Api.csproj"

# Copia o resto e publica em Release
COPY . .
WORKDIR "/src/DotnetCicdShowcase.Api"
RUN dotnet publish -c Release -o /app/publish

# ---------- Estágio 2: runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "DotnetCicdShowcase.Api.dll"]