using DeathManagement.API.DTOs.Identification;
using DeathManagement.API.Services;

namespace DeathManagement.Tests;

public class SimilarityScoreTests
{
    [Fact]
    public void CalculateSimilarityScore_AllThreeCriteria_ComputesWeightedTotalAndLevel()
    {
        var service = new IdentificationService();
        // 50*92 + 30*90 + 20*85 = (4600 + 2700 + 1700) / 100 = 90.00 -> CanXacMinh (90 không > 90)
        var res = service.CalculateSimilarityScore(92m, 90m, 85m);

        Assert.Equal(90.00m, res.TongDiem);
        Assert.Equal("CanXacMinh", res.MucDoPhuHop);
        Assert.Equal(100m, res.TongMauSoHieuLuc);
        Assert.Equal(50m, res.TrongSoCoBanHieuLuc);
        Assert.Equal(30m, res.TrongSoDiaDiemHieuLuc);
        Assert.Equal(20m, res.TrongSoThoiGianHieuLuc);
        Assert.Empty(res.TieuChiBiKhuyet);
    }

    [Fact]
    public void CalculateSimilarityScore_MissingOneCriterion_RenormalizesDenominatorAndWeights()
    {
        var service = new IdentificationService();
        // ThoiGian bị NULL => mẫu số = 50 + 30 = 80
        // Điểm = (50*80 + 30*100) / 80 = 7000 / 80 = 87.50 -> CanXacMinh (> 75)
        var res = service.CalculateSimilarityScore(80m, 100m, null);

        Assert.Equal(87.50m, res.TongDiem);
        Assert.Equal("CanXacMinh", res.MucDoPhuHop);
        Assert.Equal(80m, res.TongMauSoHieuLuc);
        Assert.Equal(62.50m, res.TrongSoCoBanHieuLuc);
        Assert.Equal(37.50m, res.TrongSoDiaDiemHieuLuc);
        Assert.Equal(0m, res.TrongSoThoiGianHieuLuc);
        Assert.Equal(["ThoiGian"], res.TieuChiBiKhuyet);
    }

    [Fact]
    public void CalculateSimilarityScore_AllNull_ReturnsNullScoreAndNullLevel()
    {
        var service = new IdentificationService();
        var res = service.CalculateSimilarityScore(null, null, null);

        Assert.Null(res.TongDiem);
        Assert.Null(res.MucDoPhuHop);
        Assert.Equal(0m, res.TongMauSoHieuLuc);
        Assert.Equal(3, res.TieuChiBiKhuyet.Count);
    }

    [Theory]
    [InlineData(90.01, "UuTien")]
    [InlineData(90.00, "CanXacMinh")]
    [InlineData(75.01, "CanXacMinh")]
    [InlineData(75.00, "CoKhaNang")]
    [InlineData(50.01, "CoKhaNang")]
    [InlineData(50.00, "Thap")]
    [InlineData(0.00, "Thap")]
    public void ClassifyLevel_MatchesSqlFnMucDoBoundaries(double score, string expectedLevel)
    {
        var level = IdentificationService.ClassifyLevel((decimal)score, new MatchingParametersDto());
        Assert.Equal(expectedLevel, level);
    }

    [Fact]
    public async Task CalculateSimilarityScoreAsync_UsesDynamicWeightsFromParameters()
    {
        var service = new IdentificationService(() => Task.FromResult(new MatchingParametersDto
        {
            WeightBasic = 40m,
            WeightLocation = 40m,
            WeightTime = 20m,
            ThresholdPriority = 85m,
            ThresholdVerify = 70m,
            ThresholdPossible = 50m
        }));

        // (40*90 + 40*85 + 20*80) / 100 = (3600 + 3400 + 1600)/100 = 86.00 > 85 -> UuTien
        var res = await service.CalculateSimilarityScoreAsync(90m, 85m, 80m);

        Assert.Equal(86.00m, res.TongDiem);
        Assert.Equal("UuTien", res.MucDoPhuHop);
        Assert.Equal(40m, res.TrongSoCoBanGoc);
    }

    [Fact]
    public void BuildBreakdownFromTieuChi_ParsesSqlProcedureStringIncludingMissingDash()
    {
        var service = new IdentificationService();
        var res = service.BuildBreakdownFromTieuChi("CoBan=85.50; DiaDiem=-; ThoiGian=100.00", 89.64m, "CanXacMinh");

        Assert.Equal(85.50m, res.DiemCoBan);
        Assert.Null(res.DiemDiaDiem);
        Assert.Equal(100.00m, res.DiemThoiGian);
        Assert.Equal(["DiaDiem"], res.TieuChiBiKhuyet);
        Assert.Equal(70m, res.TongMauSoHieuLuc);
        Assert.Equal(89.64m, res.TongDiem);
        Assert.Equal("CanXacMinh", res.MucDoPhuHop);
    }

    [Fact]
    public void CalculateSimilarityScore_OutOfRange_ThrowsArgumentOutOfRangeException()
    {
        var service = new IdentificationService();
        Assert.Throws<ArgumentOutOfRangeException>(() => service.CalculateSimilarityScore(101m, 50m, 50m));
        Assert.Throws<ArgumentOutOfRangeException>(() => service.CalculateSimilarityScore(50m, -1m, 50m));
    }

    [Fact]
    public async Task CalculateCombinedMatchScoreAsync_MatchesDbFnTongDiemFormula_50_30_20Weights()
    {
        var service = new IdentificationService(() => Task.FromResult(new MatchingParametersDto()));
        // Thống nhất với dbo.fn_TongDiem: (50*90 + 30*70 + 20*60) / 100 = (4500 + 2100 + 1200) / 100 = 78.00 (CanXacMinh)
        var res = await service.CalculateCombinedMatchScoreAsync(new CombinedMatchScoreRequest
        {
            DiemThongTinCaNhan = 90m,
            DiemHinhAnh = 80m,
            DiemDacDiemNhanDang = 100m,
            DiemDiaDiem = 70m,
            DiemThoiGian = 60m,
            CapNhatDb = false
        });

        Assert.Equal(78.00m, res.DiemDoiSanh);
        Assert.Equal("CanXacMinh", res.MucDoPhuHop);
        Assert.Equal(100m, res.TongMauSoHieuLuc);
        Assert.Contains("ThongTinCaNhan=90", res.TieuChi);
        Assert.Contains("DiaDiem=70", res.TieuChi);
        Assert.Contains("ThoiGian=60", res.TieuChi);
    }

    [Fact]
    public async Task CalculateCombinedMatchScoreAsync_WithoutLocation_RenormalizesRemaining70Percent()
    {
        var service = new IdentificationService(() => Task.FromResult(new MatchingParametersDto()));
        // Thiếu DiaDiem (30%) => mẫu số = 50 + 20 = 70
        // (50*100 + 20*80) / 70 = 6600 / 70 = 94.29 (UuTien)
        var res = await service.CalculateCombinedMatchScoreAsync(new CombinedMatchScoreRequest
        {
            DiemThongTinCaNhan = 100m,
            DiemHinhAnh = null,
            DiemDacDiemNhanDang = 80m,
            DiemDiaDiem = null,
            DiemThoiGian = 80m,
            CapNhatDb = false
        });

        Assert.Equal(94.29m, res.DiemDoiSanh);
        Assert.Equal("UuTien", res.MucDoPhuHop);
        Assert.Equal(70m, res.TongMauSoHieuLuc);
        Assert.Contains("DiaDiem=-", res.TieuChi);
    }
}
