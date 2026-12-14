/* ============================================================================
 * V003__citizen_registry.sql
 * Tao bang HoSoCongDan (Kho du lieu cong dan / CCCD) de tra cuu nhan than
 * va doi chieu nan nhan chua ro tung tich ngay ca khi chua co tin bao mat tich.
 * Idempotent: an toan khi chay nhieu lan.
 * ============================================================================ */
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF OBJECT_ID(N'dbo.HoSoCongDan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HoSoCongDan (
        MaCongDan          BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_HoSoCongDan PRIMARY KEY,
        CCCD               VARCHAR(12)          NOT NULL CONSTRAINT UQ_HoSoCongDan_CCCD UNIQUE,
        HoTen              NVARCHAR(150)        NOT NULL,
        NgaySinh           DATE                 NULL,
        GioiTinh           NVARCHAR(10)         NULL,
        QueQuan            NVARCHAR(255)        NULL,
        NoiThuongTru       NVARCHAR(255)        NULL,
        ChieuCao           DECIMAL(5,2)         NULL,
        NhomMau            VARCHAR(10)          NULL,
        DacDiemNhanDang    NVARCHAR(500)        NULL,
        SoDienThoai        VARCHAR(20)          NULL,
        NguoiLienHeKhanCap NVARCHAR(150)        NULL,
        SDTLienHeKhanCap   VARCHAR(20)          NULL,
        AnhChanDung        NVARCHAR(500)        NULL,
        TrangThai          NVARCHAR(30)         NOT NULL CONSTRAINT DF_HoSoCongDan_TrangThai DEFAULT (N'HoatDong'),
        NgayTao            DATETIME2            NOT NULL CONSTRAINT DF_HoSoCongDan_NgayTao DEFAULT (SYSDATETIME()),
        CONSTRAINT CK_HoSoCongDan_GioiTinh CHECK (GioiTinh IS NULL OR GioiTinh IN (N'Nam', N'Nu', N'Khac')),
        CONSTRAINT CK_HoSoCongDan_TrangThai CHECK (TrangThai IN (N'HoatDong', N'MatTich', N'DaMat'))
    );

    CREATE INDEX IX_HoSoCongDan_HoTen ON dbo.HoSoCongDan(HoTen);
    CREATE INDEX IX_HoSoCongDan_GioiTinh ON dbo.HoSoCongDan(GioiTinh);
END
GO

