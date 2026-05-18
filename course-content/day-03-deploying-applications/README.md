# Dia 3: Deploying Applications

Guia concreta de laboratorio: [step-by-step.md](step-by-step.md)

## 1. Objetivo del dia

Desplegar la API y Blazor en Kubernetes usando Deployments y Services. Al final del dia, la aplicacion debe correr dentro del cluster Kind y poder probarse con `port-forward`.

## 2. Que vamos a instalar o usar

| Herramienta | Que es | Para que la usaremos |
| --- | --- | --- |
| kubectl | CLI de Kubernetes | Crear Deployments, Services y revisar estado |
| Docker | Motor de contenedores | Construir imagenes de API y Blazor |
| Kind | Cluster local | Cargar imagenes locales y ejecutarlas en Kubernetes |
| `KubernetesCourse.Shop` | Proyecto final | Aplicacion que vamos a desplegar |

## 3. Conceptos que veremos

| Concepto | Explicacion |
| --- | --- |
| Deployment | Recurso que administra Pods de una aplicacion. Mantiene replicas, permite actualizaciones y rollback. |
| ReplicaSet | Recurso creado por un Deployment para asegurar que exista el numero deseado de Pods. |
| Label | Par clave-valor pegado a un recurso. Sirve para identificar y agrupar Pods. |
| Selector | Regla que usa labels para encontrar recursos. Un Service usa selectors para saber a que Pods enviar trafico. |
| Service | Direccion estable para acceder a Pods. Los Pods pueden cambiar, pero el Service permanece. |
| ClusterIP | Tipo de Service interno. Solo es accesible dentro del cluster. |
| NodePort | Tipo de Service que expone un puerto en los nodos. Util en local, aunque Ingress sera mejor para HTTP. |
| Escalado | Cambiar el numero de replicas de una aplicacion. |
| Rolling update | Actualizacion gradual de Pods para evitar apagar toda la app al mismo tiempo. |
| Rollback | Regresar a una version anterior del Deployment. |
| `kind load docker-image` | Copia una imagen Docker local dentro del cluster Kind. |

Idea clave: no desplegamos un Pod manual para la API. Usamos Deployment, porque queremos reinicios automaticos, replicas y actualizaciones controladas.

## 4. Comandos principales

| Comando | Para que sirve | Cuando usarlo |
| --- | --- | --- |
| `docker build -t kubernetescourse-shop-api:local -f KubernetesCourse.Shop.Api/Dockerfile .` | Construye la imagen local de la API | Antes de desplegar o despues de cambiar codigo |
| `docker build -t kubernetescourse-shop-blazor:local -f KubernetesCourse.Shop.Blazor/Dockerfile .` | Construye la imagen local de Blazor | Antes de desplegar o despues de cambiar UI |
| `kind load docker-image kubernetescourse-shop-api:local --name shop` | Copia la imagen de API al cluster Kind | Para que Kubernetes pueda usar una imagen local |
| `kind load docker-image kubernetescourse-shop-blazor:local --name shop` | Copia la imagen de Blazor al cluster Kind | Para ejecutar Blazor dentro del cluster |
| `kubectl apply -f k8s/api-deployment.yaml` | Crea o actualiza el Deployment de la API | Al aplicar el manifiesto de API |
| `kubectl apply -f k8s/blazor-deployment.yaml` | Crea o actualiza el Deployment de Blazor | Al aplicar el manifiesto de Blazor |
| `kubectl get deployments -n mini-shop` | Lista Deployments y replicas listas | Para revisar si la app esta desplegada |
| `kubectl get services -n mini-shop` | Lista Services y puertos | Para revisar como se expone cada aplicacion |
| `kubectl port-forward service/api 5000:80 -n mini-shop` | Redirige trafico local al Service de API | Para probar Swagger desde la maquina local |
| `kubectl port-forward service/blazor 5001:80 -n mini-shop` | Redirige trafico local al Service de Blazor | Para probar la UI desde la maquina local |
| `kubectl scale deployment/api --replicas=2 -n mini-shop` | Cambia replicas del Deployment | Para practicar escalado horizontal |
| `kubectl rollout status deployment/api -n mini-shop` | Muestra si el rollout termino bien | Despues de actualizar imagen o manifiesto |
| `kubectl rollout history deployment/api -n mini-shop` | Muestra historial de versiones | Para saber si hay versiones a las que volver |
| `kubectl rollout undo deployment/api -n mini-shop` | Regresa al rollout anterior | Para corregir una actualizacion mala |

## 5. Practica del dia

1. Construir imagenes Docker de API y Blazor.
2. Cargar ambas imagenes al cluster Kind.
3. Aplicar el namespace si no existe.
4. Crear Deployment de API.
5. Crear Deployment de Blazor.
6. Crear Services para API y Blazor.
7. Probar API con:

   ```bash
   kubectl port-forward service/api 5000:80 -n mini-shop
   ```

8. Probar Blazor con:

   ```bash
   kubectl port-forward service/blazor 5001:80 -n mini-shop
   ```

9. Escalar API a 2 replicas.
10. Revisar el rollout.
11. Simular una actualizacion y volver con rollback.

## 6. Resultado esperado

API y Blazor corren dentro de Kubernetes. El estudiante entiende que Deployment administra Pods y que Service da una direccion estable para acceder a ellos.

## 7. Checklist final

- [ ] Las imagenes Docker se construyen correctamente.
- [ ] Las imagenes se cargan en Kind.
- [ ] Los Deployments quedan en estado `Ready`.
- [ ] Se entiende como labels y selectors conectan Services con Pods.
- [ ] Los Services apuntan a los Pods correctos.
- [ ] `port-forward` permite probar API y Blazor.
- [ ] Se ejecuto un escalado.
- [ ] Se reviso rollout y rollback.
