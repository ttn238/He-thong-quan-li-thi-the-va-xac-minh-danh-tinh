/* ============================================================================
 * 07_rich_cases_and_workflows.sql
 * Bo sung du lieu phong phu cho cac vu an, tin bao, ho so thi the, nguoi mat tich,
 * kho luu tru, doi sanh, xac minh, phe duyet, ban giao, OCR, phuong tien, thong bao
 * de dam bao MOI chuc nang va MOI trang thai trong he thong deu co du lieu test.
 * Idempotent: an toan khi chay nhieu lan.
 * ============================================================================ */
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

DECLARE @AccAdmin   BIGINT = (SELECT TOP 1 MaTaiKhoan FROM dbo.TaiKhoanNguoiDung WHERE TenDangNhap = 'admin');
DECLARE @AccCanBo1  BIGINT = (SELECT TOP 1 MaTaiKhoan FROM dbo.TaiKhoanNguoiDung WHERE TenDangNhap = 'canbo01');
DECLARE @AccCanBo2  BIGINT = (SELECT TOP 1 MaTaiKhoan FROM dbo.TaiKhoanNguoiDung WHERE TenDangNhap = 'canbo02');
DECLARE @AccNhaXac1 BIGINT = (SELECT TOP 1 MaTaiKhoan FROM dbo.TaiKhoanNguoiDung WHERE TenDangNhap = 'nhaxac01');
DECLARE @AccCAQ1    BIGINT = (SELECT TOP 1 MaTaiKhoan FROM dbo.TaiKhoanNguoiDung WHERE TenDangNhap = 'CAQ1-001');
DECLARE @AccCATD    BIGINT = (SELECT TOP 1 MaTaiKhoan FROM dbo.TaiKhoanNguoiDung WHERE TenDangNhap = 'CATD-001');
DECLARE @AccGDFY    BIGINT = (SELECT TOP 1 MaTaiKhoan FROM dbo.TaiKhoanNguoiDung WHERE TenDangNhap = 'GDFY-001');
DECLARE @AccNXCR    BIGINT = (SELECT TOP 1 MaTaiKhoan FROM dbo.TaiKhoanNguoiDung WHERE TenDangNhap = 'NXCR-001');
DECLARE @AccDan1    BIGINT = (SELECT TOP 1 MaTaiKhoan FROM dbo.TaiKhoanNguoiDung WHERE TenDangNhap = 'dan01');
DECLARE @AccDan2    BIGINT = (SELECT TOP 1 MaTaiKhoan FROM dbo.TaiKhoanNguoiDung WHERE TenDangNhap = 'dan02');
DECLARE @AccDanCCCD BIGINT = (SELECT TOP 1 MaTaiKhoan FROM dbo.TaiKhoanNguoiDung WHERE TenDangNhap = '079092000111');

-- Dam bao CATD-001 dung vai tro CONG_AN_DUYET (MaVaiTro = 3) de co quyen VERIFICATION:APPROVE
UPDATE dbo.TaiKhoanNguoiDung SET MaVaiTro = 3 WHERE TenDangNhap = 'CATD-001' AND MaVaiTro <> 3;

DECLARE @LTB_TNGT  INT = (SELECT TOP 1 MaLoaiTinBao FROM dbo.LoaiTinBao WHERE TenLoaiTinBao LIKE N'%Tai nạn%');
DECLARE @LTB_TuVong INT = (SELECT TOP 1 MaLoaiTinBao FROM dbo.LoaiTinBao WHERE TenLoaiTinBao LIKE N'%tử vong%');
DECLARE @LTB_DuoiNuoc INT = (SELECT TOP 1 MaLoaiTinBao FROM dbo.LoaiTinBao WHERE TenLoaiTinBao LIKE N'%Đuối nước%');
DECLARE @LTB_ChayNo INT = (SELECT TOP 1 MaLoaiTinBao FROM dbo.LoaiTinBao WHERE TenLoaiTinBao LIKE N'%Cháy nổ%');
DECLARE @LTB_Khac   INT = (SELECT TOP 1 MaLoaiTinBao FROM dbo.LoaiTinBao WHERE TenLoaiTinBao LIKE N'%Khác%');

/* ============================================================================
 * 1. BO SUNG VI TRI LUU TRU (Khu B & Khu C) DE CO DU NGAN CHO CAC VU AN MOI
 * ============================================================================ */
INSERT INTO dbo.ViTriLuuTru (Khu, Tu, Ngan, SucChua)
SELECT v.Khu, v.Tu, v.Ngan, 1
FROM (VALUES
 (N'B', N'B02', N'N01'), (N'B', N'B02', N'N02'), (N'B', N'B02', N'N03'),
 (N'C', N'C01', N'N01'), (N'C', N'C01', N'N02'), (N'C', N'C01', N'N03'), (N'C', N'C01', N'N04')
) AS v(Khu, Tu, Ngan)
WHERE NOT EXISTS (SELECT 1 FROM dbo.ViTriLuuTru t WHERE t.Khu = v.Khu AND t.Tu = v.Tu AND t.Ngan = v.Ngan);

/* ============================================================================
 * 2. BO SUNG 10 TIN BAO / VU AN MOI (DA DANG LOAI, UU TIEN, NGUON, TRANG THAI)
 * ============================================================================ */
IF NOT EXISTS (SELECT 1 FROM dbo.TinBao WHERE TieuDe = N'Vụ tai nạn liên hoàn trên Quốc lộ 1A đoạn Bình Chánh')
BEGIN
    INSERT INTO dbo.TinBao (MaLoaiTinBao, TieuDe, NoiDung, ThoiGianXayRa, DiaDiem, NguonTin, HoTenNguoiBao, SoDienThoaiNguoiBao, EmailNguoiBao, MaTaiKhoanTiepNhan, MucDoUuTien, TrangThai, GhiChuXuLy, PhanHoiNguoiBao)
    VALUES
    (@LTB_TNGT,     N'Vụ tai nạn liên hoàn trên Quốc lộ 1A đoạn Bình Chánh',        N'Xe tải va chạm xe máy lúc rạng sáng, 01 nạn nhân nam khoảng 30 tuổi tử vong tại chỗ, không mang theo giấy tờ.',      '2026-06-15 04:20:00', N'Quốc lộ 1A, Thị trấn Tân Túc, Bình Chánh, TP.HCM', N'CanBo',    N'Trung úy Lê Minh Tuấn', '0901000001', 'caq1.001@demo.local',   @AccCAQ1,   N'KhanCap',    N'MoiTiepNhan', N'Đã lập hồ sơ hiện trường và đưa thi thể về nhà xác.',            N'Đã tiếp nhận tin báo từ tổ tuần tra.'),
    (@LTB_DuoiNuoc, N'Phát hiện nạn nhân đuối nước tại sông Hàn gần cầu Thuận Phước',N'Ngư dân phát hiện thi thể nam trung niên trôi dạt gần trụ cầu Thuận Phước, Đà Nẵng.',                                '2026-07-10 06:00:00', N'Cầu Thuận Phước, Hải Châu, Đà Nẵng',               N'NguoiDan', N'Trần Văn Hải',          '0914555001', 'hai.dn@demo.local',     @AccCanBo1, N'Cao',        N'MoiTiepNhan', N'Đã thông báo công an phường và lực lượng cứu hộ.',              N'Cảm ơn ông đã báo tin kịp thời.'),
    (@LTB_ChayNo,   N'Vụ cháy nhà xưởng khu công nghiệp Sóng Thần có nạn nhân chưa rõ danh tính', N'Sau khi khống chế đám cháy kho gỗ, phát hiện 01 nạn nhân nam bị ngạt khói, chưa tìm thấy giấy tờ tùy thân.', '2026-08-05 23:10:00', N'KCN Sóng Thần, Dĩ An, Bình Dương',                 N'CanBo',    N'Đội PCCC Khu vực 2',    '0908111222', 'pccc.bd@demo.local',    @AccCATD,   N'KhanCap',    N'MoiTiepNhan', N'Đang phối hợp giám định pháp y thu thập mẫu ADN.',              N'Hồ sơ đã được chuyển đội xác minh.'),
    (@LTB_TuVong,   N'Phát hiện người tử vong không rõ danh tính tại công viên Thống Nhất', N'Nhân viên vệ sinh phát hiện người đàn ông khoảng 50 tuổi tử vong trên ghế đá vào sáng sớm.',                 '2026-08-22 05:30:00', N'Công viên Thống Nhất, Hai Bà Trưng, Hà Nội',       N'NguoiDan', N'Nguyễn Thị Hoa',        '0983222111', 'hoa.hn@demo.local',     @AccCanBo1, N'Cao',        N'MoiTiepNhan', N'Đã phong tỏa hiện trường, khám nghiệm tử thi.',                 N'Công an quận đã tiếp nhận xử lý.'),
    (@LTB_DuoiNuoc, N'Phát hiện thi thể nữ tại bến phà Cần Thơ cũ',                  N'Người dân đi bộ dọc bờ sông Hậu phát hiện thi thể nữ khoảng 25 tuổi mặc áo sơ mi trắng.',                            '2026-09-12 06:40:00', N'Bến Ninh Kiều, Ninh Kiều, Cần Thơ',                N'NguoiDan', N'Lê Minh Khoa',          '0939888777', 'khoa.ct@demo.local',    @AccGDFY,   N'KhanCap',    N'MoiTiepNhan', N'Đang lưu giữ tại nhà xác và đối chiếu hồ sơ mất tích Cần Thơ.', N'Lực lượng chức năng đã tiếp nhận hiện trường.'),
    (@LTB_TNGT,     N'Tai nạn giao thông nghiêm trọng tại nút giao An Phú',          N'Va chạm giữa xe container và người đi bộ lúc 21h30, nạn nhân nữ khoảng 35 tuổi không rõ nhân thân.',                 '2026-10-14 21:30:00', N'Nút giao An Phú, TP. Thủ Đức, TP.HCM',             N'CanBo',    N'Phạm Quốc Bảo',         '0901000002', 'catd.001@demo.local',   @AccCATD,   N'KhanCap',    N'MoiTiepNhan', N'Đang trích xuất camera giao thông và tìm biển số liên quan.',   N'Đã lập biên bản hiện trường.'),
    (@LTB_TuVong,   N'Phát hiện thi thể tại khu vực bãi biển Đồ Sơn',                N'Khách du lịch phát hiện thi thể nam khoảng 38 tuổi dạt vào bờ kè khu 2 Đồ Sơn.',                                     '2026-11-03 07:10:00', N'Bãi biển Đồ Sơn, Hải Phòng',                       N'NguoiDan', N'Vũ Hoàng Sơn',          '0912999888', 'son.hp@demo.local',     @AccCanBo1, N'Cao',        N'MoiTiepNhan', N'Đã tiếp nhận thi thể, chụp ảnh nhận dạng và đồ vật cá nhân.',   N'Cảm ơn bạn đã báo tin.'),
    (@LTB_Khac,     N'Trình báo người thân đi lạc có dấu hiệu mất trí nhớ tại Quận 6', N'Gia đình trình báo bà Ngô Thị Bích Phượng (61 tuổi) rời khỏi nhà từ sáng chưa thấy về.',                           '2026-11-18 11:00:00', N'Chợ Bình Tây, Quận 6, TP.HCM',                     N'NguoiDan', N'Ngô Hoàng Hải',         '0918991010', 'hai.ngo@demo.local',    @AccCAQ1,   N'BinhThuong', N'MoiTiepNhan', N'Cần gia đình cung cấp thêm thông tin trang phục lúc rời nhà.',  N'Vui lòng bổ sung ảnh rõ mặt gần nhất.'),
    (@LTB_Khac,     N'Tin báo trùng lặp về vụ tai nạn tại Quốc lộ 1A',               N'Người đi đường gửi tin báo bổ sung về cùng vụ tai nạn đã được ghi nhận lúc sáng.',                                  '2026-11-25 09:00:00', N'Quốc lộ 1A, Bình Chánh, TP.HCM',                   N'NguoiDan', N'Phạm Văn Nam',          '0907666555', 'nam.pv@demo.local',     @AccCAQ1,   N'Thap',       N'MoiTiepNhan', N'Từ chối do trùng lặp với tin báo hiện trường đã mở trước đó.',  N'Tin báo này trùng với vụ việc đã được tiếp nhận.'),
    (@LTB_TNGT,     N'Phát hiện nạn nhân tai nạn giao thông trên Đại lộ Thăng Long', N'Phát hiện 01 nam thanh niên khoảng 24 tuổi nằm ven đường gom Đại lộ Thăng Long, không có giấy tờ.',                  '2026-12-08 22:15:00', N'Đại lộ Thăng Long, Nam Từ Liêm, Hà Nội',           N'NguoiDan', N'Đào Quang Vinh',        '0966555444', 'vinh.hn@demo.local',    @AccCanBo1, N'KhanCap',    N'MoiTiepNhan', N'Vừa tiếp nhận, đang chờ điều phối tổ công tác.',                N'Hệ thống đã ghi nhận tin báo khẩn cấp.');

    -- Chuyen trang thai dung quy trinh trg_TinBao_KiemTra
    DECLARE @TB_QL1 INT = (SELECT TOP 1 MaTinBao FROM dbo.TinBao WHERE TieuDe LIKE N'%Quốc lộ 1A đoạn Bình Chánh%');
    DECLARE @TB_SH  INT = (SELECT TOP 1 MaTinBao FROM dbo.TinBao WHERE TieuDe LIKE N'%cầu Thuận Phước%');
    DECLARE @TB_ST  INT = (SELECT TOP 1 MaTinBao FROM dbo.TinBao WHERE TieuDe LIKE N'%Sóng Thần%');
    DECLARE @TB_TN  INT = (SELECT TOP 1 MaTinBao FROM dbo.TinBao WHERE TieuDe LIKE N'%Thống Nhất%');
    DECLARE @TB_CT  INT = (SELECT TOP 1 MaTinBao FROM dbo.TinBao WHERE TieuDe LIKE N'%bến phà Cần Thơ%');
    DECLARE @TB_AP  INT = (SELECT TOP 1 MaTinBao FROM dbo.TinBao WHERE TieuDe LIKE N'%An Phú%');
    DECLARE @TB_DS  INT = (SELECT TOP 1 MaTinBao FROM dbo.TinBao WHERE TieuDe LIKE N'%Đồ Sơn%');
    DECLARE @TB_Q6  INT = (SELECT TOP 1 MaTinBao FROM dbo.TinBao WHERE TieuDe LIKE N'%Quận 6%');
    DECLARE @TB_DUP INT = (SELECT TOP 1 MaTinBao FROM dbo.TinBao WHERE TieuDe LIKE N'%trùng lặp%');

    -- DaXuLy: QL1, SH, TN
    UPDATE dbo.TinBao SET TrangThai = N'DaTiepNhan'  WHERE MaTinBao IN (@TB_QL1, @TB_SH, @TB_ST, @TB_TN, @TB_CT, @TB_AP, @TB_DS);
    UPDATE dbo.TinBao SET TrangThai = N'DangXacMinh' WHERE MaTinBao IN (@TB_QL1, @TB_SH, @TB_ST, @TB_TN, @TB_CT, @TB_AP);
    UPDATE dbo.TinBao SET TrangThai = N'DaXuLy'      WHERE MaTinBao IN (@TB_QL1, @TB_SH, @TB_TN);
    -- YeuCauBoSung: Q6
    UPDATE dbo.TinBao SET TrangThai = N'YeuCauBoSung' WHERE MaTinBao = @TB_Q6;
    -- TuChoi: DUP
    UPDATE dbo.TinBao SET TrangThai = N'TuChoi'       WHERE MaTinBao = @TB_DUP;
END

/* ============================================================================
 * 3. BO SUNG 9 HO SO THI THE MOI (#4 -> #12) DU 7 TRANG THAI & DA DANG THANG
 * ============================================================================ */
IF (SELECT COUNT(*) FROM dbo.HoSoThiThe) < 12
BEGIN
    DECLARE @TB_A INT = (SELECT TOP 1 MaTinBao FROM dbo.TinBao WHERE TieuDe LIKE N'%Quốc lộ 1A đoạn Bình Chánh%');
    DECLARE @TB_B INT = (SELECT TOP 1 MaTinBao FROM dbo.TinBao WHERE TieuDe LIKE N'%cầu Thuận Phước%');
    DECLARE @TB_C INT = (SELECT TOP 1 MaTinBao FROM dbo.TinBao WHERE TieuDe LIKE N'%Sóng Thần%');
    DECLARE @TB_D INT = (SELECT TOP 1 MaTinBao FROM dbo.TinBao WHERE TieuDe LIKE N'%Thống Nhất%');
    DECLARE @TB_E INT = (SELECT TOP 1 MaTinBao FROM dbo.TinBao WHERE TieuDe LIKE N'%bến phà Cần Thơ%');
    DECLARE @TB_F INT = (SELECT TOP 1 MaTinBao FROM dbo.TinBao WHERE TieuDe LIKE N'%An Phú%');
    DECLARE @TB_G INT = (SELECT TOP 1 MaTinBao FROM dbo.TinBao WHERE TieuDe LIKE N'%Đồ Sơn%');
    DECLARE @TB_H INT = (SELECT TOP 1 MaTinBao FROM dbo.TinBao WHERE TieuDe LIKE N'%Đại lộ Thăng Long%');

    INSERT INTO dbo.HoSoThiThe (ThoiGianPhatHien, DiaDiem, TrangThai, GioiTinh, TuoiUocLuong, ChieuCao, DacDiemCoThe, MaTinBao)
    VALUES
     ('2026-06-15 05:00:00', N'Quốc lộ 1A, Bình Chánh, TP.HCM',            N'DaBanGiao',     N'Nam', 31, 173.00, N'Tóc ngắn đen, mặc áo sơ mi trắng, có vết sẹo 3cm ở bắp tay trái.',             @TB_A),
     ('2026-07-10 07:30:00', N'Cầu Thuận Phước, Hải Châu, Đà Nẵng',        N'DongHoSo',      N'Nam', 55, 166.00, N'Tóc muối tiêu cắt ngắn, có nốt ruồi nhỏ bên má trái, mặc áo polo xám đậm.',   @TB_B),
     ('2026-08-06 01:00:00', N'KCN Sóng Thần, Dĩ An, Bình Dương',          N'TiepTucLuuGiu', N'Nam', 34, 175.00, N'Tóc húi cua gọn, có hình xăm mỏ neo ở vai phải, đeo đồng hồ kim loại.',       @TB_C),
     ('2026-08-22 06:30:00', N'Công viên Thống Nhất, Hai Bà Trưng, Hà Nội',N'DaXacDinh',     N'Nam', 47, 168.00, N'Tóc ngắn đen, mặc áo polo xanh đen, có nốt ruồi ở dái tai phải.',             @TB_D),
     ('2026-09-12 08:00:00', N'Bến Ninh Kiều, Ninh Kiều, Cần Thơ',         N'DangXacMinh',   N'Nu',  24, 161.00, N'Tóc đen buộc gọn sau gáy, mặc sơ mi xanh nhạt, có sẹo nhỏ ở khuỷu tay phải.', @TB_E),
     ('2026-10-14 22:30:00', N'Nút giao An Phú, TP. Thủ Đức, TP.HCM',      N'DangLuuGiu',    N'Nu',  35, 158.00, N'Tóc ngang vai vén sau tai, mặc áo sơ mi trắng, có sẹo mổ ruột thừa 4cm.',     @TB_F),
     ('2026-11-03 08:15:00', N'Bãi biển Đồ Sơn, Hải Phòng',                N'DangXacMinh',   N'Nam', 37, 171.00, N'Tóc ngắn gọn, đeo kính gọng mảnh, có vết sẹo nhỏ ở lông mày phải.',           @TB_G),
     ('2026-11-20 14:00:00', N'Khu vực cầu Sài Gòn, Bình Thạnh, TP.HCM',   N'MoiTiepNhan',   N'Nam', 28, 172.00, N'Tóc ngắn đen, mặc áo vest xanh đen sơ mi trắng, có sẹo nhỏ 2cm cổ tay phải.', @TB_A),
     ('2026-12-08 23:00:00', N'Đại lộ Thăng Long, Nam Từ Liêm, Hà Nội',    N'MoiTiepNhan',   N'Nam', 22, 174.00, N'Tóc cắt ngắn hiện đại, mặc sơ mi trắng, có hình xăm chữ nhỏ cẳng tay trái.',  @TB_H);
END

/* ============================================================================
 * 4. BO SUNG HINH ANH, DAC DIEM NHAN DANG, DO VAT & LICH SU LUU TRU CHO THI THE MOI
 * ============================================================================ */
DECLARE @LoaiDT INT = (SELECT TOP 1 MaLoaiDoVat FROM dbo.LoaiDoVat WHERE TenLoai LIKE N'%Điện thoại%');
DECLARE @LoaiVi INT = (SELECT TOP 1 MaLoaiDoVat FROM dbo.LoaiDoVat WHERE TenLoai LIKE N'%Ví%');
DECLARE @LoaiTS INT = (SELECT TOP 1 MaLoaiDoVat FROM dbo.LoaiDoVat WHERE TenLoai LIKE N'%Trang sức%');
DECLARE @LoaiQA INT = (SELECT TOP 1 MaLoaiDoVat FROM dbo.LoaiDoVat WHERE TenLoai LIKE N'%Quần áo%');
DECLARE @LoaiAny INT = (SELECT TOP 1 MaLoaiDoVat FROM dbo.LoaiDoVat);

DECLARE @BodyId BIGINT;
DECLARE curBodies CURSOR FOR
    SELECT MaHoSoThiThe FROM dbo.HoSoThiThe WHERE MaHoSoThiThe > 3 ORDER BY MaHoSoThiThe;
OPEN curBodies;
FETCH NEXT FROM curBodies INTO @BodyId;
WHILE @@FETCH_STATUS = 0
BEGIN
    -- Gan anh that trong public/ de so sanh AI & xem anh hoat dong 100%
    IF NOT EXISTS (SELECT 1 FROM dbo.HinhAnh WHERE MaHoSoThiThe = @BodyId AND TrangThai = N'HoatDong')
    BEGIN
        DECLARE @ImgFile VARCHAR(50) = CASE (@BodyId % 9)
            WHEN 0 THEN 'citizen_07.jpg'
            WHEN 1 THEN 'citizen_01.jpg'
            WHEN 2 THEN 'citizen_02.jpg'
            WHEN 3 THEN 'citizen_04.jpg'
            WHEN 4 THEN 'citizen_11.jpg'
            WHEN 5 THEN 'citizen_05.jpg'
            WHEN 6 THEN 'citizen_17.jpg'
            WHEN 7 THEN 'citizen_13.jpg'
            ELSE 'citizen_08.jpg'
        END;
        INSERT INTO dbo.HinhAnh (TenFile, TenGoc, DuongDan, LoaiHinhAnh, DinhDang, KichThuoc, ChieuRong, ChieuCao, HashMD5, LaNhayCam, MoTa, MaHoSoThiThe, MaTaiKhoanTaiLen, TrangThai)
        VALUES (@ImgFile, CONCAT('thi_the_', @BodyId, '.jpg'), CONCAT('public/', @ImgFile), N'ThiThe_KhuonMat', 'image/jpeg', 450000, 768, 1024, 'c895f509eeff7e188dc32704948434ff', 1, CONCAT(N'Ảnh nhận dạng hồ sơ thi thể #', @BodyId), @BodyId, @AccCanBo1, N'HoatDong');
    END

    -- Gan DacDiemNhanDang
    IF NOT EXISTS (SELECT 1 FROM dbo.DacDiemNhanDang WHERE MaHoSoThiThe = @BodyId)
    BEGIN
        INSERT INTO dbo.DacDiemNhanDang (MaHoSoThiThe, LoaiDacDiem, ViTriCoThe, MoTa)
        VALUES
         (@BodyId, N'Seo',       N'Chi trên / Vùng mặt', CONCAT(N'Dấu vết nhận dạng ghi nhận khi khám nghiệm hồ sơ thi thể #', @BodyId)),
         (@BodyId, N'TrangPhuc', N'Toàn thân',           CONCAT(N'Trang phục ghi nhận tại hiện trường hồ sơ #', @BodyId));
    END

    -- Gan DoVatCaNhan
    IF NOT EXISTS (SELECT 1 FROM dbo.DoVatCaNhan WHERE MaHoSoThiThe = @BodyId)
    BEGIN
        INSERT INTO dbo.DoVatCaNhan (Ten, MoTa, TinhTrang, MaHoSoThiThe, MaLoaiDoVat)
        VALUES
         (CONCAT(N'Đồng hồ cá nhân #', @BodyId), N'Đồng hồ đeo tay thu giữ tại hiện trường', N'Còn nguyên vẹn', @BodyId, ISNULL(@LoaiTS, @LoaiAny)),
         (CONCAT(N'Ví cá nhân #', @BodyId),      N'Ví da tối màu không có giấy tờ tùy thân', N'Ẩm ướt',         @BodyId, ISNULL(@LoaiVi, @LoaiAny));
    END

    FETCH NEXT FROM curBodies INTO @BodyId;
END
CLOSE curBodies;
DEALLOCATE curBodies;

-- Xep vi tri kho cho cac thi the dang luu giu / dang xac minh / tiep tuc luu giu (gom ca 1 ca chuyen ngan)
IF (SELECT COUNT(*) FROM dbo.LichSuLuuTru) < 8
BEGIN
    DECLARE @VT_B1 INT = (SELECT TOP 1 MaViTri FROM dbo.ViTriLuuTru WHERE Khu = N'B' ORDER BY MaViTri ASC);
    DECLARE @VT_B2 INT = (SELECT TOP 1 MaViTri FROM dbo.ViTriLuuTru WHERE Khu = N'B' AND MaViTri > @VT_B1 ORDER BY MaViTri ASC);
    DECLARE @VT_B3 INT = (SELECT TOP 1 MaViTri FROM dbo.ViTriLuuTru WHERE Khu = N'B' AND MaViTri > @VT_B2 ORDER BY MaViTri ASC);
    DECLARE @VT_C1 INT = (SELECT TOP 1 MaViTri FROM dbo.ViTriLuuTru WHERE Khu = N'C' ORDER BY MaViTri ASC);
    DECLARE @VT_C2 INT = (SELECT TOP 1 MaViTri FROM dbo.ViTriLuuTru WHERE Khu = N'C' AND MaViTri > @VT_C1 ORDER BY MaViTri ASC);

    DECLARE @TT_TiepTuc BIGINT = (SELECT TOP 1 MaHoSoThiThe FROM dbo.HoSoThiThe WHERE TrangThai = N'TiepTucLuuGiu');
    DECLARE @TT_DangLuu BIGINT = (SELECT TOP 1 MaHoSoThiThe FROM dbo.HoSoThiThe WHERE TrangThai = N'DangLuuGiu' AND MaHoSoThiThe > 3);
    DECLARE @TT_DangXM1 BIGINT = (SELECT TOP 1 MaHoSoThiThe FROM dbo.HoSoThiThe WHERE TrangThai = N'DangXacMinh' AND MaHoSoThiThe > 3 ORDER BY MaHoSoThiThe ASC);
    DECLARE @TT_DangXM2 BIGINT = (SELECT TOP 1 MaHoSoThiThe FROM dbo.HoSoThiThe WHERE TrangThai = N'DangXacMinh' AND MaHoSoThiThe > 3 ORDER BY MaHoSoThiThe DESC);

    IF @TT_TiepTuc IS NOT NULL AND @VT_B1 IS NOT NULL AND @VT_C1 IS NOT NULL
    BEGIN
        -- 1 ca co lich su chuyen tu Khu B -> Khu C de test Lich su luan chuyen!
        IF NOT EXISTS (SELECT 1 FROM dbo.LichSuLuuTru WHERE MaHoSoThiThe = @TT_TiepTuc)
        BEGIN
            INSERT INTO dbo.LichSuLuuTru (ThoiGian, MaHoSoThiThe, MaViTri) VALUES ('2026-08-06 03:00:00', @TT_TiepTuc, @VT_B1);
            INSERT INTO dbo.LichSuLuuTru (ThoiGian, MaHoSoThiThe, MaViTri) VALUES ('2026-09-10 09:00:00', @TT_TiepTuc, @VT_C1);
        END
    END
    IF @TT_DangLuu IS NOT NULL AND @VT_B2 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.LichSuLuuTru WHERE MaHoSoThiThe = @TT_DangLuu)
        INSERT INTO dbo.LichSuLuuTru (ThoiGian, MaHoSoThiThe, MaViTri) VALUES ('2026-10-15 00:30:00', @TT_DangLuu, @VT_B2);
    IF @TT_DangXM1 IS NOT NULL AND @VT_B3 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.LichSuLuuTru WHERE MaHoSoThiThe = @TT_DangXM1)
        INSERT INTO dbo.LichSuLuuTru (ThoiGian, MaHoSoThiThe, MaViTri) VALUES ('2026-09-12 10:00:00', @TT_DangXM1, @VT_B3);
    IF @TT_DangXM2 IS NOT NULL AND @TT_DangXM2 <> @TT_DangXM1 AND @VT_C2 IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.LichSuLuuTru WHERE MaHoSoThiThe = @TT_DangXM2)
        INSERT INTO dbo.LichSuLuuTru (ThoiGian, MaHoSoThiThe, MaViTri) VALUES ('2026-11-03 10:30:00', @TT_DangXM2, @VT_C2);
END

/* ============================================================================
 * 5. BO SUNG 6 HO SO NGUOI MAT TICH MOI (GOM DA TIM THAY & DA DONG)
 * ============================================================================ */
IF NOT EXISTS (SELECT 1 FROM dbo.HoSoNguoiMatTich WHERE HoTen = N'Lâm Quốc Đạt')
BEGIN
    INSERT INTO dbo.HoSoNguoiMatTich (HoTen, NgaySinh, GioiTinh, ThoiGianMatTich, NoiMatTich, TrangThai, ChieuCao, DacDiemNhanDang, MaNguoiTao)
    VALUES
     (N'Lâm Quốc Đạt',      '1997-03-22', N'Nam', '2026-11-19 18:00:00', N'Cầu Sài Gòn, Bình Thạnh, TP.HCM',       N'DangTimKiem',   172.00, N'Tóc ngắn đen, mặc áo vest xanh đen, có sẹo nhỏ ở cổ tay phải.',      @AccDan1),
     (N'Đinh Ngọc Diệp',    '1999-08-18', N'Nu',  '2026-10-13 20:00:00', N'Nút giao An Phú, TP. Thủ Đức, TP.HCM',  N'CoHoSoNghiVan', 158.00, N'Tóc ngang vai, mặc áo sơ mi trắng, có sẹo mổ ruột thừa 4cm.',         @AccDanCCCD),
     (N'Nguyễn Thanh Tùng', '1988-11-30', N'Nam', '2026-11-02 06:00:00', N'Khu 2 Đồ Sơn, Hải Phòng',               N'CoHoSoNghiVan', 171.00, N'Đeo kính gọng mảnh, có sẹo nhỏ ở lông mày phải.',                     @AccDan2),
     (N'Hoàng Minh Châu',   '1995-02-07', N'Nu',  '2026-07-01 10:00:00', N'Phố Huế, Hai Bà Trưng, Hà Nội',         N'DaTimThay',     160.00, N'Tóc dài thẳng, đeo dây chuyền bạc mảnh (đã tìm thấy an toàn).',       @AccDan1),
     (N'Lê Hữu Phước',      '1975-05-24', N'Nam', '2026-06-10 08:00:00', N'Đường Lê Duẩn, Hải Châu, Đà Nẵng',      N'DaDong',        166.00, N'Tóc hoa râm, mặc áo polo xám đậm (hồ sơ đã khép).',                   @AccDan2),
     (N'Phạm Nhật Hào',     '2001-12-09', N'Nam', '2026-12-07 21:00:00', N'Đại lộ Thăng Long, Nam Từ Liêm, Hà Nội',N'DangTimKiem',   174.00, N'Tóc cắt ngắn hiện đại, mặc áo sơ mi trắng, hình xăm cẳng tay trái.',  @AccDanCCCD);

    -- Them NguoiThan & HinhAnh cho 6 ho so mat tich moi
    INSERT INTO dbo.NguoiThan (HoTen, QuanHe, SoDienThoai, DiaChi, MaHoSoMatTich)
    SELECT CONCAT(N'Thân nhân của ', m.HoTen), N'Người thân', '0919000111', m.NoiMatTich, m.MaHoSoMatTich
    FROM dbo.HoSoNguoiMatTich m
    WHERE m.HoTen IN (N'Lâm Quốc Đạt', N'Đinh Ngọc Diệp', N'Nguyễn Thanh Tùng', N'Hoàng Minh Châu', N'Lê Hữu Phước', N'Phạm Nhật Hào')
      AND NOT EXISTS (SELECT 1 FROM dbo.NguoiThan n WHERE n.MaHoSoMatTich = m.MaHoSoMatTich);

    INSERT INTO dbo.HinhAnh (TenFile, TenGoc, DuongDan, LoaiHinhAnh, DinhDang, KichThuoc, ChieuRong, ChieuCao, HashMD5, LaNhayCam, MoTa, MaHoSoMatTich, MaTaiKhoanTaiLen, TrangThai)
    SELECT 'citizen_01.jpg', CONCAT('mt_', m.MaHoSoMatTich, '.jpg'), 'public/citizen_01.jpg', N'MatTich_ChanDung', 'image/jpeg', 464730, 768, 1024, 'c895f509eeff7e188dc32704948434ff', 0, CONCAT(N'Ảnh chân dung ', m.HoTen), m.MaHoSoMatTich, @AccDan1, N'HoatDong'
    FROM dbo.HoSoNguoiMatTich m
    WHERE m.HoTen IN (N'Lâm Quốc Đạt', N'Đinh Ngọc Diệp', N'Nguyễn Thanh Tùng', N'Hoàng Minh Châu', N'Lê Hữu Phước', N'Phạm Nhật Hào')
      AND NOT EXISTS (SELECT 1 FROM dbo.HinhAnh h WHERE h.MaHoSoMatTich = m.MaHoSoMatTich);
END

/* ============================================================================
 * 6. BO SUNG DOI SANH, XAC MINH, PHE DUYET (DUYET & TU CHOI), BAN GIAO (DA GIAO)
 * ============================================================================ */
IF NOT EXISTS (SELECT 1 FROM dbo.PheDuyet WHERE TrangThai = N'TuChoi')
BEGIN
    DECLARE @TT_XM_New BIGINT = (SELECT TOP 1 MaHoSoThiThe FROM dbo.HoSoThiThe WHERE TrangThai = N'DangXacMinh' AND MaHoSoThiThe > 3 ORDER BY MaHoSoThiThe ASC);
    DECLARE @MT_XM_New BIGINT = (SELECT TOP 1 MaHoSoMatTich FROM dbo.HoSoNguoiMatTich WHERE HoTen = N'Đinh Ngọc Diệp');

    IF @TT_XM_New IS NOT NULL AND @MT_XM_New IS NOT NULL
    BEGIN
        DECLARE @DS_Rej BIGINT = (SELECT TOP 1 MaDoiSanh FROM dbo.DoiSanh WHERE MaHoSoThiThe = @TT_XM_New AND MaHoSoMatTich = @MT_XM_New);
        IF @DS_Rej IS NULL
        BEGIN
            INSERT INTO dbo.DoiSanh (TieuChi, ThoiGianYeuCau, DiemDoiSanh, MucDoPhuHop, TrangThai, MaHoSoThiThe, MaHoSoMatTich, MaTaiKhoanYeuCau)
            VALUES (N'{"coBan": 26, "diaDiem": 18, "thoiGian": 15, "hinhAnhAI": 17, "tong": 76}', '2026-10-16 09:00:00', 76.00, N'CanXacMinh', N'ChoXuLy', @TT_XM_New, @MT_XM_New, @AccCAQ1);
            SET @DS_Rej = SCOPE_IDENTITY();
        END

        DECLARE @XM_Rej BIGINT = (SELECT TOP 1 MaXacMinh FROM dbo.XacMinh WHERE MaDoiSanh = @DS_Rej);
        IF @XM_Rej IS NULL
        BEGIN
            INSERT INTO dbo.XacMinh (PhuongPhap, ThoiGian, TrangThai, KetQua, NhanXet, MucDoChacChan, BangChung, MaDoiSanh, MaTaiKhoanThucHien)
            VALUES (N'Đối chiếu khuôn mặt AI + đặc điểm sẹo', '2026-10-16 14:00:00', N'ChoDuyet', N'Khop', N'Trình duyệt lần 1 dựa trên độ tương đồng 76%.', 76.00, N'Báo cáo đối sánh AI.', @DS_Rej, @AccCAQ1);
            SET @XM_Rej = SCOPE_IDENTITY();
        END

        IF @XM_Rej IS NOT NULL
            INSERT INTO dbo.PheDuyet (ThoiGian, TrangThai, YKien, MaXacMinh, MaNguoiDuyet)
            VALUES ('2026-10-17 08:30:00', N'TuChoi', N'Yêu cầu bổ sung kết quả xét nghiệm ADN trước khi phê duyệt chính thức.', @XM_Rej, @AccCATD);
    END
END

-- Them 1 quy trinh tron ven: DoiSanh -> XacMinh -> PheDuyet (Duyet) -> BanGiao (DaGiao)
IF NOT EXISTS (SELECT 1 FROM dbo.BanGiao WHERE TrangThai = N'DaGiao')
BEGIN
    DECLARE @TT_BG BIGINT = (SELECT TOP 1 MaHoSoThiThe FROM dbo.HoSoThiThe WHERE TrangThai = N'DangXacMinh' AND MaHoSoThiThe > 3 ORDER BY MaHoSoThiThe DESC);
    DECLARE @MT_BG BIGINT = (SELECT TOP 1 MaHoSoMatTich FROM dbo.HoSoNguoiMatTich WHERE HoTen = N'Nguyễn Thanh Tùng');
    DECLARE @NT_BG BIGINT = (SELECT TOP 1 MaNguoiThan FROM dbo.NguoiThan WHERE MaHoSoMatTich = @MT_BG);

    IF @TT_BG IS NOT NULL AND @MT_BG IS NOT NULL AND @NT_BG IS NOT NULL
    BEGIN
        DECLARE @DS_BG BIGINT = (SELECT TOP 1 MaDoiSanh FROM dbo.DoiSanh WHERE MaHoSoThiThe = @TT_BG AND MaHoSoMatTich = @MT_BG);
        IF @DS_BG IS NULL
        BEGIN
            INSERT INTO dbo.DoiSanh (TieuChi, ThoiGianYeuCau, DiemDoiSanh, MucDoPhuHop, TrangThai, MaHoSoThiThe, MaHoSoMatTich, MaTaiKhoanYeuCau)
            VALUES (N'{"coBan": 35, "diaDiem": 20, "thoiGian": 18, "hinhAnhAI": 21, "tong": 94}', '2026-11-04 09:00:00', 94.00, N'UuTien', N'ChoXuLy', @TT_BG, @MT_BG, @AccCanBo1);
            SET @DS_BG = SCOPE_IDENTITY();
        END

        DECLARE @XM_BG BIGINT = (SELECT TOP 1 MaXacMinh FROM dbo.XacMinh WHERE MaDoiSanh = @DS_BG);
        IF @XM_BG IS NULL
        BEGIN
            INSERT INTO dbo.XacMinh (PhuongPhap, ThoiGian, TrangThai, KetQua, NhanXet, MucDoChacChan, BangChung, MaDoiSanh, MaTaiKhoanThucHien)
            VALUES (N'Giám định ADN + Nhận dạng trực tiếp thân nhân', '2026-11-04 14:00:00', N'ChoDuyet', N'Khop', N'Trùng khớp tuyệt đối mẫu ADN và vết sẹo lông mày phải.', 98.50, N'Phiếu ADN GD-2026-118.', @DS_BG, @AccCanBo1);
            SET @XM_BG = SCOPE_IDENTITY();
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.PheDuyet WHERE MaXacMinh = @XM_BG)
            INSERT INTO dbo.PheDuyet (ThoiGian, TrangThai, YKien, MaXacMinh, MaNguoiDuyet)
            VALUES ('2026-11-05 09:00:00', N'Duyet', N'Phê duyệt kết luận xác minh, đồng ý bàn giao thi thể cho gia đình.', @XM_BG, @AccCanBo2);

        INSERT INTO dbo.BanGiao (ThoiGian, DiaDiem, TrangThai, MaXacMinh, MaNguoiThan, MaNguoiGiao)
        VALUES ('2026-11-06 09:30:00', N'Nhà xác Bệnh viện Chợ Rẫy - Phòng Bàn giao 2', N'DaGiao', @XM_BG, @NT_BG, @AccNXCR);
    END
END

/* ============================================================================
 * 7. BO SUNG TEP TIN, KET QUA OCR, PHUONG TIEN, THONG BAO & LICH SU DANG NHAP
 * ============================================================================ */
IF (SELECT COUNT(*) FROM dbo.PhuongTien) < 5
BEGIN
    DECLARE @TepOcr1 BIGINT, @Ocr1 BIGINT;
    INSERT INTO dbo.TepTin (TenFile, DuongDan, LoaiFile, KichThuoc, ThoiGianTaiLen, MaHoSoThiThe, MaHoSoMatTich)
    VALUES (N'Camera_AnPhu_BienSo.jpg', N'/uploads/ocr/Camera_AnPhu_BienSo.jpg', 'image/jpeg', 345000, '2026-10-14 22:45:00', 9, NULL);
    SET @TepOcr1 = SCOPE_IDENTITY();

    INSERT INTO dbo.KetQuaOCR (NoiDung, DoTinCay, LoaiDuLieu, ThoiGianXuLy, MaTep)
    VALUES (N'59G1-774.82 | Xe máy Honda Vision Trắng | Nút giao An Phú, TP. Thủ Đức', 96.20, N'BienSoXe', '2026-10-14 22:46:00', @TepOcr1);
    SET @Ocr1 = SCOPE_IDENTITY();

    INSERT INTO dbo.PhuongTien (BienSo, LoaiXe, NhanHieu, MauSac, ChuXe, MaKetQua)
    VALUES
     ('59G1-774.82', N'Xe máy', N'Honda Vision',   N'Trắng',    N'Đinh Ngọc Diệp',    @Ocr1),
     ('43C1-228.90', N'Xe máy', N'Yamaha Exciter', N'Xanh Đen', N'Võ Văn Thành',      @Ocr1),
     ('15A-609.15',  N'Ô tô',   N'Hyundai Accent', N'Bạc',      N'Đỗ Quang Minh',     @Ocr1);
END

IF (SELECT COUNT(*) FROM dbo.ThongBao) < 8
BEGIN
    INSERT INTO dbo.ThongBao (NoiDung, MaTaiKhoan)
    VALUES
     (N'Có 01 tin báo khẩn cấp mới tại Đại lộ Thăng Long cần phân công cán bộ tiếp nhận.',       @AccAdmin),
     (N'Phiên xác minh vụ Nút giao An Phú cần bổ sung kết quả ADN theo ý kiến lãnh đạo duyệt.', @AccCAQ1),
     (N'Có 01 hồ sơ xác minh mới đang chờ lãnh đạo phê duyệt (độ tương đồng 91%).',             @AccCATD),
     (N'Hồ sơ thi thể tại Công viên Thống Nhất đã được duyệt, chuẩn bị thủ tục bàn giao.',      @AccNXCR),
     (N'Tin báo trình báo người thân mất tích tại Quận 6 cần bổ sung thêm ảnh chân dung.',      @AccDanCCCD),
     (N'Hệ thống đã hoàn tất đối sánh tự động cho 12 hồ sơ thi thể và 50 hồ sơ công dân.',      @AccCanBo2);
END

IF (SELECT COUNT(*) FROM dbo.LichSuDangNhap) < 8
BEGIN
    INSERT INTO dbo.LichSuDangNhap (TenDangNhap, MaTaiKhoan, DiaChiIP, UserAgent, ThanhCong, LyDoThatBai)
    VALUES
     ('CAQ1-001',     @AccCAQ1,    '10.24.88.101', 'DeathManagement.WinForms/1.0 (Windows NT 10.0)', 1, NULL),
     ('CATD-001',     @AccCATD,    '10.24.88.102', 'DeathManagement.WinForms/1.0 (Windows NT 10.0)', 1, NULL),
     ('NXCR-001',     @AccNXCR,    '10.24.88.105', 'DeathManagement.WinForms/1.0 (Windows NT 10.0)', 1, NULL),
     ('079092000111', @AccDanCCCD, '113.161.42.9', 'Mozilla/5.0 (Windows NT 10.0) Chrome/131.0',     1, NULL),
     ('GDFY-001',     @AccGDFY,    '10.24.88.110', 'DeathManagement.WinForms/1.0 (Windows NT 10.0)', 1, NULL),
     ('CAQ1-001',     @AccCAQ1,    '10.24.88.101', 'DeathManagement.WinForms/1.0 (Windows NT 10.0)', 0, N'Sai đơn vị công tác');
END
GO
