-- Cập nhật sp_ChayDoiSanh để lần chạy lại không trả điểm cũ dưới ngưỡng.
-- Chạy sau các script 01-10 trên CSDL hiện có; có thể chạy lặp lại an toàn.
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ChayDoiSanh
    @MaHoSoThiThe BIGINT,
    @MaTaiKhoan BIGINT,
    @DiemToiThieu DECIMAL(5,2) = 0
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF dbo.fn_CoQuyen(@MaTaiKhoan, 'MATCHING', 'CREATE') = 0
        THROW 50403, N'Tai khoan khong co quyen chay doi sanh', 1;
    SET @DiemToiThieu = ISNULL(@DiemToiThieu, 0);
    IF @DiemToiThieu < 0 OR @DiemToiThieu > 100
        THROW 50400, N'Nguong diem doi sanh phai nam trong khoang 0 den 100', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.HoSoThiThe WHERE MaHoSoThiThe = @MaHoSoThiThe)
        THROW 50404, N'Khong tim thay ho so thi the', 1;

    EXEC sys.sp_set_session_context @key = N'user_id', @value = @MaTaiKhoan;

    IF OBJECT_ID('tempdb..#KetQuaDoiSanh') IS NOT NULL DROP TABLE #KetQuaDoiSanh;

    SELECT s.MaHoSoMatTich, s.DiemCoBan, s.DiemDiaDiem, s.DiemThoiGian,
           dbo.fn_TongDiem(s.DiemCoBan, s.DiemDiaDiem, s.DiemThoiGian) AS TongDiem
    INTO #KetQuaDoiSanh
    FROM (
        SELECT m.MaHoSoMatTich,
               dbo.fn_DiemCoBan(@MaHoSoThiThe, m.MaHoSoMatTich) AS DiemCoBan,
               dbo.fn_DiemDiaDiem(@MaHoSoThiThe, m.MaHoSoMatTich) AS DiemDiaDiem,
               dbo.fn_DiemThoiGian(@MaHoSoThiThe, m.MaHoSoMatTich) AS DiemThoiGian
        FROM dbo.HoSoNguoiMatTich m
        WHERE m.TrangThai IN (N'DangTimKiem', N'CoHoSoNghiVan')
          AND NOT EXISTS (
              SELECT 1 FROM dbo.DoiSanh x
              WHERE x.MaHoSoThiThe = @MaHoSoThiThe
                AND x.MaHoSoMatTich = m.MaHoSoMatTich
                AND x.TrangThai = N'LoaiBo')
    ) s;

    BEGIN TRAN;

    UPDATE ds
       SET ds.DiemDoiSanh = k.TongDiem,
           ds.TieuChi = CONCAT(N'CoBan=', ISNULL(CONVERT(VARCHAR(10), k.DiemCoBan), '-'),
                               N'; DiaDiem=', ISNULL(CONVERT(VARCHAR(10), k.DiemDiaDiem), '-'),
                               N'; ThoiGian=', ISNULL(CONVERT(VARCHAR(10), k.DiemThoiGian), '-')),
           ds.ThoiGianYeuCau = SYSDATETIME(),
           ds.MaTaiKhoanYeuCau = @MaTaiKhoan
    FROM dbo.DoiSanh ds
    JOIN #KetQuaDoiSanh k ON k.MaHoSoMatTich = ds.MaHoSoMatTich
    WHERE ds.MaHoSoThiThe = @MaHoSoThiThe
      AND ds.TrangThai = N'ChoXuLy';

    INSERT dbo.DoiSanh (TieuChi, DiemDoiSanh, MaHoSoThiThe, MaHoSoMatTich, MaTaiKhoanYeuCau)
    SELECT CONCAT(N'CoBan=', ISNULL(CONVERT(VARCHAR(10), k.DiemCoBan), '-'),
                  N'; DiaDiem=', ISNULL(CONVERT(VARCHAR(10), k.DiemDiaDiem), '-'),
                  N'; ThoiGian=', ISNULL(CONVERT(VARCHAR(10), k.DiemThoiGian), '-')),
           k.TongDiem, @MaHoSoThiThe, k.MaHoSoMatTich, @MaTaiKhoan
    FROM #KetQuaDoiSanh k
    WHERE k.TongDiem >= @DiemToiThieu
      AND NOT EXISTS (
          SELECT 1 FROM dbo.DoiSanh ds
          WHERE ds.MaHoSoThiThe = @MaHoSoThiThe
            AND ds.MaHoSoMatTich = k.MaHoSoMatTich);

    COMMIT;

    SELECT ds.MaDoiSanh, ds.MaHoSoMatTich, mt.HoTen, ds.DiemDoiSanh,
           ds.MucDoPhuHop, ds.TrangThai, ds.TieuChi
    FROM dbo.DoiSanh ds
    JOIN dbo.HoSoNguoiMatTich mt ON mt.MaHoSoMatTich = ds.MaHoSoMatTich
    JOIN #KetQuaDoiSanh k ON k.MaHoSoMatTich = ds.MaHoSoMatTich
    WHERE ds.MaHoSoThiThe = @MaHoSoThiThe
      AND ds.TrangThai <> N'LoaiBo'
      AND ds.DiemDoiSanh >= @DiemToiThieu
      AND k.TongDiem >= @DiemToiThieu
    ORDER BY ds.DiemDoiSanh DESC;
END
GO
