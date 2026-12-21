<#
.SYNOPSIS
Khoi chay dong bo toan bo 4 dich vu cua du an DeathManagement:
  1. AI Service (Python FastAPI)          -> http://127.0.0.1:8000
  2. Backend Core API (DeathManagement.API)-> http://localhost:5000
  3. Backend Image Gateway (ImageApi)     -> http://localhost:5001
  4. Frontend Web (React + Vite)          -> http://localhost:5173
#>

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path

Write-Host "=== KHOI CHAY DONG BO TOAN BO API & FRONTEND ===" -ForegroundColor Cyan

# 1. AI Service (:8000)
$aiPython = Join-Path $root "ai-service\.venv\Scripts\python.exe"
if (-not (Test-Path $aiPython)) {
    throw "Khong tim thay Python venv tai $aiPython. Hay chay setup Python truoc."
}
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$root\ai-service'; & '$aiPython' -m uvicorn main:app --host 127.0.0.1 --port 8000"

# 2. Backend Core API (:5000)
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$root'; dotnet run --project backend/src/DeathManagement.API -- --body-api --urls http://localhost:5000"

# 3. Backend Image / AI Gateway API (:5001)
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$root'; dotnet run --project backend/src/DeathManagement.ImageApi --urls http://localhost:5001"

# 4. Frontend Web (:5173)
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$root\frontend'; npm.cmd run dev"

Write-Host "Da mo 4 cua so dich vu. Cho 10 giay de kiem tra health check..." -ForegroundColor Yellow
Start-Sleep -Seconds 10

foreach ($url in @("http://127.0.0.1:8000/health", "http://localhost:5001/health")) {
    try {
        $res = Invoke-RestMethod -Uri $url -TimeoutSec 5
        Write-Host "[OK] $url -> $($res | ConvertTo-Json -Compress)" -ForegroundColor Green
    } catch {
        Write-Host "[CHO] $url chua san sang: $($_.Exception.Message)" -ForegroundColor Yellow
    }
}

Write-Host "Truy cap giao dien Web tai: http://localhost:5173" -ForegroundColor Cyan
Write-Host "Truy cap Swagger AI Service tai: http://127.0.0.1:8000/docs" -ForegroundColor Cyan
