# Etapa 1: restaura dependencias y publica la API
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Se copian primero los archivos de proyecto para aprovechar la caché de Docker
COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]
COPY ["src/BootcampCLTNoviembreLucasMiranda7088006.Domain/BootcampCLTNoviembreLucasMiranda7088006.Domain.csproj", "src/BootcampCLTNoviembreLucasMiranda7088006.Domain/"]
COPY ["src/BootcampCLTNoviembreLucasMiranda7088006.Application/BootcampCLTNoviembreLucasMiranda7088006.Application.csproj", "src/BootcampCLTNoviembreLucasMiranda7088006.Application/"]
COPY ["src/BootcampCLTNoviembreLucasMiranda7088006.Infrastructure/BootcampCLTNoviembreLucasMiranda7088006.Infrastructure.csproj", "src/BootcampCLTNoviembreLucasMiranda7088006.Infrastructure/"]
COPY ["src/BootcampCLTNoviembreLucasMiranda7088006.Api/BootcampCLTNoviembreLucasMiranda7088006.Api.csproj", "src/BootcampCLTNoviembreLucasMiranda7088006.Api/"]

RUN dotnet restore "src/BootcampCLTNoviembreLucasMiranda7088006.Api/BootcampCLTNoviembreLucasMiranda7088006.Api.csproj"

# Se copia el código fuente después del restore para reutilizar esa capa
COPY . .

RUN dotnet publish "src/BootcampCLTNoviembreLucasMiranda7088006.Api/BootcampCLTNoviembreLucasMiranda7088006.Api.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Etapa 2: imagen final. Solo contiene el runtime y los archivos publicados
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=build /app/publish .

# Usuario sin privilegios incluido en las imágenes oficiales de .NET
USER $APP_UID

ENTRYPOINT ["dotnet", "BootcampCLTNoviembreLucasMiranda7088006.Api.dll"]