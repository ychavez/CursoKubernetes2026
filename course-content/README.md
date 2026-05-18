# Curso: Kubernetes local con .NET

Curso practico de 5 dias para aprender Docker y Kubernetes local usando Kind. Durante el curso desplegaremos `KubernetesCourse.Shop`, una solucion .NET con API, Blazor y SQL Server.

La idea no es aprender Kubernetes en abstracto. Cada tema se conecta con una tarea real del proyecto: construir imagenes, crear manifiestos, levantar SQL Server, publicar con Ingress, empaquetar con Helm y diagnosticar errores.

## Requisitos

| Requisito | Para que se necesita |
| --- | --- |
| Terminal basica | Ejecutar comandos de Docker, kubectl y Helm |
| .NET basico | Entender la API, Blazor y las variables de configuracion |
| HTTP basico | Probar endpoints, Swagger y health checks |
| Docker instalado | Ejecutar contenedores y crear el cluster Kind |

## Herramientas a instalar

| Herramienta | Que es | Para que la usaremos |
| --- | --- | --- |
| Docker Desktop | Motor local de contenedores | Construir imagenes y ejecutar SQL Server, API y Blazor |
| Visual Studio Code | Editor de codigo | Editar C#, Dockerfile, YAML y Markdown |
| Git | Control de versiones | Clonar o versionar el proyecto |
| kubectl | CLI oficial de Kubernetes | Crear, consultar y borrar recursos del cluster |
| Kind | Kubernetes in Docker | Crear un cluster local ligero para practicar |
| Helm | Gestor de paquetes para Kubernetes | Empaquetar todos los manifiestos en un chart |
| k9s | UI de terminal para Kubernetes | Revisar pods, logs, eventos y recursos rapidamente |
| NGINX Ingress Controller | Componente de entrada HTTP | Publicar la app con un dominio local como `shop.local` |

Extensiones recomendadas de VS Code:

| Extension | Uso |
| --- | --- |
| Docker | Ver imagenes, contenedores y Dockerfiles |
| Kubernetes | Navegar recursos YAML y clusters |
| YAML | Validacion y autocompletado de manifiestos |
| REST Client | Probar endpoints HTTP desde archivos `.http` |

## Estructura de los 5 dias

| Dia | Tema | Que se aprende | Resultado |
| --- | --- | --- | --- |
| 1 | Ambiente local y Docker | Imagenes, contenedores, puertos, variables y compose | App corriendo con `docker-compose` |
| 2 | Fundamentos de Kubernetes | Cluster, node, pod, namespace y kubectl | Cluster Kind y primer Pod |
| 3 | Despliegue de aplicaciones | Deployments, Services, escalado y rollbacks | API y Blazor en Kubernetes |
| 4 | Configuracion, storage e ingress | ConfigMaps, Secrets, PVC, SQL Server e Ingress | App publicada con dominio local |
| 5 | Helm y troubleshooting | Charts, releases, k9s, errores comunes y entrega | App instalada con Helm |

Para ver el detalle de los temas y una explicacion rapida de cada uno, revisa [Temario detallado por dia](topics-by-day.md).

## Guias paso a paso

| Dia | Guia practica |
| --- | --- |
| 1 | [Dia 1 step-by-step](day-01-local-environment-and-docker/step-by-step.md) |
| 2 | [Dia 2 step-by-step](day-02-kubernetes-basics/step-by-step.md) |
| 3 | [Dia 3 step-by-step](day-03-deploying-applications/step-by-step.md) |
| 4 | [Dia 4 step-by-step](day-04-configuration-storage-and-ingress/step-by-step.md) |
| 5 | [Dia 5 step-by-step](day-05-helm-troubleshooting-and-final-project/step-by-step.md) |

## Proyecto final

`KubernetesCourse.Shop` es un mini eCommerce didactico con:

- ASP.NET Core Web API: expone productos y ordenes.
- Blazor: interfaz web para ver productos y crear ordenes.
- SQL Server: base de datos del sistema.
- Docker: empaqueta cada aplicacion como imagen.
- Kubernetes local con Kind: ejecuta el sistema como si estuviera en un cluster.
- kubectl: administra los recursos.
- Helm: empaqueta el despliegue final.
- NGINX Ingress: publica la app con dominio local.

## Resultado esperado

Al finalizar, el estudiante podra:

- Construir imagenes Docker.
- Ejecutar la aplicacion con `docker-compose`.
- Crear un cluster local con Kind.
- Desplegar API, Blazor y SQL Server en Kubernetes.
- Usar ConfigMaps, Secrets y PVC.
- Publicar la app con Ingress.
- Empaquetar el proyecto con Helm.
- Diagnosticar errores con `kubectl`, logs, eventos y k9s.
