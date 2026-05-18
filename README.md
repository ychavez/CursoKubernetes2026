# KubernetesCourse.Shop

Mini eCommerce didactico para un proyecto final de Kubernetes local. La solucion usa .NET 10, ASP.NET Core Minimal APIs, Blazor Server, Entity Framework Core y SQL Server.

El objetivo principal es practicar configuracion, contenedores, manifiestos de Kubernetes y Helm sin construir un eCommerce grande.

## Proyectos

- `KubernetesCourse.Shop.Api`: API REST de productos y ordenes con Swagger, EF Core, SQL Server y health checks.
- `KubernetesCourse.Shop.Blazor`: UI Blazor Server que consume la API por HTTP.
- `KubernetesCourse.Shop.Domain`: entidades y reglas simples de dominio.
- `KubernetesCourse.Shop.Application`: casos de uso `GetProducts`, `CreateOrder` y `GetOrders`.
- `KubernetesCourse.Shop.Infrastructure`: `DbContext`, configuracion EF, repositorios y seed inicial.
- `KubernetesCourse.Shop.Database`: scripts SQL iniciales.

## Requisitos previos

- .NET SDK 10.
- Docker Desktop o Docker Engine.
- Kubernetes local: Docker Desktop Kubernetes, minikube o kind.
- `kubectl`.
- Helm 3.
- Ingress controller si quieres usar `shop.local`.

## Ejecutar con docker-compose

```powershell
docker compose up --build
```

Servicios locales:

- Blazor: http://localhost:5001
- API Swagger: http://localhost:5000/swagger
- Health check: http://localhost:5000/health
- SQL Server: `localhost,1433`

Para detener y borrar volumenes:

```powershell
docker compose down -v
```

## Ejecutar con kubectl

Construye las imagenes locales:

```powershell
docker build -t kubernetescourse-shop-api:local -f KubernetesCourse.Shop.Api/Dockerfile .
docker build -t kubernetescourse-shop-blazor:local -f KubernetesCourse.Shop.Blazor/Dockerfile .
```

Si usas minikube, primero apunta Docker al daemon de minikube:

```powershell
minikube docker-env | Invoke-Expression
```

Aplica los manifiestos:

```powershell
kubectl apply -f k8s
kubectl get pods -n mini-shop
```

Acceso rapido sin Ingress:

```powershell
kubectl port-forward -n mini-shop service/blazor 5001:80
kubectl port-forward -n mini-shop service/api 5000:80
```

Con Ingress, agrega `shop.local` a tu archivo hosts apuntando a la IP de tu cluster local y abre:

- http://shop.local
- http://shop.local/swagger

Eliminar recursos:

```powershell
kubectl delete -f k8s
```

## Ejecutar con Helm

Construye las imagenes locales igual que en la seccion anterior y despliega:

```powershell
helm upgrade --install mini-shop charts/mini-shop --namespace mini-shop --create-namespace
kubectl get pods -n mini-shop
```

Acceso rapido:

```powershell
kubectl port-forward -n mini-shop service/mini-shop-blazor 5001:80
kubectl port-forward -n mini-shop service/mini-shop-api 5000:80
```

Sobrescribir host de Ingress o password:

```powershell
helm upgrade --install mini-shop charts/mini-shop --namespace mini-shop --create-namespace --set ingress.host=shop.local --set sqlserver.password=Your_password123
```

Eliminar:

```powershell
helm uninstall mini-shop --namespace mini-shop
```

## Variables de entorno importantes

- `ConnectionStrings__DefaultConnection`: cadena SQL Server para la API.
- `ASPNETCORE_ENVIRONMENT`: entorno de ejecucion.
- `ApiSettings__BaseUrl`: URL publica/base de la API si se requiere.
- `BackendApi__BaseUrl`: URL que Blazor usa para llamar a la API.

## Comandos .NET utiles

```powershell
dotnet restore KubernetesCourse.Shop.sln
dotnet build KubernetesCourse.Shop.sln
dotnet run --project KubernetesCourse.Shop.Api
dotnet run --project KubernetesCourse.Shop.Blazor
```

La API crea el esquema con EF Core al arrancar para simplificar el laboratorio. En un proyecto productivo conviene reemplazarlo por migraciones.
