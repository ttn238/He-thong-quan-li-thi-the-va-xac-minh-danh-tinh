/* ============================================================================
 * 03_citizens_batch_01.sql
 * Dot 1 (10 cong dan): TaiKhoanNguoiDung (CCCD) + HoSoNguoiMatTich + NguoiThan
 * + HinhAnh (MatTich_ChanDung tro toi D:\DeathManagementStorage\public\citizen_01..10.jpg).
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
(1,  '079098001001', N'Nguyễn Hoàng Nam',   '1998-03-15', N'Nam', '0918001001', 'hoangnam.98@demo.local',   172.00, '2026-10-08 19:30:00', N'Ngã tư Hàng Xanh, Bình Thạnh, TP.HCM',      N'Tóc ngắn đen, mặc áo vest xanh đen, sơ mi trắng cà vạt xanh; có sẹo nhỏ 2cm ở cổ tay phải.',                   N'Nguyễn Văn Tài',    N'Bố đẻ',  '0918991001', N'142 Xô Viết Nghệ Tĩnh, Bình Thạnh, TP.HCM',       'citizen_01.jpg', 464730, 'c895f509eeff7e188dc32704948434ff'),
(2,  '079100001002', N'Trần Ngọc Mai',      '2000-07-22', N'Nu',  '0918001002', 'ngocmai.00@demo.local',    160.00, '2026-10-09 17:45:00', N'Công viên Tao Đàn, Quận 1, TP.HCM',         N'Tóc buộc gọn sau gáy, mặc áo vest đen sơ mi trắng; có nốt ruồi nhỏ dưới khóe mắt trái, đeo bông tai bạc.',  N'Trần Thị Thu',      N'Mẹ đẻ',  '0918991002', N'58 Cách Mạng Tháng 8, Quận 3, TP.HCM',            'citizen_02.jpg', 424451, 'ea28ac91e1bb18017b030cbdb880858d'),
(3,  '001084001003', N'Lê Quốc Hùng',       '1984-11-04', N'Nam', '0918001003', 'quochung.84@demo.local',   169.00, '2026-10-10 06:20:00', N'Bến xe Mỹ Đình, Nam Từ Liêm, Hà Nội',       N'Tóc ngắn chẻ ngôi nhẹ, mặc áo sơ mi xanh nhạt; có vết bớt nâu nhạt ở bả vai trái.',                        N'Lê Thị Hạnh',       N'Vợ',     '0918991003', N'24 Phạm Hùng, Nam Từ Liêm, Hà Nội',               'citizen_03.jpg', 437650, '706979fa03b669f0f9466f6328cbb950'),
(4,  '001191001004', N'Phạm Thanh Thảo',    '1991-02-18', N'Nu',  '0918001004', 'thanhthao.91@demo.local',  158.00, '2026-10-11 20:10:00', N'Hồ Hoàn Kiếm, Hoàn Kiếm, Hà Nội',           N'Tóc đen ngang vai vén sau tai, mặc sơ mi trắng cổ đức; có sẹo mổ ruột thừa dài 4cm.',                       N'Phạm Minh Đức',     N'Anh trai','0918991004', N'19 Hàng Bài, Hoàn Kiếm, Hà Nội',                  'citizen_04.jpg', 424265, '6435a6847b247a8d354df1933c862363'),
(5,  '048071001005', N'Võ Văn Thành',       '1971-09-09', N'Nam', '0918001005', 'vanthanh.71@demo.local',   166.00, '2026-10-12 05:50:00', N'Cầu Rồng, Hải Châu, Đà Nẵng',               N'Tóc muối tiêu cắt ngắn, có nốt ruồi nhỏ bên má trái, mặc áo polo xám đậm có cổ.',                           N'Võ Thị Kim Anh',    N'Con gái','0918991005', N'88 Bạch Đằng, Hải Châu, Đà Nẵng',                 'citizen_05.jpg', 540752, '13e28299bd90a2cda0fb4760c91b07f2'),
(6,  '048174001006', N'Đặng Thị Hồng Nhung','1974-12-03', N'Nu',  '0918001006', 'hongnhung.74@demo.local',  155.00, '2026-10-13 15:15:00', N'Chợ Hàn, Hải Châu, Đà Nẵng',                N'Tóc búi thấp gọn gàng, mặc áo sơ mi xanh navy; có răng khểnh hàm trên bên phải.',                          N'Đặng Văn Sơn',      N'Chồng',  '0918991006', N'105 Trần Phú, Hải Châu, Đà Nẵng',                 'citizen_06.jpg', 428711, 'd3afc919af4c5bf66d709823b4100af5'),
(7,  '092204001007', N'Huỳnh Minh Khang',   '2004-06-27', N'Nam', '0918001007', 'minhkhang.04@demo.local',  174.00, '2026-10-14 22:00:00', N'Bến Ninh Kiều, Ninh Kiều, Cần Thơ',         N'Tóc cắt ngắn hiện đại, mặc áo sơ mi trắng; có hình xăm chữ nhỏ ở mặt trong cẳng tay trái.',                  N'Huỳnh Văn Long',    N'Bố đẻ',  '0918991007', N'33 Hai Bà Trưng, Ninh Kiều, Cần Thơ',             'citizen_07.jpg', 397594, 'db3098c2ecf8e8309422b833264add1d'),
(8,  '092202001008', N'Bùi Thị Lan Anh',    '2002-08-14', N'Nu',  '0918001008', 'lananh.02@demo.local',     161.00, '2026-10-15 18:40:00', N'Đại học Cần Thơ, Ninh Kiều, Cần Thơ',       N'Tóc đen buộc gọn sau gáy, mặc sơ mi xanh nhạt; có vết sẹo nhỏ ở khuỷu tay phải, đeo đồng hồ dây da.',       N'Bùi Thị Mỹ Linh',   N'Chị gái','0918991008', N'71 Đường 3/2, Ninh Kiều, Cần Thơ',                'citizen_08.jpg', 418736, '25773bb08dcecef94307cf5d068db2eb'),
(9,  '031089001009', N'Đỗ Quang Minh',      '1989-04-30', N'Nam', '0918001009', 'quangminh.89@demo.local',  171.00, '2026-10-16 08:15:00', N'Nhà hát Lớn, Hồng Bàng, Hải Phòng',         N'Tóc ngắn gọn, đeo kính gọng mảnh trong suốt, mặc vest xám than; có sẹo nhỏ ở lông mày phải.',               N'Đỗ Thị Thu Trang',  N'Vợ',     '0918991009', N'12 Hoàng Văn Thụ, Hồng Bàng, Hải Phòng',          'citizen_09.jpg', 489212, '95096b16dfb74bbda5e2e4a02e60518e'),
(10, '079165001010', N'Ngô Thị Bích Phượng','1965-01-11', N'Nu',  '0918001010', 'bichphuong.65@demo.local', 154.00, '2026-10-17 07:00:00', N'Chợ Bình Tây, Quận 6, TP.HCM',              N'Tóc muối tiêu buộc gọn sau gáy, mặc áo sơ mi đỏ mận; có tật nhẹ ở ngón út tay trái.',                        N'Ngô Hoàng Hải',     N'Con trai','0918991010', N'210 Hậu Giang, Quận 6, TP.HCM',                   'citizen_10.jpg', 478255, '2fc6930aeee7ba79e931509e197e2af1');

/* 1. TaiKhoanNguoiDung */
INSERT INTO dbo.TaiKhoanNguoiDung (TenDangNhap, Email, SoDienThoai, CCCD, MatKhauHash, HoTen, DonVi, ChucVu, MaVaiTro)
SELECT b.CCCD, b.Email, b.SDT, b.CCCD, @HashDefault, b.HoTen, NULL, NULL, @RoleCitizen
FROM @Batch b
WHERE NOT EXISTS (SELECT 1 FROM dbo.TaiKhoanNguoiDung u WHERE u.TenDangNhap = b.CCCD);

/* 2. HoSoNguoiMatTich + NguoiThan + HinhAnh */
DECLARE @STT INT = 1;
WHILE @STT <= 10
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

