

/* ============================================================================
 * 12_full_test_data.sql
 * Bo sung day du du lieu mau cho TOAN BO 27 bang, khong de trong thong tin
 * nghiep vu de test tron ven tat ca chuc nang Epic 1 -> Epic 9.
 * Script an toan khi chay nhieu lan (idempotent).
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
DECLARE @AccNXCR    BIGINT = (SELECT TOP 1 MaTaiKhoan FROM dbo.TaiKhoanNguoiDung WHERE TenDangNhap = 'NXCR-001');
DECLARE @AccDan1    BIGINT = (SELECT TOP 1 MaTaiKhoan FROM dbo.TaiKhoanNguoiDung WHERE TenDangNhap = 'dan01');
DECLARE @AccDan2    BIGINT = (SELECT TOP 1 MaTaiKhoan FROM dbo.TaiKhoanNguoiDung WHERE TenDangNhap = 'dan02');
DECLARE @AccDanCCCD BIGINT = (SELECT TOP 1 MaTaiKhoan FROM dbo.TaiKhoanNguoiDung WHERE TenDangNhap = '079092000111');

/* 1. Hoan thien cac truong con thieu trong HoSoNguoiMatTich */
UPDATE dbo.HoSoNguoiMatTich
SET ChieuCao = 170.00,
    DacDiemNhanDang = N'Tóc ngắn đen, da ngăm, có vết sẹo dài 5cm ở cẳng tay trái, mặc áo thun xanh và quần jean dài.',
    MaNguoiTao = ISNULL(MaNguoiTao, @AccDan1)
WHERE MaHoSoMatTich = 1 AND (ChieuCao IS NULL OR DacDiemNhanDang IS NULL OR MaNguoiTao IS NULL);

UPDATE dbo.HoSoNguoiMatTich
SET ChieuCao = 165.00,
    DacDiemNhanDang = N'Tóc hoa râm hói đỉnh đầu, có hình xăm rồng ở bả vai phải, mặc áo sơ mi trắng.',
    MaNguoiTao = ISNULL(MaNguoiTao, @AccDan2)
WHERE MaHoSoMatTich = 2 AND (ChieuCao IS NULL OR DacDiemNhanDang IS NULL OR MaNguoiTao IS NULL);

/* 2. Cap nhat TinBao day du thong tin va da dang trang thai (tuan thu trg_TinBao_KiemTra) */
IF EXISTS (SELECT 1 FROM dbo.TinBao WHERE MaTinBao = 1 AND TrangThai = N'MoiTiepNhan')
BEGIN
    UPDATE dbo.TinBao SET TrangThai = N'DaTiepNhan', MaTaiKhoanTiepNhan = ISNULL(MaTaiKhoanTiepNhan, @AccCanBo1) WHERE MaTinBao = 1;
    UPDATE dbo.TinBao SET TrangThai = N'DangXacMinh' WHERE MaTinBao = 1;
END
UPDATE dbo.TinBao
SET TieuDe = N'Phát hiện thi thể nam tại khu vực chân cầu Nhật Tân',
    NoiDung = N'Người dân đi tập thể dục buổi sáng phát hiện thi thể nam giới trôi dạt vào bờ sông Hồng gần chân cầu Nhật Tân, Tây Hồ.',
    DiaDiem = N'Chân cầu Nhật Tân, Tây Hồ, Hà Nội',
    HoTenNguoiBao = N'Nguyễn Minh Tuấn',
    SoDienThoaiNguoiBao = '0911223344',
    EmailNguoiBao = 'tuan.nguyen@demo.local',
    MaTaiKhoanTiepNhan = ISNULL(MaTaiKhoanTiepNhan, @AccCanBo1),
    MucDoUuTien = N'KhanCap',
    TrangThai = N'DaXuLy',
    GhiChuXuLy = N'Đã cử tổ công tác tiếp nhận hiện trường, lập hồ sơ thi thể TT-001 và đưa về nhà xác bảo quản.',
    PhanHoiNguoiBao = N'Cảm ơn ông/bà đã cung cấp tin báo kịp thời. Lực lượng chức năng đã tiếp nhận và xử lý hiện trường.',
    NgayCapNhat = SYSDATETIME()
WHERE MaTinBao = 1;

IF EXISTS (SELECT 1 FROM dbo.TinBao WHERE MaTinBao = 2 AND TrangThai = N'MoiTiepNhan')
    UPDATE dbo.TinBao SET TrangThai = N'DaTiepNhan', MaTaiKhoanTiepNhan = ISNULL(MaTaiKhoanTiepNhan, @AccCAQ1) WHERE MaTinBao = 2;
UPDATE dbo.TinBao
SET TieuDe = N'Tin báo phát hiện nạn nhân đuối nước tại Kênh Nhiêu Lộc',
    NoiDung = N'Người đi đường phát hiện thi thể nam giới khoảng 55-60 tuổi gần cầu Thị Nghè, Quận 1, TP.HCM.',
    DiaDiem = N'Kênh Nhiêu Lộc, đoạn gần cầu Thị Nghè, Quận 1, TP.HCM',
    HoTenNguoiBao = N'Lê Thị Thu Hà',
    SoDienThoaiNguoiBao = '0933445566',
    EmailNguoiBao = 'ha.le@demo.local',
    MaTaiKhoanTiepNhan = ISNULL(MaTaiKhoanTiepNhan, @AccCAQ1),
    MucDoUuTien = N'Cao',
    TrangThai = N'DangXacMinh',
    GhiChuXuLy = N'Đã tiếp nhận hồ sơ thi thể, đang đối chiếu thông tin người mất tích trên địa bàn Quận 1.',
    PhanHoiNguoiBao = N'Tin báo đã được chuyển cho Công an Quận 1 xác minh danh tính nạn nhân.',
    NgayCapNhat = SYSDATETIME()
WHERE MaTinBao = 2;

UPDATE dbo.TinBao
SET TieuDe = N'Phát hiện thi thể tại bờ sông Sài Gòn gần Bến Bạch Đằng',
    NoiDung = N'Bảo vệ bến tàu phát hiện thi thể trôi dạt vào khu vực Bến Bạch Đằng lúc rạng sáng.',
    DiaDiem = N'Bến Bạch Đằng, Phường Bến Nghé, Quận 1, TP.HCM',
    HoTenNguoiBao = N'Phạm Văn Hùng',
    SoDienThoaiNguoiBao = '0977889900',
    EmailNguoiBao = 'hung.pham@demo.local',
    MaTaiKhoanTiepNhan = ISNULL(MaTaiKhoanTiepNhan, @AccCAQ1),
    MucDoUuTien = N'Cao',
    TrangThai = N'DaTiepNhan',
    GhiChuXuLy = N'Đã phân công cán bộ kiểm tra hiện trường và trích xuất camera khu vực.',
    PhanHoiNguoiBao = N'Công an Quận 1 đã tiếp nhận thông tin và đang xử lý.',
    NgayCapNhat = SYSDATETIME()
WHERE MaTinBao = 3;

UPDATE dbo.TinBao
SET TieuDe = N'Trình báo người thân mất tích khu vực Chợ Bến Thành',
    NoiDung = N'Gia đình trình báo ông Trần Văn Cường (58 tuổi) đi lạc từ sáng ngày 25/09 chưa liên lạc được.',
    DiaDiem = N'Chợ Bến Thành, Quận 1, TP.HCM',
    HoTenNguoiBao = N'Trần Thị Mai',
    SoDienThoaiNguoiBao = '0987654321',
    EmailNguoiBao = 'mai.tran@demo.local',
    MaTaiKhoanTiepNhan = ISNULL(MaTaiKhoanTiepNhan, @AccCanBo1),
    MucDoUuTien = N'BinhThuong',
    TrangThai = N'YeuCauBoSung',
    GhiChuXuLy = N'Đề nghị gia đình bổ sung ảnh chân dung rõ mặt gần nhất để hỗ trợ nhận dạng AI.',
    PhanHoiNguoiBao = N'Quý gia đình vui lòng cập nhật thêm 01 ảnh chân dung rõ mặt của ông Trần Văn Cường.',
    NgayCapNhat = SYSDATETIME()
WHERE MaTinBao = 4;

UPDATE dbo.TinBao
SET TieuDe = N'Tin báo tai nạn giao thông chưa rõ tung tích nạn nhân',
    NoiDung = N'Vụ va chạm giao thông tại Xa lộ Hà Nội, TP. Thủ Đức, nạn nhân không mang theo giấy tờ tùy thân.',
    DiaDiem = N'Xa lộ Hà Nội, Phường Hiệp Phú, TP. Thủ Đức, TP.HCM',
    HoTenNguoiBao = N'Võ Minh Đức',
    SoDienThoaiNguoiBao = '0909112233',
    EmailNguoiBao = 'duc.vo@demo.local',
    MaTaiKhoanTiepNhan = ISNULL(MaTaiKhoanTiepNhan, @AccCATD),
    MucDoUuTien = N'BinhThuong',
    TrangThai = N'MoiTiepNhan',
    GhiChuXuLy = N'Chờ cán bộ trực ban TP. Thủ Đức phân công xác minh.',
    PhanHoiNguoiBao = N'Hệ thống đã ghi nhận tin báo của bạn.',
    NgayCapNhat = SYSDATETIME()
WHERE MaTinBao = 5;

/* 3. Lien ket MaTinBao cho HoSoThiThe */
UPDATE dbo.HoSoThiThe SET MaTinBao = 1 WHERE MaHoSoThiThe = 1 AND MaTinBao IS NULL;
UPDATE dbo.HoSoThiThe SET MaTinBao = 2 WHERE MaHoSoThiThe = 2 AND MaTinBao IS NULL;
UPDATE dbo.HoSoThiThe SET MaTinBao = 3 WHERE MaHoSoThiThe = 3 AND MaTinBao IS NULL;

/* 4. Bo sung DacDiemNhanDang & DoVatCaNhan cho HoSoThiThe #1, #2, #3 */
IF NOT EXISTS (SELECT 1 FROM dbo.DacDiemNhanDang WHERE MaHoSoThiThe = 1)
BEGIN
    INSERT INTO dbo.DacDiemNhanDang (MaHoSoThiThe, LoaiDacDiem, ViTriCoThe, MoTa)
    VALUES
     (1, N'Seo',      N'Cẳng tay trái', N'Vết sẹo dài khoảng 5cm ở mặt ngoài cẳng tay trái'),
     (1, N'TrangPhuc',N'Toàn thân',     N'Áo thun ngắn tay màu xanh dương, quần jean dài màu xanh đậm');
END
IF NOT EXISTS (SELECT 1 FROM dbo.DacDiemNhanDang WHERE MaHoSoThiThe = 2)
BEGIN
    INSERT INTO dbo.DacDiemNhanDang (MaHoSoThiThe, LoaiDacDiem, ViTriCoThe, MoTa)
    VALUES
     (2, N'HinhXam',  N'Bả vai phải',   N'Hình xăm đầu rồng kích thước 10x12cm ở bả vai phải'),
     (2, N'TocDa',    N'Đỉnh đầu',      N'Tóc hoa râm, hói phần đỉnh đầu');
END

DECLARE @LoaiTrangSuc INT = (SELECT TOP 1 MaLoaiDoVat FROM dbo.LoaiDoVat WHERE TenLoai LIKE N'%Trang sức%');
DECLARE @LoaiGiayTo   INT = (SELECT TOP 1 MaLoaiDoVat FROM dbo.LoaiDoVat WHERE TenLoai LIKE N'%Giấy tờ%');
DECLARE @LoaiViTien   INT = (SELECT TOP 1 MaLoaiDoVat FROM dbo.LoaiDoVat WHERE TenLoai LIKE N'%Ví%');
DECLARE @LoaiBatKy    INT = (SELECT TOP 1 MaLoaiDoVat FROM dbo.LoaiDoVat);

IF NOT EXISTS (SELECT 1 FROM dbo.DoVatCaNhan WHERE MaHoSoThiThe = 2)
BEGIN
    INSERT INTO dbo.DoVatCaNhan (Ten, MoTa, TinhTrang, MaHoSoThiThe, MaLoaiDoVat)
    VALUES (N'Nhẫn kim loại màu vàng', N'Nhẫn trơn mặt tròn đeo ở ngón áp út tay trái', N'Nguyên vẹn', 2, ISNULL(@LoaiTrangSuc, @LoaiBatKy));
END
IF NOT EXISTS (SELECT 1 FROM dbo.DoVatCaNhan WHERE MaHoSoThiThe = 3)
BEGIN
    INSERT INTO dbo.DoVatCaNhan (Ten, MoTa, TinhTrang, MaHoSoThiThe, MaLoaiDoVat)
    VALUES (N'Ví da màu nâu cũ', N'Bên trong có 01 thẻ giữ xe Bến Thành và 120.000đ tiền mặt', N'Ẩm ướt, còn đọc được chữ', 3, ISNULL(@LoaiViTien, ISNULL(@LoaiGiayTo, @LoaiBatKy)));
END

/* 5. Bo sung LichSuLuuTru (gan vi tri kho cho thi the) */
IF NOT EXISTS (SELECT 1 FROM dbo.LichSuLuuTru)
BEGIN
    DECLARE @VT1 INT = (SELECT TOP 1 MaViTri FROM dbo.ViTriLuuTru ORDER BY MaViTri ASC);
    DECLARE @VT2 INT = (SELECT TOP 1 MaViTri FROM dbo.ViTriLuuTru WHERE MaViTri <> @VT1 ORDER BY MaViTri ASC);
    DECLARE @VT3 INT = (SELECT TOP 1 MaViTri FROM dbo.ViTriLuuTru WHERE MaViTri NOT IN (@VT1, @VT2) ORDER BY MaViTri ASC);

    IF @VT1 IS NOT NULL
        INSERT INTO dbo.LichSuLuuTru (ThoiGian, MaHoSoThiThe, MaViTri) VALUES ('2026-09-20 23:30:00', 1, @VT1);
    IF @VT2 IS NOT NULL
        INSERT INTO dbo.LichSuLuuTru (ThoiGian, MaHoSoThiThe, MaViTri) VALUES ('2026-09-28 08:30:00', 2, @VT2);
    IF @VT3 IS NOT NULL
        INSERT INTO dbo.LichSuLuuTru (ThoiGian, MaHoSoThiThe, MaViTri) VALUES ('2026-10-02 06:45:00', 3, @VT3);
END

/* 6. Bo sung TieuChi cho DoiSanh hien co & them cap doi sanh da chuyen xac minh */
UPDATE dbo.DoiSanh
SET TieuChi = N'{"coBan": 28, "diaDiem": 18, "thoiGian": 16, "hinhAnhAI": 8, "tong": 70}'
WHERE MaDoiSanh = 1 AND TieuChi IS NULL;

UPDATE dbo.DoiSanh
SET TieuChi = N'{"coBan": 18, "diaDiem": 8, "thoiGian": 10, "hinhAnhAI": 8, "tong": 44}'
WHERE MaDoiSanh = 2 AND TieuChi IS NULL;

UPDATE dbo.DoiSanh
SET TieuChi = N'{"coBan": 30, "diaDiem": 15, "thoiGian": 15, "hinhAnhAI": 10, "tong": 70}'
WHERE MaDoiSanh = 3 AND TieuChi IS NULL;

UPDATE dbo.DoiSanh
SET TieuChi = N'{"coBan": 12, "diaDiem": 6, "thoiGian": 7, "hinhAnhAI": 5, "tong": 30}'
WHERE MaDoiSanh = 4 AND TieuChi IS NULL;

IF NOT EXISTS (SELECT 1 FROM dbo.DoiSanh WHERE MaHoSoThiThe = 3 AND MaHoSoMatTich = 4)
BEGIN
    INSERT INTO dbo.DoiSanh (TieuChi, ThoiGianYeuCau, DiemDoiSanh, MucDoPhuHop, TrangThai, MaHoSoThiThe, MaHoSoMatTich, MaTaiKhoanYeuCau)
    VALUES
     (N'{"coBan": 32, "diaDiem": 20, "thoiGian": 18, "hinhAnhAI": 12, "tong": 82}', '2026-10-03 09:00:00', 82.00, N'UuTien', N'ChoXuLy', 3, 4, @AccCAQ1);
END

/* 7. Bo sung XacMinh (moi phien dung 1 HoSoThiThe & HoSoMatTich khac nhau) */
IF NOT EXISTS (SELECT 1 FROM dbo.DoiSanh WHERE MaHoSoThiThe = 3 AND MaHoSoMatTich = 3)
BEGIN
    INSERT INTO dbo.DoiSanh (TieuChi, ThoiGianYeuCau, DiemDoiSanh, MucDoPhuHop, TrangThai, MaHoSoThiThe, MaHoSoMatTich, MaTaiKhoanYeuCau)
    VALUES (N'{"coBan": 24, "diaDiem": 14, "thoiGian": 12, "hinhAnhAI": 10, "tong": 60}', '2026-10-03 10:00:00', 60.00, N'CoKhaNang', N'ChoXuLy', 3, 3, @AccCAQ1);
END

IF NOT EXISTS (SELECT 1 FROM dbo.XacMinh)
BEGIN
    DECLARE @DS_1 BIGINT = (SELECT TOP 1 MaDoiSanh FROM dbo.DoiSanh WHERE MaHoSoThiThe = 2 AND MaHoSoMatTich = 2 AND TrangThai = N'ChoXuLy');
    DECLARE @DS_2 BIGINT = (SELECT TOP 1 MaDoiSanh FROM dbo.DoiSanh WHERE MaHoSoThiThe = 3 AND MaHoSoMatTich = 3 AND TrangThai = N'ChoXuLy');
    DECLARE @DS_3 BIGINT = (SELECT TOP 1 MaDoiSanh FROM dbo.DoiSanh WHERE MaHoSoThiThe = 1 AND MaHoSoMatTich = 2 AND TrangThai = N'ChoXuLy');

    IF @DS_1 IS NOT NULL
        INSERT INTO dbo.XacMinh (PhuongPhap, ThoiGian, TrangThai, KetQua, NhanXet, MucDoChacChan, BangChung, MaDoiSanh, MaTaiKhoanThucHien)
        VALUES (N'Kết hợp ADN + Nhân dạng sẹo & tư trang', '2026-09-22 14:30:00', N'ChoDuyet', N'Khop',
                N'Khớp 100% đặc điểm hình xăm bả vai phải, độ tuổi 58 và kết quả đối chiếu mẫu ADN thân nhân.',
                96.50, N'Phiếu giám định ADN số GD-2026-091; Biên bản nhận dạng người thân Trần Thị Mai.',
                @DS_1, @AccCanBo1);

    IF @DS_2 IS NOT NULL
        INSERT INTO dbo.XacMinh (PhuongPhap, ThoiGian, TrangThai, KetQua, NhanXet, MucDoChacChan, BangChung, MaDoiSanh, MaTaiKhoanThucHien)
        VALUES (N'Đối chiếu khuôn mặt AI + Đặc điểm nhận dạng', '2026-10-04 10:15:00', N'ChoDuyet', N'Khop',
                N'Độ tương đồng khuôn mặt AI đạt 82%, đề xuất trình lãnh đạo xem xét phê duyệt.',
                88.00, N'Ảnh đối chiếu khuôn mặt AI; Biên bản xác nhận tư trang.',
                @DS_2, @AccCAQ1);

    IF @DS_3 IS NOT NULL
        INSERT INTO dbo.XacMinh (PhuongPhap, ThoiGian, TrangThai, KetQua, NhanXet, MucDoChacChan, BangChung, MaDoiSanh, MaTaiKhoanThucHien)
        VALUES (N'Đối chiếu vết sẹo cẳng tay và lời khai thân nhân', '2026-10-05 09:00:00', N'DangXacMinh', NULL,
                N'Đang mời thân nhân đến nhà xác nhận dạng trực tiếp.',
                72.00, N'Ảnh chụp vết sẹo tại phòng khám nghiệm.',
                @DS_3, @AccCanBo1);
END

/* 8. Bo sung PheDuyet */
IF NOT EXISTS (SELECT 1 FROM dbo.PheDuyet)
BEGIN
    DECLARE @XM_ChoDuyet BIGINT = (SELECT TOP 1 MaXacMinh FROM dbo.XacMinh WHERE TrangThai = N'ChoDuyet' ORDER BY MaXacMinh ASC);

    IF @XM_ChoDuyet IS NOT NULL
        INSERT INTO dbo.PheDuyet (ThoiGian, TrangThai, YKien, MaXacMinh, MaNguoiDuyet)
        VALUES ('2026-10-04 11:00:00', N'ChoDuyet', N'Hồ sơ đã đủ căn cứ đối chiếu, trình lãnh đạo duyệt.', @XM_ChoDuyet, @AccCanBo2);
END

/* 9. Bo sung BanGiao */
IF NOT EXISTS (SELECT 1 FROM dbo.BanGiao)
BEGIN
    DECLARE @XM_Giao BIGINT = (SELECT TOP 1 MaXacMinh FROM dbo.XacMinh WHERE TrangThai = N'DaDuyet' ORDER BY MaXacMinh ASC);
    DECLARE @NT_Giao BIGINT = (SELECT TOP 1 MaNguoiThan FROM dbo.NguoiThan WHERE MaHoSoMatTich = 2);
    DECLARE @TT_Giao BIGINT = (SELECT TOP 1 ds.MaHoSoThiThe FROM dbo.XacMinh xm JOIN dbo.DoiSanh ds ON ds.MaDoiSanh = xm.MaDoiSanh WHERE xm.MaXacMinh = @XM_Giao);

    IF @TT_Giao IS NOT NULL
        UPDATE dbo.HoSoThiThe SET TrangThai = N'DaXacDinh' WHERE MaHoSoThiThe = @TT_Giao AND TrangThai NOT IN (N'DaXacDinh', N'DaBanGiao');

    IF @XM_Giao IS NOT NULL AND @NT_Giao IS NOT NULL
        INSERT INTO dbo.BanGiao (ThoiGian, DiaDiem, TrangThai, MaXacMinh, MaNguoiThan, MaNguoiGiao)
        VALUES ('2026-09-24 10:00:00', N'Nhà xác Trung tâm - Phòng Bàn giao số 1', N'ChoBanGiao', @XM_Giao, @NT_Giao, @AccNhaXac1);
END

/* 10. Bo sung TepTin (tuan thu CK_TepTin_MotHoSo) */
IF NOT EXISTS (SELECT 1 FROM dbo.TepTin)
BEGIN
    INSERT INTO dbo.TepTin (TenFile, DuongDan, LoaiFile, KichThuoc, ThoiGianTaiLen, MaHoSoThiThe, MaHoSoMatTich)
    VALUES
     (N'BienBanKhamNghiem_TT001.pdf', N'/uploads/docs/BienBanKhamNghiem_TT001.pdf', 'application/pdf', 452100, '2026-09-21 08:00:00', 1, NULL),
     (N'Camera_BienSoXe_TT002.jpg',   N'/uploads/ocr/Camera_BienSoXe_TT002.jpg',   'image/jpeg',      318400, '2026-09-28 09:15:00', 2, NULL),
     (N'CCCD_Scan_MT004.jpg',         N'/uploads/ocr/CCCD_Scan_MT004.jpg',         'image/jpeg',      284900, '2026-10-02 10:20:00', NULL, 4);
END

/* 11. Bo sung KetQuaOCR & PhuongTien */
IF NOT EXISTS (SELECT 1 FROM dbo.KetQuaOCR)
BEGIN
    DECLARE @TepXe   BIGINT = (SELECT TOP 1 MaTep FROM dbo.TepTin WHERE TenFile LIKE N'%BienSoXe%');
    DECLARE @TepCCCD BIGINT = (SELECT TOP 1 MaTep FROM dbo.TepTin WHERE TenFile LIKE N'%CCCD_Scan%');

    IF @TepXe IS NOT NULL
        INSERT INTO dbo.KetQuaOCR (NoiDung, DoTinCay, LoaiDuLieu, ThoiGianXuLy, MaTep)
        VALUES (N'51F-889.21 | Honda Air Blade Đen-Bạc | Phát hiện gần hiện trường Kênh Nhiêu Lộc', 94.80, N'BienSoXe', '2026-09-28 09:16:00', @TepXe);

    IF @TepCCCD IS NOT NULL
        INSERT INTO dbo.KetQuaOCR (NoiDung, DoTinCay, LoaiDuLieu, ThoiGianXuLy, MaTep)
        VALUES (N'CCCD: 079098004512 | Họ tên: Đặng Minh Khôi | Ngày sinh: 10/11/1998', 91.50, N'GiayToTuyThan', '2026-10-02 10:21:00', @TepCCCD);
END

IF NOT EXISTS (SELECT 1 FROM dbo.PhuongTien)
BEGIN
    DECLARE @OcrXe BIGINT = (SELECT TOP 1 MaKetQua FROM dbo.KetQuaOCR WHERE LoaiDuLieu = N'BienSoXe');
    DECLARE @OcrAny BIGINT = (SELECT TOP 1 MaKetQua FROM dbo.KetQuaOCR);

    IF @OcrXe IS NOT NULL
    BEGIN
        INSERT INTO dbo.PhuongTien (BienSo, LoaiXe, NhanHieu, MauSac, ChuXe, MaKetQua)
        VALUES
         ('51F-889.21', N'Xe máy', N'Honda Air Blade', N'Đen - Bạc', N'Trần Văn Cường', @OcrXe),
         ('29A-543.21', N'Ô tô',   N'Toyota Vios',     N'Trắng',     N'Nguyễn Văn Bảo', ISNULL(@OcrAny, @OcrXe));
    END
END

/* 12. Bo sung TepTinBao */
IF NOT EXISTS (SELECT 1 FROM dbo.TepTinBao)
BEGIN
    INSERT INTO dbo.TepTinBao (MaTinBao, TenTep, DuongDan, LoaiTep, KichThuoc, MaNguoiTaiLen)
    VALUES
     (1, N'hien_truong_cau_nhat_tan.jpg', N'/uploads/incidents/hien_truong_cau_nhat_tan.jpg', N'Anh',     612000, @AccCanBo1),
     (2, N'camera_kenh_nhieu_loc.mp4',    N'/uploads/incidents/camera_kenh_nhieu_loc.mp4',    N'Video',  4250000, @AccCAQ1),
     (4, N'don_trinh_bao_mat_tich.pdf',   N'/uploads/incidents/don_trinh_bao_mat_tich.pdf',   N'TaiLieu', 215000, @AccDan2);
END
GO
