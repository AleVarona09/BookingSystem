#!/bin/sh
set -e

psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname postgres <<EOSQL
CREATE ROLE booking_migrator LOGIN PASSWORD '${MIGRATOR_PASSWORD}';
CREATE ROLE booking_app      LOGIN PASSWORD '${APP_PASSWORD}'    NOSUPERUSER NOCREATEDB NOCREATEROLE;
CREATE ROLE booking_worker   LOGIN PASSWORD '${WORKER_PASSWORD}' NOSUPERUSER NOCREATEDB NOCREATEROLE;

CREATE DATABASE bookingsystem OWNER booking_migrator;
REVOKE ALL ON DATABASE bookingsystem FROM PUBLIC;
GRANT CONNECT ON DATABASE bookingsystem TO booking_app, booking_worker;
EOSQL

psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname bookingsystem <<EOSQL
CREATE EXTENSION IF NOT EXISTS btree_gist;
GRANT USAGE ON SCHEMA public TO booking_app, booking_worker;

ALTER DEFAULT PRIVILEGES FOR ROLE booking_migrator IN SCHEMA public
  GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO booking_app, booking_worker;
ALTER DEFAULT PRIVILEGES FOR ROLE booking_migrator IN SCHEMA public
  GRANT USAGE, SELECT ON SEQUENCES TO booking_app, booking_worker;
EOSQL