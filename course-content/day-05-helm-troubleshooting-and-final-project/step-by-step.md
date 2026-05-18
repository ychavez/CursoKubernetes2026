# Guia paso a paso: Dia 5

Objetivo practico: instalar el proyecto completo con Helm, actualizar valores y diagnosticar errores comunes.

## Paso 0: Instalar herramientas requeridas

Para este dia necesitas Helm y k9s, ademas de Docker, Kind y kubectl:

```powershell
winget install Helm.Helm
winget install Derailed.k9s
```

Si `winget` no encuentra algun paquete, busca el nombre exacto:

```powershell
winget search helm
winget search k9s
```

Despues de instalar, cierra y abre de nuevo la terminal.

## Paso 1: Verificar herramientas

```powershell
helm version
k9s version
kubectl version --client
```

Si `helm` o `k9s` no responden, instalalos antes de continuar.

## Paso 2: Limpiar recursos instalados manualmente

Si vienes del dia 4, elimina los recursos aplicados con kubectl para evitar conflictos con Helm:

```powershell
kubectl delete -f k8s --ignore-not-found=true
```

Espera a que el namespace desaparezca:

```powershell
kubectl get namespaces
```

## Paso 3: Construir y cargar imagenes

```powershell
docker build -t kubernetescourse-shop-api:local -f KubernetesCourse.Shop.Api/Dockerfile .
docker build -t kubernetescourse-shop-blazor:local -f KubernetesCourse.Shop.Blazor/Dockerfile .
kind load docker-image kubernetescourse-shop-api:local --name shop
kind load docker-image kubernetescourse-shop-blazor:local --name shop
```

## Paso 4: Revisar estructura del chart

```powershell
dir charts/mini-shop
dir charts/mini-shop/templates
```

Archivos importantes:

| Archivo | Para que sirve |
| --- | --- |
| `Chart.yaml` | Metadatos del chart |
| `values.yaml` | Valores configurables |
| `templates` | Manifiestos generados por Helm |

## Paso 5: Renderizar YAML sin instalar

```powershell
helm template mini-shop charts/mini-shop
```

Este comando sirve para revisar que Helm puede generar YAML valido antes de tocar el cluster.

## Paso 6: Instalar el proyecto completo

```powershell
helm upgrade --install mini-shop charts/mini-shop --namespace mini-shop --create-namespace
```

Que hace:

- Crea la release `mini-shop`.
- Crea el namespace si no existe.
- Instala SQL Server, API, Blazor, Services, ConfigMaps, Secrets, PVC e Ingress.

## Paso 7: Revisar release

```powershell
helm list -n mini-shop
```

Debes ver la release `mini-shop` en estado `deployed`.

## Paso 8: Revisar recursos con kubectl

```powershell
kubectl get pods -n mini-shop
kubectl get services -n mini-shop
kubectl get ingress -n mini-shop
kubectl get pvc -n mini-shop
```

## Paso 9: Revisar recursos con k9s

```powershell
k9s
```

Dentro de k9s:

| Accion | Para que sirve |
| --- | --- |
| `:pods` | Ver Pods |
| `:svc` | Ver Services |
| `:ingress` | Ver Ingress |
| `:cm` | Ver ConfigMaps |
| `:secrets` | Ver Secrets |
| `l` sobre un Pod | Ver logs |
| `d` sobre un recurso | Describir recurso |
| `0` | Ver todos los namespaces |

## Paso 10: Actualizar un valor con Helm

Escala Blazor a 2 replicas:

```powershell
helm upgrade mini-shop charts/mini-shop --namespace mini-shop --set blazor.replicaCount=2
kubectl get pods -n mini-shop
```

Regresa a 1 replica:

```powershell
helm upgrade mini-shop charts/mini-shop --namespace mini-shop --set blazor.replicaCount=1
```

## Paso 11: Simular error de imagen

Cambia temporalmente el tag de API a uno que no existe:

```powershell
helm upgrade mini-shop charts/mini-shop --namespace mini-shop --set api.image.tag=missing
```

Revisa el error:

```powershell
kubectl get pods -n mini-shop
kubectl describe pod <api-pod-name> -n mini-shop
kubectl get events -n mini-shop --sort-by=.lastTimestamp
```

Debes encontrar algo como `ImagePullBackOff` o `ErrImagePull`.

Corrige:

```powershell
helm upgrade mini-shop charts/mini-shop --namespace mini-shop --set api.image.tag=local
kubectl rollout status deployment/mini-shop-api -n mini-shop --timeout=180s
```

## Paso 12: Simular error de configuracion

Cambia temporalmente la URL interna de la API usada por Blazor:

```powershell
kubectl patch configmap mini-shop-blazor -n mini-shop --type merge -p '{"data":{"BackendApi__BaseUrl":"http://api-wrong"}}'
kubectl rollout restart deployment/mini-shop-blazor -n mini-shop
kubectl rollout status deployment/mini-shop-blazor -n mini-shop --timeout=180s
```

Revisa el ConfigMap:

```powershell
kubectl describe configmap mini-shop-blazor -n mini-shop
```

Abre Blazor y valida que no puede cargar datos de la API. Luego revisa logs:

```powershell
kubectl logs deployment/mini-shop-blazor -n mini-shop
kubectl describe service mini-shop-api -n mini-shop
```

Corrige regresando al valor generado por Helm:

```powershell
helm upgrade mini-shop charts/mini-shop --namespace mini-shop
kubectl rollout restart deployment/mini-shop-blazor -n mini-shop
kubectl rollout status deployment/mini-shop-blazor -n mini-shop --timeout=180s
```

## Paso 13: Probar aplicacion final

Verifica que `hosts` tenga:

```text
127.0.0.1 shop.local
```

Abre:

```text
http://shop.local
http://shop.local/swagger
http://shop.local/health
```

## Paso 14: Desinstalar release

```powershell
helm uninstall mini-shop --namespace mini-shop
```

Si quieres borrar tambien el namespace:

```powershell
kubectl delete namespace mini-shop
```

## Validacion final

- `helm template` genera YAML.
- `helm upgrade --install` instala la app.
- `helm list` muestra la release.
- k9s permite revisar recursos.
- Se simulo y corrigio un error de imagen.
- Se revisaron logs, eventos y describe.
- La app final abre en `shop.local`.
