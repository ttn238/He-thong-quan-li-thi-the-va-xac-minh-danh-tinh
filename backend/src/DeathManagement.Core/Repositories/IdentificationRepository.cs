using DeathManagement.API.Data;
using DeathManagement.API.DTOs.Identification;
using DeathManagement.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.API.Repositories;

/// <summary>
/// Repository thực thi thuật toán đối sánh trong CSDL thông qua sp_ChayDoiSanh
/// và các hàm tính điểm thành phần fn_DiemCoBan, fn_DiemDiaDiem, fn_DiemThoiGian (Task 9.1 / QLTT-85).
/// </summary>
public class IdentificationRepository : IIdentificationRepository
{
    private readonly ApplicationDbContext? _injectedDb;

    public IdentificationRepository(ApplicationDbContext? db = null)
    {
        _injectedDb = db;
    }

    private async Task<T> WithDbAsync<T>(Func<ApplicationDbContext, Task<T>> action)
    {
        if (_injectedDb != null)
            return await action(_injectedDb);

        await using var db = AppRuntime.NewDb();
        return await action(db);
    }

    public Task<string?> GetBodyStatusAsync(long maHoSoThiThe) =>
        WithDbAsync(db =>
            db.Bodies.AsNoTracking()
                .Where(x => x.MaHoSoThiThe == maHoSoThiThe)
                .Select(x => x.TrangThai)
                .FirstOrDefaultAsync());

    public Task<bool> MissingPersonExistsAsync(long maHoSoMatTich) =>
        WithDbAsync(db =>
            db.MissingPersons.AsNoTracking()
                .AnyAsync(x => x.MaHoSoMatTich == maHoSoMatTich));

    public Task<List<MatchProcedureRow>> RunMatchingProcedureAsync(
        long maHoSoThiThe,
        long maTaiKhoan,
        decimal diemToiThieu = 0) =>
        WithDbAsync(db =>
            db.Database.SqlQuery<MatchProcedureRow>($"""
                EXEC dbo.sp_ChayDoiSanh {maHoSoThiThe}, {maTaiKhoan}, {diemToiThieu}
                """).ToListAsync());

    public Task<ComponentMatchScores> GetComponentScoresAsync(long maHoSoThiThe, long maHoSoMatTich) =>
        WithDbAsync(async db =>
        {
            var rows = await db.Database.SqlQuery<ComponentMatchScores>($"""
                SELECT
                    dbo.fn_DiemCoBan({maHoSoThiThe}, {maHoSoMatTich})    AS DiemCoBan,
                    dbo.fn_DiemDiaDiem({maHoSoThiThe}, {maHoSoMatTich})  AS DiemDiaDiem,
                    dbo.fn_DiemThoiGian({maHoSoThiThe}, {maHoSoMatTich}) AS DiemThoiGian
                """).ToListAsync();
            return rows.FirstOrDefault() ?? new ComponentMatchScores();
        });

    public Task<List<CandidateDetailDto>> GetCandidatesByBodyIdAsync(
        long maHoSoThiThe,
        decimal? diemToiThieu = null) =>
        WithDbAsync(db =>
        {
            if (diemToiThieu.HasValue)
            {
                var threshold = diemToiThieu.Value;
                return db.Database.SqlQuery<CandidateDetailDto>($"""
                    SELECT
                        MaDoiSanh,
                        MaHoSoThiThe,
                        MaHoSoMatTich,
                        HoTenNguoiMatTich,
                        DiemDoiSanh,
                        MucDoPhuHop,
                        TrangThai,
                        TieuChi,
                        ThoiGianYeuCau,
                        NguoiYeuCau
                    FROM dbo.v_DoiSanhChiTiet
                    WHERE MaHoSoThiThe = {maHoSoThiThe}
                      AND TrangThai <> N'LoaiBo'
                      AND DiemDoiSanh IS NOT NULL
                      AND DiemDoiSanh >= {threshold}
                    ORDER BY DiemDoiSanh DESC, ThoiGianYeuCau DESC, MaDoiSanh DESC
                    """).ToListAsync();
            }

            return db.Database.SqlQuery<CandidateDetailDto>($"""
                SELECT
                    MaDoiSanh,
                    MaHoSoThiThe,
                    MaHoSoMatTich,
                    HoTenNguoiMatTich,
                    DiemDoiSanh,
                    MucDoPhuHop,
                    TrangThai,
                    TieuChi,
                    ThoiGianYeuCau,
                    NguoiYeuCau
                FROM dbo.v_DoiSanhChiTiet
                WHERE MaHoSoThiThe = {maHoSoThiThe}
                  AND TrangThai <> N'LoaiBo'
                ORDER BY DiemDoiSanh DESC, ThoiGianYeuCau DESC, MaDoiSanh DESC
                """).ToListAsync();
        });
}
