param(
    [string]$Server = "localhost\SQLEXPRESS",
    [string]$Database = "QL_XACMINHTHITHE",
    [string]$Username = "sa",
    [string]$Password = "1234567",
    [switch]$UseIntegratedSecurity,
    [switch]$CreateDatabase,
    [switch]$IncludeTestData,
    [switch]$RunTests
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path

function Invoke-SqlFile([string]$FilePath, [string]$TargetDb) {
    Write-Host "-> Dang chay: $FilePath" -ForegroundColor Cyan
    if ($UseIntegratedSecurity) {
        if ([string]::IsNullOrWhiteSpace($TargetDb)) {
            sqlcmd -S $Server -E -C -I -b -f 65001 -i $FilePath
        } else {
            sqlcmd -S $Server -E -d $TargetDb -C -I -b -f 65001 -i $FilePath
        }
    } else {
        if ([string]::IsNullOrWhiteSpace($TargetDb)) {
            sqlcmd -S $Server -U $Username -P $Password -C -I -b -f 65001 -i $FilePath
        } else {
            sqlcmd -S $Server -U $Username -P $Password -d $TargetDb -C -I -b -f 65001 -i $FilePath
        }
    }
    if ($LASTEXITCODE -ne 0) {
        throw "Loi khi chay script: $FilePath (exit code $LASTEXITCODE)"
    }
}

if ($CreateDatabase) {
    Invoke-SqlFile (Join-Path $root "schema\01_create_database.sql") ""
    Get-ChildItem (Join-Path $root "schema\*.sql") | Where-Object { $_.Name -ne "01_create_database.sql" } | Sort-Object Name | ForEach-Object {
        Invoke-SqlFile $_.FullName $Database
    }
}

Get-ChildItem (Join-Path $root "migrations\*.sql") | Sort-Object Name | ForEach-Object {
    Invoke-SqlFile $_.FullName $Database
}

Invoke-SqlFile (Join-Path $root "seeds\01_core_seed.sql") $Database

if ($IncludeTestData) {
    Get-ChildItem (Join-Path $root "seeds\*.sql") | Where-Object { $_.Name -ne "01_core_seed.sql" } | Sort-Object Name | ForEach-Object {
        Invoke-SqlFile $_.FullName $Database
    }
}

if ($RunTests) {
    Invoke-SqlFile (Join-Path $root "tests\verify_database.sql") $Database
}


Write-Host "Hoan tat cap nhat database [$Database]!" -ForegroundColor Green

