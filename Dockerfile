# Etapa 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar archivo de proyecto y restaurar dependencias
COPY ["TodoApi.csproj", "./"]
RUN dotnet restore "TodoApi.csproj"

# Copiar el resto del código y compilar
COPY . .
RUN dotnet build "TodoApi.csproj" -c Release -o /app/build

# Etapa 2: Publish
FROM build AS publish
RUN dotnet publish "TodoApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Exponer el puerto 8080 (puerto predeterminado en .NET 8)
EXPOSE 8080

# Copiar los archivos publicados
COPY --from=publish /app/publish .

# Variable de entorno por defecto (puede ser sobrescrita al ejecutar)
ENV NOMBRE_API="Usuario Docker"
ENV ASPNETCORE_URLS=http://+:8080

# Punto de entrada
ENTRYPOINT ["dotnet", "TodoApi.dll"]
