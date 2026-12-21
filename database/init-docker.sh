#!/bin/bash
set -e

SQLCMD="/opt/mssql-tools18/bin/sqlcmd"
if [ ! -x "$SQLCMD" ]; then
  SQLCMD="/opt/mssql-tools/bin/sqlcmd"
fi

SERVER="database,1433"
USER="sa"
PASS="${MSSQL_SA_PASSWORD}"
DB="QL_XACMINHTHITHE"

echo "Waiting for SQL Server at $SERVER..."
for i in $(seq 1 30); do
  if $SQLCMD -S "$SERVER" -U "$USER" -P "$PASS" -C -Q "SELECT 1" >/dev/null 2>&1; then
    break
  fi
  sleep 2
done

EXISTS=$($SQLCMD -S "$SERVER" -U "$USER" -P "$PASS" -C -h -1 -Q "SET NOCOUNT ON; SELECT COUNT(*) FROM sys.databases WHERE name = N'$DB'" | tr -d '[:space:]')
if [ "$EXISTS" = "1" ]; then
  echo "Database $DB already exists. Skipping initial schema creation."
  exit 0
fi

echo "Creating database $DB..."
$SQLCMD -S "$SERVER" -U "$USER" -P "$PASS" -C -I -b -i /database/schema/01_create_database.sql

for f in $(ls /database/schema/*.sql | sort); do
  if [ "$(basename "$f")" != "01_create_database.sql" ]; then
    echo "Running $f..."
    $SQLCMD -S "$SERVER" -U "$USER" -P "$PASS" -d "$DB" -C -I -b -i "$f"
  fi
done

if [ -d /database/migrations ]; then
  for f in $(ls /database/migrations/*.sql 2>/dev/null | sort); do
    echo "Running migration $f..."
    $SQLCMD -S "$SERVER" -U "$USER" -P "$PASS" -d "$DB" -C -I -b -i "$f"
  done
fi

if [ -f /database/seeds/01_core_seed.sql ]; then
  echo "Running core seed..."
  $SQLCMD -S "$SERVER" -U "$USER" -P "$PASS" -d "$DB" -C -I -b -i /database/seeds/01_core_seed.sql
fi

echo "Database $DB initialized successfully!"
