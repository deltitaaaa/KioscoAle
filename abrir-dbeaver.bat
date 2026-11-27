@echo off
echo Abriendo DBeaver Community...
start "" "%LOCALAPPDATA%\DBeaver\dbeaver.exe"
echo.
echo Conexion sugerida en DBeaver:
echo   Servidor: 127.0.0.1   Puerto: 3306
echo   Base: KioscoAleDB     Usuario: root   Password: (vacia)
echo.
timeout /t 3 >nul
