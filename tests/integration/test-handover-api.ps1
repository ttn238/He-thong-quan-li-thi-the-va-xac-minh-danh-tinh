<#
.SYNOPSIS
    Kiem thu tich hop End-to-End (API + SQL Server) cho Task 7.10 - Ban giao thi the (QLTT-76).

.DESCRIPTION
    Kich ban test tuan tu quy trinh ban giao nhieu buoc:
      1. Dang nhap lay JWT token cho canbo01 (lap phieu) va nhaxac01 (kiem tra, giao, xac nhan).
      2. Goi GET /api/v1/handovers/eligible lay ca da duyet xac minh (DaDuyet + DaXacDinh).
      3. Goi POST /api/v1/handovers (sp_LapBanGiao) -> ChoBanGiao.
      4. Goi POST /api/v1/handovers/{id}/inspect (sp_BuocBanGiao KIEMTRA) -> DangKiemTra.
      5. Goi POST /api/v1/handovers/{id}/deliver (sp_BuocBanGiao GIAO) -> DaGiao.
      6. Goi POST /api/v1/handovers/{id}/confirm (sp_BuocBanGiao XACNHAN) -> DaXacNhan,
         dong thoi trigger trg_BanGiao_CapNhat tu dong chuyen HoSoThiThe sang DaBanGiao.

.EXAMPLE
    # Terminal 1: chay API host
    dotnet run --project backend\src\DeathManagement.API\DeathManagement.API.csproj -- --body-api --urls http://localhost:5000

    # Terminal 2: chay script test (dam bao DB da co it nhat 1 ca DaDuyet + DaXacDinh)
    powershell -ExecutionPolicy Bypass -File tests\integration\test-handover-api.ps1
#>
param(
    [string]$BaseUrl = "http://localhost:5000"
)

$ErrorActionPreference = "Stop"

# 1. Dang nhap canbo01 va nhaxac01
$canbo  = Invoke-RestMethod -Method Post -Uri "$BaseUrl/api/v1/auth/login" -ContentType "application/json" -Body '{"tenDangNhap":"canbo01","matKhau":"123456"}'
$nhaxac = Invoke-RestMethod -Method Post -Uri "$BaseUrl/api/v1/auth/login" -ContentType "application/json" -Body '{"tenDangNhap":"nhaxac01","matKhau":"123456"}'

$cbHeaders = @{ Authorization = "Bearer $($canbo.token)" }
$nxHeaders = @{ Authorization = "Bearer $($nhaxac.token)" }

# 2. Lay ca da duyet xac minh tu /eligible
$eligible = Invoke-RestMethod -Method Get -Uri "$BaseUrl/api/v1/handovers/eligible" -Headers $cbHeaders
if (-not $eligible -or $eligible.Count -eq 0) {
    Write-Host "Chua co ca DaDuyet + DaXacDinh trong DB! Hay tao 1 ca xac minh da duyet trong SSMS truoc khi chay test E2E." -ForegroundColor Yellow
    exit 1
}

$case = $eligible[0]
if (-not $case.danhSachNguoiThan -or $case.danhSachNguoiThan.Count -eq 0) {
    Write-Host "Ca xac minh #$($case.maXacMinh) chua co thong tin NguoiThan de nhan ban giao." -ForegroundColor Yellow
    exit 1
}

$payload = @{
    maXacMinh   = $case.maXacMinh
    maNguoiThan = $case.danhSachNguoiThan[0].maNguoiThan
    maNguoiGiao = $nhaxac.maTaiKhoan
    diaDiem     = "Nha xac Trung tam"
} | ConvertTo-Json

# 3. Lap phieu ban giao (canbo01)
$created = Invoke-RestMethod -Method Post -Uri "$BaseUrl/api/v1/handovers" -Headers $cbHeaders -ContentType "application/json" -Body $payload
$id = $created.maBanGiao
Write-Host "Da lap phieu #$id -> TrangThai: $($created.trangThai)" -ForegroundColor Cyan

# 4. Chay tuan tu 3 buoc (nhaxac01): KIEMTRA -> GIAO -> XACNHAN
$s1 = Invoke-RestMethod -Method Post -Uri "$BaseUrl/api/v1/handovers/$id/inspect" -Headers $nxHeaders
Write-Host "Buoc 1 (KIEMTRA) -> TrangThai: $($s1.trangThai)"

$s2 = Invoke-RestMethod -Method Post -Uri "$BaseUrl/api/v1/handovers/$id/deliver" -Headers $nxHeaders -ContentType "application/json" -Body '{"buoc":"GIAO","diaDiem":"Phong ban giao 01"}'
Write-Host "Buoc 2 (GIAO)    -> TrangThai: $($s2.trangThai)"

$s3 = Invoke-RestMethod -Method Post -Uri "$BaseUrl/api/v1/handovers/$id/confirm" -Headers $nxHeaders
Write-Host "Buoc 3 (XACNHAN) -> TrangThai: $($s3.trangThai) | ThiThe: $($s3.trangThaiThiThe)" -ForegroundColor Green

$s3 | ConvertTo-Json -Depth 4
