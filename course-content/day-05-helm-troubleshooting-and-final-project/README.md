# Dia 5: Helm, Troubleshooting and Final Project

Guia concreta de laboratorio: [step-by-step.md](step-by-step.md)

## 1. Objetivo del dia

Empaquetar la aplicacion con Helm, diagnosticar errores comunes y entregar el proyecto final. Al final del dia, `KubernetesCourse.Shop` debe poder instalarse con un solo comando de Helm.

## 2. Que vamos a instalar o usar

| Herramienta | Que es | Para que la usaremos |
| --- | --- | --- |
| Helm | Gestor de paquetes para Kubernetes | Convertir los YAML en un chart configurable |
| k9s | Interfaz de terminal para Kubernetes | Navegar Pods, logs, eventos, Services y ConfigMaps |
| kubectl | CLI de Kubernetes | Diagnosticar detalles, logs y eventos |
| `charts/mini-shop` | Chart del proyecto | Desplegar SQL Server, API, Blazor, Services, Ingress, Secrets y PVC |

## 3. Conceptos que veremos

| Concepto | Explicacion |
| --- | --- |
| Helm | Herramienta que instala, actualiza y elimina conjuntos de manifiestos Kubernetes. |
| Chart | Carpeta que representa un paquete Helm. Contiene `Chart.yaml`, `values.yaml` y `templates`. |
| `Chart.yaml` | Metadatos del chart: nombre, version y descripcion. |
| `values.yaml` | Archivo de valores configurables. Ejemplo: imagenes, tags, password, host de Ingress. |
| Templates | Manifiestos YAML con variables de Helm. Permiten generar YAML diferente segun valores. |
| Release | Instalacion concreta de un chart en un namespace. Un mismo chart puede tener varias releases. |
| `helm install` | Instala una release nueva. |
| `helm upgrade` | Actualiza una release existente. |
| `helm uninstall` | Elimina una release y sus recursos. |
| k9s | Herramienta visual de terminal para explorar recursos sin escribir tantos comandos. |
| Troubleshooting | Proceso ordenado para encontrar errores: estado, eventos, logs, variables, imagenes y red. |
| Health checks | Endpoints o probes para saber si una app esta viva y lista. |
| Requests y limits | Cantidad minima y maxima de CPU/memoria que un contenedor puede usar. |
| Jobs | Recursos para ejecutar una tarea hasta terminar. Ejemplo: script de inicializacion. |
| CronJobs | Jobs programados. Ejemplo: tarea cada noche. |
| ServiceAccount | Identidad usada por Pods dentro de Kubernetes. |
| RBAC | Permisos para decir que puede hacer una identidad dentro del cluster. |

Helm no reemplaza Kubernetes. Helm genera y administra manifiestos Kubernetes de forma mas ordenada y configurable.

## 4. Comandos principales

| Comando | Para que sirve | Cuando usarlo |
| --- | --- | --- |
| `helm create mini-shop` | Crea una estructura base de chart | Para iniciar un chart desde cero |
| `helm template mini-shop charts/mini-shop` | Renderiza los YAML sin instalarlos | Para validar que los templates generan YAML correcto |
| `helm install mini-shop charts/mini-shop --namespace mini-shop --create-namespace` | Instala la release | Primera instalacion del proyecto final |
| `helm upgrade mini-shop charts/mini-shop --namespace mini-shop` | Actualiza la release | Despues de cambiar templates o `values.yaml` |
| `helm upgrade --install mini-shop charts/mini-shop --namespace mini-shop --create-namespace` | Instala si no existe o actualiza si ya existe | Comando practico para despliegues repetibles |
| `helm uninstall mini-shop --namespace mini-shop` | Elimina la release | Para limpiar el despliegue Helm |
| `helm list -n mini-shop` | Lista releases instaladas | Para confirmar nombre, namespace y revision |
| `k9s` | Abre la UI de terminal | Para revisar recursos y logs de forma interactiva |
| `kubectl describe pod <pod-name> -n mini-shop` | Muestra detalle y eventos del Pod | Primer paso cuando un Pod falla |
| `kubectl logs <pod-name> -n mini-shop` | Muestra logs del contenedor | Para ver errores de aplicacion |
| `kubectl get events -n mini-shop --sort-by=.lastTimestamp` | Lista eventos recientes ordenados | Para encontrar errores de scheduling, imagen o probes |

## 5. Practica del dia

1. Revisar estructura del chart:

   ```text
   charts/mini-shop/
   ├── Chart.yaml
   ├── values.yaml
   └── templates/
   ```

2. Renderizar manifiestos sin instalar:

   ```bash
   helm template mini-shop charts/mini-shop
   ```

3. Instalar la app completa:

   ```bash
   helm upgrade --install mini-shop charts/mini-shop --namespace mini-shop --create-namespace
   ```

4. Revisar recursos con kubectl y k9s.
5. Modificar `values.yaml`, por ejemplo el host de Ingress.
6. Actualizar la release con `helm upgrade`.
7. Simular errores comunes:

   | Error | Como detectarlo | Como corregirlo |
   | --- | --- | --- |
   | Imagen incorrecta | `ImagePullBackOff` en Pod | Corregir repository/tag o cargar imagen en Kind |
   | Variable faltante | Logs de API o Blazor | Revisar ConfigMap, Secret y `envFrom` |
   | Selector incorrecto | Service sin endpoints | Comparar labels del Pod y selector del Service |
   | Ingress mal configurado | Dominio no abre | Revisar host, paths e Ingress Controller |
   | SQL Server no inicia | Pod reinicia o falla readiness | Revisar Secret, password y PVC |

8. Usar `kubectl describe`, `kubectl logs`, eventos y k9s para diagnosticar.
9. Entregar el proyecto final con instrucciones de ejecucion.

## 6. Resultado esperado

El proyecto final se instala con Helm y queda listo para demostrarse:

- SQL Server con Secret y PVC.
- API con health check.
- Blazor consumiendo la API.
- Services internos.
- Ingress local.
- Chart configurable por `values.yaml`.

## 7. Checklist final

- [ ] El chart renderiza con `helm template`.
- [ ] La release se instala con `helm install` o `helm upgrade --install`.
- [ ] La app funciona despues de `helm upgrade`.
- [ ] Se entiende la diferencia entre chart y release.
- [ ] k9s muestra Pods, Services, ConfigMaps y Secrets.
- [ ] Se revisaron logs, eventos y `describe`.
- [ ] Se corrigieron errores simulados.
- [ ] El proyecto final queda listo para entregar.
