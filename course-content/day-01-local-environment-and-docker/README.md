# Dia 1: Local Environment and Docker

Guia concreta de laboratorio: [step-by-step.md](step-by-step.md)

## 1. Objetivo del dia

Preparar la maquina local y entender los fundamentos de contenedores. Al final del dia, `KubernetesCourse.Shop` debe correr localmente con API, Blazor y SQL Server usando `docker-compose`.

## 2. Que vamos a instalar o usar

| Herramienta | Que es | Para que la usaremos |
| --- | --- | --- |
| Docker Desktop | Motor para construir y ejecutar contenedores | Levantar SQL Server, API y Blazor en local |
| Visual Studio Code | Editor ligero | Revisar codigo, Dockerfiles y archivos YAML |
| Git | Sistema de control de versiones | Clonar o versionar el proyecto |
| Docker extension | Extension de VS Code | Ver imagenes y contenedores |
| Kubernetes extension | Extension de VS Code | Prepararnos para ver recursos de Kubernetes |
| YAML extension | Extension de VS Code | Editar archivos `.yaml` con ayuda visual |
| REST Client | Extension de VS Code | Probar endpoints HTTP desde archivos `.http` |

## 3. Conceptos que veremos

| Concepto | Explicacion |
| --- | --- |
| Docker | Plataforma para empaquetar aplicaciones con todo lo necesario para ejecutarlas. |
| Imagen | Plantilla inmutable. Contiene sistema base, runtime, codigo publicado y configuracion inicial. |
| Contenedor | Proceso en ejecucion creado a partir de una imagen. Si la imagen es la receta, el contenedor es el plato servido. |
| Dockerfile | Archivo con instrucciones para construir una imagen. Define desde que imagen base partir, que copiar y que comando ejecutar. |
| Build de imagen | Proceso de leer un Dockerfile y producir una imagen versionada con un tag. |
| Puertos | Mapean un puerto de la maquina local hacia un puerto interno del contenedor. Ejemplo: `5000:8080`. |
| Variables de entorno | Valores externos que cambian el comportamiento sin recompilar. Ejemplo: connection string o URL de la API. |
| docker-compose | Forma de levantar varios contenedores juntos con redes, variables, puertos y volumenes. |
| Volumen Docker | Almacenamiento persistente para que los datos no desaparezcan al borrar un contenedor. |

En este proyecto, `docker-compose` levanta tres servicios:

| Servicio | Rol |
| --- | --- |
| `sqlserver` | Guarda productos y ordenes |
| `api` | Expone endpoints REST y Swagger |
| `blazor` | UI web que consume la API |

## 4. Comandos principales

| Comando | Para que sirve | Cuando usarlo |
| --- | --- | --- |
| `docker version` | Muestra version del cliente y del servidor Docker | Para validar que Docker esta instalado y activo |
| `docker ps` | Lista contenedores en ejecucion | Para confirmar que API, Blazor y SQL Server estan arriba |
| `docker build -t kubernetescourse-shop-api:local -f KubernetesCourse.Shop.Api/Dockerfile .` | Construye la imagen de la API | Cuando cambias codigo de la API o su Dockerfile |
| `docker build -t kubernetescourse-shop-blazor:local -f KubernetesCourse.Shop.Blazor/Dockerfile .` | Construye la imagen de Blazor | Cuando cambias codigo de la UI o su Dockerfile |
| `docker run --rm -p 5000:8080 kubernetescourse-shop-api:local` | Ejecuta un contenedor individual y publica su puerto | Para probar una imagen sin compose |
| `docker compose up -d` | Levanta todos los servicios definidos en `docker-compose.yml` en segundo plano | Para iniciar el ambiente completo |
| `docker compose logs -f` | Muestra logs de todos los servicios en tiempo real | Para diagnosticar errores de arranque |
| `docker compose down` | Detiene y elimina contenedores y red del compose | Para apagar el ambiente |
| `docker compose down -v` | Tambien elimina volumenes | Para reiniciar SQL Server desde cero |

## 5. Practica del dia

1. Verificar Docker con `docker version`.
2. Abrir el proyecto `KubernetesCourse.Shop`.
3. Revisar el Dockerfile de la API.
4. Revisar el Dockerfile de Blazor.
5. Revisar `docker-compose.yml` y ubicar servicios, puertos y variables.
6. Ejecutar `docker compose up -d`.
7. Revisar contenedores con `docker ps`.
8. Abrir Swagger de la API.
9. Abrir Blazor y crear una orden simple.
10. Revisar logs con `docker compose logs -f`.
11. Apagar el ambiente con `docker compose down`.

## 6. Resultado esperado

La aplicacion completa corre localmente en contenedores.

URLs esperadas:

| Recurso | URL |
| --- | --- |
| API Swagger | `http://localhost:5000/swagger` |
| Blazor | `http://localhost:5001` |
| Health check | `http://localhost:5000/health` |
| SQL Server | `localhost,1433` |

## 7. Checklist final

- [ ] Docker responde con `docker version`.
- [ ] Se entiende la diferencia entre imagen y contenedor.
- [ ] Se identifican los Dockerfiles de API y Blazor.
- [ ] `docker compose up -d` levanta los tres servicios.
- [ ] `docker ps` muestra API, Blazor y SQL Server.
- [ ] Swagger abre correctamente.
- [ ] Blazor permite ver productos.
- [ ] Se entiende donde estan las variables de entorno.
- [ ] El ambiente se puede apagar con `docker compose down`.
