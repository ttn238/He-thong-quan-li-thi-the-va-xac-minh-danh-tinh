/* ============================================================================
 * V004__emergency_routing_and_dvi.sql
 * 1. Bang CoQuanTiepNhan (co toa do GPS ViDo, KinhDo) & cot MaCoQuanTiepNhan tren TinBao
 *    de dinh tuyen tin bao khan cap den co quan gan nhat theo khoang cach Haversine.
 * 2. Bang HoSoDVI (chuan DVI: ADN, Van tay, Nha khoa - G1, G2) gan voi HoSoThiThe.
 * Idempotent: an toan khi chay nhieu lan.
 * ============================================================================ */
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF OBJECT_ID(N'dbo.CoQuanTiepNhan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CoQuanTiepNhan (
        MaCoQuan    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CoQuanTiepNhan PRIMARY KEY,
        TenDonVi    NVARCHAR(200)     NOT NULL,
        DiaBan      NVARCHAR(255)     NOT NULL,
        SoDienThoai VARCHAR(20)       NOT NULL,
        ViDo        DECIMAL(9,6)      NOT NULL,
        KinhDo      DECIMAL(9,6)      NOT NULL,
        TrangThai   BIT               NOT NULL CONSTRAINT DF_CoQuanTiepNhan_TrangThai DEFAULT (1),
        NgayTao     DATETIME2         NOT NULL CONSTRAINT DF_CoQuanTiepNhan_NgayTao DEFAULT (SYSDATETIME()),
        CONSTRAINT CK_CoQuanTiepNhan_ViDo CHECK (ViDo BETWEEN -90 AND 90),
        CONSTRAINT CK_CoQuanTiepNhan_KinhDo CHECK (KinhDo BETWEEN -180 AND 180)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.CoQuanTiepNhan)
BEGIN
    INSERT INTO dbo.CoQuanTiepNhan (TenDonVi, DiaBan, SoDienThoai, ViDo, KinhDo, TrangThai)
    VALUES
        (N'Công an Quận 1 - Đội Điều tra Tổng hợp', N'Quận 1, TP. Hồ Chí Minh', '02838296113', 10.776889, 106.700806, 1),
        (N'Công an TP. Thủ Đức - Trung tâm Tiếp nhận Tin báo', N'TP. Thủ Đức, TP. Hồ Chí Minh', '02838966113', 10.849409, 106.771713, 1),
        (N'Trung tâm Pháp y TP. Hồ Chí Minh', N'Quận 5, TP. Hồ Chí Minh', '02838552113', 10.755341, 106.666712, 1),
        (N'Phòng Cảnh sát Hình sự (PC02) - Công an TP. Hà Nội', N'Quận Hoàn Kiếm, TP. Hà Nội', '02439396113', 21.024500, 105.841170, 1),
        (N'Phòng Kỹ thuật Hình sự (PC09) - Công an TP. Đà Nẵng', N'Quận Hải Châu, TP. Đà Nẵng', '02363822113', 16.067780, 108.220830, 1),
        (N'Công an Quận Ninh Kiều - Đội Trực ban Khẩn cấp', N'Quận Ninh Kiều, TP. Cần Thơ', '02923820113', 10.034185, 105.787582, 1);
END
GO

IF COL_LENGTH(N'dbo.TinBao', N'MaCoQuanTiepNhan') IS NULL
BEGIN
    ALTER TABLE dbo.TinBao
        ADD MaCoQuanTiepNhan INT NULL;

    ALTER TABLE dbo.TinBao
        ADD CONSTRAINT FK_TinBao_CoQuanTiepNhan
            FOREIGN KEY (MaCoQuanTiepNhan) REFERENCES dbo.CoQuanTiepNhan(MaCoQuan);

    CREATE INDEX IX_TinBao_MaCoQuanTiepNhan ON dbo.TinBao(MaCoQuanTiepNhan);
END
GO

IF OBJECT_ID(N'dbo.HoSoDVI', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HoSoDVI (
        MaDVI             BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_HoSoDVI PRIMARY KEY,
        MaHoSoThiThe      BIGINT               NOT NULL CONSTRAINT UQ_HoSoDVI_MaHoSoThiThe UNIQUE,
        MaDviChuan        NVARCHAR(50)         NULL,

        -- ADN (G1/G2)
        AdnCoMau          BIT                  NOT NULL CONSTRAINT DF_HoSoDVI_AdnCoMau DEFAULT (0),
        AdnMaMau          NVARCHAR(100)        NULL,
        AdnHoSoSTR        NVARCHAR(MAX)        NULL,
        AdnKetLuan        NVARCHAR(500)        NULL,

        -- Van tay (G1/G2)
        VanTayCoMau       BIT                  NOT NULL CONSTRAINT DF_HoSoDVI_VanTayCoMau DEFAULT (0),
        VanTayMaMau       NVARCHAR(100)        NULL,
        VanTayChiTiet     NVARCHAR(MAX)        NULL,
        VanTayKetLuan     NVARCHAR(500)        NULL,

        -- Nha khoa (G1/G2)
        NhaKhoaCoMau      BIT                  NOT NULL CONSTRAINT DF_HoSoDVI_NhaKhoaCoMau DEFAULT (0),
        NhaKhoaMaHoSo     NVARCHAR(100)        NULL,
        NhaKhoaSoDoRang   NVARCHAR(MAX)        NULL,
        NhaKhoaKetLuan     NVARCHAR(500)        NULL,

        MucDoHoanThienDVI NVARCHAR(30)         NOT NULL CONSTRAINT DF_HoSoDVI_MucDo DEFAULT (N'ChuaThuThap'),
        GhiChuChung       NVARCHAR(1000)       NULL,
        MaNguoiCapNhat    BIGINT               NULL,
        NgayTao           DATETIME2            NOT NULL CONSTRAINT DF_HoSoDVI_NgayTao DEFAULT (SYSDATETIME()),
        NgayCapNhat       DATETIME2            NOT NULL CONSTRAINT DF_HoSoDVI_NgayCapNhat DEFAULT (SYSDATETIME()),

        CONSTRAINT FK_HoSoDVI_HoSoThiThe
            FOREIGN KEY (MaHoSoThiThe) REFERENCES dbo.HoSoThiThe(MaHoSoThiThe) ON DELETE CASCADE,
        CONSTRAINT FK_HoSoDVI_TaiKhoan
            FOREIGN KEY (MaNguoiCapNhat) REFERENCES dbo.TaiKhoanNguoiDung(MaTaiKhoan),
        CONSTRAINT CK_HoSoDVI_MucDo
            CHECK (MucDoHoanThienDVI IN (N'ChuaThuThap', N'MotPhan', N'DayDuG1', N'DayDuG2'))
    );
END
GO
