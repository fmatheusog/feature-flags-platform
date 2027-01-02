-- Creates the two roles of the platform (ADR 0003 and 0004). The PostgreSQL image runs this
-- once, as the administrator, when the data volume is empty.
--
--   flags_owner  owns the database and its tables; used only by migrations.
--   flags_app    used by the running API; it changes no schema and does not bypass
--                row-level security.

-- psql reads the passwords from the environment and quotes them as SQL literals, so none
-- is written in this file.
\getenv owner_password FLAGS_OWNER_PASSWORD
\getenv app_password FLAGS_APP_PASSWORD

BEGIN;

CREATE ROLE flags_owner LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE NOBYPASSRLS PASSWORD :'owner_password';
CREATE ROLE flags_app LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE NOBYPASSRLS PASSWORD :'app_password';

-- Owning the database also gives flags_owner the right to create in its public schema.
ALTER DATABASE feature_flags OWNER TO flags_owner;

-- By default every role may connect and create temporary tables. Take both away, then give
-- the application only the connection.
REVOKE ALL ON DATABASE feature_flags FROM PUBLIC;
GRANT CONNECT ON DATABASE feature_flags TO flags_app;

-- The server is dedicated to this project, so only the administrator needs the others.
REVOKE CONNECT, TEMPORARY ON DATABASE postgres, template1 FROM PUBLIC;

COMMIT;
