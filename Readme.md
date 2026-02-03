# Pasos para ejecutar el proyecto

### 1. Compilar el proyecto
Para compilar el proyecto, abre una terminal en el directorio raíz del proyecto y ejecuta el siguiente comando:
```
dotnet build
```
### 2. Crear imagen Docker
Para crear una imagen Docker del proyecto, asegúrate de tener Docker instalado y ejecuta el siguiente comando en la terminal:
```
docker build . -t sampledockerimage:local
```
### 3. Ejecutar contenedor Docker
Para ejecutar un contenedor Docker a partir de la imagen creada, utiliza el siguiente comando:
```
docker run -d -p 8080:8080 sampledockerimage:local
```

### 4. Probar la aplicación
Abre tu navegador web y ejecuta la siguiente URL para probar la aplicación:
```
http://localhost:8080/health
http://localhost:8080/ready
http://localhost:8080/info
```
o desde la terminal puedes usar `curl`:
```
curl http://localhost:8080/health
curl http://localhost:8080/ready
curl http://localhost:8080/info
```