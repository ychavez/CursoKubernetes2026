# Temario detallado por dia

Este documento resume los temas que veremos cada dia y explica rapidamente para que sirve cada uno dentro del curso. La meta es conectar cada concepto con el proyecto `KubernetesCourse.Shop`.

## Dia 1: Local Environment and Docker

| Tema | Explicacion rapida |
| --- | --- |
| Ambiente local | Preparar la maquina con las herramientas necesarias para desarrollar, construir y probar la app. |
| Docker | Plataforma para empaquetar aplicaciones en contenedores reproducibles. |
| Imagen Docker | Plantilla que contiene runtime, archivos publicados y configuracion base de una aplicacion. |
| Contenedor | Instancia en ejecucion de una imagen. Es lo que realmente corre en la maquina. |
| Dockerfile | Archivo con los pasos para construir una imagen Docker. |
| Build de imagen | Proceso que convierte un Dockerfile y el codigo fuente en una imagen ejecutable. |
| Puertos | Permiten acceder desde la maquina local a servicios que corren dentro de contenedores. |
| Variables de entorno | Valores externos para configurar una app sin cambiar el codigo. |
| Volumen Docker | Almacenamiento persistente usado por contenedores, por ejemplo para SQL Server. |
| docker-compose | Herramienta para levantar varios contenedores relacionados con un solo archivo YAML. |
| API + Blazor + SQL Server | Primer despliegue local completo del proyecto usando contenedores. |

## Dia 2: Kubernetes Basics

| Tema | Explicacion rapida |
| --- | --- |
| Kubernetes | Plataforma para ejecutar, conectar y administrar contenedores en un cluster. |
| Kind | Herramienta para crear clusters Kubernetes locales usando Docker. |
| Cluster | Conjunto de nodos administrados por Kubernetes. En Kind vive dentro de contenedores Docker. |
| Node | Maquina donde Kubernetes ejecuta Pods. En local, cada node de Kind es un contenedor. |
| Control Plane | Parte del cluster que decide y coordina el estado de Kubernetes. |
| Pod | Unidad minima de ejecucion en Kubernetes. Normalmente contiene un contenedor principal. |
| Manifiesto YAML | Archivo donde declaramos recursos Kubernetes como Pods, Services o Deployments. |
| kubectl | CLI para comunicarnos con el cluster y administrar recursos. |
| Namespace | Separacion logica para ordenar recursos por proyecto, ambiente o equipo. |
| Logs | Salida escrita por una aplicacion dentro de un contenedor. |
| Eventos | Mensajes del cluster que ayudan a entender errores o cambios de estado. |

## Dia 3: Deploying Applications

| Tema | Explicacion rapida |
| --- | --- |
| Deployment | Recurso que administra Pods, replicas y actualizaciones de una aplicacion. |
| ReplicaSet | Recurso creado por un Deployment para mantener el numero deseado de Pods. |
| Labels | Etiquetas clave-valor para identificar recursos. |
| Selectors | Reglas que encuentran recursos usando labels. |
| Service | Punto de acceso estable para llegar a Pods aunque cambien o se reinicien. |
| ClusterIP | Tipo de Service accesible solo dentro del cluster. |
| NodePort | Tipo de Service que expone un puerto en los nodos del cluster. |
| Port-forward | Redireccion temporal desde la maquina local hacia un Service o Pod. |
| Escalado | Aumentar o reducir replicas de una aplicacion. |
| Rolling update | Actualizacion gradual de Pods sin apagar toda la app al mismo tiempo. |
| Rollback | Regresar a una version anterior cuando una actualizacion falla. |
| kind load docker-image | Copiar imagenes locales al cluster Kind para que Kubernetes pueda ejecutarlas. |

## Dia 4: Configuration, Storage and Ingress

| Tema | Explicacion rapida |
| --- | --- |
| ConfigMap | Recurso para guardar configuracion no sensible, como URLs o ambiente. |
| Secret | Recurso para guardar datos sensibles, como passwords o connection strings. |
| Variables de entorno en Kubernetes | Forma comun de inyectar ConfigMaps y Secrets en contenedores. |
| Volume | Directorio montado dentro de un contenedor. |
| PersistentVolumeClaim | Solicitud de almacenamiento persistente para que los datos sobrevivan al reinicio de Pods. |
| SQL Server en Kubernetes | Ejecucion de la base de datos dentro del cluster usando Secret y PVC. |
| Service interno | Nombre estable para que componentes internos se comuniquen dentro del cluster. |
| Ingress | Reglas HTTP para publicar Services fuera del cluster. |
| Ingress Controller | Componente que implementa las reglas Ingress. Usaremos NGINX. |
| Dominio local | Nombre como `shop.local` para acceder a la app desde el navegador. |
| Archivo hosts | Archivo local que permite apuntar `shop.local` a la IP del cluster. |

## Dia 5: Helm, Troubleshooting and Final Project

| Tema | Explicacion rapida |
| --- | --- |
| Helm | Herramienta para empaquetar, instalar y actualizar aplicaciones Kubernetes. |
| Chart | Paquete Helm que contiene templates, valores y metadatos. |
| Chart.yaml | Archivo con nombre, version y descripcion del chart. |
| values.yaml | Archivo donde se definen valores configurables como imagenes, tags y host. |
| Templates | Manifiestos YAML con variables de Helm. |
| Release | Instalacion concreta de un chart en un namespace. |
| helm install | Instala una release nueva. |
| helm upgrade | Actualiza una release existente. |
| helm uninstall | Elimina una release instalada. |
| helm template | Renderiza los YAML finales sin instalarlos. Muy util para revisar errores. |
| k9s | Herramienta visual de terminal para inspeccionar recursos, logs y eventos. |
| Troubleshooting | Proceso para diagnosticar fallas revisando estado, logs, eventos, imagenes y configuracion. |
| Health checks | Endpoints o probes que indican si una app esta viva y lista para recibir trafico. |
| Requests y limits | Configuracion de recursos minimos y maximos de CPU/memoria por contenedor. |
| Jobs | Recursos para ejecutar tareas que terminan, como scripts de inicializacion. |
| CronJobs | Jobs programados para correr en horarios definidos. |
| ServiceAccounts | Identidades que usan los Pods dentro de Kubernetes. |
| RBAC basico | Permisos que controlan que puede hacer una identidad en el cluster. |
| Proyecto final | Instalacion completa de `KubernetesCourse.Shop` usando Helm y buenas practicas basicas. |

## Lectura recomendada por dia

| Dia | Documento |
| --- | --- |
| 1 | [Local Environment and Docker](day-01-local-environment-and-docker/README.md) |
| 2 | [Kubernetes Basics](day-02-kubernetes-basics/README.md) |
| 3 | [Deploying Applications](day-03-deploying-applications/README.md) |
| 4 | [Configuration, Storage and Ingress](day-04-configuration-storage-and-ingress/README.md) |
| 5 | [Helm, Troubleshooting and Final Project](day-05-helm-troubleshooting-and-final-project/README.md) |
