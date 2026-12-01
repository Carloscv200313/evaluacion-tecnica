set -eu
cd "$(dirname "$0")/.."
dotnet test tests/Beneficiarios.UnitTests --nologo
python3 tests/integration_api.py
docker compose exec -T sqlserver sh -c 'SQLCMDPASSWORD="$MSSQL_SA_PASSWORD" /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -d BeneficiariosDB' < tests/database_constraints.sql
