@echo off
rem Starts the project's own local PostgreSQL: port 5433, no password, reachable from this PC only.
rem The first run creates it in the pgdata folder next to this repository.
setlocal
set "BIN=%ProgramFiles%\PostgreSQL\18\bin"
for %%I in ("%~dp0..\pgdata") do set "DATA=%%~fI"

if not exist "%DATA%\PG_VERSION" "%BIN%\initdb.exe" -D "%DATA%" -U postgres -A trust -E UTF8 || exit /b 1

"%BIN%\pg_isready.exe" -q -h localhost -p 5433 && goto ready

rem A hidden window of its own keeps the database running after this window closes.
powershell -NoProfile -Command "Start-Process -WindowStyle Hidden -FilePath $env:BIN\pg_ctl.exe -ArgumentList ('-D \"{0}\" -l \"{0}\server.log\" -o \"-p 5433 -c listen_addresses=localhost\" start' -f $env:DATA)"
for /l %%N in (1,1,20) do (
  "%BIN%\pg_isready.exe" -q -h localhost -p 5433 && goto ready
  ping -n 2 127.0.0.1 >nul
)
echo The database did not start. See "%DATA%\server.log".
exit /b 1

:ready
echo Database is ready on localhost:5433
