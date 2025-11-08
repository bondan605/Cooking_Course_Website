@echo off
title 🚀 SOUP Local Environment (Hot Reload)
echo ===============================================
echo 🚀 Starting SOUP Local Environment with Hot Reload
echo ===============================================

setlocal
set API_PATH=src\06.WebAPI
set FRONTEND_PATH=src\Frontend
set API_PORT=5099
set FRONTEND_URL=https://localhost:5085

REM ===== [1/3] Jalankan WebAPI =====
echo [1/3] Starting WebAPI (dotnet watch run)...
start "SOUP WebAPI" cmd /k "cd /d %API_PATH% && dotnet watch run"

REM ===== [2/3] Tunggu port API siap =====
echo [2/3] Waiting for WebAPI to be ready on port %API_PORT%...
:wait_for_api
timeout /t 3 /nobreak >nul
powershell -Command "$tcp = New-Object Net.Sockets.TcpClient; try { $tcp.Connect('localhost', %API_PORT%) } catch {} $connected = $tcp.Connected; $tcp.Close(); exit [int](!$connected)"
if %errorlevel%==1 (
    echo   ⏳ WebAPI not ready yet... retrying
    goto wait_for_api
)
echo ✅ WebAPI is ready!

REM ===== [3/3] Jalankan Frontend =====
echo [3/3] Starting Frontend (dotnet watch run)...
start "SOUP Frontend" cmd /k "cd /d %FRONTEND_PATH% && dotnet watch run"

REM ===== Buka browser otomatis =====
timeout /t 5 /nobreak >nul
echo 🌐 Opening browser: %FRONTEND_URL%
start "" "%FRONTEND_URL%"

echo ===============================================
echo ✅ Both WebAPI ^& Frontend are running with Hot Reload!
echo ===============================================
pause
