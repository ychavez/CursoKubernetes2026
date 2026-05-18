# Dia 2: Kubernetes Basics

Guia concreta de laboratorio: [step-by-step.md](step-by-step.md)

## 1. Objetivo del dia

Crear un cluster local con Kind y entender los conceptos basicos de Kubernetes. Al final del dia, el estudiante debe poder crear un namespace, aplicar un manifiesto YAML, revisar un Pod y eliminar recursos.

## 2. Que vamos a instalar o usar

| Herramienta | Que es | Para que la usaremos |
| --- | --- | --- |
| kubectl | CLI oficial de Kubernetes | Enviar instrucciones al cluster y consultar recursos |
| Kind | Kubernetes in Docker | Crear un cluster local usando contenedores Docker |
| Docker | Motor de contenedores | Kind lo usa para ejecutar los nodos del cluster |

## 3. Conceptos que veremos

| Concepto | Explicacion |
| --- | --- |
| Kubernetes | Plataforma para ejecutar y administrar contenedores en un cluster. Decide donde correrlos, como reiniciarlos y como conectarlos. |
| Cluster | Conjunto de nodos administrados por Kubernetes. En local, Kind crea ese cluster dentro de Docker. |
| Node | Maquina donde corren los Pods. En Kind, cada node es un contenedor Docker. |
| Control Plane | Cerebro del cluster. Guarda el estado deseado y coordina los cambios. |
| Pod | Unidad mas pequena que Kubernetes ejecuta. Normalmente contiene un contenedor principal. |
| Manifiesto YAML | Archivo donde declaramos el estado deseado de un recurso. Ejemplo: "quiero este Pod". |
| kubectl | Herramienta para aplicar YAML, consultar estado, revisar logs y eliminar recursos. |
| Namespace | Separacion logica dentro del cluster. Ayuda a ordenar recursos por ambiente, equipo o proyecto. |
| Logs | Salida escrita por el contenedor. Sirve para ver que esta pasando dentro de la app. |
| Eventos | Mensajes del cluster sobre scheduling, errores de imagen, reinicios o problemas de recursos. |

Idea clave: en Kubernetes no "ejecutamos manualmente" un contenedor como en Docker. Declaramos lo que queremos en YAML y el cluster intenta mantener ese estado.

## 4. Comandos principales

| Comando | Para que sirve | Cuando usarlo |
| --- | --- | --- |
| `kind create cluster` | Crea un cluster local con configuracion por defecto | Al iniciar la practica si no existe cluster |
| `kind create cluster --name shop` | Crea un cluster local con nombre | Cuando quieres identificar el cluster del curso |
| `kind delete cluster` | Elimina el cluster por defecto | Para limpiar el ambiente local |
| `kind delete cluster --name shop` | Elimina un cluster con nombre | Para borrar especificamente el cluster del curso |
| `kubectl get nodes` | Lista nodos del cluster | Para confirmar que kubectl esta conectado |
| `kubectl get namespaces` | Lista namespaces existentes | Para ver separaciones logicas del cluster |
| `kubectl create namespace mini-shop` | Crea un namespace | Para aislar los recursos del proyecto |
| `kubectl get pods -n mini-shop` | Lista Pods en un namespace | Para revisar si los Pods existen y su estado |
| `kubectl describe pod <pod-name> -n mini-shop` | Muestra detalle, eventos y configuracion del Pod | Para diagnosticar por que un Pod no arranca |
| `kubectl logs <pod-name> -n mini-shop` | Muestra logs del contenedor principal | Para revisar errores de la aplicacion |
| `kubectl apply -f archivo.yaml` | Crea o actualiza recursos desde YAML | Cada vez que aplicamos un manifiesto |
| `kubectl delete -f archivo.yaml` | Elimina recursos definidos en YAML | Para limpiar lo creado en una practica |

## 5. Practica del dia

1. Crear cluster local:

   ```bash
   kind create cluster --name shop
   ```

2. Confirmar conexion:

   ```bash
   kubectl get nodes
   ```

3. Crear namespace:

   ```bash
   kubectl create namespace mini-shop
   ```

4. Crear un archivo `pod.yaml` sencillo con una imagen como `nginx`.
5. Aplicar el manifiesto:

   ```bash
   kubectl apply -f pod.yaml
   ```

6. Consultar el Pod:

   ```bash
   kubectl get pods -n mini-shop
   ```

7. Inspeccionar detalle y eventos:

   ```bash
   kubectl describe pod <pod-name> -n mini-shop
   ```

8. Revisar logs:

   ```bash
   kubectl logs <pod-name> -n mini-shop
   ```

9. Eliminar recursos:

   ```bash
   kubectl delete -f pod.yaml
   ```

## 6. Resultado esperado

El estudiante tiene un cluster Kind funcionando y entiende como Kubernetes crea, muestra, describe y elimina recursos declarados en YAML.

## 7. Checklist final

- [ ] Kind crea el cluster correctamente.
- [ ] `kubectl get nodes` muestra al menos un nodo.
- [ ] Se entiende que un node de Kind es un contenedor Docker.
- [ ] Existe el namespace `mini-shop`.
- [ ] Se creo un Pod desde YAML.
- [ ] Se revisaron estado, logs y eventos.
- [ ] Se entiende la diferencia entre `get`, `describe` y `logs`.
- [ ] Los recursos se eliminaron correctamente.
