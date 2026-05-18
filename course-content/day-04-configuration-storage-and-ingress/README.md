# Dia 4: Configuration, Storage and Ingress

Guia concreta de laboratorio: [step-by-step.md](step-by-step.md)

## 1. Objetivo del dia

Agregar configuracion, secretos, persistencia y publicacion local por dominio. Al final del dia, API, Blazor y SQL Server deben correr en Kubernetes y abrirse desde un dominio local como `shop.local`.

## 2. Que vamos a instalar o usar

| Herramienta | Que es | Para que la usaremos |
| --- | --- | --- |
| kubectl | CLI de Kubernetes | Aplicar ConfigMaps, Secrets, PVC, Deployments, Services e Ingress |
| NGINX Ingress Controller | Controlador que recibe HTTP externo | Publicar Blazor y API por rutas o dominio |
| Archivo `hosts` local | Archivo del sistema operativo para resolver nombres | Apuntar `shop.local` al cluster local |
| SQL Server | Base de datos relacional | Persistir productos y ordenes |

## 3. Conceptos que veremos

| Concepto | Explicacion |
| --- | --- |
| ConfigMap | Recurso para guardar configuracion no sensible. Ejemplo: `ASPNETCORE_ENVIRONMENT` o `BackendApi__BaseUrl`. |
| Secret | Recurso para guardar datos sensibles. Ejemplo: password de SQL Server o connection string. |
| Variables de entorno | Forma comun de inyectar ConfigMaps y Secrets dentro de contenedores. |
| Volume | Directorio montado dentro de un contenedor. Puede venir de diferentes tipos de almacenamiento. |
| PersistentVolumeClaim | Solicitud de almacenamiento persistente. Permite que SQL Server conserve datos aunque el Pod cambie. |
| SQL Server en Kubernetes | Base de datos ejecutada como Pod, con password por Secret y datos en PVC. |
| Service interno | Nombre estable dentro del cluster. La API puede conectarse a `sqlserver` aunque cambie el Pod de base de datos. |
| Ingress | Recurso que define reglas HTTP externas hacia Services internos. |
| Ingress Controller | Componente que implementa esas reglas. Sin controller, el Ingress no hace nada. |
| Dominio local | Nombre como `shop.local` usado solo en tu maquina para entrar a la app. |
| Archivo `hosts` | Archivo que permite mapear `shop.local` a una IP local sin DNS real. |

En Kubernetes, la configuracion debe vivir fuera de la imagen. La misma imagen de API puede ejecutarse en local, pruebas o produccion cambiando variables de entorno.

## 4. Comandos principales

| Comando | Para que sirve | Cuando usarlo |
| --- | --- | --- |
| `kubectl create secret generic sqlserver-secret --from-literal=SA_PASSWORD=Your_password123 -n mini-shop` | Crea un Secret manual con el password de SQL Server | Para practicar creacion imperativa de Secrets |
| `kubectl apply -f k8s/sqlserver-secret.yaml` | Crea o actualiza el Secret desde YAML | Cuando queremos versionar la configuracion del curso |
| `kubectl apply -f k8s/sqlserver-pvc.yaml` | Crea el PVC de SQL Server | Antes de desplegar la base de datos |
| `kubectl apply -f k8s/sqlserver-deployment.yaml` | Despliega SQL Server | Cuando ya existen Secret y PVC |
| `kubectl apply -f k8s/api-configmap.yaml` | Aplica configuracion no sensible de API | Para definir ambiente y puerto |
| `kubectl apply -f k8s/api-secret.yaml` | Aplica connection string de API | Para conectar API con SQL Server |
| `kubectl apply -f k8s/blazor-configmap.yaml` | Aplica configuracion de Blazor | Para indicar la URL interna de la API |
| `kubectl get pvc -n mini-shop` | Lista volumenes solicitados | Para confirmar que SQL Server tiene almacenamiento |
| `kubectl get ingress -n mini-shop` | Lista reglas de Ingress | Para confirmar que existe entrada HTTP |
| `kubectl describe ingress mini-shop-ingress -n mini-shop` | Muestra rutas, host y backend del Ingress | Para diagnosticar rutas incorrectas |
| `kubectl logs <pod-name> -n mini-shop` | Muestra logs de un Pod | Para revisar errores de API, Blazor o SQL Server |
| `kubectl exec -it <pod-name> -n mini-shop -- /bin/sh` | Entra a un contenedor con shell | Para inspeccionar variables, archivos o conectividad |
| `kubectl port-forward service/blazor 5001:80 -n mini-shop` | Expone Blazor temporalmente sin Ingress | Para probar si la app funciona antes de publicar dominio |

## 5. Practica del dia

1. Crear o aplicar el Secret de SQL Server.
2. Crear el PVC de SQL Server.
3. Desplegar SQL Server.
4. Confirmar que el Pod de SQL Server esta `Running`.
5. Aplicar ConfigMap y Secret de API.
6. Desplegar API y revisar `/health`.
7. Aplicar ConfigMap de Blazor.
8. Desplegar Blazor.
9. Instalar NGINX Ingress Controller para Kind usando el manifiesto recomendado por su documentacion.
10. Aplicar `k8s/ingress.yaml`.
11. Configurar `shop.local` en el archivo `hosts`.
12. Abrir:

   ```text
   http://shop.local
   http://shop.local/swagger
   ```

## 6. Resultado esperado

La aplicacion completa corre en Kubernetes:

| Componente | Resultado |
| --- | --- |
| SQL Server | Corre con password desde Secret y datos en PVC |
| API | Lee connection string desde Secret y responde `/health` |
| Blazor | Lee URL de API desde ConfigMap |
| Ingress | Publica Blazor y API por dominio local |

## 7. Checklist final

- [ ] SQL Server usa Secret para password.
- [ ] SQL Server usa PVC.
- [ ] Se entiende la diferencia entre ConfigMap y Secret.
- [ ] API lee `ConnectionStrings__DefaultConnection`.
- [ ] Blazor lee `BackendApi__BaseUrl`.
- [ ] NGINX Ingress Controller esta instalado.
- [ ] `shop.local` apunta al cluster local.
- [ ] La app abre por Ingress.
- [ ] Swagger abre por `http://shop.local/swagger`.
