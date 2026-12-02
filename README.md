# Gestión de beneficiarios

## Instalación

Requisitos: .NET SDK 8, Node.js 24, npm, Git, Docker y Docker Compose. Docker debe estar en ejecución y los puertos 1433, 5226 y 5173 deben estar disponibles.

```bash
git clone https://github.com/Carloscv200313/CASO-DE-EVALUACI-N.git
cd CASO-DE-EVALUACI-N
cp .env.example .env
cp frontend/.env.example frontend/.env
```

Completa `MSSQL_SA_PASSWORD` en `.env` con una contraseña de al menos 8 caracteres que incluya mayúsculas, minúsculas, números y símbolos. Escríbela entre comillas simples y evita incluir comillas simples, punto y coma o saltos de línea en la contraseña.

Si el puerto 1433 está ocupado, cambia `SQLSERVER_PORT` en `.env` por uno disponible.

En `frontend/.env`, utiliza:

```text
VITE_API_URL=http://localhost:5226/api
```

Desde la raíz del proyecto, instala las dependencias e inicializa la base de datos:

```bash
dotnet restore backend
npm --prefix frontend ci
bash scripts/init-db.sh
```

## Ejecución

Inicia el backend desde la raíz del proyecto:

```bash
bash scripts/run-backend.sh
```

En otra terminal, inicia el frontend:

```bash
cd frontend
npm run dev
```

- Frontend: http://localhost:5173
- Swagger: http://localhost:5226/swagger

Para detener el frontend y el backend, presiona `Ctrl+C` en sus respectivas terminales. Para detener SQL Server conservando los datos:

```bash
docker compose stop
```

## Scripts de base de datos

El comando siguiente inicia SQL Server, espera a que acepte conexiones y ejecuta los scripts en orden:

```bash
bash scripts/init-db.sh
```

1. [01_create_database.sql](database/01_create_database.sql): crea la base `BeneficiariosDB`.
2. [02_create_tables.sql](database/02_create_tables.sql): crea las tablas y restricciones.
3. [03_seed_data.sql](database/03_seed_data.sql): registra los tipos de documento iniciales.
4. [04_stored_procedures.sql](database/04_stored_procedures.sql): crea o actualiza los procedimientos almacenados.
