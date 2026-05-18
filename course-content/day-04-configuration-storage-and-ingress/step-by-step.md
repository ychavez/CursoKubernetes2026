# Guia paso a paso: Dia 4

Objetivo practico: revisar configuracion, secretos, almacenamiento persistente e instalar Ingress para abrir la app con `shop.local`.

## Paso 0: Instalar o verificar herramientas requeridas

Para este dia necesitas Docker, Kind y kubectl. Verifica:

```powershell
docker version
kind version
kubectl version --client
```

Si falta alguna herramienta:

```powershell
winget install Docker.DockerDesktop
winget install Kubernetes.kind
winget install Kubernetes.kubectl
```

Tambien necesitaras permisos de administrador para editar el archivo `hosts` de Windows.

## Paso 1: Confirmar que el cluster fue creado con puertos 80 y 443

El cluster del dia 2 debio crearse con `kind-config.yaml` y `extraPortMappings`.

Valida que el cluster existe:

```powershell
kubectl get nodes
```

Si necesitas recrearlo, vuelve al dia 2 y usa:

```powershell
kind create cluster --name shop --config kind-config.yaml
```

## Paso 2: Construir y cargar imagenes si hace falta

```powershell
docker build -t kubernetescourse-shop-api:local -f KubernetesCourse.Shop.Api/Dockerfile .
docker build -t kubernetescourse-shop-blazor:local -f KubernetesCourse.Shop.Blazor/Dockerfile .
kind load docker-image kubernetescourse-shop-api:local --name shop
kind load docker-image kubernetescourse-shop-blazor:local --name shop
```

## Paso 3: Aplicar recursos base

```powershell
kubectl apply -f k8s/namespace.yaml
kubectl apply -f k8s/sqlserver-secret.yaml
kubectl apply -f k8s/sqlserver-pvc.yaml
kubectl apply -f k8s/sqlserver-deployment.yaml
kubectl apply -f k8s/sqlserver-service.yaml
kubectl apply -f k8s/api-configmap.yaml
kubectl apply -f k8s/api-secret.yaml
kubectl apply -f k8s/api-deployment.yaml
kubectl apply -f k8s/api-service.yaml
kubectl apply -f k8s/blazor-configmap.yaml
kubectl apply -f k8s/blazor-deployment.yaml
kubectl apply -f k8s/blazor-service.yaml
```

## Paso 4: Revisar ConfigMaps

```powershell
kubectl get configmaps -n mini-shop
kubectl describe configmap api-config -n mini-shop
kubectl describe configmap blazor-config -n mini-shop
```

Aqui debes identificar:

- `ASPNETCORE_ENVIRONMENT`
- `ApiSettings__BaseUrl`
- `BackendApi__BaseUrl`

## Paso 5: Revisar Secrets

```powershell
kubectl get secrets -n mini-shop
kubectl describe secret sqlserver-secret -n mini-shop
kubectl describe secret api-secret -n mini-shop
```

Kubernetes no muestra el valor real del Secret con `describe`. Eso es esperado.

## Paso 6: Revisar almacenamiento persistente

```powershell
kubectl get pvc -n mini-shop
kubectl describe pvc sqlserver-data -n mini-shop
```

El PVC debe estar en estado `Bound`.

## Paso 7: Esperar que la app este lista

```powershell
kubectl rollout status deployment/sqlserver -n mini-shop --timeout=180s
kubectl rollout status deployment/api -n mini-shop --timeout=180s
kubectl rollout status deployment/blazor -n mini-shop --timeout=180s
```

## Paso 8: Instalar NGINX Ingress Controller para Kind

El Ingress Controller es el componente que realmente recibe trafico HTTP externo y lo manda a los Services internos. El recurso `Ingress` por si solo no publica nada si no existe un controller.

```powershell
kubectl apply -f https://raw.githubusercontent.com/kubernetes/ingress-nginx/main/deploy/static/provider/kind/deploy.yaml
```

Espera a que el controller este listo:

```powershell
kubectl wait --namespace ingress-nginx --for=condition=ready pod --selector=app.kubernetes.io/component=controller --timeout=180s
```

## Paso 9: Aplicar Ingress del proyecto

```powershell
kubectl apply -f k8s/ingress.yaml
```

Revisa:

```powershell
kubectl get ingress -n mini-shop
kubectl describe ingress mini-shop-ingress -n mini-shop
```

## Paso 10: Configurar archivo hosts

En Windows, abre como administrador:

```text
C:\Windows\System32\drivers\etc\hosts
```

Agrega:

```text
127.0.0.1 shop.local
```

Guarda el archivo.

## Paso 11: Probar desde navegador

Abre:

```text
http://shop.local
http://shop.local/swagger
http://shop.local/health
```

## Paso 12: Diagnosticar si no abre

Revisa Ingress:

```powershell
kubectl describe ingress mini-shop-ingress -n mini-shop
```

Revisa Pods:

```powershell
kubectl get pods -n mini-shop
```

Revisa logs de API:

```powershell
kubectl logs deployment/api -n mini-shop
```

Revisa logs de Blazor:

```powershell
kubectl logs deployment/blazor -n mini-shop
```

Revisa el controller de Ingress:

```powershell
kubectl logs -n ingress-nginx deployment/ingress-nginx-controller
```

## Validacion final

- ConfigMaps existen.
- Secrets existen.
- PVC esta `Bound`.
- SQL Server, API y Blazor estan listos.
- NGINX Ingress Controller esta listo.
- `shop.local` esta en el archivo hosts.
- La app abre en `http://shop.local`.
- Swagger abre en `http://shop.local/swagger`.
