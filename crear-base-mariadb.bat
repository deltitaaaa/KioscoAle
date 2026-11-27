@echo off
echo Creando/verificando la base KioscoAleDB en MariaDB (127.0.0.1:3306)...
"c:\xamp\mysql\bin\mysql.exe" -h 127.0.0.1 -P 3306 -u root < "%~dp0schema.sql"
if errorlevel 1 (
  echo No se pudo crear la base. Revisa que MariaDB este encendido.
  pause
  exit /b 1
)
echo Listo. La base KioscoAleDB ya esta disponible.
pause
