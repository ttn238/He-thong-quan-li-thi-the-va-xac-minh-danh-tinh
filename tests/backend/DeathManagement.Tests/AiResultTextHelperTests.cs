using DeathManagement.API.DTOs.Ai;
using DeathManagement.API.Services;

namespace DeathManagement.Tests;

public class AiResultTextHelperTests
{
    [Fact]
    public void ParseLinkedRecord_ParsesBodyAndIncidentCorrectly()
    {
        var b = AiResultTextHelper.ParseLinkedRecord("Body#42");
        Assert.Equal(42, b.BodyId);
        Assert.Null(b.IncidentId);
        Assert.True(b.HasAttachment);
        Assert.Equal("Hồ sơ thi thể #42", AiResultTextHelper.FormatLinkedRecordLabel("Body#42"));

        var inc = AiResultTextHelper.ParseLinkedRecord("TinBao#7");
        Assert.Null(inc.BodyId);
        Assert.Equal(7, inc.IncidentId);
        Assert.True(inc.HasAttachment);
        Assert.Equal("Tin báo #7", AiResultTextHelper.FormatLinkedRecordLabel("TinBao#7"));

        var img = AiResultTextHelper.ParseLinkedRecord("IMG#12");
        Assert.False(img.HasAttachment);
        Assert.Equal("Chưa gắn hồ sơ (chỉ phân tích tham khảo)", AiResultTextHelper.FormatLinkedRecordLabel(null));
    }

    [Fact]
    public void SplitOcrPlatesAndDocs_HandlesSingleAndTwoLineMotorbikePlates()
    {
        var items = new List<AiOcrItem>
        {
            new() { Text = "50-CA", Kind = "other" },
            new() { Text = "5874", Kind = "other" },
            new() { Text = "29A-123.45", Kind = "license_plate" },
            new() { Text = "CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM", Kind = "other" },
            new() { Text = "Số / No: 001098012345", Kind = "other" },
        };

        var split = AiResultTextHelper.SplitOcrPlatesAndDocs(items);
        Assert.Equal(new[] { "50-CA 5874", "29A-123.45" }, split.Plates);
        Assert.Equal(2, split.OtherItems.Count);
    }

    [Fact]
    public void FormatDocumentOcrSummary_ExtractsCccdFieldsAndStripsBoilerplate()
    {
        var items = new List<AiOcrItem>
        {
            new() { Text = "CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM", Bbox = new[] { 10, 10, 400, 20 } },
            new() { Text = "CĂN CƯỚC CÔNG DÂN", Bbox = new[] { 10, 35, 300, 20 } },
            new() { Text = "Số / No: 001098012345", Bbox = new[] { 10, 70, 260, 20 } },
            new() { Text = "Họ và tên / Full name:", Bbox = new[] { 10, 100, 200, 18 } },
            new() { Text = "NGUYỄN VĂN AN", Bbox = new[] { 12, 122, 220, 22 } },
            new() { Text = "Ngày sinh / Date of birth: 15/08/1998", Bbox = new[] { 10, 155, 280, 18 } },
            new() { Text = "Giới tính / Sex: Nam", Bbox = new[] { 10, 180, 180, 18 } },
        };

        var summary = AiResultTextHelper.FormatDocumentOcrSummary(items);
        Assert.Contains("Số CCCD/CMND: 001098012345", summary);
        Assert.Contains("Họ tên: NGUYỄN VĂN AN", summary);
        Assert.Contains("Ngày sinh: 15/08/1998", summary);
        Assert.Contains("Giới tính: Nam", summary);
        Assert.DoesNotContain("CỘNG HÒA", summary);
    }

    [Fact]
    public void BuildReviewGroups_ReturnsOnlyNonEmptyGroupsMaxThree()
    {
        var dto = new AiResultDto
        {
            Ocr = new() { new AiOcrItem { Text = "29A-12345" }, new AiOcrItem { Text = "Xuân La" } },
            Objects = new(),
            Locations = new() { new AiLocationItem { Rank = 1, Name = "Đường Xuân La" } }
        };

        var groups = AiResultTextHelper.BuildReviewGroups(dto);
        Assert.Equal(2, groups.Count);
        Assert.Equal("group-ocr", groups[0].Id);
        Assert.Equal("group-locations", groups[1].Id);
    }
}
