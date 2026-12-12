namespace DeathManagement.API.DTOs.Verification;

/// <summary>
/// Bước 1: Tạo phiên xác minh từ một cặp đối sánh qua sp_TaoXacMinh (Task 9.9).
/// </summary>
public sealed class CreateVerificationRequest
{
    public long MaDoiSanh { get; set; }
    public string? PhuongPhap { get; set; } = "Đối chiếu hồ sơ và hình ảnh";
}

/// <summary>
/// Bước 2: Cán bộ thực hiện ra kết luận Khop hoặc KhongKhop qua sp_KetLuanXacMinh (Task 9.9).
/// </summary>
public sealed class ConcludeVerificationRequest
{
    public string? PhuongPhap { get; set; }
    public string KetLuan { get; set; } = string.Empty;
    public string? NhanXet { get; set; }
    public decimal? MucDoChacChan { get; set; }
    public string? BangChung { get; set; }
}

/// <summary>
/// Bước 3: Cấp chỉ huy có thẩm quyền duyệt hoặc từ chối kết luận qua sp_DuyetKetLuan (Task 9.9).
/// </summary>
public sealed class ApproveVerificationRequest
{
    public string QuyetDinh { get; set; } = string.Empty;
    public string? YKien { get; set; }
}
