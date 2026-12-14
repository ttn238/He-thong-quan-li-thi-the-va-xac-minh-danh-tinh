/* ============================================================================
 * 04_citizens_batch_02.sql
 * Dot 2 (6 cong dan da co anh AI: 11, 13, 16, 17, 18, 19):
 * TaiKhoanNguoiDung (CCCD) + HoSoNguoiMatTich + NguoiThan + HinhAnh.
 * Idempotent: an toan khi chay nhieu lan.
 * ============================================================================ */
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

DECLARE @RoleCitizen INT = (
    SELECT TOP 1 MaVaiTro FROM dbo.VaiTro WHERE TenVaiTro LIKE N'%Người dân%'
);
DECLARE @HashDefault VARCHAR(64) = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '123456'), 2);

DECLARE @Batch TABLE (
    STT INT,
    CCCD VARCHAR(12),
    HoTen NVARCHAR(150),
    NgaySinh DATE,
    GioiTinh NVARCHAR(10),
    SDT VARCHAR(15),
    Email VARCHAR(150),
    ChieuCao DECIMAL(5,2),
    ThoiGianMatTich DATETIME2,
    NoiMatTich NVARCHAR(255),
    DacDiemNhanDang NVARCHAR(500),
    TenNguoiThan NVARCHAR(150),
    QuanHe NVARCHAR(50),
    SDTNguoiThan VARCHAR(15),
    DiaChiNguoiThan NVARCHAR(255),
    TenFile VARCHAR(100),
    KichThuoc BIGINT,
    HashMD5 VARCHAR(64)
);

INSERT INTO @Batch VALUES
(1, '079095002011', N'Nguyễn Tấn Phát',    '1995-05-19', N'Nam', '0918002011', 'tanphat.95@demo.local',    173.00, '2026-10-18 14:20:00', N'Ngã tư Thủ Đức, TP. Thủ Đức, TP.HCM',       N'Tóc ngắn gọn, mặc áo sơ mi trắng cà vạt xám đậm; có vết sẹo 3cm ở bắp tay trái.',                  N'Nguyễn Thị Hoa',    N'Mẹ đẻ',   '0918992011', N'45 Võ Văn Ngân, TP. Thủ Đức, TP.HCM',          'citizen_11.jpg', 423939, '07ab5229d1f5fac45563d1b09429c70a'),
(2, '001079002013', N'Hoàng Văn Dũng',     '1979-10-08', N'Nam', '0918002013', 'vandung.79@demo.local',    168.00, '2026-10-19 07:30:00', N'Cầu Chương Dương, Long Biên, Hà Nội',       N'Tóc ngắn đen, mặc áo polo xanh đen có cổ; có nốt ruồi ở dái tai phải.',                          N'Hoàng Thị Lan',     N'Vợ',      '0918992013', N'18 Nguyễn Văn Cừ, Long Biên, Hà Nội',          'citizen_13.jpg', 496466, '3a99e8bde3d7704ab92e01c567ef2b44'),
(3, '079205002016', N'Lê Thị Minh Thư',    '2005-02-12', N'Nu',  '0918002016', 'minhthu.05@demo.local',    159.00, '2026-10-20 20:00:00', N'Phố đi bộ Nguyễn Huệ, Quận 1, TP.HCM',      N'Tóc đen vén sau tai, mặc áo sơ mi trắng cổ đức; có đồng tiền má phải.',                           N'Lê Văn Cường',      N'Bố đẻ',   '0918992016', N'92 Trần Hưng Đạo, Quận 5, TP.HCM',             'citizen_16.jpg', 399236, 'a119572d6de13834c9f8b3740afc4450'),
(4, '048092002017', N'Trần Bảo Long',      '1992-07-03', N'Nam', '0918002017', 'baolong.92@demo.local',    175.00, '2026-10-21 16:45:00', N'Bãi biển Mỹ Khê, Sơn Trà, Đà Nẵng',         N'Tóc húi cua gọn, mặc vest xám than áo sơ mi xanh nhạt; có hình xăm mỏ neo ở vai phải.',           N'Trần Văn Hải',      N'Anh trai','0918992017', N'14 Võ Nguyên Giáp, Sơn Trà, Đà Nẵng',          'citizen_17.jpg', 514972, '3a6d88a293e72f474a7de81b24c10c61'),
(5, '031188002018', N'Phạm Thị Thanh Hương','1988-11-25', N'Nu',  '0918002018', 'thanhhuong.88@demo.local', 157.00, '2026-10-22 09:10:00', N'Chợ Sắt, Hồng Bàng, Hải Phòng',             N'Tóc búi thấp gọn sau gáy, mặc áo sơ mi đỏ đô; có vết bỏng nhỏ ở mu bàn tay trái.',                N'Phạm Văn Nam',      N'Chồng',   '0918992018', N'67 Quang Trung, Hồng Bàng, Hải Phòng',         'citizen_18.jpg', 477289, '6be7ce086be278fc16861a495cf7f99b'),
(6, '092201002019', N'Vũ Ngọc Huy',        '2001-01-29', N'Nam', '0918002019', 'ngochuy.01@demo.local',    170.00, '2026-10-23 18:25:00', N'Công viên Lưu Hữu Phước, Ninh Kiều, Cần Thơ', N'Tóc ngắn gọn, đeo kính cận gọng mảnh, mặc áo sơ mi trắng; có sẹo nhỏ ở cằm trái.',                N'Vũ Thị Tuyết',      N'Mẹ đẻ',   '0918992019', N'118 Mậu Thân, Ninh Kiều, Cần Thơ',             'citizen_19.jpg', 414683, 'dd13bb0efe6e2e94bb6164fe1cf6abbd');

INSERT INTO dbo.TaiKhoanNguoiDung (TenDangNhap, Email, SoDienThoai, CCCD, MatKhauHash, HoTen, DonVi, ChucVu, MaVaiTro)
SELECT b.CCCD, b.Email, b.SDT, b.CCCD, @HashDefault, b.HoTen, NULL, NULL, @RoleCitizen
FROM @Batch b
WHERE NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanNguoiDung u WHERE u.TenDangNhap = b.CCCD);

DECLARE @STT INT = 1;
WHILE @STT <= 6
BEGIN
    DECLARE @CCCD VARCHAR(12), @HoTen NVARCHAR(150), @NgaySinh DATE, @GioiTinh NVARCHAR(10),
            @ChieuCao DECIMAL(5,2), @TG DATETIME2, @Noi NVARCHAR(255), @DacDiem NVARCHAR(500),
            @TenNT NVARCHAR(150), @QuanHe NVARCHAR(50), @SDTNT VARCHAR(15), @DCNT NVARCHAR(255),
            @TenFile VARCHAR(100), @KichThuoc BIGINT, @HashMD5 VARCHAR(64);

    SELECT @CCCD = CCCD, @HoTen = HoTen, @NgaySinh = NgaySinh, @GioiTinh = GioiTinh,
           @ChieuCao = ChieuCao, @TG = ThoiGianMatTich, @Noi = NoiMatTich, @DacDiem = DacDiemNhanDang,
           @TenNT = TenNguoiThan, @QuanHe = QuanHe, @SDTNT = SDTNguoiThan, @DCNT = DiaChiNguoiThan,
           @TenFile = TenFile, @KichThuoc = KichThuoc, @HashMD5 = HashMD5
    FROM @Batch WHERE STT = @STT;

    DECLARE @AccId BIGINT = (SELECT TOP 1 MaTaiKhoan FROM dbo.TaiKhoanNguoiDung WHERE TenDangNhap = @CCCD);
    DECLARE @MissingId BIGINT = (SELECT TOP 1 MaHoSoMatTich FROM dbo.HoSoNguoiMatTich WHERE HoTen = @HoTen AND NgaySinh = @NgaySinh);

    IF @MissingId IS NULL
    BEGIN
        INSERT INTO dbo.HoSoNguoiMatTich (HoTen, NgaySinh, GioiTinh, ThoiGianMatTich, NoiMatTich, TrangThai, ChieuCao, DacDiemNhanDang, MaNguoiTao)
        VALUES (@HoTen, @NgaySinh, @GioiTinh, @TG, @Noi, N'DangTimKiem', @ChieuCao, @DacDiem, @AccId);
        SET @MissingId = SCOPE_IDENTITY();
    END

    IF @MissingId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.NguoiThan WHERE MaHoSoMatTich = @MissingId)
    BEGIN
        INSERT INTO dbo.NguoiThan (HoTen, QuanHe, SoDienThoai, DiaChi, MaHoSoMatTich)
        VALUES (@TenNT, @QuanHe, @SDTNT, @DCNT, @MissingId);
    END

    IF @MissingId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.HinhAnh WHERE MaHoSoMatTich = @MissingId AND TenFile = @TenFile)
    BEGIN
        INSERT INTO dbo.HinhAnh
            (TenFile, TenGoc, DuongDan, LoaiHinhAnh, DinhDang, KichThuoc, ChieuRong, ChieuCao, HashMD5, LaNhayCam, MoTa, MaHoSoMatTich, MaTaiKhoanTaiLen, TrangThai)
        VALUES
            (@TenFile, CONCAT(N'cccd_', @CCCD, '.jpg'), CONCAT('public/', @TenFile), N'MatTich_ChanDung', 'image/jpeg', @KichThuoc, 768, 1024, @HashMD5, 0,
             CONCAT(N'Ảnh chân dung CCCD của ', @HoTen, N' (CCCD: ', @CCCD, ')'), @MissingId, @AccId, N'HoatDong');
    END

    SET @STT += 1;
END
GO

