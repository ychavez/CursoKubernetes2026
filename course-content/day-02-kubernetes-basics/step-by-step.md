# Guia paso a paso: Dia 2

Objetivo practico: crear un cluster local con Kind, crear un namespace y desplegar un primer Pod desde YAML.

## Paso 0: Instalar herramientas requeridas

Necesitas Docker instalado y encendido desde el dia 1. Para Kubernetes local instala `kubectl` y Kind:

```powershell
winget install Kubernetes.kubectl
winget install Kubernetes.kind
```

Si `winget` no encuentra algun paquete, busca el nombre exacto:

```powershell
winget search kubectl
winget search kind
```

Despues de instalar, cierra y abre de nuevo la terminal.

## Paso 1: Verificar herramientas

```powershell
kind version
kubectl version --client
docker version
```

Estos comandos confirman que Kind, kubectl y Docker estan disponibles.

## Paso 2: Crear archivo de configuracion para Kind

Crea un archivo llamado `kind-config.yaml` en la raiz del proyecto:

```yaml
kind: Cluster
apiVersion: kind.x-k8s.io/v1alpha4
nodes:
  - role: control-plane
    extraPortMappings:
      - containerPort: 80
        hostPort: 80
        protocol: TCP
      - containerPort: 443
        hostPort: 443
        protocol: TCP
```

Por que usamos este archivo:

- Crea un cluster Kind.
- Prepara los puertos 80 y 443 para usar Ingress en el dia 4.
- Evita recrear el cluster despues.

## Paso 3: Crear el cluster

```powershell
kind create cluster --name shop --config kind-config.yaml
```

Si ya existe un cluster con ese nombre y quieres empezar desde cero:

```powershell
kind delete cluster --name shop
kind create cluster --name shop --config kind-config.yaml
```

## Paso 4: Validar conexion con Kubernetes

```powershell
kubectl get nodes
```

Resultado esperado: debe aparecer un nodo en estado `Ready`.

## Paso 5: Crear namespace del curso

```powershell
kubectl create namespace mini-shop
```

Verifica:

```powershell
kubectl get namespaces
```

El namespace ayuda a mantener separados los recursos del curso.

## Paso 6: Crear un manifiesto de Pod

Crea un archivo llamado `pod-nginx.yaml`:

```yaml
apiVersion: v1
kind: Pod
metadata:
  name: first-pod
  namespace: mini-shop
  labels:
    app: first-pod
spec:
  containers:
    - name: nginx
      image: nginx:1.27
      ports:
        - containerPort: 80
```

Que significa:

| Campo | Explicacion |
| --- | --- |
| `apiVersion` | Version de la API de Kubernetes para este recurso |
| `kind` | Tipo de recurso, en este caso `Pod` |
| `metadata.name` | Nombre del Pod |
| `metadata.namespace` | Namespace donde se crea |
| `labels` | Etiquetas para identificar el recurso |
| `containers` | Lista de contenedores dentro del Pod |
| `image` | Imagen Docker que ejecutara el contenedor |

## Paso 7: Aplicar el Pod

```powershell
kubectl apply -f pod-nginx.yaml
```

Este comando envia el YAML al cluster. Kubernetes intentara crear el recurso descrito.

## Paso 8: Revisar estado del Pod

```powershell
kubectl get pods -n mini-shop
```

Resultado esperado: `first-pod` debe aparecer en estado `Running`.

## Paso 9: Inspeccionar el Pod

```powershell
kubectl describe pod first-pod -n mini-shop
```

Este comando muestra:

- Imagen usada.
- Node donde se ejecuto.
- Estado del contenedor.
- Eventos del Pod.

## Paso 10: Ver logs

```powershell
kubectl logs first-pod -n mini-shop
```

En este caso NGINX puede no mostrar mucho al inicio. Lo importante es aprender el comando.

## Paso 11: Probar acceso con port-forward

```powershell
kubectl port-forward pod/first-pod 8080:80 -n mini-shop
```

Abre:

```text
http://localhost:8080
```

Usa `Ctrl + C` para detener el port-forward.

## Paso 12: Eliminar el Pod

```powershell
kubectl delete -f pod-nginx.yaml
```

Verifica:

```powershell
kubectl get pods -n mini-shop
```

## Validacion final

- El cluster `shop` existe.
- `kubectl get nodes` muestra un nodo `Ready`.
- Existe el namespace `mini-shop`.
- El Pod se creo desde YAML.
- Se uso `get`, `describe`, `logs` y `port-forward`.
- El Pod se elimino correctamente.
