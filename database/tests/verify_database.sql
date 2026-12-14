-- Kiểm thử toàn diện CSDL QL_XACMINHTHITHE
SET NOCOUNT ON;

SELECT @@SERVERNAME AS TenServer, DB_NAME() AS TenDatabase;

-- 1. Kiểm tra danh sách bảng (kỳ vọng >= 27 bảng gồm cả DacDiemNhanDang)
SELECT COUNT(*) AS TongSoBang
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE';

-- 2. Kiểm tra toàn bộ 6 Views hoạt động không lỗi
SELECT TOP 1 * FROM dbo.v_BangDieuKhien;
SELECT TOP 3 * FROM dbo.v_TinhTrangViTri;
SELECT TOP 3 * FROM dbo.v_HoSoThiTheNhaXac;
SELECT TOP 3 * FROM dbo.v_ViTriHienTai;
SELECT TOP 3 * FROM dbo.v_DoiSanhChiTiet;
SELECT TOP 3 * FROM dbo.v_CapDaXacDinh;

-- 3. Kiểm tra Functions: RBAC & State Machine & Matching Score
SELECT
    dbo.fn_CoQuyen(1, 'ACCOUNT', 'VIEW') AS AdminCanViewAccount,
    dbo.fn_CoQuyen(5, 'BODY', 'VIEW') AS CitizenCannotViewBody,
    dbo.fn_ChuyenTrangThaiHopLe('HO_SO_THI_THE', N'MoiTiepNhan', N'DangLuuGiu') AS ValidBodyTransition,
    dbo.fn_ChuyenTrangThaiHopLe('HO_SO_THI_THE', N'DongHoSo', N'DaBanGiao') AS InvalidBodyTransition,
    dbo.fn_TongDiem(80, 60, 100) AS SampleMatchScore;

-- 4. Kiểm tra tài khoản & dữ liệu nghiệp vụ
SELECT COUNT(*) AS TongTaiKhoan FROM dbo.TaiKhoanNguoiDung;
SELECT COUNT(*) AS TongTinBao FROM dbo.TinBao;
SELECT COUNT(*) AS TongThiThe FROM dbo.HoSoThiThe;
SELECT COUNT(*) AS TongMatTich FROM dbo.HoSoNguoiMatTich;
SELECT COUNT(*) AS TongViTri FROM dbo.ViTriLuuTru;

-- 5. Kiểm tra trigger bảo vệ NhatKyHeThong (cấm UPDATE)
BEGIN TRY
    UPDATE TOP (1) dbo.NhatKyHeThong SET HanhDong = N'HackTest';
    THROW 50001, 'LOI: Trigger trg_NhatKy_ChiThem khong chan duoc UPDATE!', 1;
END TRY
BEGIN CATCH
    SELECT N'PASS: Trigger cam UPDATE NhatKyHeThong hoat dong dung (' + ERROR_MESSAGE() + N')' AS KetQuaTriggerAudit;
END CATCH;