@echo off
REM ============================================================
REM  Inicia el servidor MongoDB portatil para el proyecto KioscoAle
REM  Base de datos: KioscoAleDB   Puerto: 27017
REM  Deja esta ventana ABIERTA mientras usas la aplicacion.
REM ============================================================
set RAIZ=%~dp0
set MONGOD=%RAIZ%mongodb\mongodb-win32-x86_64-windows-9.0.8\bin\mongod.exe
set DATOS=%RAIZ%mongodb\data
set LOG=%RAIZ%mongodb\log\mongod.log

if not exist "%DATOS%" mkdir "%DATOS%"
if not exist "%RAIZ%mongodb\log" mkdir "%RAIZ%mongodb\log"

echo Iniciando MongoDB en mongodb://localhost:27017 ...
"%MONGOD%" --dbpath "%DATOS%" --logpath "%LOG%" --port 27017 --bind_ip 127.0.0.1

pause
