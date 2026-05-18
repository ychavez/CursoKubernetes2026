# Guia paso a paso: Dia 3

Objetivo practico: construir imagenes de API y Blazor, cargarlas en Kind y desplegarlas con Deployments y Services.

Nota: la API necesita SQL Server para iniciar correctamente. En este laboratorio aplicaremos tambien los recursos minimos de SQL Server, pero la explicacion detallada de Secrets, PVC y configuracion queda para el dia 4.

## Paso 0: Instalar o verificar herramientas requeridas

Para este dia necesitas las herramientas instaladas en los dias anteriores:

```powershell
docker version
kind version
kubectl version --client
```

Si falta alguna:

```powershell
winget install Docker.DockerDesktop
winget install Kubernetes.kind
winget install Kubernetes.kubectl
```

Abre Docker Desktop antes de continuar. Kind necesita Docker para cargar imagenes y ejecutar el cluster.

## Paso 1: Verificar que el cluster existe

```powershell
kubectl get nodes
```

Si no hay nodos, vuelve al dia 2 y crea el cluster con Kind.

## Paso 2: Construir imagenes Docker

Desde la raiz del proyecto:

```powershell
docker build -t kubernetescourse-shop-api:local -f KubernetesCourse.Shop.Api/Dockerfile .
docker build -t kubernetescourse-shop-blazor:local -f KubernetesCourse.Shop.Blazor/Dockerfile .
```

Estas imagenes seran usadas por los Deployments de Kubernetes.

## Paso 3: Cargar imagenes al cluster Kind

```powershell
kind load docker-image kubernetescourse-shop-api:local --name shop
kind load docker-image kubernetescourse-shop-blazor:local --name shop
```

Kind no siempre puede ver automaticamente las imagenes de tu Docker local. Este comando las copia dentro del cluster.

## Paso 4: Crear namespace

```powershell
kubectl apply -f k8s/namespace.yaml
```

Verifica:

```powershell
kubectl get namespaces
```

## Paso 5: Levantar SQL Server minimo para que la API arranque

```powershell
kubectl apply -f k8s/sqlserver-secret.yaml
kubectl apply -f k8s/sqlserver-pvc.yaml
kubectl apply -f k8s/sqlserver-deployment.yaml
kubectl apply -f k8s/sqlserver-service.yaml
```

Espera a que este listo:

```powershell
kubectl rollout status deployment/sqlserver -n mini-shop --timeout=180s
```

## Paso 6: Desplegar API

```powershell
kubectl apply -f k8s/api-configmap.yaml
kubectl apply -f k8s/api-secret.yaml
kubectl apply -f k8s/api-deployment.yaml
kubectl apply -f k8s/api-service.yaml
```

Revisa estado:

```powershell
kubectl get deployments -n mini-shop
kubectl get pods -n mini-shop
```

Espera rollout:

```powershell
kubectl rollout status deployment/api -n mini-shop --timeout=180s
```

## Paso 7: Desplegar Blazor

```powershell
kubectl apply -f k8s/blazor-configmap.yaml
kubectl apply -f k8s/blazor-deployment.yaml
kubectl apply -f k8s/blazor-service.yaml
```

Espera rollout:

```powershell
kubectl rollout status deployment/blazor -n mini-shop --timeout=180s
```

## Paso 8: Revisar Services

```powershell
kubectl get services -n mini-shop
```

Debes ver:

- `sqlserver`
- `api`
- `blazor`

## Paso 9: Probar API con port-forward

En una terminal:

```powershell
kubectl port-forward service/api 5000:80 -n mini-shop
```

Abre:

```text
http://localhost:5000/swagger
http://localhost:5000/health
```

Usa `Ctrl + C` para detener el port-forward.

## Paso 10: Probar Blazor con port-forward

En una terminal:

```powershell
kubectl port-forward service/blazor 5001:80 -n mini-shop
```

Abre:

```text
http://localhost:5001
```

Valida que se muestren productos y se pueda crear una orden.

## Paso 11: Escalar API

```powershell
kubectl scale deployment/api --replicas=2 -n mini-shop
kubectl get pods -n mini-shop
```

Debes ver dos Pods de API.

Regresa a una replica:

```powershell
kubectl scale deployment/api --replicas=1 -n mini-shop
```

## Paso 12: Probar rolling update

Construye una nueva imagen con tag `v2`:

```powershell
docker build -t kubernetescourse-shop-api:v2 -f KubernetesCourse.Shop.Api/Dockerfile .
kind load docker-image kubernetescourse-shop-api:v2 --name shop
```

Actualiza el Deployment:

```powershell
kubectl set image deployment/api api=kubernetescourse-shop-api:v2 -n mini-shop
kubectl rollout status deployment/api -n mini-shop
kubectl rollout history deployment/api -n mini-shop
```

## Paso 13: Probar rollback

```powershell
kubectl rollout undo deployment/api -n mini-shop
kubectl rollout status deployment/api -n mini-shop
```

## Validacion final

- Las imagenes se construyeron.
- Las imagenes se cargaron en Kind.
- API, Blazor y SQL Server tienen Pods en estado `Running`.
- Los Services existen.
- API responde por `port-forward`.
- Blazor responde por `port-forward`.
- Se practico escalado.
- Se practico rollout y rollback.
