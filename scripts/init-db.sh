set -eu
cd "$(dirname "$0")/.."
docker compose up -d --wait --wait-timeout 180
for script in 01_create_database.sql 02_create_tables.sql 03_seed_data.sql 04_stored_procedures.sql; do
  docker compose exec -T sqlserver sh -c 'SQLCMDPASSWORD="$MSSQL_SA_PASSWORD" /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -i "/database/$1"' sh "$script"
done
