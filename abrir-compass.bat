@echo off
REM ============================================================
REM  Abre MongoDB Compass (version portable) y se conecta
REM  automaticamente a la base de datos del proyecto KioscoAle.
REM
REM  Requisitos:
REM    - El servidor MongoDB debe estar encendido
REM      (ejecuta primero "iniciar-mongodb.bat").
REM ============================================================

start "" "%~dp0compass\MongoDBCompass.exe" "mongodb://localhost:27017"

REM  Al abrir Compass:
REM    - Panel izquierdo:  KioscoAleDB  >  productos
REM    - Veras los documentos con todos sus campos.
