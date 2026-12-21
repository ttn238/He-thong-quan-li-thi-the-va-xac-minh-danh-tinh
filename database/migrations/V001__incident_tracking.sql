-- Nâng cấp CSDL cho chức năng theo dõi tiến trình tin báo (Task 10.4).
-- Chạy trên CSDL hiện có sau các script 01-09; có thể chạy lặp lại an toàn.
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF COL_LENGTH(N'dbo.TinBao', N'PhanHoiNguoiBao') IS NULL
    ALTER TABLE dbo.TinBao ADD PhanHoiNguoiBao NVARCHAR(1000) NULL;
GO

CREATE OR ALTER PROCEDURE dbo.sp_XuLyTinBao
    @MaTinBao INT,
    @MaTaiKhoan BIGINT,
    @QuyetDinh NVARCHAR(30) = NULL,
    @PhanHoiNguoiBao NVARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF dbo.fn_CoQuyen(@MaTaiKhoan, 'INCIDENT', 'CONFIRM') = 0
        THROW 50403, N'Tai khoan khong co quyen xu ly tin bao', 1;
    IF @QuyetDinh IS NOT NULL
       AND @QuyetDinh NOT IN (N'MoiTiepNhan', N'DaTiepNhan', N'TuChoi', N'YeuCauBoSung', N'DangXacMinh', N'DaXuLy')
        THROW 50400, N'Quyet dinh khong hop le', 1;
    IF @QuyetDinh IS NULL AND @PhanHoiNguoiBao IS NULL
        THROW 50400, N'Can cap nhat trang thai hoac phan hoi nguoi bao', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.TinBao WHERE MaTinBao = @MaTinBao)
        THROW 50404, N'Khong tim thay tin bao', 1;

    EXEC sys.sp_set_session_context @key = N'user_id', @value = @MaTaiKhoan;

    UPDATE dbo.TinBao
       SET TrangThai = COALESCE(@QuyetDinh, TrangThai),
           PhanHoiNguoiBao = COALESCE(@PhanHoiNguoiBao, PhanHoiNguoiBao),
           MaTaiKhoanTiepNhan = ISNULL(MaTaiKhoanTiepNhan, @MaTaiKhoan),
           NgayCapNhat = SYSDATETIME()
     WHERE MaTinBao = @MaTinBao;
END
GO
