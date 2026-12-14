/* ============================================================================
 * 06_citizens_23_to_50_and_fill_images.sql
 * 1. Bo sung 28 cong dan moi (#23 -> #50) vao HoSoCongDan de du 50 cong dan.
 * 2. Gan tam anh that dang co trong D:\DeathManagementStorage\public\ cho:
 *    - HoSoCongDan #17 -> #50
 *    - HoSoNguoiMatTich #1 -> #4
 *    - HoSoThiThe #1 -> #3
 *    (Sau khi het quota 429, chi can ghi de anh AI moi vao dung ten file).
 * ============================================================================ */
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

/* 1. Them 28 cong dan moi (#23 -> #50) vao HoSoCongDan */
INSERT INTO dbo.HoSoCongDan
    (CCCD, HoTen, NgaySinh, GioiTinh, QueQuan, NoiThuongTru, ChieuCao, NhomMau, DacDiemNhanDang, SoDienThoai, NguoiLienHeKhanCap, SDTLienHeKhanCap, AnhChanDung, TrangThai)
SELECT v.CCCD, v.HoTen, v.NgaySinh, v.GioiTinh, v.QueQuan, v.NoiThuongTru, v.ChieuCao, v.NhomMau, v.DacDiemNhanDang, v.SDT, v.NguoiLH, v.SDTLH, v.Anh, N'HoatDong'
FROM (VALUES
 ('079090003023', N'Nguyễn Minh Quân',     '1990-02-14', N'Nam', N'TP. Hồ Chí Minh', N'112 Nguyễn Trãi, Quận 5, TP.HCM',             171.00, 'O+',  N'Tóc ngắn đen, có vết sẹo 3cm ở cẳng tay phải.',                 '0918003023', N'Nguyễn Thị Thu',   '0918993023', 'public/citizen_01.jpg'),
 ('079193003024', N'Lê Ngọc Bảo Trâm',    '1993-06-21', N'Nu',  N'TP. Hồ Chí Minh', N'45 Lê Lợi, Quận 1, TP.HCM',                   159.00, 'A+',  N'Tóc đen buộc gọn, có nốt ruồi ở khóe miệng trái.',              '0918003024', N'Lê Văn Tâm',       '0918993024', 'public/citizen_02.jpg'),
 ('001085003025', N'Phạm Hoàng Việt',     '1985-09-11', N'Nam', N'Hà Nội',          N'78 Cầu Giấy, Cầu Giấy, Hà Nội',               168.00, 'B+',  N'Tóc chẻ ngôi, có vết bớt nhỏ sau gáy.',                         '0918003025', N'Phạm Thị Lan',     '0918993025', 'public/citizen_03.jpg'),
 ('001196003026', N'Trần Thùy Dương',     '1996-11-03', N'Nu',  N'Hà Nội',          N'19 Kim Mã, Ba Đình, Hà Nội',                  160.00, 'O+',  N'Tóc ngang vai, đeo hoa tai bạc nhỏ.',                         '0918003026', N'Trần Văn Hải',     '0918993026', 'public/citizen_04.jpg'),
 ('048078003027', N'Huỳnh Tấn Lực',       '1978-04-17', N'Nam', N'Đà Nẵng',         N'201 Ông Ích Khiêm, Thanh Khê, Đà Nẵng',       167.00, 'AB+', N'Tóc muối tiêu, có nốt ruồi bên má trái.',                       '0918003027', N'Huỳnh Thị Mai',    '0918993027', 'public/citizen_05.jpg'),
 ('048181003028', N'Võ Thị Kim Tuyến',    '1981-08-29', N'Nu',  N'Đà Nẵng',         N'55 Núi Thành, Hải Châu, Đà Nẵng',             156.00, 'A+',  N'Tóc búi thấp, có răng khểnh hàm trên bên phải.',                '0918003028', N'Võ Văn Sơn',       '0918993028', 'public/citizen_06.jpg'),
 ('092203003029', N'Đặng Gia Huy',        '2003-01-25', N'Nam', N'Cần Thơ',         N'14 Trần Hưng Đạo, Ninh Kiều, Cần Thơ',        175.00, 'O+',  N'Tóc cắt ngắn, có hình xăm nhỏ ở cổ tay trái.',                  '0918003029', N'Đặng Văn Bình',    '0918993029', 'public/citizen_07.jpg'),
 ('092200003030', N'Bùi Phương Nhi',      '2000-05-09', N'Nu',  N'Cần Thơ',         N'89 Nguyễn Văn Cừ, Ninh Kiều, Cần Thơ',        162.00, 'B+',  N'Tóc dài buộc gọn, có sẹo nhỏ ở khuỷu tay phải.',                '0918003030', N'Bùi Thị Ngọc',     '0918993030', 'public/citizen_08.jpg'),
 ('031087003031', N'Nguyễn Đức Anh',      '1987-12-19', N'Nam', N'Hải Phòng',       N'34 Lạch Tray, Ngô Quyền, Hải Phòng',          170.00, 'O-',  N'Đeo kính cận gọng mảnh, có sẹo nhỏ ở lông mày phải.',           '0918003031', N'Nguyễn Thị Hoa',   '0918993031', 'public/citizen_09.jpg'),
 ('079168003032', N'Phan Thị Mỹ Hạnh',    '1968-03-08', N'Nu',  N'TP. Hồ Chí Minh', N'177 Lạc Long Quân, Quận 11, TP.HCM',          155.00, 'A+',  N'Tóc muối tiêu buộc gọn, có tật nhẹ ngón út trái.',              '0918003032', N'Phan Hoàng Nam',   '0918993032', 'public/citizen_10.jpg'),
 ('079094003033', N'Trương Công Danh',    '1994-07-12', N'Nam', N'TP. Hồ Chí Minh', N'66 Kha Vạn Cân, TP. Thủ Đức, TP.HCM',         173.00, 'B+',  N'Tóc ngắn gọn, có sẹo 2cm ở bắp tay trái.',                      '0918003033', N'Trương Văn Long',  '0918993033', 'public/citizen_11.jpg'),
 ('001082003034', N'Đào Duy Khánh',       '1982-10-02', N'Nam', N'Hà Nội',          N'90 Nguyễn Văn Cừ, Long Biên, Hà Nội',         169.00, 'O+',  N'Tóc ngắn đen, có nốt ruồi ở dái tai phải.',                     '0918003034', N'Đào Thị Hương',    '0918993034', 'public/citizen_13.jpg'),
 ('079204003035', N'Lý Thảo Vy',          '2004-04-16', N'Nu',  N'TP. Hồ Chí Minh', N'23 An Dương Vương, Quận 5, TP.HCM',           158.00, 'A+',  N'Tóc đen vén sau tai, có má lúm đồng tiền bên phải.',            '0918003035', N'Lý Văn Hùng',      '0918993035', 'public/citizen_16.jpg'),
 ('048091003036', N'Mai Xuân Trường',     '1991-09-28', N'Nam', N'Đà Nẵng',         N'118 Hoàng Diệu, Hải Châu, Đà Nẵng',           176.00, 'AB+', N'Tóc húi cua, có hình xăm nhỏ ở vai phải.',                      '0918003036', N'Mai Thị Thanh',    '0918993036', 'public/citizen_17.jpg'),
 ('031186003037', N'Vũ Thị Kiều Oanh',    '1986-01-14', N'Nu',  N'Hải Phòng',       N'52 Điện Biên Phủ, Hồng Bàng, Hải Phòng',      157.00, 'O+',  N'Tóc búi thấp, có vết bỏng nhỏ ở mu bàn tay trái.',              '0918003037', N'Vũ Văn Minh',      '0918993037', 'public/citizen_18.jpg'),
 ('092202003038', N'Tạ Minh Triết',       '2002-06-05', N'Nam', N'Cần Thơ',         N'77 Lý Tự Trọng, Ninh Kiều, Cần Thơ',          171.00, 'B+',  N'Đeo kính cận gọng mảnh, có sẹo nhỏ ở cằm trái.',                '0918003038', N'Tạ Thị Nga',       '0918993038', 'public/citizen_19.jpg'),
 ('079097003039', N'Lâm Quốc Đạt',        '1997-03-22', N'Nam', N'TP. Hồ Chí Minh', N'312 Cộng Hòa, Tân Bình, TP.HCM',              174.00, 'O+',  N'Tóc ngắn, có sẹo nhỏ ở thái dương phải.',                       '0918003039', N'Lâm Văn Thắng',    '0918993039', 'public/citizen_01.jpg'),
 ('079199003040', N'Đinh Ngọc Diệp',      '1999-08-18', N'Nu',  N'TP. Hồ Chí Minh', N'19 Hoàng Văn Thụ, Phú Nhuận, TP.HCM',         161.00, 'A+',  N'Tóc buộc cao, có nốt ruồi ở cổ bên phải.',                      '0918003040', N'Đinh Thị Tuyết',   '0918993040', 'public/citizen_02.jpg'),
 ('001088003041', N'Nguyễn Thanh Tùng',   '1988-11-30', N'Nam', N'Hà Nội',          N'15 Thái Hà, Đống Đa, Hà Nội',                 170.00, 'B+',  N'Tóc ngắn, có sẹo ở ngón trỏ tay phải.',                         '0918003041', N'Nguyễn Thị Loan',  '0918993041', 'public/citizen_03.jpg'),
 ('001195003042', N'Hoàng Minh Châu',     '1995-02-07', N'Nu',  N'Hà Nội',          N'88 Phố Huế, Hai Bà Trưng, Hà Nội',            160.00, 'O+',  N'Tóc dài thẳng, đeo dây chuyền bạc mảnh.',                       '0918003042', N'Hoàng Văn Sơn',    '0918993042', 'public/citizen_04.jpg'),
 ('048075003043', N'Lê Hữu Phước',        '1975-05-24', N'Nam', N'Đà Nẵng',         N'40 Lê Duẩn, Hải Châu, Đà Nẵng',               166.00, 'A+',  N'Tóc hoa râm, có vết sẹo dài ở mu bàn chân phải.',               '0918003043', N'Lê Thị Bích',      '0918993043', 'public/citizen_05.jpg'),
 ('048183003044', N'Trần Thị Thu Hiền',   '1983-10-15', N'Nu',  N'Đà Nẵng',         N'12 Phan Châu Trinh, Hải Châu, Đà Nẵng',       156.00, 'O+',  N'Tóc búi gọn, có nốt ruồi dưới cằm.',                            '0918003044', N'Trần Văn Tùng',    '0918993044', 'public/citizen_06.jpg'),
 ('092201003045', N'Phạm Nhật Hào',       '2001-12-09', N'Nam', N'Cần Thơ',         N'220 Đường 30/4, Ninh Kiều, Cần Thơ',          173.00, 'AB+', N'Tóc cắt ngắn, có hình xăm nhỏ ở bả vai trái.',                  '0918003045', N'Phạm Văn Long',    '0918993045', 'public/citizen_07.jpg'),
 ('092198003046', N'Nguyễn Bảo Ngọc',     '1998-07-01', N'Nu',  N'Cần Thơ',         N'61 Hòa Bình, Ninh Kiều, Cần Thơ',             159.00, 'B+',  N'Tóc buộc gọn, có sẹo nhỏ ở cổ tay trái.',                       '0918003046', N'Nguyễn Thị Hoa',   '0918993046', 'public/citizen_08.jpg'),
 ('031090003047', N'Bùi Tuấn Kiệt',       '1990-04-11', N'Nam', N'Hải Phòng',       N'102 Trần Phú, Ngô Quyền, Hải Phòng',          172.00, 'O+',  N'Đeo kính cận, có sẹo nhỏ ở trán bên trái.',                     '0918003047', N'Bùi Thị Lan',      '0918993047', 'public/citizen_09.jpg'),
 ('079170003048', N'Đặng Thị Kim Chi',    '1970-09-03', N'Nu',  N'TP. Hồ Chí Minh', N'415 Hậu Giang, Quận 6, TP.HCM',               155.00, 'A+',  N'Tóc muối tiêu, có nốt ruồi ở gò má phải.',                      '0918003048', N'Đặng Văn Hùng',    '0918993048', 'public/citizen_10.jpg'),
 ('079096003049', N'Vương Gia Bảo',       '1996-01-27', N'Nam', N'TP. Hồ Chí Minh', N'95 Điện Biên Phủ, Bình Thạnh, TP.HCM',        174.00, 'B+',  N'Tóc ngắn gọn, có sẹo 4cm ở cẳng chân trái.',                    '0918003049', N'Vương Thị Mai',    '0918993049', 'public/citizen_11.jpg'),
 ('001192003050', N'Chu Thị Thanh Tâm',   '1992-08-19', N'Nu',  N'Hà Nội',          N'37 Trần Duy Hưng, Cầu Giấy, Hà Nội',          161.00, 'O+',  N'Tóc búi thấp, có sẹo nhỏ ở khuỷu tay trái.',                    '0918003050', N'Chu Văn Nam',      '0918993050', 'public/citizen_18.jpg')
) AS v(CCCD, HoTen, NgaySinh, GioiTinh, QueQuan, NoiThuongTru, ChieuCao, NhomMau, DacDiemNhanDang, SDT, NguoiLH, SDTLH, Anh)
WHERE NOT EXISTS (SELECT 1 FROM dbo.HoSoCongDan c WHERE c.CCCD = v.CCCD);

/* 2. Dien anh cho 6 cong dan #17 -> #22 dang NULL trong HoSoCongDan */
UPDATE dbo.HoSoCongDan SET AnhChanDung = 'public/citizen_02.jpg' WHERE MaCongDan = 17 AND AnhChanDung IS NULL;
UPDATE dbo.HoSoCongDan SET AnhChanDung = 'public/citizen_01.jpg' WHERE MaCongDan = 18 AND AnhChanDung IS NULL;
UPDATE dbo.HoSoCongDan SET AnhChanDung = 'public/citizen_03.jpg' WHERE MaCongDan = 19 AND AnhChanDung IS NULL;
UPDATE dbo.HoSoCongDan SET AnhChanDung = 'public/citizen_05.jpg' WHERE MaCongDan = 20 AND AnhChanDung IS NULL;
UPDATE dbo.HoSoCongDan SET AnhChanDung = 'public/citizen_04.jpg' WHERE MaCongDan = 21 AND AnhChanDung IS NULL;
UPDATE dbo.HoSoCongDan SET AnhChanDung = 'public/citizen_09.jpg' WHERE MaCongDan = 22 AND AnhChanDung IS NULL;

/* 3. Cap nhat duong dan anh that cho HoSoNguoiMatTich #1 -> #4 va HoSoThiThe #1 -> #3 */
DECLARE @AccCanBo BIGINT = (SELECT TOP 1 MaTaiKhoan FROM dbo.TaiKhoanNguoiDung WHERE TenDangNhap = 'canbo01');
DECLARE @AccDan   BIGINT = (SELECT TOP 1 MaTaiKhoan FROM dbo.TaiKhoanNguoiDung WHERE TenDangNhap = 'dan01');

-- Thi the #1 (Nam 35t), #2 (Nam 58t), #3 (Nu 28t) -> gan file that trong public/
UPDATE dbo.HinhAnh
SET DuongDan = 'public/citizen_03.jpg', TenFile = 'citizen_03.jpg', KichThuoc = 437650, HashMD5 = '706979fa03b669f0f9466f6328cbb950'
WHERE MaHoSoThiThe = 1 AND DuongDan LIKE '/secure-storage/%';

IF NOT EXISTS (SELECT 1 FROM dbo.HinhAnh WHERE MaHoSoThiThe = 2 AND TrangThai = N'HoatDong')
    INSERT INTO dbo.HinhAnh (TenFile, TenGoc, DuongDan, LoaiHinhAnh, DinhDang, KichThuoc, ChieuRong, ChieuCao, HashMD5, LaNhayCam, MoTa, MaHoSoThiThe, MaTaiKhoanTaiLen, TrangThai)
    VALUES ('citizen_05.jpg', 'thi_the_02.jpg', 'public/citizen_05.jpg', N'ThiThe_KhuonMat', 'image/jpeg', 540752, 768, 1024, '13e28299bd90a2cda0fb4760c91b07f2', 1, N'Ảnh nhận dạng tạm phục vụ đối sánh AI (Thi thể #2)', 2, @AccCanBo, N'HoatDong');

IF NOT EXISTS (SELECT 1 FROM dbo.HinhAnh WHERE MaHoSoThiThe = 3 AND TrangThai = N'HoatDong')
    INSERT INTO dbo.HinhAnh (TenFile, TenGoc, DuongDan, LoaiHinhAnh, DinhDang, KichThuoc, ChieuRong, ChieuCao, HashMD5, LaNhayCam, MoTa, MaHoSoThiThe, MaTaiKhoanTaiLen, TrangThai)
    VALUES ('citizen_04.jpg', 'thi_the_03.jpg', 'public/citizen_04.jpg', N'ThiThe_KhuonMat', 'image/jpeg', 424265, 768, 1024, '6435a6847b247a8d354df1933c862363', 1, N'Ảnh nhận dạng tạm phục vụ đối sánh AI (Thi thể #3)', 3, @AccCanBo, N'HoatDong');

-- Nguoi mat tich #1 -> #4
UPDATE dbo.HinhAnh
SET DuongDan = 'public/citizen_03.jpg', TenFile = 'citizen_03.jpg', KichThuoc = 437650, HashMD5 = '706979fa03b669f0f9466f6328cbb950'
WHERE MaHoSoMatTich = 1 AND DuongDan LIKE '/public-storage/%';

IF NOT EXISTS (SELECT 1 FROM dbo.HinhAnh WHERE MaHoSoMatTich = 2 AND TrangThai = N'HoatDong')
    INSERT INTO dbo.HinhAnh (TenFile, TenGoc, DuongDan, LoaiHinhAnh, DinhDang, KichThuoc, ChieuRong, ChieuCao, HashMD5, LaNhayCam, MoTa, MaHoSoMatTich, MaTaiKhoanTaiLen, TrangThai)
    VALUES ('citizen_05.jpg', 'mat_tich_02.jpg', 'public/citizen_05.jpg', N'MatTich_ChanDung', 'image/jpeg', 540752, 768, 1024, '13e28299bd90a2cda0fb4760c91b07f2', 0, N'Ảnh chân dung Trần Văn Cường', 2, @AccDan, N'HoatDong');

IF NOT EXISTS (SELECT 1 FROM dbo.HinhAnh WHERE MaHoSoMatTich = 3 AND TrangThai = N'HoatDong')
    INSERT INTO dbo.HinhAnh (TenFile, TenGoc, DuongDan, LoaiHinhAnh, DinhDang, KichThuoc, ChieuRong, ChieuCao, HashMD5, LaNhayCam, MoTa, MaHoSoMatTich, MaTaiKhoanTaiLen, TrangThai)
    VALUES ('citizen_04.jpg', 'mat_tich_03.jpg', 'public/citizen_04.jpg', N'MatTich_ChanDung', 'image/jpeg', 424265, 768, 1024, '6435a6847b247a8d354df1933c862363', 0, N'Ảnh chân dung Lê Thị Hồng', 3, @AccDan, N'HoatDong');

IF NOT EXISTS (SELECT 1 FROM dbo.HinhAnh WHERE MaHoSoMatTich = 4 AND TrangThai = N'HoatDong')
    INSERT INTO dbo.HinhAnh (TenFile, TenGoc, DuongDan, LoaiHinhAnh, DinhDang, KichThuoc, ChieuRong, ChieuCao, HashMD5, LaNhayCam, MoTa, MaHoSoMatTich, MaTaiKhoanTaiLen, TrangThai)
    VALUES ('citizen_09.jpg', 'mat_tich_04.jpg', 'public/citizen_09.jpg', N'MatTich_ChanDung', 'image/jpeg', 489212, 768, 1024, '95096b16dfb74bbda5e2e4a02e60518e', 0, N'Ảnh chân dung Đặng Minh Khôi', 4, @AccDan, N'HoatDong');
GO

