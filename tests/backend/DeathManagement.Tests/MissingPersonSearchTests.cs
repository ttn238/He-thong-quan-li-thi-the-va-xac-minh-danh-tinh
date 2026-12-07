using System.Security.Claims;
using DeathManagement.API.Data;
using DeathManagement.API.DTOs.MissingPerson;
using DeathManagement.API.Entities;
using DeathManagement.API.Forms;
using DeathManagement.API.Repositories;
using DeathManagement.API.Security;
using DeathManagement.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DeathManagement.Tests;

/// <summary>
/// Bộ kiểm thử cho Task 8.7 — Tìm kiếm hồ sơ người mất tích:
/// - Tìm không phân biệt hoa thường và dấu tiếng Việt (Vietnamese_CI_AI)
/// - Tìm đa trường: HoTen, NoiMatTich, DacDiemNhanDang và NguoiThans (HoTen, SoDienThoai)
/// - Thanh tìm kiếm trên FrmQuanLyNguoiMatTich
/// </summary>
[Collection("MissingPerson filter")]
public class MissingPersonSearchTests
{
    private static ApplicationDbContext CreateSqlServerDesignContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=.;Database=QL_XACMINHTHITHE;Trusted_Connection=True;")
            .Options;
        return new ApplicationDbContext(options);
    }

    private sealed class StubMissingPersonService : IMissingPersonService
    {
        public List<MissingPersonFilterRequest> RecordedFilters { get; } = new();

        public Task<(List<MissingPersonDto> Items, int Total)> FilterAsync(MissingPersonFilterRequest request)
        {
            RecordedFilters.Add(request);
            return Task.FromResult((new List<MissingPersonDto>(), 0));
        }

        public Task<MissingPersonDto?> GetSummaryByIdAsync(long id) => Task.FromResult<MissingPersonDto?>(null);
        public Task<(List<MissingPersonDto> Items, int Total)> GetPagedListAsync(string? keyword = null, string? status = null, int page = 1, int pageSize = 20)
            => Task.FromResult((new List<MissingPersonDto>(), 0));
        public Task<MissingPersonDto> CreateAsync(CreateMissingPersonRequest request) => throw new NotSupportedException();
        public Task<MissingPersonDto> UpdateAsync(long id, UpdateMissingPersonRequest request) => throw new NotSupportedException();
        public Task<MissingPersonDto> UpdateCharacteristicsAsync(long id, UpdateMissingPersonCharacteristicsRequest request) => throw new NotSupportedException();
        public Task<MissingPersonDto> ChangeStatusAsync(long id, string newStatus, string? reason = null) => throw new NotSupportedException();
        public Task<MissingPersonDetailDto?> GetByIdAsync(long id) => Task.FromResult<MissingPersonDetailDto?>(null);
    }

    [Fact]
    public void ApplyKeywordFilter_EmptyOrWhitespace_DoesNotAddWhereClause()
    {
        using var db = CreateSqlServerDesignContext();
        var baseQuery = db.MissingPersons.AsNoTracking();

        var sqlNull = MissingPersonRepository.ApplyKeywordFilter(baseQuery, null).ToQueryString();
        var sqlSpaces = MissingPersonRepository.ApplyKeywordFilter(baseQuery, "   ").ToQueryString();

        Assert.DoesNotContain("WHERE", sqlNull, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("WHERE", sqlSpaces, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ApplyKeywordFilter_GeneratesVietnameseCiAiAndRelativeSubquerySql()
    {
        using var db = CreateSqlServerDesignContext();
        var query = MissingPersonRepository.ApplyKeywordFilter(
            db.MissingPersons.AsNoTracking().Include(x => x.NguoiThans),
            "  nguyen van dat  ");

        var sql = query.ToQueryString();

        Assert.Contains("COLLATE Latin1_General_100_CI_AI", sql);
        Assert.Contains("[h].[HoTen]", sql);
        Assert.Contains("[h].[NoiMatTich]", sql);
        Assert.Contains("[h].[DacDiemNhanDang]", sql);
        Assert.Contains("[NguoiThan]", sql);
        Assert.Contains("[n].[HoTen]", sql);
        Assert.Contains("[n].[SoDienThoai]", sql);
        Assert.Contains("EXISTS", sql, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("LIKE", sql, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("ESCAPE N'\\'", sql);
    }

    [Fact]
    public void ApplyKeywordFilter_EscapesLikeWildcards()
    {
        using var db = CreateSqlServerDesignContext();
        var query = MissingPersonRepository.ApplyKeywordFilter(
            db.MissingPersons.AsNoTracking(),
            "100%_Đà[Nẵng]\\test");

        var sql = query.ToQueryString();

        Assert.Contains(@"%100\%\_Đà\[Nẵng]\\test%", sql);
    }

    [Fact]
    public void FrmQuanLyNguoiMatTich_HasSearchBar_DebouncesAndSubmitsKeyword()
    {
        var prev = AccessControl.PrincipalProvider;
        AccessControl.PrincipalProvider = () => new ClaimsPrincipal(new ClaimsIdentity(
            new[]
            {
                new Claim("sub", "1"),
                new Claim("role", "CONG_AN"),
                new Claim("perm", "MISSING_PERSON:VIEW:ALL")
            }, "test"));

        try
        {
            var stub = new StubMissingPersonService();
            using var frm = new FrmQuanLyNguoiMatTich(stub);
            frm.ShowInTaskbar = false;
            frm.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            frm.Location = new System.Drawing.Point(-2000, -2000);
            frm.Show();

            var txtKeyword = FindControls<System.Windows.Forms.TextBox>(frm)
                .FirstOrDefault(t => t.PlaceholderText.Contains("thân nhân", StringComparison.OrdinalIgnoreCase));

            Assert.NotNull(txtKeyword);

            // 1. Bấm nút Tìm kiếm trực tiếp
            txtKeyword!.Text = "0912345678";
            var btnFilter = FindControls<System.Windows.Forms.Button>(frm)
                .First(b => b.Text.Contains("Tìm kiếm", StringComparison.OrdinalIgnoreCase));
            btnFilter.PerformClick();
            System.Windows.Forms.Application.DoEvents();

            Assert.Contains(stub.RecordedFilters, f => f.Keyword == "0912345678");

            // 2. Gõ mới và đợi debounce 300ms trên cùng UI thread
            var countBeforeDebounce = stub.RecordedFilters.Count;
            txtKeyword.Text = "nguyen van bao";
            var deadline = DateTime.UtcNow.AddMilliseconds(600);
            while (DateTime.UtcNow < deadline && stub.RecordedFilters.Count == countBeforeDebounce)
            {
                Thread.Sleep(25);
                System.Windows.Forms.Application.DoEvents();
            }

            Assert.True(stub.RecordedFilters.Count > countBeforeDebounce);
            Assert.Equal("nguyen van bao", stub.RecordedFilters[^1].Keyword);
        }
        finally
        {
            AccessControl.PrincipalProvider = prev;
        }
    }

    private static IEnumerable<T> FindControls<T>(System.Windows.Forms.Control root) where T : System.Windows.Forms.Control
    {
        foreach (System.Windows.Forms.Control c in root.Controls)
        {
            if (c is T match) yield return match;
            foreach (var nested in FindControls<T>(c)) yield return nested;
        }
    }
}
