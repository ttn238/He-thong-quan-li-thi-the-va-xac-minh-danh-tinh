-- Run against the seeded development database. Test records are rolled back.
-- Identity counters can advance even when SQL Server rolls back the records.
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
BEGIN TRAN;
BEGIN TRY
    DECLARE @officer BIGINT = (SELECT MaTaiKhoan FROM dbo.TaiKhoanNguoiDung WHERE TenDangNhap = 'canbo01');
    DECLARE @approver BIGINT = (SELECT MaTaiKhoan FROM dbo.TaiKhoanNguoiDung WHERE TenDangNhap = 'canbo02');
    DECLARE @morgue BIGINT = (SELECT MaTaiKhoan FROM dbo.TaiKhoanNguoiDung WHERE TenDangNhap = 'nhaxac01');
    IF @officer IS NULL OR @approver IS NULL OR @morgue IS NULL
        THROW 51000, N'Missing seeded development accounts.', 1;

    DECLARE @now DATETIME2 = SYSDATETIME(), @incident INT, @body BIGINT, @missing BIGINT,
        @relative BIGINT, @slot INT, @match BIGINT, @verification BIGINT, @handover BIGINT;
    DECLARE @type INT = (SELECT TOP (1) MaLoaiTinBao FROM dbo.LoaiTinBao ORDER BY MaLoaiTinBao);
    DECLARE @tag NVARCHAR(36) = CONVERT(NVARCHAR(36), NEWID());
    EXEC sys.sp_set_session_context @key=N'user_id', @value=@officer;
    EXEC dbo.sp_TaoTinBao @MaLoaiTinBao=@type, @TieuDe=N'Test task 15.3', @NoiDung=N'Test transaction',
        @ThoiGianXayRa=@now, @DiaDiem=N'Quan 1', @NguonTin=N'NguoiDan',
        @MaTaiKhoanTiepNhan=@officer, @MucDoUuTien=N'KhanCap', @MaTinBaoMoi=@incident OUTPUT;
    EXEC dbo.sp_XuLyTinBao @MaTinBao=@incident, @MaTaiKhoan=@officer, @QuyetDinh=N'DaTiepNhan';
    EXEC dbo.sp_XuLyTinBao @MaTinBao=@incident, @MaTaiKhoan=@officer,
        @QuyetDinh=NULL, @PhanHoiNguoiBao=N'[AI] Test applying reviewed suggestions';
    IF NOT EXISTS(SELECT 1 FROM dbo.TinBao WHERE MaTinBao=@incident AND PhanHoiNguoiBao LIKE N'[[]AI]%')
        THROW 51000, N'Applying AI suggestions to incident failed.', 1;
    EXEC dbo.sp_LapHoSoThiThe @MaTaiKhoan=@officer, @ThoiGianPhatHien=@now,
        @DiaDiem=N'Quan 1', @GioiTinh=N'Nam', @TuoiUocLuong=30, @ChieuCao=170,
        @MaTinBao=@incident, @MaHoSoThiThe=@body OUTPUT;
    UPDATE dbo.HoSoThiThe SET DacDiemCoThe=N'[AI] Test applying reviewed suggestions'
        WHERE MaHoSoThiThe=@body;

    EXEC sys.sp_set_session_context @key=N'user_id', @value=@morgue;
    INSERT dbo.ViTriLuuTru(Khu, Tu, Ngan, SucChua) VALUES(N'TEST-15.3', @tag, N'1', 1);
    SET @slot = SCOPE_IDENTITY();
    EXEC dbo.sp_XepViTri @MaHoSoThiThe=@body, @MaViTri=@slot, @MaTaiKhoan=@morgue;
    IF NOT EXISTS(SELECT 1 FROM dbo.LichSuLuuTru WHERE MaHoSoThiThe=@body AND MaViTri=@slot)
        THROW 51000, N'Storage assignment failed.', 1;

    EXEC sys.sp_set_session_context @key=N'user_id', @value=@officer;
    INSERT dbo.HoSoNguoiMatTich(HoTen, NgaySinh, GioiTinh, ThoiGianMatTich, NoiMatTich, ChieuCao, MaNguoiTao)
        VALUES(N'Test task 15.3', DATEADD(YEAR,-30,CAST(@now AS DATE)), N'Nam', DATEADD(DAY,-1,@now), N'Quan 1', 170, @officer);
    SET @missing = SCOPE_IDENTITY();
    INSERT dbo.NguoiThan(HoTen, QuanHe, MaHoSoMatTich) VALUES(N'Test relative', N'Anh', @missing);
    SET @relative = SCOPE_IDENTITY();
    EXEC dbo.sp_ChayDoiSanh @MaHoSoThiThe=@body, @MaTaiKhoan=@officer, @DiemToiThieu=0;
    SELECT @match=MaDoiSanh FROM dbo.DoiSanh WHERE MaHoSoThiThe=@body AND MaHoSoMatTich=@missing;
    IF @match IS NULL THROW 51000, N'Matching did not produce the test pair.', 1;
    EXEC dbo.sp_TaoXacMinh @MaDoiSanh=@match, @MaTaiKhoan=@officer, @PhuongPhap=N'ADN', @MaXacMinh=@verification OUTPUT;
    EXEC dbo.sp_KetLuanXacMinh @MaXacMinh=@verification, @MaTaiKhoan=@officer,
        @KetLuan=N'Khop', @NhanXet=N'Test only', @MucDoChacChan=99, @BangChung=N'Test only';
    EXEC dbo.sp_DuyetKetLuan @MaXacMinh=@verification, @MaNguoiDuyet=@approver,
        @QuyetDinh=N'Duyet', @YKien=N'Test only';
    EXEC dbo.sp_LapBanGiao @MaXacMinh=@verification, @MaNguoiThan=@relative,
        @MaTaiKhoan=@officer, @MaNguoiGiao=@morgue, @DiaDiem=N'Test only', @MaBanGiao=@handover OUTPUT;
    EXEC dbo.sp_BuocBanGiao @MaBanGiao=@handover, @MaTaiKhoan=@morgue, @Buoc='KIEMTRA';
    EXEC dbo.sp_BuocBanGiao @MaBanGiao=@handover, @MaTaiKhoan=@morgue, @Buoc='GIAO';
    EXEC dbo.sp_BuocBanGiao @MaBanGiao=@handover, @MaTaiKhoan=@officer, @Buoc='XACNHAN';
    IF NOT EXISTS(SELECT 1 FROM dbo.BanGiao WHERE MaBanGiao=@handover AND TrangThai=N'DaXacNhan')
        THROW 51000, N'Handover did not reach confirmed state.', 1;
    EXEC dbo.sp_DongHoSoThiThe @MaHoSoThiThe=@body, @MaTaiKhoan=@officer;
    IF NOT EXISTS(SELECT 1 FROM dbo.HoSoThiThe WHERE MaHoSoThiThe=@body AND TrangThai=N'DongHoSo')
        THROW 51000, N'Body case was not closed.', 1;
    EXEC dbo.sp_MoLaiHoSoThiThe @MaHoSoThiThe=@body, @MaTaiKhoan=@officer, @LyDo=N'Test reopening only';
    IF NOT EXISTS(SELECT 1 FROM dbo.HoSoThiThe WHERE MaHoSoThiThe=@body AND TrangThai=N'TiepTucLuuGiu')
        THROW 51000, N'Body case was not reopened.', 1;
    ROLLBACK;
    SELECT N'PASS - emergency, receipt, storage, matching, verification, approval, handover, close, reopen; rolled back' AS TestResult;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    THROW;
END CATCH;
