set -eu
cd "$(dirname "$0")/.."
set -a
. ./.env
set +a
export ConnectionStrings__Beneficiarios="Server=127.0.0.1,${SQLSERVER_PORT:-1433};Database=BeneficiariosDB;User Id=sa;Password=${MSSQL_SA_PASSWORD};Encrypt=True;TrustServerCertificate=True"
exec dotnet run --project backend --launch-profile http
