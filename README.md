# Entorno de desarrollo .NET SDK con Docker

Este entorno instala únicamente el .NET SDK dentro de un contenedor. No crea otro SQL Server ni requiere instalar el SDK en Windows.

## Requisitos

- Docker Desktop iniciado.
- Visual Studio Code.
- Extensión **Dev Containers** de Microsoft en VS Code:
  https://marketplace.visualstudio.com/items?itemName=ms-vscode-remote.remote-containers

## Iniciar el contenedor

Abre PowerShell en la carpeta raíz de tu proyecto (donde está `compose.yaml`) y ejecuta:

```powershell
docker compose up -d
```

Verifica el SDK:

```powershell
docker compose exec dotnet dotnet --version
```

## Abrir el proyecto dentro del contenedor

En VS Code:

1. Abre la carpeta del proyecto.
2. Presiona `Ctrl+Shift+P`.
3. Selecciona **Dev Containers: Reopen in Container**.

VS Code se conectará al contenedor y podrás usar la terminal integrada con el SDK disponible.

## Ejecutar una aplicación ASP.NET Core MVC existente

Desde la terminal integrada de VS Code, en `/workspace`, localiza el archivo `.csproj` y ejecuta (reemplaza la ruta por la real):

```bash
dotnet restore
dotnet watch --project ./Ruta/De/TuProyecto.csproj run --no-launch-profile --urls http://0.0.0.0:8080
```

Abre en Windows:

http://localhost:5000

Si el `.csproj` está directamente en la raíz:

```bash
dotnet watch run --no-launch-profile --urls http://0.0.0.0:8080
```

## Conectar con tu SQL Server existente

Si tu contenedor de SQL Server publica el puerto `1433` hacia el host, desde este contenedor .NET usa `host.docker.internal,1433` como servidor en la cadena de conexión; no uses `localhost`, porque dentro del contenedor `localhost` apunta al propio contenedor .NET.

Ejemplo de formato (ajusta base de datos y credenciales a tu configuración):

```text
Server=host.docker.internal,1433;Database=NombreBase;User Id=Usuario;Password=TuClave;TrustServerCertificate=True;
```

No guardes credenciales reales en el repositorio. Usa User Secrets o variables de entorno.

Si SQL Server no publica el puerto 1433, o ambos contenedores comparten una red Docker personalizada, la dirección puede ser distinta.

## Detener el entorno

```powershell
docker compose down
```

Los archivos del proyecto permanecen en Windows; el volumen los monta en `/workspace`.
