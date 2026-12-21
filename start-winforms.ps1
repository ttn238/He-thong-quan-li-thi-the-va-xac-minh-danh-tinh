<#
.SYNOPSIS
Khoi chay 1-click cho do an LTTQ:
  1. Bat Backend Core API (http://localhost:5000) neu chua chay
  2. Bat Backend ImageApi (http://localhost:5001) neu chua chay
  3. Bat AI Service (http://127.0.0.1:8000) neu co .venv va chua chay
  4. Cho API san sang roi mo ung dung DeathManagement.WinForms
#>

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path

function Test-PortOpen([string]$hostName, [int]$port) {
    try {
        $client = New-Object System.Net.Sockets.TcpClient
        $iar = $client.BeginConnect($hostName, $port, $null, $null)
        $ok = $iar.AsyncWaitHandle.WaitOne(400, $false)
        if ($ok -and $client.Connected) {
            $client.EndConnect($iar)
            $client.Close()
            return $true
        }
        $client.Close()
    } catch { }
    return $false
}

Write-Host "=== KHOI DONG HE THONG WINFORMS + API (1-CLICK) ===" -ForegroundColor Cyan

if (-not (Test-PortOpen "127.0.0.1" 5000)) {
    Write-Host "[1/3] Dang bat DeathManagement.API (cong 5000)..." -ForegroundColor Yellow
    Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$root'; dotnet run --project backend/src/DeathManagement.API -- --body-api --urls http://localhost:5000"
} else {
    Write-Host "[1/3] DeathManagement.API (5000) da chay san." -ForegroundColor Green
}

if (-not (Test-PortOpen "127.0.0.1" 5001)) {
    Write-Host "[2/3] Dang bat DeathManagement.ImageApi (cong 5001)..." -ForegroundColor Yellow
    Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$root'; dotnet run --project backend/src/DeathManagement.ImageApi --urls http://localhost:5001"
} else {
    Write-Host "[2/3] DeathManagement.ImageApi (5001) da chay san." -ForegroundColor Green
}

$aiPython = Join-Path $root "ai-service\.venv\Scripts\python.exe"
if ((Test-Path $aiPython) -and (-not (Test-PortOpen "127.0.0.1" 8000))) {
    Write-Host "[3/3] Dang bat AI Service (cong 8000)..." -ForegroundColor Yellow
    Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$root\ai-service'; & '$aiPython' -m uvicorn main:app --host 127.0.0.1 --port 8000"
}

Write-Host "Dang cho DeathManagement.API (5000) san sang..." -ForegroundColor Cyan
for ($i = 0; $i -lt 30; $i++) {
    if (Test-PortOpen "127.0.0.1" 5000) {
        Write-Host "API da san sang! Dang mo DeathManagement.WinForms..." -ForegroundColor Green
        break
    }
    Start-Sleep -Milliseconds 700
}

Set-Location $root
dotnet run --project backend/src/DeathManagement.WinForms
