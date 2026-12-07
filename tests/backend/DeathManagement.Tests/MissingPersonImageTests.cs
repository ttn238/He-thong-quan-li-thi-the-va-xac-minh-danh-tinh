using System.Security.Claims;
using DeathManagement.API.Controllers;
using DeathManagement.API.DTOs.Image;
using DeathManagement.API.DTOs.MissingPerson;
using DeathManagement.API.Helpers;
using DeathManagement.API.Security;
using DeathManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace DeathManagement.Tests;

[Collection("Body access")]
public class MissingPersonImageTests
{
    private sealed class FakeMissingPersonService : IMissingPersonService
    {
        public Dictionary<long, MissingPersonDetailDto> Profiles { get; } = new()
        {
            [1] = new MissingPersonDetailDto
            {
                MaHoSoMatTich = 1,
                HoTen = "Nguyễn Văn An",
                CoQuyenXemHinhAnh = true,
                HinhAnh =
                [
                    new MissingPersonImageDto
                    {
                        MaHinhAnh = 10,
                        TenGoc = "chan-dung.png",
                        LoaiHinhAnh = ImageHelper.TypeMissingPortrait,
                        DuongDan = "/storage/missing/10.png"
                    }
                ]
            }
        };

        public Task<List<MissingPersonDto>> GetAllAsync() => throw new NotSupportedException();
        public Task<(List<MissingPersonDto> Items, int Total)> GetPagedListAsync(string? keyword = null, string? status = null, int page = 1, int pageSize = 20) => throw new NotSupportedException();
        public Task<(List<MissingPersonDto> Items, int Total)> FilterAsync(MissingPersonFilterRequest request) => throw new NotSupportedException();
        public Task<MissingPersonDto> CreateAsync(CreateMissingPersonRequest request) => throw new NotSupportedException();
        public Task<MissingPersonDto> UpdateAsync(long id, UpdateMissingPersonRequest request) => throw new NotSupportedException();
        public Task<MissingPersonDto> UpdateCharacteristicsAsync(long id, UpdateMissingPersonCharacteristicsRequest request) => throw new NotSupportedException();
        public Task<MissingPersonDto> ChangeStatusAsync(long id, string newStatus, string? reason = null) => throw new NotSupportedException();

        public Task<MissingPersonDetailDto?> GetByIdAsync(long id) =>
            Task.FromResult(Profiles.GetValueOrDefault(id));

        public Task<MissingPersonDto?> GetSummaryByIdAsync(long id) => throw new NotSupportedException();
    }

    private sealed class FakeImageService : IImageService
    {
        public List<UploadImageRequest> UploadRequests { get; } = [];
        public List<long> DeletedIds { get; } = [];
        public byte[] SampleBytes { get; } = [0x89, 0x50, 0x4E, 0x47];

        public Task<List<ImageDto>> LayDanhSachHinhAnhAsync(ImageFilterRequest filter, bool coQuyenXemNhayCam) =>
            throw new NotSupportedException();

        public Task<ImageDto> TaiLenHinhAnhAsync(UploadImageRequest req, IProgress<int>? progress = null) =>
            throw new NotSupportedException();

        public Task<ImageDto> TaiLenHinhAnhTuStreamAsync(
            Stream nguon,
            string tenFileTaiLen,
            UploadImageRequest req,
            IProgress<int>? progress = null)
        {
            UploadRequests.Add(req);
            return Task.FromResult(new ImageDto(
                MaHinhAnh: 25,
                TenFile: "stored.jpg",
                TenGoc: tenFileTaiLen,
                DuongDan: "/storage/missing/stored.jpg",
                LoaiHinhAnh: req.LoaiHinhAnh,
                DinhDang: "image/jpeg",
                KichThuoc: nguon.Length,
                ChieuRong: 400,
                ChieuCao: 400,
                HashMD5: "abc",
                LaNhayCam: false,
                MoTa: req.MoTa,
                MaHoSoThiThe: null,
                MaHoSoMatTich: req.MaHoSoMatTich,
                MaTinBao: null,
                MaXacMinh: null,
                MaTaiKhoanTaiLen: req.MaTaiKhoanTaiLen,
                NguoiTaiLen: "Cán bộ",
                ThoiGianTaiLen: DateTime.Now,
                TrangThai: "HoatDong"));
        }

        public Task<bool> XoaHinhAnhAsync(long maHinhAnh, long maTaiKhoan)
        {
            DeletedIds.Add(maHinhAnh);
            return Task.FromResult(true);
        }

        public string LayDuongDanVatLy(string duongDanLuuTru) => duongDanLuuTru;

        public Task<byte[]?> DocDuLieuHinhAnhAsync(long maHinhAnh, bool coQuyenXemNhayCam) =>
            Task.FromResult<byte[]?>(maHinhAnh == 10 ? SampleBytes : null);

        public Task<(byte[] DuLieu, string DinhDang)?> DocAnhCuaHoSoThiTheAsync(long maHoSoThiThe, long maHinhAnh) =>
            throw new NotSupportedException();
    }

    private static IFormFile CreateFormFile(string fileName, long length)
    {
        var stream = new MemoryStream(new byte[Math.Min(length, 16)]);
        return new FormFile(stream, 0, length, "file", fileName);
    }

    private static void SetUser(long userId)
    {
        AccessControl.PrincipalProvider = () => new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim("sub", userId.ToString()),
            new Claim("role", AuthorizationPolicies.RoleOfficer)
        ], "test"));
    }

    [Fact]
    public async Task UploadImage_ValidPortrait_ReturnsCreatedAndStoresMissingPersonId()
    {
        var previous = AccessControl.PrincipalProvider;
        SetUser(7);
        try
        {
            var imageService = new FakeImageService();
            var controller = new MissingPersonController(new FakeMissingPersonService(), imageService);

            var result = await controller.UploadImage(1, CreateFormFile("anh.jpg", 1024), null, "Ảnh mới nhất");

            var created = Assert.IsType<CreatedAtActionResult>(result);
            var dto = Assert.IsType<ImageDto>(created.Value);
            Assert.Equal(1L, dto.MaHoSoMatTich);
            Assert.Equal(ImageHelper.TypeMissingPortrait, dto.LoaiHinhAnh);
            Assert.Equal("Ảnh mới nhất", dto.MoTa);
            Assert.Single(imageService.UploadRequests);
            Assert.Equal(7L, imageService.UploadRequests[0].MaTaiKhoanTaiLen);
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task UploadImage_InvalidTypeOrEmptyFile_ReturnsBadRequest()
    {
        var previous = AccessControl.PrincipalProvider;
        SetUser(7);
        try
        {
            var controller = new MissingPersonController(new FakeMissingPersonService(), new FakeImageService());

            var emptyResult = await controller.UploadImage(1, null, null, null);
            Assert.IsType<BadRequestObjectResult>(emptyResult);

            var invalidTypeResult = await controller.UploadImage(1, CreateFormFile("anh.jpg", 512), "LoaiKhongHopLe", null);
            Assert.IsType<BadRequestObjectResult>(invalidTypeResult);
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }

    [Fact]
    public async Task UploadImage_FileTooLarge_Returns413()
    {
        var controller = new MissingPersonController(new FakeMissingPersonService(), new FakeImageService());

        var result = await controller.UploadImage(
            1,
            CreateFormFile("huge.jpg", FileHelper.MaxFileSizeInBytes + 1),
            ImageHelper.TypeMissingFeatures,
            null);

        var obj = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status413PayloadTooLarge, obj.StatusCode);
    }

    [Fact]
    public async Task UploadImage_MissingProfile_ReturnsNotFound()
    {
        var controller = new MissingPersonController(new FakeMissingPersonService(), new FakeImageService());

        var result = await controller.UploadImage(999, CreateFormFile("anh.jpg", 512), null, null);
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetImage_And_DeleteImage_EnforceProfileOwnership()
    {
        var previous = AccessControl.PrincipalProvider;
        SetUser(7);
        try
        {
            var imageService = new FakeImageService();
            var controller = new MissingPersonController(new FakeMissingPersonService(), imageService);

            var getOk = await controller.GetImage(1, 10);
            var fileResult = Assert.IsType<FileContentResult>(getOk);
            Assert.Equal("image/png", fileResult.ContentType);

            var getWrongId = await controller.GetImage(1, 999);
            Assert.IsType<NotFoundObjectResult>(getWrongId);

            var delOk = await controller.DeleteImage(1, 10);
            Assert.IsType<OkObjectResult>(delOk);
            Assert.Contains(10L, imageService.DeletedIds);
        }
        finally
        {
            AccessControl.PrincipalProvider = previous;
        }
    }
}
