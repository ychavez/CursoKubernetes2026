# Guia paso a paso: Dia 1

Objetivo practico: levantar `KubernetesCourse.Shop` completo con Docker Compose y validar API, Blazor y SQL Server.

## Paso 0: Instalar herramientas requeridas

En Windows, abre PowerShell como usuario normal y usa `winget`:

```powershell
winget install Docker.DockerDesktop
winget install Microsoft.VisualStudioCode
winget install Git.Git
winget install Microsoft.DotNet.SDK.10
```

Si algun paquete no aparece en `winget`, instalalo desde su sitio oficial. Despues de instalar Docker Desktop, abre la aplicacion y espera a que Docker Engine este iniciado.

Instala extensiones recomendadas de VS Code:

```powershell
code --install-extension ms-azuretools.vscode-docker
code --install-extension ms-kubernetes-tools.vscode-kubernetes-tools
code --install-extension redhat.vscode-yaml
code --install-extension humao.rest-client
```

Verifica instalaciones:

```powershell
docker version
git --version
code --version
dotnet --list-sdks
```

Si `code` no se reconoce en la terminal, abre VS Code y ejecuta `Shell Command: Install 'code' command in PATH` desde la paleta de comandos.

## Paso 1: Abrir una terminal en la raiz del proyecto

Ubicate en la carpeta donde esta la solucion:

```powershell
cd D:\DW\CursoKubernetes
```

Valida que estes en el lugar correcto:

```powershell
dir
```

Debes ver archivos como `KubernetesCourse.Shop.sln`, `docker-compose.yml`, `KubernetesCourse.Shop.Api` y `KubernetesCourse.Shop.Blazor`.

## Paso 2: Verificar Docker

```powershell
docker version
```

Este comando confirma que el cliente y el servidor de Docker estan funcionando. Si falla, abre Docker Desktop y espera a que termine de iniciar.

## Paso 3: Revisar el archivo docker-compose

Abre `docker-compose.yml` y ubica estos servicios:

| Servicio | Que hace |
| --- | --- |
| `sqlserver` | Ejecuta SQL Server |
| `api` | Ejecuta ASP.NET Core Web API |
| `blazor` | Ejecuta la UI Blazor |

Tambien revisa los puertos:

| Servicio | Puerto local | Puerto contenedor |
| --- | --- | --- |
| API | `5000` | `8080` |
| Blazor | `5001` | `8080` |
| SQL Server | `1433` | `1433` |

## Paso 4: Construir y levantar todo

```powershell
docker compose up -d --build
```

Que hace este comando:

- Construye las imagenes de API y Blazor.
- Descarga la imagen de SQL Server si no existe.
- Crea una red local para los servicios.
- Levanta los contenedores en segundo plano.

## Paso 5: Verificar contenedores

```powershell
docker ps
```

Debes ver contenedores similares a:

- `mini-shop-sqlserver`
- `mini-shop-api`
- `mini-shop-blazor`

Si alguno no aparece, revisa logs:

```powershell
docker compose logs -f
```

## Paso 6: Probar la API

Abre en el navegador:

```text
http://localhost:5000/swagger
```

Prueba tambien el health check:

```powershell
Invoke-WebRequest http://localhost:5000/health
```

Resultado esperado: respuesta `Healthy`.

## Paso 7: Probar Blazor

Abre:

```text
http://localhost:5001
```

Valida que:

- Se muestren productos.
- Puedas capturar un nombre de cliente.
- Puedas crear una orden simple.

## Paso 8: Revisar logs por servicio

Logs de API:

```powershell
docker compose logs -f api
```

Logs de Blazor:

```powershell
docker compose logs -f blazor
```

Logs de SQL Server:

```powershell
docker compose logs -f sqlserver
```

Usa `Ctrl + C` para salir de los logs.

## Paso 9: Apagar el ambiente

```powershell
docker compose down
```

Esto detiene y elimina contenedores, pero conserva el volumen de SQL Server.

Si quieres borrar tambien la base de datos local:

```powershell
docker compose down -v
```

## Validacion final

- `docker version` funciona.
- `docker compose up -d --build` levanta los servicios.
- Swagger abre en `http://localhost:5000/swagger`.
- Blazor abre en `http://localhost:5001`.
- Se puede crear una orden.
- `docker compose down` apaga el ambiente.
