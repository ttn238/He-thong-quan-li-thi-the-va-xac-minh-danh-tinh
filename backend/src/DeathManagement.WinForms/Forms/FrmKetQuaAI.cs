using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text.Json.Nodes;
using DeathManagement.API.DTOs.Ai;
using DeathManagement.API.DTOs.Body;
using DeathManagement.API.DTOs.Image;
using DeathManagement.API.DTOs.TinBao;
using DeathManagement.API.Repositories;
using DeathManagement.API.Security;
using DeathManagement.API.Services;
using Microsoft.EntityFrameworkCore;
using static DeathManagement.API.Security.AuthorizationPolicies;

namespace DeathManagement.API.Forms;

/// <summary>
/// Màn "Phân tích AI & Đối chiếu" — đồng bộ luồng 3 bước chuẩn từ Web, giữ nguyên phong cách Bureau Daylight (UITheme):
/// - Bước 1: Kiểm tra hình ảnh đối chiếu (ghim khung BBox + phóng to Lightbox) & kết quả nhận diện AI
/// - Bước 2: Hiệu chỉnh (tách biển số / CCCD) & gắn/áp dụng trực tiếp vào Hồ sơ thi thể hoặc Tin báo
/// - Bước 3: Thẩm định của cán bộ (khóa khi chưa gắn hồ sơ, gom tối đa 3 nhóm đối chiếu)
/// - Mục thu gọn: Thông tin kỹ thuật & nhật ký yêu cầu AI (ẩn mặc định)
/// </summary>
public partial class FrmKetQuaAI : Form
{
    // ===== Bảng màu đồng bộ UITheme (Bureau Daylight) =====
    static readonly Color CSurface = UITheme.Bg;
    static readonly Color CHead = UITheme.Soft;
    static readonly Color CChip = UITheme.Soft;
    static readonly Color CNavy = UITheme.Navy;
    static readonly Color COk = ColorTranslator.FromHtml("#d1fae5");
    static readonly Color COkText = ColorTranslator.FromHtml("#065f46");
    static readonly Color CErr = UITheme.Red;
    static readonly Color CErrBg = ColorTranslator.FromHtml("#fee2e2");
    static readonly Color CErrText = ColorTranslator.FromHtml("#991b1b");
    static readonly Color CText = UITheme.DarkText;
    static readonly Color CSub = UITheme.Muted;
    static readonly Color CLine = UITheme.Line;
    static readonly Color CWarnBg = ColorTranslator.FromHtml("#fef3c7");
    static readonly Color CWarnText = ColorTranslator.FromHtml("#92400e");
    static readonly Color CActiveBg = ColorTranslator.FromHtml("#eef6f1");
    static readonly Color CSlate = UITheme.Muted;

    // Màu khung nhận diện trên ảnh
    static readonly Color COcr = ColorTranslator.FromHtml("#fbbf24");
    static readonly Color CPlate = ColorTranslator.FromHtml("#34d399");
    static readonly Color CVeh = ColorTranslator.FromHtml("#fb923c");
    static readonly Color CItem = ColorTranslator.FromHtml("#a5b4fc");

    static readonly Font F8 = UITheme.FontRegular(8.5f), F9 = UITheme.FontRegular(9f);
    static readonly Font B8 = UITheme.FontBold(8f), B9 = UITheme.FontBold(9f), B10 = UITheme.FontBold(10f), B12 = UITheme.FontBold(12f);
    static readonly Font Mono = UITheme.FontMono(8.5f);
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    const double LowConf = 0.8;
    const int IncidentNoteLimit = 1000;

    // ===== Trạng thái chính =====
    private AiResultDto? _data;
    private AiServiceException? _ex;
    private bool _busy, _hienBox = true;
    private string? _filePath, _idCanMo, _linkedRecordId;
    private readonly string? _initialLinkedRecordId;
    private long? _attachedBodyId;
    private int? _attachedIncidentId;
    private Bitmap? _anh;
    private AiLocationItem? _diaDiemChon;
    private CancellationTokenSource? _cts;
    private int _anim;
    private bool _laying;
    private Row? _barRow, _anhRow, _step1HeadRow;
    private string? _pinnedBoxKey;
    private bool _moThongTinKyThuat;
    private string? _copiedFeedbackKey;
    private DateTime _copiedFeedbackUntil;

    // ===== Trạng thái Bước 2 (giữ nguyên khi re-render cùng RequestId) =====
    private string? _step2InitRequestId;
    private string _step2DiaDiem = string.Empty;
    private string _step2BienSo = string.Empty;
    private string _step2OcrText = string.Empty;
    private string _step2VatThe = string.Empty;
    private bool _step2KeepExistingLocation;
    private string? _existingBodyLocation;
    private long? _loadedExistingBodyId;
    private bool _loadingExistingLocation;
    private bool _confirmTruncateIncident;
    private bool _changingRecord;
    private string? _step2MsgText;
    private bool _step2MsgOk = true;
    private List<LinkableRecordOption>? _linkableOptions;
    private bool _loadingLinkables;
    private string? _linkableLoadError;

    // ===== Tham chiếu control động =====
    private readonly List<Control> _dyn = new();
    private readonly List<Card> _topFull = new(), _left = new(), _right = new(), _bottomFull = new();
    private Card? _cardStep2, _cardStep3, _cardMeta;
    private Panel? _step2Host;
    private ComboBox? _cboStep2Rec;
    private Action<string>? _populateStep2Combo;
    private string _step2SearchText = string.Empty;
    private TextBox? _txtStep2DiaDiem, _txtStep2BienSo, _txtStep2Ocr, _txtStep2VatThe;
    private CheckBox? _chkKeepLoc;
    private Label? _lblExistingLoc, _lblStep2Msg, _lblStep2PickHint, _lblStep3Status;
    private Action? _relayoutStep2;
    private Button? _btnStep2Apply;
    private CheckedListBox? _clb;
    private RadioButton[] _rdoKl = Array.Empty<RadioButton>();
    private TextBox? _txtGhiChu;
    private Button? _btnLuu;

    // ===== Sự kiện công khai (giữ nguyên tương thích các Form gọi) =====
    /// <summary>Phát ra khi cán bộ chọn một địa điểm gợi ý (để form khác đăng ký nhận).</summary>
    public event Action<AiLocationItem>? LocationApplied;

    /// <summary>Dữ liệu tổng hợp (đã cho phép cán bộ chỉnh sửa) khi bấm "Áp dụng vào hồ sơ".</summary>
    public sealed record AiProfileApplyPayload(string DiaDiem, string BienSo, string OcrText, string VatThe)
    {
        public string BuildSummary()
        {
            var lines = new List<string>();
            if (!string.IsNullOrWhiteSpace(DiaDiem)) lines.Add($"Địa điểm AI: {DiaDiem.Trim()}");
            if (!string.IsNullOrWhiteSpace(BienSo)) lines.Add($"Biển số xe: {BienSo.Trim()}");
            if (!string.IsNullOrWhiteSpace(OcrText)) lines.Add($"Thông tin OCR/Giấy tờ: {OcrText.Trim()}");
            if (!string.IsNullOrWhiteSpace(VatThe)) lines.Add($"Vật thể nhận diện: {VatThe.Trim()}");
            return string.Join(Environment.NewLine, lines);
        }
    }

    /// <summary>Phát ra khi cán bộ chỉnh sửa xong dữ liệu AI và bấm "Áp dụng vào hồ sơ".</summary>
    public event Action<AiProfileApplyPayload>? ProfileApplied;

    // ===== Điều khiển cố định =====
    private sealed class NoJumpScrollPanel : Panel
    {
        internal bool AllowAutoScrollOnFocus;
        protected override Point ScrollToControl(Control activeControl)
            => AllowAutoScrollOnFocus ? base.ScrollToControl(activeControl) : DisplayRectangle.Location;
    }

    private sealed class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
    }

    private sealed class NoWheelComboBox : ComboBox
    {
        private const int WmMouseWheel = 0x020A;
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WmMouseWheel && !DroppedDown)
            {
                m.Result = IntPtr.Zero;
                return;
            }
            base.WndProc(ref m);
        }
    }

    private readonly NoJumpScrollPanel pnlBody = new() { Dock = DockStyle.Fill, AutoScroll = true, BackColor = CSurface };
    private readonly Label lblNguon = new() { AutoSize = true, UseMnemonic = false, Font = F8, ForeColor = CSub, Margin = new Padding(14, 9, 0, 0) };
    private readonly FlowLayoutPanel pnlSwitch = new() { BackColor = UITheme.PaperCard, Height = 46, Padding = new Padding(10, 7, 10, 7), WrapContents = true };
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 80 };
    private readonly WheelScrollFilter _wheelFilter;
    private Row _banner = null!;

    private sealed class WheelScrollFilter : IMessageFilter
    {
        private const int WmMouseWheel = 0x020A;
        private readonly FrmKetQuaAI _owner;

        public WheelScrollFilter(FrmKetQuaAI owner) => _owner = owner;

        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg != WmMouseWheel || _owner.IsDisposed || ActiveForm != _owner)
                return false;

            var pnl = _owner.pnlBody;
            if (!pnl.Visible || !pnl.IsHandleCreated || !pnl.VerticalScroll.Visible)
                return false;

            var pnlClient = pnl.PointToClient(Cursor.Position);
            if (!pnl.ClientRectangle.Contains(pnlClient))
                return false;

            var target = Control.FromHandle(m.HWnd);
            if (target is ComboBox { DroppedDown: true })
                return false;
            if (target is CheckedListBox or ListView)
                return false;
            if (target is TextBox { Multiline: true, Focused: true })
                return false;

            int delta = (short)((long)m.WParam >> 16);
            if (delta == 0) return false;

            int lines = Math.Max(1, SystemInformation.MouseWheelScrollLines);
            int step = (int)Math.Round(delta / 120.0 * lines * 24);
            int curY = -pnl.AutoScrollPosition.Y;
            int maxY = Math.Max(0, pnl.VerticalScroll.Maximum - pnl.ClientSize.Height + 1);
            int nextY = Math.Clamp(curY - step, 0, maxY);
            if (nextY != curY)
                pnl.AutoScrollPosition = new Point(-pnl.AutoScrollPosition.X, nextY);
            return true;
        }
    }

    private sealed record LinkableRecordOption(string Value, string Label, string Group);

    private bool HasParentProfileSubscriber => ProfileApplied != null || LocationApplied != null;
    private bool HasAttachedProfile =>
        (_attachedBodyId is > 0) || (_attachedIncidentId is > 0) || HasParentProfileSubscriber;

    private string? EffectiveLinkedRaw =>
        _attachedBodyId is > 0 ? $"Body#{_attachedBodyId.Value}"
        : _attachedIncidentId is > 0 ? $"TinBao#{_attachedIncidentId.Value}"
        : !string.IsNullOrWhiteSpace(_linkedRecordId) ? _linkedRecordId
        : null;

    public FrmKetQuaAI()
    {
        InitializeComponent();
        FormUi.Configure(this);
        btnApDungHoSo.AccessibleDescription = "Cần kết quả phân tích hoàn tất và hồ sơ liên kết.";

        _wheelFilter = new WheelScrollFilter(this);
        BuildUI();

        Load += (s, e) =>
        {
            if (!AccessControl.Can(ResourceAiResult, ActionView)) { BeginInvoke(new Action(Close)); return; }
            Application.AddMessageFilter(_wheelFilter);
            SyncAttachedFromRaw(_linkedRecordId);
            Chay(KiemTraKetNoiAsync);
            if (_idCanMo != null) Chay(() => MoTheoMaAsync(_idCanMo));
            else if (!string.IsNullOrWhiteSpace(_filePath) && File.Exists(_filePath)) Chay(() => PhanTichAsync(_filePath));
            else Render();
        };
    }

    /// <summary>Mở thẳng một kết quả đã có trên ai-service theo mã yêu cầu (AI-REQ-...).</summary>
    public FrmKetQuaAI(string requestId) : this() { _idCanMo = requestId; }

    /// <summary>Mở và phân tích một tệp ảnh vật lý từ ổ đĩa.</summary>
    public FrmKetQuaAI(string? filePath, string? linkedRecordId = null) : this()
    {
        _filePath = filePath;
        _linkedRecordId = linkedRecordId;
        _initialLinkedRecordId = linkedRecordId;
        SyncAttachedFromRaw(linkedRecordId);
        _idCanMo = null;
    }

    private void ResetSessionAttachmentToInitial()
    {
        _attachedBodyId = null;
        _attachedIncidentId = null;
        _linkedRecordId = _initialLinkedRecordId;
        _loadedExistingBodyId = null;
        _existingBodyLocation = null;
        _step2KeepExistingLocation = false;
        _changingRecord = false;
        if (!string.IsNullOrWhiteSpace(_initialLinkedRecordId))
            SyncAttachedFromRaw(_initialLinkedRecordId);
    }

    private void SyncAttachedFromRaw(string? raw)
    {
        var parsed = AiResultTextHelper.ParseLinkedRecord(raw);
        if (parsed.BodyId is > 0)
        {
            if (_attachedBodyId != parsed.BodyId)
            {
                _loadedExistingBodyId = null;
                _existingBodyLocation = null;
            }
            _attachedBodyId = parsed.BodyId;
            _attachedIncidentId = null;
            _linkedRecordId = parsed.RawCode;
        }
        else if (parsed.IncidentId is > 0)
        {
            _attachedBodyId = null;
            _attachedIncidentId = parsed.IncidentId;
            _linkedRecordId = parsed.RawCode;
            _loadedExistingBodyId = null;
            _existingBodyLocation = null;
        }
    }

    // =====================================================================
    //  XÂY GIAO DIỆN KHUNG
    // =====================================================================
    private static Button NutHead(string text, int w, bool primary)
    {
        var b = new Button
        {
            Text = text,
            Size = new Size(w, 34),
            Margin = new Padding(8, 0, 0, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = primary ? UITheme.Blue : Color.White,
            ForeColor = primary ? Color.White : CNavy,
            Font = UITheme.FontBold(8.5f),
            Cursor = Cursors.Hand
        };
        b.FlatAppearance.BorderColor = primary ? UITheme.Blue : CLine;
        return b;
    }

    private void BuildUI()
    {
        btnLichSuAi.Click += (_, _) => Chay(MoHopThoaiLichSuAiAsync);
        pnlHead.Paint += (s, e) => { using var p = new Pen(CLine); e.Graphics.DrawLine(p, 0, pnlHead.Height - 1, pnlHead.Width, pnlHead.Height - 1); };

        btnDong.Click += (s, e) => Close();
        btnLamMoi.Click += (s, e) => Chay(LamMoiAsync);
        btnApDungHoSo.Click += (s, e) => ScrollToStep2();
        lblKetNoi.Click += (s, e) => Chay(KiemTraKetNoiAsync);

        // Banner khuyến cáo pháp lý + hướng dẫn 3 bước
        _banner = new Row(82, (row, g, r) =>
        {
            using (var b = new SolidBrush(CNavy)) g.FillRectangle(b, r);
            const string chip = "ĐIỀU 88 BỘ LUẬT TỐ TỤNG HÌNH SỰ";
            int cw = MeasureChip(g, chip);
            Chip(g, chip, r.Width - cw - 14, 10, CChip, CNavy);
            Txt(g, "⚖  LƯU Ý NGHIỆP VỤ & QUY TRÌNH 3 BƯỚC BẮT BUỘC", B10, Color.White, new Rectangle(14, 10, r.Width - cw - 40, 20), single: true);
            Txt(g, "Kết quả AI chỉ mang tính gợi ý tham khảo kỹ thuật, hoàn toàn không thay thế kết luận giám định chính thức. " +
                   "Cán bộ thực hiện lần lượt: Bước 1 (Kiểm tra ảnh & kết quả AI) → Bước 2 (Hiệu chỉnh & gắn/áp dụng hồ sơ) → Bước 3 (Thẩm định lưu vết).",
                F9, Color.FromArgb(228, 223, 212), new Rectangle(14, 34, r.Width - 28, 42));
        })
        { BackColor = CNavy };

        // Thanh thao tác chính
        var btnThat = new Button
        {
            Text = "Chọn ảnh từ máy tính",
            Size = new Size(185, 30),
            Margin = new Padding(0, 0, 8, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = UITheme.Blue,
            ForeColor = Color.White,
            Font = UITheme.FontBold(8.5f),
            Cursor = Cursors.Hand
        };
        btnThat.FlatAppearance.BorderSize = 0;
        btnThat.Click += (s, e) => ChonAnh();

        var btnKhoAnh = new Button
        {
            Text = "Chọn từ Kho hình ảnh",
            Size = new Size(185, 30),
            Margin = new Padding(0, 0, 8, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = UITheme.Navy,
            ForeColor = Color.White,
            Font = UITheme.FontBold(8.5f),
            Cursor = Cursors.Hand
        };
        btnKhoAnh.FlatAppearance.BorderSize = 0;
        btnKhoAnh.Click += (s, e) => Chay(ChonAnhTuKhoAsync);

        var btnLichSu = new Button
        {
            Text = "Phân tích ảnh khác",
            Size = new Size(155, 30),
            Margin = new Padding(0, 0, 12, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = UITheme.Navy,
            Font = UITheme.FontBold(8.5f),
            Cursor = Cursors.Hand
        };
        btnLichSu.FlatAppearance.BorderColor = CLine;
        btnLichSu.Click += (s, e) =>
        {
            _cts?.Cancel();
            _busy = false;
            _ex = null;
            _data = null;
            _pinnedBoxKey = null;
            _step2InitRequestId = null;
            _step2MsgText = null;
            ResetSessionAttachmentToInitial();
            Render();
        };

        pnlSwitch.Controls.AddRange(new Control[] { btnThat, btnKhoAnh, btnLichSu, lblNguon });

        pnlBody.AllowDrop = true;
        pnlBody.DragEnter += (_, e) => e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true
            ? DragDropEffects.Copy : DragDropEffects.None;
        pnlBody.DragDrop += (_, e) =>
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
            {
                ResetSessionAttachmentToInitial();
                Chay(() => PhanTichAsync(files[0]));
            }
        };

        pnlBody.Controls.Add(_banner);
        pnlBody.Controls.Add(pnlSwitch);
        pnlBody.ClientSizeChanged += (s, e) => LayoutPage();

        _timer.Tick += (s, e) => { _anim += 12; _barRow?.Invalidate(); };

        Controls.Add(pnlBody);
        pnlBody.BringToFront();
    }

    private void ScrollToStep2()
    {
        if (_cardStep2 != null && !_cardStep2.IsDisposed)
        {
            pnlBody.AllowAutoScrollOnFocus = true;
            try { pnlBody.ScrollControlIntoView(_cardStep2); }
            finally { pnlBody.AllowAutoScrollOnFocus = false; }
            _txtStep2DiaDiem?.Focus();
        }
    }

    // =====================================================================
    //  CÁC LỚP VẼ: Row (một dòng tự vẽ) và Card (thẻ có tiêu đề)
    // =====================================================================
    private sealed class Row : Control
    {
        public readonly List<(Rectangle R, Action A)> Hits = new();
        public Func<int, int>? HeightFor;
        private readonly Action<Row, Graphics, Rectangle> _draw;

        public Row(int height, Action<Row, Graphics, Rectangle> draw)
        {
            _draw = draw;
            Height = height;
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Hits.Clear();
            e.Graphics.Clear(BackColor);
            _draw(this, e.Graphics, ClientRectangle);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            Cursor = Hits.Any(h => h.R.Contains(e.Location)) ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            // Ưu tiên hit vùng sau cùng (nút bấm vẽ đè lên nền dòng)
            for (int i = Hits.Count - 1; i >= 0; i--)
            {
                if (Hits[i].R.Contains(e.Location))
                {
                    BeginInvoke(Hits[i].A);
                    break;
                }
            }
        }

        /// <summary>Vẽ nút bấm và đăng ký vùng click.</summary>
        public void Btn(Graphics g, Rectangle r, string text, bool primary, Action act, bool enabled = true)
        {
            using (var back = new SolidBrush(!enabled ? CHead : primary ? CNavy : Color.White)) g.FillRectangle(back, r);
            using (var pen = new Pen(primary && enabled ? CNavy : CLine)) g.DrawRectangle(pen, r.X, r.Y, r.Width - 1, r.Height - 1);
            TextRenderer.DrawText(g, text, B8, r, !enabled ? CSub : primary ? Color.White : CNavy,
                TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            if (enabled) Hits.Add((r, act));
        }
    }

    private sealed class Card : Panel
    {
        public const int HeadH = 36;
        private readonly List<Control> _rows = new();
        private Rectangle _act;
        public string Title;
        public string? StepBadge;
        public Color StepBadgeBack = UITheme.Navy, StepBadgeFore = Color.White;
        public string? RightChip;
        public Color RightBack = CChip, RightFore = CNavy, Border = CLine, HeadBack = CHead;
        public string? ActionText;
        public Action? OnAction;
        public bool Collapsed;
        public bool HeaderClickable;

        public Card(string title)
        {
            Title = title;
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        public void AddRow(Control c) { _rows.Add(c); Controls.Add(c); }

        /// <summary>Xếp các dòng theo bề rộng được cấp, trả về chiều cao thẻ.</summary>
        public int Arrange(int width)
        {
            int y = HeadH;
            foreach (var c in _rows)
            {
                c.Visible = !Collapsed;
                if (Collapsed) continue;
                if (c is Row r && r.HeightFor != null) r.Height = r.HeightFor(width - 2);
                c.SetBounds(1, y, width - 2, c.Height);
                y += c.Height;
            }
            return Collapsed ? HeadH + 1 : y + 1;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            using (var b = new SolidBrush(HeadBack)) g.FillRectangle(b, 0, 0, Width, HeadH);
            using (var p = new Pen(Border))
            {
                g.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
                if (!Collapsed) g.DrawLine(p, 0, HeadH - 1, Width, HeadH - 1);
            }
            int right = Width - 10;
            _act = Rectangle.Empty;
            if (!string.IsNullOrEmpty(ActionText))
            {
                int w = TextRenderer.MeasureText(g, ActionText, B8, new Size(600, 20), TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix).Width + 8;
                _act = new Rectangle(right - w, 9, w, 18);
                TextRenderer.DrawText(g, ActionText, B8, _act, UITheme.Blue, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter);
                right = _act.X - 10;
            }
            if (!string.IsNullOrEmpty(RightChip))
            {
                int w = MeasureChip(g, RightChip);
                Chip(g, RightChip, right - w, 9, RightBack, RightFore);
                right -= w + 10;
            }
            int left = 10;
            if (!string.IsNullOrEmpty(StepBadge))
            {
                int sw = Chip(g, StepBadge, left, 9, StepBadgeBack, StepBadgeFore);
                left += sw + 8;
            }
            TextRenderer.DrawText(g, Title, B9, new Rectangle(left, 0, Math.Max(40, right - left), HeadH), CText,
                TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool hit = OnAction != null && (_act.Contains(e.Location) || (HeaderClickable && e.Y <= HeadH));
            Cursor = hit ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (OnAction != null && (_act.Contains(e.Location) || (HeaderClickable && e.Y <= HeadH)))
            {
                var act = OnAction;
                BeginInvoke(act);
            }
        }
    }

    // ===== Hàm vẽ / định dạng dùng chung =====
    static void Txt(Graphics g, string s, Font f, Color c, Rectangle r, TextFormatFlags al = TextFormatFlags.Left, bool single = false)
    {
        var fl = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis | al;
        fl |= single ? TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter : TextFormatFlags.WordBreak | TextFormatFlags.Top;
        TextRenderer.DrawText(g, s, f, r, c, fl);
    }

    static int MeasureChip(Graphics g, string s, Font? f = null)
        => TextRenderer.MeasureText(g, s, f ?? B8, new Size(1200, 24), TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix).Width + 12;

    static int Chip(Graphics g, string s, int x, int y, Color back, Color fore, Font? f = null)
    {
        int w = MeasureChip(g, s, f);
        var r = new Rectangle(x, y, w, 18);
        using (var b = new SolidBrush(back)) g.FillRectangle(b, r);
        TextRenderer.DrawText(g, s, f ?? B8, r, fore, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        return w;
    }

    static string Pct(double c) => (c * 100).ToString("0.0", Inv) + "%";
    static string Dash(string? s) => string.IsNullOrWhiteSpace(s) ? "Chưa có dữ liệu" : s;
    static string Bbox(int[]? b) => b is { Length: 4 } ? "[" + string.Join(", ", b) + "]" : "Không có tọa độ";
    static string Dt(string? iso) => DateTimeOffset.TryParse(iso, out var d) ? d.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss") : "Chưa có dữ liệu";
    static string Toa(double la, double ln) => la.ToString("0.000000", Inv) + ", " + ln.ToString("0.000000", Inv);

    private void CopyWithFeedback(string key, string s)
    {
        try { Clipboard.SetText(s); } catch { }
        _copiedFeedbackKey = key;
        _copiedFeedbackUntil = DateTime.UtcNow.AddSeconds(2.2);
        pnlBody.Invalidate(true);
    }

    private string CopyLabel(string key, string defaultText) =>
        _copiedFeedbackKey == key && DateTime.UtcNow <= _copiedFeedbackUntil ? "✓ Đã sao chép" : defaultText;

    static void MoBanDo(double la, double ln)
    {
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(
                $"https://www.google.com/maps?q={la.ToString(Inv)},{ln.ToString(Inv)}")
            { UseShellExecute = true });
        }
        catch { }
    }

    static Row Ghi(string text) => new(46, (row, g, r) => Txt(g, text, F9, CSub, new Rectangle(12, 8, r.Width - 24, r.Height - 12)));

    static Row HangNut(params (string Text, bool Primary, Action Act)[] nuts) => new(56, (row, g, r) =>
    {
        var ws = nuts.Select(n => TextRenderer.MeasureText(g, n.Text, B8, new Size(900, 20), TextFormatFlags.NoPadding).Width + 36).ToArray();
        int x = (r.Width - ws.Sum() - 10 * (nuts.Length - 1)) / 2;
        for (int i = 0; i < nuts.Length; i++)
        {
            row.Btn(g, new Rectangle(x, 12, ws[i], 32), nuts[i].Text, nuts[i].Primary, nuts[i].Act);
            x += ws[i] + 10;
        }
    });

    // =====================================================================
    //  BỐ CỤC TRANG (tính tay, cuộn dọc)
    // =====================================================================
    private Card Dat(List<Card>? list, Card c)
    {
        pnlBody.Controls.Add(c);
        _dyn.Add(c);
        list?.Add(c);
        return c;
    }

    private Row DatRow(Row r)
    {
        pnlBody.Controls.Add(r);
        _dyn.Add(r);
        return r;
    }

    private void LayoutPage()
    {
        if (_laying || IsDisposed) return;
        _laying = true;
        pnlBody.SuspendLayout();
        try
        {
            int off = pnlBody.AutoScrollPosition.Y;
            int x = 16, gap = 12;
            int W = Math.Max(640, pnlBody.ClientSize.Width - 2 * x);
            int y = 14 + off;

            void Full(Control c, int h) { c.SetBounds(x, y, W, h); y += h + gap; }

            Full(_banner, _banner.Height);
            Full(pnlSwitch, pnlSwitch.Height);
            foreach (var c in _topFull) Full(c, c.Arrange(W));

            if (_step1HeadRow != null)
                Full(_step1HeadRow, _step1HeadRow.Height);

            if (_left.Count + _right.Count > 0)
            {
                int wl = (int)((W - gap) * 0.43), wr = W - gap - wl;
                int yl = y, yr = y;
                foreach (var c in _left) { int h = c.Arrange(wl); c.SetBounds(x, yl, wl, h); yl += h + gap; }
                foreach (var c in _right) { int h = c.Arrange(wr); c.SetBounds(x + wl + gap, yr, wr, h); yr += h + gap; }
                y = Math.Max(yl, yr);
            }

            foreach (var c in _bottomFull) Full(c, c.Arrange(W));

            pnlBody.AutoScrollMinSize = new Size(0, Math.Max(0, y - off + 16));
        }
        finally
        {
            _laying = false;
            pnlBody.ResumeLayout(true);
        }
    }

    // =====================================================================
    //  VẼ THEO TRẠNG THÁI (LUỒNG 3 BƯỚC ĐỒNG BỘ WEB)
    // =====================================================================
    private void InitStep2FromDataIfNeeded(AiResultDto d)
    {
        if (_step2InitRequestId == d.RequestId) return;
        _step2InitRequestId = d.RequestId;
        _step2MsgText = null;
        _confirmTruncateIncident = false;

        var topLoc = d.Locations.OrderBy(x => x.Rank == 0 ? int.MaxValue : x.Rank).FirstOrDefault();
        _step2DiaDiem = topLoc == null
            ? string.Empty
            : string.Join(", ", new[] { topLoc.Name, topLoc.AdminArea }.Where(s => !string.IsNullOrWhiteSpace(s)));

        var split = AiResultTextHelper.SplitOcrPlatesAndDocs(d.Ocr);
        _step2BienSo = string.Join(", ", split.Plates);
        _step2OcrText = AiResultTextHelper.FormatDocumentOcrSummary(split.OtherItems);
        _step2VatThe = string.Join(", ", d.Objects.Select(o => $"{o.Label} ({Math.Round(o.Confidence * 100)}%)"));
    }

    private void Render(bool resetScroll = true)
    {
        if (IsDisposed) return;
        var savedScroll = pnlBody.AutoScrollPosition;

        pnlBody.SuspendLayout();
        try
        {
            foreach (var c in _dyn) { pnlBody.Controls.Remove(c); c.Dispose(); }
            _dyn.Clear(); _topFull.Clear(); _left.Clear(); _right.Clear(); _bottomFull.Clear();
            _cardStep2 = null; _cardStep3 = null; _cardMeta = null;
            _step2Host = null; _cboStep2Rec = null; _populateStep2Combo = null; _relayoutStep2 = null;
            _barRow = null; _anhRow = null; _step1HeadRow = null;
            _txtStep2DiaDiem = null; _txtStep2BienSo = null; _txtStep2Ocr = null; _txtStep2VatThe = null;
            _chkKeepLoc = null; _lblExistingLoc = null; _lblStep2Msg = null; _lblStep2PickHint = null; _lblStep3Status = null; _btnStep2Apply = null;
            _clb = null; _txtGhiChu = null; _btnLuu = null;
            _timer.Stop();

            if (_data == null && !_busy && _ex == null)
            {
                Dat(_topFull, TheSanSang());
                var linkedTag = AiResultTextHelper.FormatLinkedRecordLabel(EffectiveLinkedRaw);
                lblCrumb.Text = $"Hệ Thống DVI   ›   Phân Tích AI & Đối Chiếu   ›   {linkedTag}   ›   Sẵn sàng";
                lblNguon.Text = "";
                btnApDungHoSo.Enabled = false;
                pnlBody.AutoScrollPosition = new Point(0, 0);
                LayoutPage();
                pnlBody.Invalidate(true);
                return;
            }

            var view = AiViewHelper.Get(_data, _busy, _ex != null);
            var d = _data;
            switch (view)
            {
                case AiViewState.Loading:
                case AiViewState.Processing:
                    Dat(_topFull, TheXuLy(view == AiViewState.Loading ? null : d));
                    break;
                case AiViewState.Retrying:
                    Dat(_topFull, TheThuLai(d!));
                    break;
                case AiViewState.Error:
                    Dat(_topFull, TheLoi());
                    break;
                case AiViewState.Empty:
                    Dat(_topFull, TheRong(d!));
                    Dat(_left, TheAnh(d!));
                    _cardMeta = Dat(_right, TheMetaThuGon(d!, collapsedByDefault: false));
                    break;
                default:   // Success | Partial
                    InitStep2FromDataIfNeeded(d!);
                    if (_attachedBodyId is > 0 && _loadedExistingBodyId != _attachedBodyId && !_loadingExistingLocation)
                        Chay(() => LoadExistingBodyLocationAsync(_attachedBodyId.Value));
                    if ((!HasAttachedProfile || _changingRecord) && _linkableOptions == null && !_loadingLinkables)
                        Chay(LoadLinkableRecordsAsync);

                    Dat(_topFull, TheTomTat(d!));
                    if (view == AiViewState.Partial) Dat(_topFull, TheKhuyet(d!));

                    // BƯỚC 1: Kiểm tra hình ảnh & kết quả nhận diện AI
                    _step1HeadRow = DatRow(TieuDeBuoc1());
                    Dat(_left, TheAnh(d!));
                    Dat(_right, TheOcr(d!));
                    Dat(_right, TheDoiTuong(d!));
                    Dat(_right, TheDiaDiem(d!));

                    // BƯỚC 2: Hiệu chỉnh & áp dụng vào hồ sơ
                    _cardStep2 = Dat(_bottomFull, TheBuoc2ApDung(d!));

                    // BƯỚC 3: Thẩm định của cán bộ (khóa khi chưa gắn hồ sơ)
                    _cardStep3 = Dat(_bottomFull, TheThamDinh(d!));

                    // MỤC THU GỌN: Thông tin kỹ thuật & nhật ký yêu cầu AI (ẩn mặc định)
                    _cardMeta = Dat(_bottomFull, TheMetaThuGon(d!, collapsedByDefault: true));
                    break;
            }

            btnApDungHoSo.Enabled = _data != null && _data.Status == "completed" && _cardStep2 != null;
            lblCrumb.Text = "Hệ Thống DVI   ›   Phân Tích AI & Đối Chiếu   ›   #"
                + (string.IsNullOrEmpty(_data?.RequestId) ? "—" : _data!.RequestId)
                + "   ·   " + AiResultTextHelper.FormatLinkedRecordLabel(EffectiveLinkedRaw);
            lblNguon.Text = "(Kết quả từ AI Service)";

            LayoutPage();
            pnlBody.AutoScrollPosition = resetScroll ? new Point(0, 0) : new Point(-savedScroll.X, -savedScroll.Y);
            pnlBody.Invalidate(true);
        }
        finally
        {
            pnlBody.ResumeLayout(true);
            if (resetScroll || ActiveControl == null || ActiveControl.IsDisposed)
                pnlBody.Focus();
        }
    }

    // ---------- Màn hình sẵn sàng ----------
    private Card TheSanSang()
    {
        var c = new Card("Phân tích hình ảnh bằng Trí tuệ nhân tạo (YOLOv8 + OCR + Suy luận địa điểm)");

        var host = new Panel { Height = 360, BackColor = Color.White, Padding = new Padding(16) };
        var pnlDrop = new Panel
        {
            Dock = DockStyle.Top,
            Height = 145,
            BackColor = UITheme.PaperCard,
            AllowDrop = true
        };
        pnlDrop.Paint += (_, e) =>
        {
            using var pen = new Pen(UITheme.Blue, 1.5f) { DashStyle = DashStyle.Dash };
            e.Graphics.DrawRectangle(pen, 1, 1, pnlDrop.Width - 3, pnlDrop.Height - 3);
        };
        pnlDrop.DragEnter += (_, e) => e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true
            ? DragDropEffects.Copy : DragDropEffects.None;
        pnlDrop.DragDrop += (_, e) =>
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
            {
                ResetSessionAttachmentToInitial();
                Chay(() => PhanTichAsync(files[0]));
            }
        };

        var lblDropTitle = new Label
        {
            Text = "Kéo-thả ảnh vào đây hoặc chọn nguồn ảnh để bắt đầu phân tích",
            Font = UITheme.FontBold(10.5f),
            ForeColor = CNavy,
            AutoSize = true,
            Location = new Point(20, 18)
        };
        var lblDropSub = new Label
        {
            Text = "Hỗ trợ JPG, JPEG, PNG, WEBP, BMP (tối đa 10 MB). Tự động bóc tách văn bản OCR, tách biển số / CCCD, nhận diện vật thể và gợi ý địa điểm.",
            Font = F9,
            ForeColor = CSub,
            AutoSize = true,
            Location = new Point(20, 44)
        };

        var flowAct = new FlowLayoutPanel
        {
            Location = new Point(20, 82),
            Size = new Size(760, 40),
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent
        };
        var btnChonMay = new Button
        {
            Text = "Chọn ảnh từ máy tính...",
            Size = new Size(200, 34),
            FlatStyle = FlatStyle.Flat,
            BackColor = UITheme.Blue,
            ForeColor = Color.White,
            Font = UITheme.FontBold(8.5f),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 10, 0)
        };
        btnChonMay.FlatAppearance.BorderSize = 0;
        btnChonMay.Click += (_, _) => ChonAnh();

        var btnChonKho = new Button
        {
            Text = "Chọn từ Kho hình ảnh...",
            Size = new Size(200, 34),
            FlatStyle = FlatStyle.Flat,
            BackColor = UITheme.Navy,
            ForeColor = Color.White,
            Font = UITheme.FontBold(8.5f),
            Cursor = Cursors.Hand
        };
        btnChonKho.FlatAppearance.BorderSize = 0;
        btnChonKho.Click += (_, _) => Chay(ChonAnhTuKhoAsync);

        flowAct.Controls.AddRange(new Control[] { btnChonMay, btnChonKho });
        pnlDrop.Controls.AddRange(new Control[] { lblDropTitle, lblDropSub, flowAct });

        var lblHistTitle = new Label
        {
            Text = "LỊCH SỬ PHÂN TÍCH GẦN ĐÂY (bấm đúp để mở lại kết quả):",
            Font = B8,
            ForeColor = CSub,
            Dock = DockStyle.Top,
            Height = 26,
            TextAlign = ContentAlignment.BottomLeft
        };

        var lvHist = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            MultiSelect = false,
            Font = F8,
            BorderStyle = BorderStyle.FixedSingle
        };
        lvHist.Columns.Add("Mã yêu cầu", 170);
        lvHist.Columns.Add("Tên ảnh", 240);
        lvHist.Columns.Add("Hồ sơ liên kết", 180);
        lvHist.Columns.Add("Thời điểm", 160);
        lvHist.Columns.Add("Trạng thái", 120);

        foreach (var item in LoadRecentAiRequests())
        {
            var lvi = new ListViewItem(item.RequestId) { Tag = item.RequestId };
            lvi.SubItems.Add(item.FileName);
            lvi.SubItems.Add(AiResultTextHelper.FormatLinkedRecordLabel(item.LinkedRecordId == "—" ? null : item.LinkedRecordId));
            lvi.SubItems.Add(item.SubmittedAt);
            lvi.SubItems.Add(item.Status);
            lvHist.Items.Add(lvi);
        }
        if (lvHist.Items.Count == 0)
        {
            lvHist.Items.Add(new ListViewItem("—") { SubItems = { "Chưa có kết quả phân tích AI nào được lưu cục bộ.", "—", "—", "—" } });
        }
        lvHist.DoubleClick += (_, _) =>
        {
            if (lvHist.SelectedItems.Count > 0 && lvHist.SelectedItems[0].Tag is string reqId)
                Chay(() => MoTheoMaAsync(reqId));
        };

        host.Controls.Add(lvHist);
        host.Controls.Add(lblHistTitle);
        host.Controls.Add(pnlDrop);
        c.AddRow(host);
        return c;
    }

    private sealed record RecentAiItem(string RequestId, string FileName, string LinkedRecordId, string SubmittedAt, string Status);

    private static List<RecentAiItem> LoadRecentAiRequests()
    {
        var list = new List<RecentAiItem>();
        try
        {
            string? dataDir = null;
            foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
            {
                var dir = new DirectoryInfo(start);
                while (dir != null)
                {
                    var candidate = Path.Combine(dir.FullName, "ai-service", "app", "data");
                    if (Directory.Exists(candidate)) { dataDir = candidate; break; }
                    dir = dir.Parent;
                }
                if (dataDir != null) break;
            }
            if (dataDir == null) return list;

            var files = new DirectoryInfo(dataDir).GetFiles("AI-REQ-*.json")
                .OrderByDescending(f => f.LastWriteTimeUtc)
                .Take(20);
            foreach (var f in files)
            {
                try
                {
                    var node = JsonNode.Parse(File.ReadAllText(f.FullName));
                    if (node == null) continue;
                    var id = node["requestId"]?.GetValue<string>() ?? Path.GetFileNameWithoutExtension(f.Name);
                    var imgName = node["image"]?["fileName"]?.GetValue<string>() ?? "—";
                    var linked = node["linkedRecordId"]?.GetValue<string>() ?? "—";
                    var sub = Dt(node["submittedAt"]?.GetValue<string>());
                    var st = node["status"]?.GetValue<string>() ?? "—";
                    list.Add(new RecentAiItem(id, imgName, linked, sub, st));
                }
                catch { }
            }
        }
        catch { }
        return list;
    }

    // ---------- Dải tóm tắt nhanh (SummaryStrip) ----------
    private Card TheTomTat(AiResultDto d)
    {
        var topLoc = d.Locations.OrderBy(x => x.Rank == 0 ? int.MaxValue : x.Rank).FirstOrDefault();
        var c = new Card("Tóm tắt nhanh kết quả phân tích AI")
        {
            HeadBack = UITheme.PaperCard,
            RightChip = HasAttachedProfile ? AiResultTextHelper.FormatLinkedRecordLabel(EffectiveLinkedRaw) : "XEM THỬ (CHỌN HỒ SƠ Ở BƯỚC 2 ĐỂ LƯU)",
            RightBack = HasAttachedProfile ? COk : CWarnBg,
            RightFore = HasAttachedProfile ? COkText : CWarnText
        };
        c.AddRow(new Row(40, (row, g, r) =>
        {
            int x = 12;
            x += Chip(g, $"{d.Ocr.Count} dòng chữ OCR", x, 11, CChip, CNavy) + 8;
            x += Chip(g, $"{d.Objects.Count} đối tượng", x, 11, CChip, CNavy) + 8;
            x += Chip(g, $"{d.Locations.Count} địa điểm gợi ý", x, 11, CChip, CNavy) + 12;
            if (topLoc != null)
            {
                Txt(g, $"· Gợi ý gần nhất: {topLoc.Name} ({Pct(topLoc.Confidence)})", F9, CText,
                    new Rectangle(x, 0, Math.Max(60, r.Width - x - 12), r.Height), single: true);
            }
        }));
        return c;
    }

    // ---------- Thanh tiêu đề Bước 1 ----------
    private Row TieuDeBuoc1() => new(34, (row, g, r) =>
    {
        using (var b = new SolidBrush(CSurface)) g.FillRectangle(b, r);
        int x = 2;
        x += Chip(g, "BƯỚC 1", x, 8, CNavy, Color.White) + 10;
        int rightReserve = _pinnedBoxKey != null ? 190 : 12;
        Txt(g, "Kiểm tra hình ảnh & kết quả nhận diện AI", B10, CText,
            new Rectangle(x, 0, Math.Max(120, r.Width - x - rightReserve), r.Height), single: true);
        if (_pinnedBoxKey != null)
        {
            row.Btn(g, new Rectangle(r.Width - 178, 4, 174, 26), "✕  Bỏ ghim khung đang chọn", false, () =>
            {
                _pinnedBoxKey = null;
                pnlBody.Invalidate(true);
            });
        }
    })
    { BackColor = CSurface };

    // ---------- Thẻ trạng thái: đang xử lý / thử lại / rỗng / lỗi / khuyết ----------
    private Card TheXuLy(AiResultDto? d)
    {
        int? pct = d?.Progress;
        var c = new Card("Đang phân tích hình ảnh chứng cứ");
        c.AddRow(new Row(120, (row, g, r) =>
        {
            Txt(g, "Đang phân tích hình ảnh chứng cứ", B12, CText, new Rectangle(0, 14, r.Width, 24), TextFormatFlags.HorizontalCenter, true);
            Txt(g, "Động cơ: " + (d == null ? "dịch vụ AI (ai-service)" : Dash(d.Engine)), F9, CSub, new Rectangle(0, 42, r.Width, 18), TextFormatFlags.HorizontalCenter, true);
            Txt(g, "Hệ thống đang bóc tách điểm ảnh, nhận dạng chữ (OCR) và truy vấn định danh đồ vật. Quá trình thường diễn ra trong vài giây. Giao diện sẽ tự cập nhật khi có kết quả.",
                F9, CSub, new Rectangle(r.Width / 2 - 320, 68, 640, 44), TextFormatFlags.HorizontalCenter);
        }));
        _barRow = ThanhTienDo(pct);
        c.AddRow(_barRow);
        if (pct is int p)
            c.AddRow(new Row(100, (row, g, r) =>
            {
                int x = r.Width / 2 - 200;
                Txt(g, "TIẾN TRÌNH XỬ LÝ ĐA TẦNG:", B8, CSub, new Rectangle(x, 8, 400, 16), single: true);
                string[] bc = { "1. Khử nhiễu & Cân bằng", "2. Bóc tách OCR", "3. Định danh phương tiện..." };
                for (int i = 0; i < 3; i++)
                {
                    bool xong = p >= (i + 1) * 33 && i < 2 || p >= 100;
                    bool dang = !xong && (i == 0 || p >= i * 33);
                    Txt(g, (xong ? "✔  " : dang ? "▶  " : "○  ") + bc[i], F9, xong ? UITheme.Green : dang ? CNavy : CSub,
                        new Rectangle(x, 30 + i * 22, 400, 20), single: true);
                }
            }));
        if (pct == null) _timer.Start();
        return c;
    }

    private Row ThanhTienDo(int? pct) => new(54, (row, g, r) =>
    {
        var bar = new Rectangle(r.Width / 2 - 260, 12, 520, 10);
        using (var b = new SolidBrush(CChip)) g.FillRectangle(b, bar);
        using (var b = new SolidBrush(CNavy))
        {
            if (pct is int p) g.FillRectangle(b, bar.X, bar.Y, bar.Width * Math.Clamp(p, 0, 100) / 100, bar.Height);
            else
            {
                int seg = bar.Width / 3;
                var rc = Rectangle.Intersect(new Rectangle(bar.X + _anim % (bar.Width + seg) - seg, bar.Y, seg, bar.Height), bar);
                if (!rc.IsEmpty) g.FillRectangle(b, rc);
            }
        }
        Txt(g, pct is int q ? q + "% hoàn tất" : "Đang chờ phản hồi từ dịch vụ AI...", F8, CSub,
            new Rectangle(0, 30, r.Width, 16), TextFormatFlags.HorizontalCenter, true);
    });

    private Card TheThuLai(AiResultDto d)
    {
        var c = new Card("Đang tái gửi yêu cầu phân tích");
        c.AddRow(new Row(120, (row, g, r) =>
        {
            Txt(g, "Đang tái gửi yêu cầu phân tích", B12, CText, new Rectangle(0, 14, r.Width, 24), TextFormatFlags.HorizontalCenter, true);
            Txt(g, $"LẦN THỬ: {(d.Attempt ?? 1):00}/03 (KÊNH DỰ PHÒNG)", B8, CNavy, new Rectangle(0, 42, r.Width, 16), TextFormatFlags.HorizontalCenter, true);
            Txt(g, "Hệ thống đang tự động định tuyến lại gói tin phân tích qua kênh dự phòng. Vui lòng không đóng cửa sổ trong khi gửi dữ liệu.",
                F9, CSub, new Rectangle(r.Width / 2 - 320, 66, 640, 44), TextFormatFlags.HorizontalCenter);
        }));
        _barRow = ThanhTienDo(null);
        c.AddRow(_barRow);
        _timer.Start();
        return c;
    }

    private Card TheRong(AiResultDto d)
    {
        var c = new Card("Không tìm thấy đặc điểm nhận dạng phù hợp");
        c.AddRow(new Row(132, (row, g, r) =>
        {
            Txt(g, "Không tìm thấy đặc điểm nhận dạng phù hợp", B12, CText, new Rectangle(0, 14, r.Width, 24), TextFormatFlags.HorizontalCenter, true);
            Txt(g, $"MÃ TRUY VẤN: #{d.RequestId} (RETURN_EMPTY_FEATURES)", Mono, CSub, new Rectangle(0, 42, r.Width, 16), TextFormatFlags.HorizontalCenter, true);
            Txt(g, "Động cơ AI đã quét toàn bộ khung hình nhưng không nhận ra văn bản, đối tượng hay địa điểm nào đủ độ tin cậy. Có thể do góc chụp quá hẹp, ngược sáng mạnh hoặc bề mặt phương tiện bị che lấp.",
                F9, CSub, new Rectangle(r.Width / 2 - 340, 68, 680, 56), TextFormatFlags.HorizontalCenter);
        }));
        c.AddRow(new Row(110, (row, g, r) =>
        {
            int x = r.Width / 2 - 300;
            Txt(g, "Khuyến nghị cho cán bộ điều tra hiện trường:", B9, CText, new Rectangle(x, 4, 600, 18), single: true);
            string[] ds =
            {
                "Chụp bổ sung ảnh trực diện biển kiểm soát, cự ly 1.5m - 2.5m, vuông góc với bề mặt phản quang.",
                "Làm sạch sơ bộ bùn đất bám trên số khung, số máy hoặc lô-gô nhận diện nhãn hiệu.",
                "Dùng đèn bù sáng chuyên dụng trong điều kiện ban đêm hoặc lóa chói ban ngày."
            };
            for (int i = 0; i < ds.Length; i++) Txt(g, "•  " + ds[i], F9, CSub, new Rectangle(x, 28 + i * 24, 600, 22), single: true);
        }));
        c.AddRow(HangNut(("⟳  Phân tích lại", true, () => Chay(LamMoiAsync))));
        return c;
    }

    private static string Ly(int? h) => h switch
    {
        504 => "GATEWAY TIMEOUT",
        503 => "SERVICE UNAVAILABLE",
        400 => "BAD REQUEST",
        404 => "NOT FOUND",
        413 => "PAYLOAD TOO LARGE",
        409 => "CONFLICT",
        _ => "ERROR"
    };

    private Card TheLoi()
    {
        string code, msg, trace, when, endpoint; int? http;
        if (_ex != null)
        {
            code = _ex.Code; msg = _ex.Message; trace = _ex.TraceId; endpoint = _ex.Endpoint; http = _ex.HttpStatus;
            when = _ex.OccurredAt.ToString("yyyy-MM-dd'T'HH:mm:ss.fffzzz");
        }
        else
        {
            var e = _data?.Error;
            code = e?.Code ?? "ERR_AI_UNKNOWN"; msg = e?.Message ?? "Không thể lấy kết quả phân tích.";
            trace = e?.TraceId ?? "—"; when = e?.OccurredAt ?? "—"; endpoint = e?.Endpoint ?? AiResultClient.BaseUrl; http = e?.HttpStatus;
        }
        var c = new Card("Lỗi kết nối Dịch vụ Trí tuệ nhân tạo")
        {
            Border = CErr,
            HeadBack = CErrBg,
            RightBack = CErr,
            RightFore = Color.White,
            RightChip = http != null ? $"HTTP {http} {Ly(http)}" : null
        };
        c.AddRow(new Row(64, (row, g, r) => Txt(g, msg, F9, CText, new Rectangle(14, 10, r.Width - 28, 48))));
        c.AddRow(new Row(112, (row, g, r) =>
        {
            Txt(g, "THÔNG TIN LỖI HỆ THỐNG (STACK TRACE):", B8, CSub, new Rectangle(14, 0, r.Width - 28, 16), single: true);
            var box = new Rectangle(14, 20, r.Width - 28, 88);
            using (var b = new SolidBrush(CHead)) g.FillRectangle(b, box);
            using (var p = new Pen(CLine)) g.DrawRectangle(p, box.X, box.Y, box.Width - 1, box.Height - 1);
            Txt(g, $"Timestamp: {when}\nEndpoint: {endpoint}\nError Code: {code}\nTrace ID: {trace}", Mono, CText,
                new Rectangle(box.X + 8, box.Y + 6, box.Width - 16, box.Height - 10));
        }));
        c.AddRow(HangNut(
            ("⟳  Thử kết nối lại ngay (Retry Request)", true, () => Chay(LamMoiAsync)),
            ("⧉  Sao chép thông tin lỗi", false, () => CopyWithFeedback("err", $"{code} | HTTP {http} | {endpoint} | {trace} | {when}\n{msg}"))));
        return c;
    }

    private static (int X, int W)[] Cols(int w)
    {
        int a = (int)(w * .28), b = (int)(w * .16), c = (int)(w * .28);
        return new[] { (0, a), (a, b), (a + b, c), (a + b + c, w - a - b - c) };
    }

    private Card TheKhuyet(AiResultDto d)
    {
        int thieu = d.MissingFields.Count(f => f.Status != "done");
        var c = new Card("ℹ️  Lưu ý: Ảnh chỉ nhận diện được một phần (không có chữ / biển số rõ)")
        {
            HeadBack = CWarnBg,
            RightBack = CErrBg,
            RightFore = CErrText,
            RightChip = $"{thieu}/{d.MissingFields.Count} MỤC KHÔNG CÓ TRONG ẢNH"
        };
        c.AddRow(new Row(42, (row, g, r) => Txt(g,
            "Một số trường quan trọng chưa thể trích xuất do chất lượng ảnh nguồn hoặc do dịch vụ AI chưa hỗ trợ. Hệ thống hiển thị trạng thái mặc định an toàn thay vì giá trị rỗng/lỗi.",
            F8, CSub, new Rectangle(12, 6, r.Width - 24, 32))));
        c.AddRow(new Row(26, (row, g, r) =>
        {
            using (var b = new SolidBrush(CHead)) g.FillRectangle(b, r);
            string[] h = { "PHÂN HỆ NGHIỆP VỤ", "TRẠNG THÁI DỮ LIỆU", "GIÁ TRỊ TRÍCH XUẤT", "KHUYẾN NGHỊ XỬ LÝ" };
            var cl = Cols(r.Width);
            for (int i = 0; i < 4; i++) Txt(g, h[i], B8, CSub, new Rectangle(cl[i].X + 10, 4, cl[i].W - 14, 18), single: true);
        }));
        foreach (var f in d.MissingFields)
        {
            var (st, back, fore) = f.Status switch
            {
                "done" => ("HOÀN TẤT", COk, COkText),
                "missing" => ("KHÔNG CÓ DỮ LIỆU", CErrBg, CErrText),
                "out_of_scope" => ("NGOÀI PHẠM VI ẢNH", CChip, CNavy),
                _ => ("CHƯA HỖ TRỢ", CChip, CNavy)
            };
            c.AddRow(new Row(46, (row, g, r) =>
            {
                var cl = Cols(r.Width);
                Txt(g, f.Field, B9, CText, new Rectangle(cl[0].X + 10, 6, cl[0].W - 14, 36));
                Chip(g, st, cl[1].X + 10, 10, back, fore);
                Txt(g, Dash(f.Value), F8, CText, new Rectangle(cl[2].X + 10, 6, cl[2].W - 14, 36));
                Txt(g, Dash(f.Recommendation), F8, CSub, new Rectangle(cl[3].X + 10, 6, cl[3].W - 14, 36));
                using var p = new Pen(CHead);
                g.DrawLine(p, 0, r.Height - 1, r.Width, r.Height - 1);
            }));
        }
        return c;
    }

    // ---------- Thẻ thông tin kỹ thuật thu gọn (MetaPanel — ẩn mặc định) ----------
    private Card TheMetaThuGon(AiResultDto d, bool collapsedByDefault)
    {
        bool collapsed = collapsedByDefault ? !_moThongTinKyThuat : false;
        bool ok = d.Status == "completed";
        var c = new Card("Thông tin kỹ thuật & nhật ký yêu cầu AI (nhấn để mở)")
        {
            HeadBack = UITheme.PaperCard,
            RightChip = ok ? "HOÀN TẤT" : d.Status == "failed" ? "THẤT BẠI" : "ĐANG XỬ LÝ",
            RightBack = ok ? COk : CErrBg,
            RightFore = ok ? COkText : CErrText,
            ActionText = collapsed ? "▸ Mở chi tiết" : "▾ Thu gọn",
            Collapsed = collapsed,
            HeaderClickable = true
        };
        c.OnAction = () =>
        {
            _moThongTinKyThuat = !_moThongTinKyThuat;
            c.Collapsed = !_moThongTinKyThuat;
            c.ActionText = c.Collapsed ? "▸ Mở chi tiết" : "▾ Thu gọn";
            LayoutPage();
            c.Invalidate(true);
        };
        c.AddRow(new Row(192, (row, g, r) =>
        {
            int half = r.Width / 2;
            void KV(string k, string v, int x, int y, int w, Font? vf = null)
            {
                Txt(g, k, B8, CSub, new Rectangle(x, y, w, 14), single: true);
                Txt(g, v, vf ?? B9, CText, new Rectangle(x, y + 16, w, 28));
            }
            KV("MÃ YÊU CẦU AI", "#" + d.RequestId, 12, 10, half - 16, Mono);
            KV("HỒ SƠ LIÊN KẾT", AiResultTextHelper.FormatLinkedRecordLabel(EffectiveLinkedRaw), half, 10, half - 16);
            KV("THỜI ĐIỂM GỬI", Dt(d.SubmittedAt), 12, 56, half - 16);
            KV("HOÀN TẤT SUY LUẬN", Dt(d.CompletedAt) + (d.DurationMs is int ms ? $" ({(ms / 1000.0).ToString("0.00", Inv)}s)" : ""), half, 56, half - 16);
            KV("ĐỘNG CƠ XỬ LÝ (MODEL ENGINE)", Dash(d.Engine), 12, 102, r.Width - 24);
            KV("MÃ BĂM CHỨNG CỨ SỐ (HASH)", Dash(d.ImageHash), 12, 146, r.Width - 24, Mono);
        }));
        return c;
    }

    // ---------- Thẻ ảnh đầu vào + khung nhận diện + Phóng to Lightbox ----------
    private int ImgH(AiResultDto d, int w)
    {
        double iw = d.Image?.Width ?? _anh?.Width ?? 0, ih = d.Image?.Height ?? _anh?.Height ?? 0;
        int h = iw > 0 && ih > 0 ? (int)(w * ih / iw) : 240;
        return Math.Clamp(h, 200, 460);
    }

    private Card TheAnh(AiResultDto d)
    {
        var im = d.Image;
        var c = new Card("Hình ảnh đối chiếu")
        {
            RightChip = im == null ? null : $"{((im.SizeBytes ?? 0) / 1024).ToString("N0", Inv)} KB · {Dash(im.Format)}"
        };
        c.AddRow(new Row(38, (row, g, r) =>
        {
            int btnBoxW = 114, btnZoomW = 132;
            Txt(g, (im?.FileName ?? "KHÔNG CÓ TÊN TỆP").ToUpper(), B8, CText, new Rectangle(12, 0, Math.Max(60, r.Width - btnBoxW - btnZoomW - 36), r.Height), single: true);
            row.Btn(g, new Rectangle(r.Width - btnBoxW - btnZoomW - 18, 6, btnZoomW, 26), "🔍 Phóng to xem ảnh", false, MoLightboxAnh, _anh != null);
            row.Btn(g, new Rectangle(r.Width - btnBoxW - 10, 6, btnBoxW, 26), _hienBox ? "▣ Ẩn khung" : "▢ Hiện khung", true,
                () => { _hienBox = !_hienBox; row.Invalidate(); _anhRow?.Invalidate(); });
        }));
        _anhRow = new Row(260, (row, g, r) => VeAnh(row, g, r, d)) { BackColor = Color.FromArgb(32, 36, 44) };
        _anhRow.HeightFor = w => ImgH(d, w);
        c.AddRow(_anhRow);
        c.AddRow(new Row(30, (row, g, r) =>
        {
            int x = 12;
            foreach (var (col, t) in new[] { (COcr, "Văn bản OCR"), (CPlate, "Biển số"), (CVeh, "Phương tiện"), (CItem, "Đồ vật") })
            {
                using (var b = new SolidBrush(col)) g.FillRectangle(b, x, 10, 10, 10);
                Txt(g, t, F8, CSub, new Rectangle(x + 14, 7, 110, 16), single: true);
                x += 14 + TextRenderer.MeasureText(g, t, F8, new Size(300, 20), TextFormatFlags.NoPadding).Width + 12;
            }
        }));
        return c;
    }

    private void TogglePinBox(string key)
    {
        _pinnedBoxKey = _pinnedBoxKey == key ? null : key;
        pnlBody.Invalidate(true);
    }

    private void VeAnh(Row row, Graphics g, Rectangle r, AiResultDto d)
    {
        if (_anh == null || r.Width <= 0 || r.Height <= 0)
        {
            Txt(g, "Không tải được ảnh đầu vào.", F9, Color.White, r, TextFormatFlags.HorizontalCenter, true);
            return;
        }
        double sw = d.Image?.Width is > 0 ? d.Image.Width.Value : _anh.Width;
        double sh = d.Image?.Height is > 0 ? d.Image.Height.Value : _anh.Height;
        if (sw <= 0 || sh <= 0) return;
        double k = Math.Min(r.Width / sw, r.Height / sh);
        int dw = (int)(sw * k), dh = (int)(sh * k), ox = r.X + (r.Width - dw) / 2, oy = r.Y + (r.Height - dh) / 2;
        if (dw <= 0 || dh <= 0) return;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.DrawImage(_anh, new Rectangle(ox, oy, dw, dh));
        if (!_hienBox) return;

        int n = 0;
        void DrawBox(string key, int[]? bb, string label, Color col)
        {
            if (bb is not { Length: 4 }) return;
            n++;
            bool isPinned = _pinnedBoxKey == key;
            bool dimmed = _pinnedBoxKey != null && !isPinned;
            var drawCol = dimmed ? Color.FromArgb(110, col) : col;
            var rc = new Rectangle(ox + (int)(bb[0] * k), oy + (int)(bb[1] * k), Math.Max(4, (int)(bb[2] * k)), Math.Max(4, (int)(bb[3] * k)));
            using (var p = new Pen(isPinned ? Color.White : drawCol, isPinned ? 3.5f : 2f)) g.DrawRectangle(p, rc);
            if (isPinned)
            {
                using var pInner = new Pen(col, 2f);
                g.DrawRectangle(pInner, Rectangle.Inflate(rc, -2, -2));
            }
            var sz = TextRenderer.MeasureText(g, label, B8, new Size(600, 20), TextFormatFlags.NoPadding);
            var tag = new Rectangle(rc.X, Math.Max(oy, rc.Y - sz.Height - 4), sz.Width + 8, sz.Height + 4);
            using (var b2 = new SolidBrush(drawCol)) g.FillRectangle(b2, tag);
            TextRenderer.DrawText(g, label, B8, tag, Color.Black, TextFormatFlags.NoPadding | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            row.Hits.Add((rc, () => TogglePinBox(key)));
        }

        for (int i = 0; i < d.Ocr.Count; i++)
        {
            var o = d.Ocr[i];
            DrawBox($"ocr-{i}", o.Bbox, (o.Kind == "license_plate" ? "LP: " : "OCR: ") + o.Text + " " + Pct(o.Confidence),
                o.Kind == "license_plate" ? CPlate : COcr);
        }
        for (int i = 0; i < d.Objects.Count; i++)
        {
            var o = d.Objects[i];
            DrawBox($"obj-{i}", o.Bbox, o.Label + " " + Pct(o.Confidence),
                o.Label.Contains("Phương tiện", StringComparison.OrdinalIgnoreCase) ? CVeh : CItem);
        }

        var info = $"X: {sw:0} | Y: {sh:0} | Zoom: {(k * 100):0}% | Khung: {n} (Bấm khung để ghim)";
        var ir = new Rectangle(ox + 6, oy + dh - 22, Math.Max(20, Math.Min(dw - 12, 390)), 18);
        using (var b3 = new SolidBrush(Color.FromArgb(175, 0, 0, 0))) g.FillRectangle(b3, ir);
        Txt(g, info, B8, Color.White, new Rectangle(ir.X + 6, ir.Y, ir.Width - 6, ir.Height), single: true);
    }

    // ---------- Lightbox phóng to ảnh (Zoom + Pan + BBox toggle) ----------
    private void MoLightboxAnh()
    {
        if (_anh == null || _data == null) return;
        var savedScroll = new Point(-pnlBody.AutoScrollPosition.X, -pnlBody.AutoScrollPosition.Y);
        var d = _data;
        double zoom = 1.0;
        PointF pan = PointF.Empty;
        bool dragging = false;
        Point dragStart = Point.Empty;
        bool showBoxes = _hienBox;

        using var dlg = new Form
        {
            Text = $"Phóng to ảnh đối chiếu — {d.Image?.FileName ?? "Ảnh phân tích"}",
            Size = new Size(1080, 740),
            StartPosition = FormStartPosition.CenterParent,
            BackColor = CNavy,
            KeyPreview = true
        };

        var pnlBar = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = CNavy, Padding = new Padding(12, 7, 12, 7) };
        var lblZoom = new Label { Text = "100%", ForeColor = Color.White, Font = B9, AutoSize = true, Location = new Point(265, 13) };

        Button MakeBarBtn(string text, int left, int w)
        {
            var b = new Button
            {
                Text = text,
                Left = left,
                Top = 7,
                Size = new Size(w, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(40, 44, 52),
                ForeColor = Color.White,
                Font = B8,
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(80, 86, 98);
            return b;
        }

        var btnZoomOut = MakeBarBtn("− Thu nhỏ", 12, 82);
        var btnReset = MakeBarBtn("100%", 100, 62);
        var btnZoomIn = MakeBarBtn("+ Phóng to", 168, 88);
        var btnToggle = MakeBarBtn(showBoxes ? "Ẩn khung" : "Hiện khung", 335, 96);
        var lblHint = new Label { Text = "Lăn chuột để phóng to/thu nhỏ · Kéo chuột để di chuyển ảnh · ESC để đóng", ForeColor = Color.Silver, Font = F8, AutoSize = true, Location = new Point(445, 14) };

        pnlBar.Controls.AddRange(new Control[] { btnZoomOut, btnReset, btnZoomIn, lblZoom, btnToggle, lblHint });

        var canvas = new DoubleBufferedPanel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(20, 22, 26), Cursor = Cursors.Hand };

        void UpdateZoom(double next)
        {
            zoom = Math.Clamp(next, 0.5, 6.0);
            lblZoom.Text = $"{Math.Round(zoom * 100)}%";
            canvas.Invalidate();
        }

        btnZoomIn.Click += (_, _) => UpdateZoom(zoom + 0.35);
        btnReset.Click += (_, _) => { pan = PointF.Empty; UpdateZoom(1.0); };
        btnZoomOut.Click += (_, _) => UpdateZoom(zoom - 0.35);
        btnToggle.Click += (_, _) => { showBoxes = !showBoxes; btnToggle.Text = showBoxes ? "Ẩn khung" : "Hiện khung"; canvas.Invalidate(); };

        canvas.MouseWheel += (_, e) => UpdateZoom(zoom + (e.Delta > 0 ? 0.25 : -0.25));
        canvas.MouseDown += (_, e) => { if (e.Button == MouseButtons.Left) { dragging = true; dragStart = e.Location; } };
        canvas.MouseMove += (_, e) =>
        {
            if (!dragging) return;
            pan = new PointF(pan.X + (e.X - dragStart.X), pan.Y + (e.Y - dragStart.Y));
            dragStart = e.Location;
            canvas.Invalidate();
        };
        canvas.MouseUp += (_, _) => dragging = false;
        canvas.Paint += (_, e) =>
        {
            if (_anh == null || canvas.Width <= 24 || canvas.Height <= 24) return;
            var g = e.Graphics;
            double sw = d.Image?.Width is > 0 ? d.Image.Width.Value : _anh.Width;
            double sh = d.Image?.Height is > 0 ? d.Image.Height.Value : _anh.Height;
            if (sw <= 0 || sh <= 0) return;
            double baseK = Math.Min((canvas.Width - 24) / sw, (canvas.Height - 24) / sh);
            double k = baseK * zoom;
            int dw = (int)(sw * k), dh = (int)(sh * k);
            if (dw <= 0 || dh <= 0) return;
            int ox = (int)((canvas.Width - dw) / 2.0 + pan.X);
            int oy = (int)((canvas.Height - dh) / 2.0 + pan.Y);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(_anh, new Rectangle(ox, oy, dw, dh));

            if (!showBoxes) return;
            void DrawBox(int[]? bb, string label, Color col)
            {
                if (bb is not { Length: 4 }) return;
                var rc = new Rectangle(ox + (int)(bb[0] * k), oy + (int)(bb[1] * k), Math.Max(4, (int)(bb[2] * k)), Math.Max(4, (int)(bb[3] * k)));
                using var p = new Pen(col, 2f);
                g.DrawRectangle(p, rc);
                var sz = TextRenderer.MeasureText(g, label, B8, new Size(600, 20), TextFormatFlags.NoPadding);
                var tag = new Rectangle(rc.X, Math.Max(oy, rc.Y - sz.Height - 4), sz.Width + 8, sz.Height + 4);
                using var b2 = new SolidBrush(col);
                g.FillRectangle(b2, tag);
                TextRenderer.DrawText(g, label, B8, tag, Color.Black, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            foreach (var o in d.Ocr) DrawBox(o.Bbox, o.Text, o.Kind == "license_plate" ? CPlate : COcr);
            foreach (var o in d.Objects) DrawBox(o.Bbox, o.Label, o.Label.Contains("Phương tiện", StringComparison.OrdinalIgnoreCase) ? CVeh : CItem);
        };

        dlg.KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) dlg.Close(); };
        dlg.Controls.Add(canvas);
        dlg.Controls.Add(pnlBar);
        FormUi.Configure(dlg);
        dlg.ShowDialog(this);

        if (!IsDisposed)
        {
            pnlBody.AutoScrollPosition = savedScroll;
            BeginInvoke(() =>
            {
                if (!IsDisposed) pnlBody.AutoScrollPosition = savedScroll;
            });
        }
    }

    // ---------- 1. OCR ----------
    private Card TheOcr(AiResultDto d)
    {
        var c = new Card($"Văn bản trích xuất (OCR) · {d.Ocr.Count} dòng")
        {
            ActionText = d.Ocr.Count > 0 ? CopyLabel("all-ocr", "⧉  Sao chép toàn bộ") : null,
            OnAction = d.Ocr.Count > 0 ? () => CopyWithFeedback("all-ocr", string.Join(Environment.NewLine, d.Ocr.Select(o => o.Text))) : null
        };
        if (d.Ocr.Count == 0) c.AddRow(Ghi("Không nhận dạng được văn bản nào trong ảnh."));
        for (int i = 0; i < d.Ocr.Count; i++)
        {
            var o = d.Ocr[i];
            var key = $"ocr-{i}";
            c.AddRow(new Row(62, (row, g, r) =>
            {
                bool pinned = _pinnedBoxKey == key;
                bool low = o.Confidence < LowConf;
                if (pinned)
                {
                    using var bg = new SolidBrush(CActiveBg);
                    g.FillRectangle(bg, r);
                }
                const int btnW = 104;
                if (o.Bbox is { Length: 4 })
                    row.Hits.Add((new Rectangle(0, 0, r.Width - btnW - 14, r.Height), () => TogglePinBox(key)));

                Txt(g, o.Text, B10, CText, new Rectangle(12, 6, r.Width - btnW - 36, 20), single: true);
                var kind = o.Kind switch { "street_sign" => "BIỂN TÊN ĐƯỜNG", "license_plate" => "BIỂN SỐ XE", _ => "VĂN BẢN KHÁC" };
                int x = 12 + Chip(g, kind, 12, 34, CChip, CNavy) + 6;
                if (low) x += Chip(g, "CẦN KIỂM TRA LẠI", x, 34, CWarnBg, CWarnText) + 6;
                if (pinned) x += Chip(g, "ĐANG GHIM", x, 34, COk, COkText) + 6;
                var tail = !string.IsNullOrWhiteSpace(o.Note) ? o.Note : (o.Bbox is { Length: 4 } ? "Bấm để ghim khung trên ảnh" : "");
                Txt(g, "Độ tin cậy: " + Pct(o.Confidence) + (string.IsNullOrEmpty(tail) ? "" : "  ·  " + tail), F8, low ? CErr : CSub,
                    new Rectangle(x, 34, Math.Max(40, r.Width - x - btnW - 20), 18), single: true);
                row.Btn(g, new Rectangle(r.Width - btnW - 10, 17, btnW, 26), CopyLabel(key, "⧉  Sao chép"), false, () => CopyWithFeedback(key, o.Text));
                using var p = new Pen(pinned ? UITheme.Blue : CHead);
                g.DrawLine(p, 0, r.Height - 1, r.Width, r.Height - 1);
            }));
        }
        return c;
    }

    // ---------- 2. Đối tượng ----------
    private void VeDoiTuong(Row row, Graphics g, AiObjectItem o, string key, Rectangle r)
    {
        bool pinned = _pinnedBoxKey == key;
        using (var bg = new SolidBrush(pinned ? CActiveBg : CSurface)) g.FillRectangle(bg, r);
        using (var p = new Pen(pinned ? UITheme.Blue : CLine, pinned ? 2f : 1f)) g.DrawRectangle(p, r.X, r.Y, r.Width - 1, r.Height - 1);
        if (o.Bbox is { Length: 4 }) row.Hits.Add((r, () => TogglePinBox(key)));

        bool low = o.Confidence < LowConf;
        var pc = Pct(o.Confidence);
        int w = MeasureChip(g, pc);
        Chip(g, pc, r.Right - w - 8, r.Y + 8, low ? CErrBg : COk, low ? CErrText : COkText);
        Txt(g, o.Label, B9, CText, new Rectangle(r.X + 8, r.Y + 6, r.Width - w - 24, 22), single: true);
        Txt(g, Dash(o.Description), F8, CSub, new Rectangle(r.X + 8, r.Y + 32, r.Width - 16, 44));
        Txt(g, pinned ? "✓ Đang ghim trên ảnh" : (o.Bbox is { Length: 4 } ? "Bấm để ghim khung trên ảnh" : "Không có tọa độ"),
            F8, pinned ? UITheme.Blue : CSub, new Rectangle(r.X + 8, r.Bottom - 22, r.Width - 90, 16), single: true);
        if (!string.IsNullOrWhiteSpace(o.Tag))
            Txt(g, o.Tag, B8, CNavy, new Rectangle(r.Right - 96, r.Bottom - 22, 88, 16), TextFormatFlags.Right, true);
    }

    private Card TheDoiTuong(AiResultDto d)
    {
        var c = new Card($"Đối tượng & phương tiện phát hiện · {d.Objects.Count} mục");
        if (d.Objects.Count == 0)
            c.AddRow(Ghi("Không phát hiện đối tượng thuộc các lớp hỗ trợ."));
        for (int i = 0; i < d.Objects.Count; i += 2)
        {
            int idxA = i, idxB = i + 1;
            var a = d.Objects[idxA];
            var b = idxB < d.Objects.Count ? d.Objects[idxB] : null;
            c.AddRow(new Row(116, (row, g, r) =>
            {
                int cw = (r.Width - 30) / 2;
                VeDoiTuong(row, g, a, $"obj-{idxA}", new Rectangle(10, 6, cw, 102));
                if (b != null) VeDoiTuong(row, g, b, $"obj-{idxB}", new Rectangle(20 + cw, 6, cw, 102));
            }));
        }
        return c;
    }

    // ---------- 3. Địa điểm suy luận ----------
    private Card TheDiaDiem(AiResultDto d)
    {
        var c = new Card("Địa điểm suy luận")
        {
            RightChip = "GỢI Ý AI — CHƯA XÁC MINH",
            RightBack = CWarnBg,
            RightFore = CWarnText
        };
        var ds = d.Locations.OrderBy(x => x.Rank == 0 ? int.MaxValue : x.Rank).ToList();
        if (ds.Count == 0)
            c.AddRow(Ghi("AI chưa gợi ý địa điểm. Cán bộ cần xác minh vị trí thực địa."));
        for (int i = 0; i < ds.Count; i++)
        {
            var l = ds[i];
            int idx = i;
            bool big = i == 0;
            int rank = l.Rank > 0 ? l.Rank : i + 1;
            c.AddRow(new Row(big ? 130 : 66, (row, g, r) =>
            {
                bool ok = l.Confidence >= LowConf;
                bool applied = ReferenceEquals(_diaDiemChon, l);
                int cw = Chip(g, "ƯU TIÊN " + rank, 12, 10, big ? CNavy : CChip, big ? Color.White : CNavy);
                Txt(g, l.Name, big ? B10 : B9, CText, new Rectangle(12 + cw + 8, 8, r.Width - cw - 40 - (big ? 0 : 130), 22), single: true);
                if (!big) Txt(g, "Độ tin cậy: " + Pct(l.Confidence), F8, CSub, new Rectangle(r.Width - 140, 8, 128, 22), TextFormatFlags.Right, true);

                string vung = Dash(l.AdminArea) + (l.Lat is double a && l.Lng is double b ? "  ·  Tọa độ: " + Toa(a, b) : "");
                if (big)
                {
                    int x = 12;
                    x += Chip(g, "Độ tin cậy: " + Pct(l.Confidence), x, 40, ok ? COk : CErrBg, ok ? COkText : CErrText) + 10;
                    if (l.Lat is double la && l.Lng is double ln)
                    {
                        var ck = $"loc-{idx}";
                        row.Btn(g, new Rectangle(x, 37, 126, 26), CopyLabel(ck, "⧉ Sao chép tọa độ"), false, () => CopyWithFeedback(ck, Toa(la, ln)));
                        x += 134;
                        row.Btn(g, new Rectangle(x, 37, 114, 26), "🗺 Xem bản đồ", false, () => MoBanDo(la, ln));
                        x += 122;
                    }
                    row.Btn(g, new Rectangle(x, 37, 156, 26), applied ? "✓ Đã chọn Bước 2" : "✓ Đưa vào Bước 2", !applied, () => ApDungDiaDiem(l));

                    int w3 = (r.Width - 24) / 3;
                    string[] k3 = { "ĐỊA BÀN HÀNH CHÍNH", "TỌA ĐỘ (WGS-84)", "CƠ SỞ GỢI Ý" };
                    string[] v3 = { Dash(l.AdminArea), l.Lat is double p1 && l.Lng is double p2 ? Toa(p1, p2) : "Chưa có dữ liệu", Dash(l.Basis) };
                    for (int j = 0; j < 3; j++)
                    {
                        Txt(g, k3[j], B8, CSub, new Rectangle(12 + j * w3, 72, w3 - 8, 14), single: true);
                        Txt(g, v3[j], F9, CText, new Rectangle(12 + j * w3, 88, w3 - 8, 36));
                    }
                }
                else
                {
                    Txt(g, vung, F8, CSub, new Rectangle(12, 38, r.Width - 190, 20), single: true);
                    row.Btn(g, new Rectangle(r.Width - 160, 34, 148, 26), applied ? "✓ Đã chọn" : "Chọn phương án " + rank, false, () => ApDungDiaDiem(l));
                }
                using var p = new Pen(CHead);
                g.DrawLine(p, 0, r.Height - 1, r.Width, r.Height - 1);
            }));
        }
        return c;
    }

    private void ApDungDiaDiem(AiLocationItem l)
    {
        _diaDiemChon = l;
        _step2DiaDiem = string.Join(", ", new[] { l.Name, l.AdminArea }.Where(s => !string.IsNullOrWhiteSpace(s)));
        if (_txtStep2DiaDiem != null && !_txtStep2DiaDiem.IsDisposed)
            _txtStep2DiaDiem.Text = _step2DiaDiem;
        LocationApplied?.Invoke(l);
        pnlBody.Invalidate(true);
    }

    // =====================================================================
    //  BƯỚC 2: HIỆU CHỈNH & GẮN / ÁP DỤNG VÀO HỒ SƠ (INLINE)
    // =====================================================================
    private Card TheBuoc2ApDung(AiResultDto d)
    {
        bool canSwitchRecord = !HasParentProfileSubscriber;
        bool showPicker = canSwitchRecord && (!HasAttachedProfile || _changingRecord);

        var c = new Card("Hiệu chỉnh & áp dụng vào hồ sơ")
        {
            StepBadge = "BƯỚC 2",
            StepBadgeBack = UITheme.Blue,
            StepBadgeFore = Color.White,
            ActionText = _anh != null ? "🔍 Xem lại ảnh đối chiếu" : null,
            OnAction = _anh != null ? MoLightboxAnh : null,
            RightChip = HasAttachedProfile ? AiResultTextHelper.FormatLinkedRecordLabel(EffectiveLinkedRaw) : "CHƯA GẮN HỒ SƠ",
            RightBack = HasAttachedProfile ? COk : CWarnBg,
            RightFore = HasAttachedProfile ? COkText : CWarnText
        };

        var host = new Panel { BackColor = Color.White, Padding = new Padding(14, 10, 14, 12) };
        _step2Host = host;

        var lblSub = new Label
        {
            Text = "Nếu AI đọc sai hoặc thiếu dấu, hãy đối chiếu ảnh ở Bước 1 và sửa trực tiếp vào các ô bên dưới (Biển số và Thông tin CCCD/giấy tờ đã được tự động tách riêng).",
            Font = F8,
            ForeColor = CSub,
            AutoSize = false
        };

        // Khu vực gắn / đổi hồ sơ (chỉ hiện khi mở độc lập từ Dashboard / Kho ảnh)
        Panel? pnlPicker = null;
        LinkLabel? lnkChangeRecord = null;
        if (showPicker)
        {
            pnlPicker = new Panel { BackColor = CWarnBg, Padding = new Padding(10, 8, 10, 8) };
            pnlPicker.Paint += (_, e) =>
            {
                using var p = new Pen(UITheme.Gold);
                e.Graphics.DrawRectangle(p, 0, 0, pnlPicker.Width - 1, pnlPicker.Height - 1);
            };
            var lblPickTitle = new Label
            {
                Text = HasAttachedProfile
                    ? "Chọn hồ sơ khác để gắn với kết quả phân tích này:"
                    : "Ảnh đang ở chế độ phân tích thử — chọn Hồ sơ thi thể hoặc Tin báo để lưu thẳng vào CSDL & mở khóa Bước 3 (Thẩm định):",
                Font = B8,
                ForeColor = CNavy,
                AutoSize = false,
                UseMnemonic = false,
                Location = new Point(10, 8),
                Height = 18
            };
            var txtSearchRec = new TextBox
            {
                PlaceholderText = "Tìm nhanh theo mã, địa điểm, tiêu đề...",
                Font = F9,
                Text = _step2SearchText,
                Location = new Point(10, 32),
                Width = 260
            };
            var cboRec = new NoWheelComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = F9,
                Location = new Point(280, 32),
                Width = 460
            };
            _cboStep2Rec = cboRec;
            var btnCancelChange = new Button
            {
                Text = "Hủy đổi",
                Size = new Size(76, 26),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = CNavy,
                Font = B8,
                Visible = _changingRecord,
                Cursor = Cursors.Hand
            };
            btnCancelChange.FlatAppearance.BorderColor = CLine;
            btnCancelChange.Click += (_, _) =>
            {
                _changingRecord = false;
                BeginInvoke(() => { if (!IsDisposed) Render(resetScroll: false); });
            };

            var lblPickHint = new Label
            {
                Text = _loadingLinkables
                    ? "Đang tải danh sách Hồ sơ thi thể & Tin báo..."
                    : !string.IsNullOrWhiteSpace(_linkableLoadError)
                        ? _linkableLoadError
                        : "Chọn xong một hồ sơ sẽ lập tức mở khóa Bước 3 (Thẩm định).",
                Font = F8,
                ForeColor = !string.IsNullOrWhiteSpace(_linkableLoadError) ? CErrText : CSub,
                AutoSize = false,
                UseMnemonic = false,
                Location = new Point(10, 64),
                Height = 18
            };
            _lblStep2PickHint = lblPickHint;

            bool bindingCombo = false;
            void PopulateCombo(string keyword)
            {
                if (cboRec.IsDisposed) return;
                bindingCombo = true;
                try
                {
                    cboRec.Items.Clear();
                    var emptyLabel = HasAttachedProfile
                        ? "-- Bỏ gắn hồ sơ (quay về phân tích thử) --"
                        : "-- Chọn Hồ sơ thi thể hoặc Tin báo để gắn ngay --";
                    cboRec.Items.Add(new LinkableRecordOption("", emptyLabel, ""));
                    var opts = _linkableOptions ?? new List<LinkableRecordOption>();
                    var q = keyword.Trim();
                    foreach (var opt in opts)
                    {
                        if (q.Length == 0 || opt.Label.Contains(q, StringComparison.OrdinalIgnoreCase) || opt.Value.Contains(q, StringComparison.OrdinalIgnoreCase))
                            cboRec.Items.Add(opt);
                    }
                    cboRec.DisplayMember = nameof(LinkableRecordOption.Label);
                    int selIdx = 0;
                    if (!string.IsNullOrWhiteSpace(EffectiveLinkedRaw))
                    {
                        for (int i = 1; i < cboRec.Items.Count; i++)
                        {
                            if (cboRec.Items[i] is LinkableRecordOption o && o.Value.Equals(EffectiveLinkedRaw, StringComparison.OrdinalIgnoreCase))
                            {
                                selIdx = i;
                                break;
                            }
                        }
                    }
                    cboRec.SelectedIndex = selIdx;
                }
                finally { bindingCombo = false; }
            }
            _populateStep2Combo = PopulateCombo;

            PopulateCombo(_step2SearchText);
            txtSearchRec.TextChanged += (_, _) =>
            {
                _step2SearchText = txtSearchRec.Text;
                PopulateCombo(_step2SearchText);
            };
            cboRec.SelectedIndexChanged += (_, _) =>
            {
                if (bindingCombo || cboRec.SelectedItem is not LinkableRecordOption sel) return;
                var val = sel.Value;
                BeginInvoke(() => { if (!IsDisposed) ChonHoSoGanKet(val); });
            };

            pnlPicker.Controls.AddRange(new Control[] { lblPickTitle, txtSearchRec, cboRec, btnCancelChange, lblPickHint });
            pnlPicker.Resize += (_, _) =>
            {
                int pw = pnlPicker.ClientSize.Width;
                lblPickTitle.Width = Math.Max(200, pw - 20);
                lblPickHint.Width = Math.Max(200, pw - 20);
                int rightBtn = btnCancelChange.Visible ? 90 : 12;
                cboRec.Width = Math.Max(220, pw - cboRec.Left - rightBtn);
                btnCancelChange.Location = new Point(pw - 86, 31);
            };
        }
        else if (canSwitchRecord && HasAttachedProfile)
        {
            lnkChangeRecord = new LinkLabel
            {
                Text = $"Đang gắn với {AiResultTextHelper.FormatLinkedRecordLabel(EffectiveLinkedRaw)}  —  Đổi hồ sơ gắn kết",
                Font = B8,
                LinkColor = UITheme.Blue,
                AutoSize = true
            };
            lnkChangeRecord.LinkClicked += (_, _) =>
            {
                _changingRecord = true;
                BeginInvoke(() => { if (!IsDisposed) Render(resetScroll: false); });
            };
        }

        var lblLoc = new Label { Text = "Địa điểm phát hiện / chuẩn hóa:", Font = B8, ForeColor = CText, AutoSize = false };
        _txtStep2DiaDiem = new TextBox
        {
            Font = F9,
            Text = _step2DiaDiem,
            Enabled = !_step2KeepExistingLocation,
            PlaceholderText = "Nhập hoặc hiệu chỉnh địa điểm..."
        };
        _txtStep2DiaDiem.TextChanged += (_, _) => { _step2DiaDiem = _txtStep2DiaDiem.Text; _confirmTruncateIncident = false; UpdateStep2ApplyButtonText(); };

        if (_attachedBodyId is > 0)
        {
            _lblExistingLoc = new Label
            {
                Font = F8,
                ForeColor = CSub,
                AutoSize = false,
                Text = _loadingExistingLocation
                    ? "Đang kiểm tra địa điểm hiện tại trong hồ sơ..."
                    : !string.IsNullOrWhiteSpace(_existingBodyLocation)
                        ? $"Địa điểm hiện tại trong hồ sơ: {_existingBodyLocation}"
                        : "Hồ sơ thi thể hiện chưa có địa điểm."
            };
            _chkKeepLoc = new CheckBox
            {
                Text = "Giữ nguyên địa điểm hiện tại của hồ sơ (không ghi đè, chỉ nối vào mô tả)",
                Font = F8,
                ForeColor = CWarnText,
                Checked = _step2KeepExistingLocation,
                AutoSize = false,
                Visible = !string.IsNullOrWhiteSpace(_existingBodyLocation)
            };
            _chkKeepLoc.CheckedChanged += (_, _) =>
            {
                _step2KeepExistingLocation = _chkKeepLoc.Checked;
                if (_txtStep2DiaDiem != null) _txtStep2DiaDiem.Enabled = !_step2KeepExistingLocation;
            };
        }

        var lblBienSo = new Label { Text = "Biển số xe (nếu có):", Font = B8, ForeColor = CText, AutoSize = false };
        _txtStep2BienSo = new TextBox
        {
            Font = F9,
            Text = _step2BienSo,
            PlaceholderText = "VD: 59-X1 123.45"
        };
        _txtStep2BienSo.TextChanged += (_, _) => { _step2BienSo = _txtStep2BienSo.Text; _confirmTruncateIncident = false; UpdateStep2ApplyButtonText(); };

        var lblOcr = new Label { Text = "Thông tin giấy tờ / văn bản (Số CCCD, Họ tên, Ngày sinh, Quê quán…):", Font = B8, ForeColor = CText, AutoSize = false };
        _txtStep2Ocr = new TextBox
        {
            Font = F9,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Text = _step2OcrText
        };
        _txtStep2Ocr.TextChanged += (_, _) => { _step2OcrText = _txtStep2Ocr.Text; _confirmTruncateIncident = false; UpdateStep2ApplyButtonText(); };

        var lblObj = new Label { Text = "Vật thể & đặc điểm phát hiện:", UseMnemonic = false, Font = B8, ForeColor = CText, AutoSize = false };
        _txtStep2VatThe = new TextBox
        {
            Font = F9,
            Text = _step2VatThe,
            PlaceholderText = "Người, xe máy, ba lô, túi xách..."
        };
        _txtStep2VatThe.TextChanged += (_, _) => { _step2VatThe = _txtStep2VatThe.Text; _confirmTruncateIncident = false; UpdateStep2ApplyButtonText(); };

        var lblNoteAppend = new Label
        {
            Text = "Biển số, thông tin giấy tờ và vật thể sẽ được nối thêm vào mục Đặc điểm cơ thể / Ghi chú (không ghi đè mô tả cũ).",
            Font = F8,
            ForeColor = CSub,
            AutoSize = false
        };

        _lblStep2Msg = new Label
        {
            Text = _step2MsgText ?? string.Empty,
            Font = B8,
            BackColor = _step2MsgOk ? COk : CErrBg,
            ForeColor = _step2MsgOk ? COkText : CErrText,
            Padding = new Padding(8, 6, 8, 6),
            AutoSize = false,
            Visible = !string.IsNullOrWhiteSpace(_step2MsgText),
            TextAlign = ContentAlignment.MiddleLeft
        };

        _btnStep2Apply = new Button
        {
            Text = ComputeStep2ApplyButtonText(),
            FlatStyle = FlatStyle.Flat,
            BackColor = UITheme.Blue,
            ForeColor = Color.White,
            Font = UITheme.FontBold(8.5f),
            Cursor = Cursors.Hand
        };
        _btnStep2Apply.AccessibleDescription = "Đang lưu dữ liệu đã chọn. Vui lòng chờ hoàn tất.";
        _btnStep2Apply.FlatAppearance.BorderSize = 0;
        _btnStep2Apply.Click += (_, _) => Chay(ApDungBuoc2Async);

        host.Controls.AddRange(new Control[]
        {
            lblSub, lblLoc, _txtStep2DiaDiem, lblBienSo, _txtStep2BienSo,
            lblOcr, _txtStep2Ocr, lblObj, _txtStep2VatThe, lblNoteAppend, _lblStep2Msg, _btnStep2Apply
        });
        if (pnlPicker != null) host.Controls.Add(pnlPicker);
        if (lnkChangeRecord != null) host.Controls.Add(lnkChangeRecord);
        if (_lblExistingLoc != null) host.Controls.Add(_lblExistingLoc);
        if (_chkKeepLoc != null) host.Controls.Add(_chkKeepLoc);

        int LayoutStep2()
        {
            int W = host.ClientSize.Width > 0 ? host.ClientSize.Width : 900;
            int pad = 14, innerW = Math.Max(400, W - pad * 2);
            int y = 8;

            lblSub.SetBounds(pad, y, innerW, 20); y += 24;

            if (pnlPicker != null)
            {
                pnlPicker.SetBounds(pad, y, innerW, 88);
                y += 96;
            }
            else if (lnkChangeRecord != null)
            {
                lnkChangeRecord.Location = new Point(pad, y);
                y += 24;
            }

            int colW = (innerW - 16) / 2;
            lblLoc.SetBounds(pad, y, colW, 18);
            lblBienSo.SetBounds(pad + colW + 16, y, colW, 18);
            y += 20;

            _txtStep2DiaDiem!.SetBounds(pad, y, colW, 26);
            _txtStep2BienSo!.SetBounds(pad + colW + 16, y, colW, 26);
            y += 30;

            if (_lblExistingLoc != null)
            {
                _lblExistingLoc.SetBounds(pad, y, innerW, 18);
                y += 20;
                if (_chkKeepLoc != null && _chkKeepLoc.Visible)
                {
                    _chkKeepLoc.SetBounds(pad, y, innerW, 20);
                    y += 22;
                }
            }

            lblOcr.SetBounds(pad, y, innerW, 18); y += 20;
            _txtStep2Ocr!.SetBounds(pad, y, innerW, 56); y += 64;

            lblObj.SetBounds(pad, y, innerW, 18); y += 20;
            _txtStep2VatThe!.SetBounds(pad, y, innerW, 26); y += 30;

            lblNoteAppend.SetBounds(pad, y, innerW, 18); y += 24;

            if (_lblStep2Msg != null && _lblStep2Msg.Visible)
            {
                _lblStep2Msg.SetBounds(pad, y, innerW, 32);
                y += 38;
            }

            _btnStep2Apply!.SetBounds(pad, y, 290, 34);
            return y + 46;
        }

        _relayoutStep2 = () =>
        {
            if (host.IsDisposed) return;
            int nextH = LayoutStep2();
            if (host.Height != nextH)
            {
                host.Height = nextH;
                LayoutPage();
            }
        };
        host.Height = LayoutStep2();
        host.Resize += (_, _) => _relayoutStep2?.Invoke();

        c.AddRow(host);
        return c;
    }

    private string ComputeStep2ApplyButtonText() => _confirmTruncateIncident
        ? "Xác nhận cắt gọn & lưu vào Tin báo"
        : HasParentProfileSubscriber
            ? "✓ Áp dụng vào hồ sơ đang mở"
            : _attachedBodyId is > 0
                ? $"✓ Áp dụng vào Hồ sơ thi thể #{_attachedBodyId.Value}"
                : _attachedIncidentId is > 0
                    ? $"✓ Áp dụng vào Tin báo #{_attachedIncidentId.Value}"
                    : "⧉ Sao chép dữ liệu đã chỉnh sửa";

    private void UpdateStep2ApplyButtonText()
    {
        if (_btnStep2Apply != null && !_btnStep2Apply.IsDisposed)
            _btnStep2Apply.Text = ComputeStep2ApplyButtonText();
    }

    private void ShowStep2MessageInPlace(bool ok, string? text)
    {
        _step2MsgOk = ok;
        _step2MsgText = text;
        if (_lblStep2Msg != null && !_lblStep2Msg.IsDisposed)
        {
            _lblStep2Msg.Text = text ?? string.Empty;
            _lblStep2Msg.BackColor = ok ? COk : CErrBg;
            _lblStep2Msg.ForeColor = ok ? COkText : CErrText;
            _lblStep2Msg.Visible = !string.IsNullOrWhiteSpace(text);
        }
        UpdateStep2ApplyButtonText();
        _relayoutStep2?.Invoke();
    }

    private void ChonHoSoGanKet(string rawCode)
    {
        _confirmTruncateIncident = false;
        _existingBodyLocation = null;
        _loadedExistingBodyId = null;
        _step2KeepExistingLocation = false;
        var parsed = AiResultTextHelper.ParseLinkedRecord(rawCode);

        if (!parsed.HasAttachment)
        {
            _attachedBodyId = null;
            _attachedIncidentId = null;
            _linkedRecordId = null;
            _changingRecord = false;
            _step2MsgText = null;
            Render(resetScroll: false);
            return;
        }

        _attachedBodyId = parsed.BodyId;
        _attachedIncidentId = parsed.IncidentId;
        _linkedRecordId = parsed.RawCode;
        _changingRecord = false;
        _step2MsgOk = true;
        _step2MsgText = parsed.BodyId is > 0
            ? $"Đã gắn kết quả AI này với Hồ sơ thi thể #{parsed.BodyId.Value}. Bước 3 (Thẩm định) đã được mở khóa."
            : $"Đã gắn kết quả AI này với Tin báo #{parsed.IncidentId!.Value}. Bước 3 (Thẩm định) đã được mở khóa.";

        Render(resetScroll: false);
        if (_attachedBodyId is > 0)
            Chay(() => LoadExistingBodyLocationAsync(_attachedBodyId.Value));
    }

    private async Task LoadLinkableRecordsAsync()
    {
        if (_loadingLinkables) return;
        _loadingLinkables = true;
        _linkableLoadError = null;
        try
        {
            var opts = new List<LinkableRecordOption>();
            using var db = Program.NewDb();

            if (AccessControl.Can(ResourceBody, ActionView))
            {
                try
                {
                    var bodySvc = new BodyService(new BodyRepository(db));
                    var (bodies, _) = await bodySvc.LayDanhSachAsync(new BodyFilterRequest { Trang = 1, SoLuong = 50 });
                    foreach (var b in bodies)
                    {
                        var loc = string.IsNullOrWhiteSpace(b.DiaDiem) ? "Chưa rõ địa điểm" : b.DiaDiem.Trim();
                        opts.Add(new LinkableRecordOption($"Body#{b.MaHoSoThiThe}", $"[Thi thể #{b.MaHoSoThiThe}] {loc}", "body"));
                    }
                }
                catch { }
            }

            if (AccessControl.Can(ResourceIncident, ActionView))
            {
                try
                {
                    var incSvc = new TinBaoService(db);
                    var incs = await incSvc.LayDanhSachTinBaoAsync(new IncidentFilterRequest { Page = 1, PageSize = 50 });
                    foreach (var inc in incs.Items)
                    {
                        var title = string.IsNullOrWhiteSpace(inc.TieuDe) ? inc.MaTin : inc.TieuDe.Trim();
                        opts.Add(new LinkableRecordOption($"TinBao#{inc.MaTinBao}", $"[Tin báo #{inc.MaTinBao}] {title}", "incident"));
                    }
                }
                catch { }
            }

            _linkableOptions = opts;
        }
        catch (Exception ex)
        {
            _linkableLoadError = "Không tải được danh sách hồ sơ: " + ex.Message;
            _linkableOptions = new List<LinkableRecordOption>();
        }
        finally
        {
            _loadingLinkables = false;
            if (!IsDisposed && _data != null)
            {
                _populateStep2Combo?.Invoke(_step2SearchText);
                if (_lblStep2PickHint != null && !_lblStep2PickHint.IsDisposed)
                {
                    _lblStep2PickHint.Text = !string.IsNullOrWhiteSpace(_linkableLoadError)
                        ? _linkableLoadError
                        : "Chọn xong một hồ sơ sẽ lập tức mở khóa Bước 3 (Thẩm định).";
                    _lblStep2PickHint.ForeColor = !string.IsNullOrWhiteSpace(_linkableLoadError) ? CErrText : CSub;
                }
            }
        }
    }

    private async Task LoadExistingBodyLocationAsync(long bodyId)
    {
        if (_loadingExistingLocation) return;
        _loadingExistingLocation = true;
        try
        {
            using var db = Program.NewDb();
            var bodySvc = new BodyService(new BodyRepository(db));
            var dto = await bodySvc.LayChiTietAsync(bodyId);
            _existingBodyLocation = string.IsNullOrWhiteSpace(dto?.DiaDiem) ? null : dto.DiaDiem.Trim();
            _loadedExistingBodyId = bodyId;
        }
        catch
        {
            _existingBodyLocation = null;
            _loadedExistingBodyId = bodyId;
        }
        finally
        {
            _loadingExistingLocation = false;
            if (!IsDisposed && _data != null && _attachedBodyId == bodyId)
            {
                if (_lblExistingLoc != null && !_lblExistingLoc.IsDisposed)
                {
                    _lblExistingLoc.Text = !string.IsNullOrWhiteSpace(_existingBodyLocation)
                        ? $"Địa điểm hiện tại trong hồ sơ: {_existingBodyLocation}"
                        : "Hồ sơ thi thể hiện chưa có địa điểm.";
                }
                if (_chkKeepLoc != null && !_chkKeepLoc.IsDisposed)
                    _chkKeepLoc.Visible = !string.IsNullOrWhiteSpace(_existingBodyLocation);
                _relayoutStep2?.Invoke();
            }
        }
    }

    private async Task ApDungBuoc2Async()
    {
        if (_data == null) return;
        var payload = new AiProfileApplyPayload(
            _step2DiaDiem.Trim(),
            _step2BienSo.Trim(),
            _step2OcrText.Trim(),
            _step2VatThe.Trim());
        var summary = payload.BuildSummary();
        if (string.IsNullOrWhiteSpace(summary))
        {
            ShowStep2MessageInPlace(false, "Chưa có thông tin nào để áp dụng vào hồ sơ.");
            return;
        }

        if (_btnStep2Apply != null) _btnStep2Apply.Enabled = false;
        try
        {
            // 1. Nếu được mở từ FrmChiTietThiThe / FrmChiTietTinBao -> trả payload về Form cha
            if (ProfileApplied != null)
            {
                var effectivePayload = _step2KeepExistingLocation
                    ? payload with { DiaDiem = string.Empty }
                    : payload;
                ProfileApplied.Invoke(effectivePayload);
                ShowStep2MessageInPlace(true, "Đã chuyển dữ liệu AI đã hiệu chỉnh vào hồ sơ đang mở. Bạn có thể hoàn tất Bước 3 (Thẩm định) bên dưới.");
                return;
            }

            // 2. Nếu gắn trực tiếp với Hồ sơ thi thể -> lưu vào CSDL
            if (_attachedBodyId is > 0)
            {
                if (!PermissionUi.Check(this, ResourceBody, ActionUpdate)) return;
                using var db = Program.NewDb();
                var bodySvc = new BodyService(new BodyRepository(db));
                var current = await bodySvc.LayChiTietAsync(_attachedBodyId.Value);
                if (current == null)
                {
                    ShowStep2MessageInPlace(false, $"Không tìm thấy Hồ sơ thi thể #{_attachedBodyId.Value} trong CSDL.");
                    return;
                }

                var mergedDacDiem = string.Join("\r\n\r\n",
                    new[] { current.DacDiemCoThe?.Trim(), $"[AI #{_data.RequestId}]\r\n{summary}" }
                        .Where(s => !string.IsNullOrWhiteSpace(s)));

                var nextLocation = _step2KeepExistingLocation
                    ? (current.DiaDiem ?? string.Empty)
                    : (!string.IsNullOrWhiteSpace(_step2DiaDiem) ? _step2DiaDiem.Trim() : (current.DiaDiem ?? string.Empty));

                await bodySvc.CapNhatAsync(_attachedBodyId.Value, new UpdateBodyRequest
                {
                    ThoiGianPhatHien = current.ThoiGianPhatHien,
                    DiaDiem = string.IsNullOrWhiteSpace(nextLocation) ? null : nextLocation,
                    GioiTinh = string.IsNullOrWhiteSpace(current.GioiTinh) ? "KhongXacDinh" : current.GioiTinh,
                    TuoiUocLuong = current.TuoiUocLuong,
                    ChieuCao = current.ChieuCao,
                    DacDiemCoThe = mergedDacDiem
                });

                _existingBodyLocation = string.IsNullOrWhiteSpace(nextLocation) ? null : nextLocation;
                _loadedExistingBodyId = _attachedBodyId.Value;
                if (_lblExistingLoc != null && !_lblExistingLoc.IsDisposed)
                {
                    _lblExistingLoc.Text = !string.IsNullOrWhiteSpace(_existingBodyLocation)
                        ? $"Địa điểm hiện tại trong hồ sơ: {_existingBodyLocation}"
                        : "Hồ sơ thi thể hiện chưa có địa điểm.";
                }
                if (_chkKeepLoc != null && !_chkKeepLoc.IsDisposed)
                    _chkKeepLoc.Visible = !string.IsNullOrWhiteSpace(_existingBodyLocation);
                ShowStep2MessageInPlace(true, $"Đã lưu kết quả AI vào Hồ sơ thi thể #{_attachedBodyId.Value}. Bạn có thể hoàn tất Bước 3 bên dưới.");
                return;
            }

            // 3. Nếu gắn trực tiếp với Tin báo -> lưu vào PhanHoiNguoiBao (giới hạn 1000 ký tự)
            if (_attachedIncidentId is > 0)
            {
                if (!PermissionUi.Check(this, ResourceIncident, ActionConfirm)) return;
                using var db = Program.NewDb();
                var currentNote = await db.Database
                    .SqlQuery<string?>($"SELECT PhanHoiNguoiBao AS [Value] FROM dbo.TinBao WHERE MaTinBao = {_attachedIncidentId.Value}")
                    .FirstOrDefaultAsync();

                var mergedNote = string.Join("\r\n\r\n",
                    new[] { currentNote?.Trim(), $"[Kết quả phân tích AI]\r\n{summary}" }
                        .Where(s => !string.IsNullOrWhiteSpace(s)));

                if (mergedNote.Length > IncidentNoteLimit && !_confirmTruncateIncident)
                {
                    _confirmTruncateIncident = true;
                    ShowStep2MessageInPlace(false, $"Ghi chú sau khi ghép dài {mergedNote.Length}/{IncidentNoteLimit} ký tự (vượt giới hạn Tin báo). Hãy rút gọn bớt hoặc bấm nút lưu thêm lần nữa để cắt gọn tự động.");
                    return;
                }

                var toSave = mergedNote.Length > IncidentNoteLimit ? mergedNote[..IncidentNoteLimit] : mergedNote;
                await new TinBaoService(db).XuLyTinBaoAsync(_attachedIncidentId.Value, null, toSave);
                _confirmTruncateIncident = false;
                ShowStep2MessageInPlace(true, $"Đã lưu dữ liệu AI vào Tin báo #{_attachedIncidentId.Value}. Bạn có thể hoàn tất Bước 3 bên dưới.");
                return;
            }

            // 4. Chưa gắn hồ sơ -> sao chép clipboard
            CopyWithFeedback("step2-copy", summary);
            ShowStep2MessageInPlace(true, "Ảnh này chưa gắn với hồ sơ — dữ liệu đã hiệu chỉnh được sao chép vào clipboard để bạn dán thủ công.");
        }
        catch (Exception ex)
        {
            ShowStep2MessageInPlace(false, "Không thể áp dụng dữ liệu AI: " + ex.Message);
        }
        finally
        {
            if (_btnStep2Apply != null && !_btnStep2Apply.IsDisposed) _btnStep2Apply.Enabled = true;
        }
    }

    // =====================================================================
    //  BƯỚC 3: THẨM ĐỊNH CỦA CÁN BỘ (KHÓA KHI CHƯA GẮN HỒ SƠ)
    // =====================================================================
    private sealed class KiemItem(string id, string label)
    {
        public string Id { get; } = id;
        public override string ToString() => label;
    }

    private Card TheThamDinh(AiResultDto d)
    {
        var tk = Session.TaiKhoan;
        bool hasPerm = AccessControl.Can(ResourceAiResult, ActionConfirm);
        bool lockedByNoRecord = !HasAttachedProfile;
        bool duocLuu = hasPerm && d.Status == "completed" && !lockedByNoRecord;

        var c = new Card("Thẩm định của cán bộ")
        {
            StepBadge = "BƯỚC 3",
            StepBadgeBack = lockedByNoRecord ? CSub : CNavy,
            StepBadgeFore = Color.White,
            RightChip = "CÁN BỘ: " + (tk?.HoTen ?? "—") + (tk != null ? $" ({tk.TenVaiTro})" : "")
        };

        int lockBannerH = lockedByNoRecord ? 42 : 0;
        var host = new Panel { Height = 320 + lockBannerH, BackColor = lockedByNoRecord ? UITheme.PaperCard : Color.White };

        Label? lblLockBanner = null;
        if (lockedByNoRecord)
        {
            lblLockBanner = new Label
            {
                Text = "🔒  Ảnh đang ở chế độ phân tích thử (chưa gắn hồ sơ). Hãy chọn một Hồ sơ thi thể hoặc Tin báo ở Bước 2 để mở khóa phần thẩm định.",
                Font = B8,
                BackColor = CWarnBg,
                ForeColor = CWarnText,
                Padding = new Padding(10, 8, 10, 8),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        var lblCl = new Label { Text = "Nhóm kết quả đối chiếu đạt yêu cầu (tối đa 3 nhóm):", Font = B8, ForeColor = CSub, AutoSize = false };
        _clb = new CheckedListBox { CheckOnClick = true, Font = F9, BorderStyle = BorderStyle.FixedSingle, HorizontalScrollbar = true };
        var groups = AiResultTextHelper.BuildReviewGroups(d);
        foreach (var (id, label) in groups)
            _clb.Items.Add(new KiemItem(id, label), d.Review?.CheckedItems.Contains(id) == true);

        var lblClHint = new Label
        {
            Text = groups.Count == 0
                ? "Không có nhóm nhận diện nào để đánh dấu (có thể chọn Yêu cầu bổ sung hoặc Bác bỏ)."
                : "Nhóm nào AI đọc sai thì bỏ trống và ghi rõ trong phần ghi chú bên cạnh.",
            Font = F8,
            ForeColor = CSub,
            AutoSize = false
        };

        var lblKl = new Label { Text = "Kết luận thẩm định:", Font = B8, ForeColor = CSub, AutoSize = false };
        string[] kl = { "Xác nhận kết quả tham khảo", "Yêu cầu bổ sung", "Bác bỏ kết quả" };
        string[] mt = { "Đã đối chiếu các nhóm cần thiết", "Cần thêm ảnh hoặc thông tin thực địa", "Nhận diện không phù hợp với thực tế" };
        string? cur = d.Review?.Decision;
        _rdoKl = new RadioButton[3];
        var moTa = new Label[3];
        for (int i = 0; i < 3; i++)
        {
            _rdoKl[i] = new RadioButton
            {
                Text = kl[i],
                Font = B9,
                AutoSize = false,
                ForeColor = i == 2 ? CErr : CText,
                Checked = cur != null && ((i == 0 && cur == "confirm") || (i == 1 && cur == "need_more") || (i == 2 && cur == "reject"))
            };
            moTa[i] = new Label { Text = mt[i], Font = F8, ForeColor = CSub, AutoSize = false };
        }
        var lblGc = new Label { Text = "Ghi chú thẩm định (bắt buộc khi Yêu cầu bổ sung / Bác bỏ):", Font = B8, ForeColor = CSub, AutoSize = false };
        _txtGhiChu = new TextBox
        {
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Font = F9,
            Text = d.Review?.Note ?? "",
            MaxLength = 1000
        };
        var lblTb = new Label { Font = F8, ForeColor = CSub, AutoSize = false, TextAlign = ContentAlignment.MiddleLeft };
        _lblStep3Status = lblTb;
        lblTb.Text = lockedByNoRecord
            ? "Chưa mở khóa Bước 3 (cần gắn hồ sơ ở Bước 2)."
            : !hasPerm
                ? "Tài khoản chỉ có quyền XEM kết quả AI (không có quyền thẩm định)."
                : d.Status != "completed"
                    ? "Chỉ thẩm định được kết quả đã phân tích xong."
                    : d.Review != null
                        ? "Đã có biên bản lúc " + Dt(d.Review.ReviewedAt) + (string.IsNullOrEmpty(d.Review.Reviewer) ? "" : " bởi " + d.Review.Reviewer) + ". Lưu lại sẽ cập nhật."
                        : "Chưa có biên bản thẩm định.";

        var btnLai = new Button { Text = "⟳  Phân tích lại", FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = CNavy, Font = UITheme.FontBold(8.5f), Cursor = Cursors.Hand };
        btnLai.FlatAppearance.BorderColor = CLine;
        btnLai.Click += (s, e) => Chay(PhanTichLaiAsync);

        _btnLuu = new Button { Text = "💾  Lưu biên bản thẩm định (Ctrl+S)", FlatStyle = FlatStyle.Flat, BackColor = duocLuu ? CNavy : CLine, ForeColor = Color.White, Font = UITheme.FontBold(8.5f), Cursor = Cursors.Hand };
        _btnLuu.FlatAppearance.BorderSize = 0;
        _btnLuu.Click += (s, e) => Chay(LuuThamDinhAsync);

        if (!duocLuu)
        {
            _clb.Enabled = false;
            _txtGhiChu.Enabled = false;
            _btnLuu.AccessibleDescription = "Bạn không có quyền lưu thẩm định cho kết quả này.";
        _btnLuu.Enabled = false;
            foreach (var rb in _rdoKl) rb.Enabled = false;
        }

        if (lblLockBanner != null) host.Controls.Add(lblLockBanner);
        host.Controls.AddRange(new Control[] { lblCl, _clb, lblClHint, lblKl, lblGc, _txtGhiChu, lblTb, btnLai, _btnLuu });
        host.Controls.AddRange(_rdoKl);
        host.Controls.AddRange(moTa);

        void Bo()
        {
            int W = host.ClientSize.Width, lw = (int)(W * 0.44);
            int top = 10;
            if (lblLockBanner != null)
            {
                lblLockBanner.SetBounds(12, top, W - 24, 34);
                top += 42;
            }
            lblCl.SetBounds(12, top, lw, 18);
            _clb!.SetBounds(12, top + 22, lw, 140);
            lblClHint.SetBounds(12, top + 168, lw, 44);

            int rx = lw + 32, rw = Math.Max(140, W - rx - 12);
            lblKl.SetBounds(rx, top, rw, 18);
            for (int i = 0; i < 3; i++)
            {
                _rdoKl[i].SetBounds(rx, top + 22 + i * 42, rw, 22);
                moTa[i].SetBounds(rx + 22, top + 43 + i * 42, rw - 22, 16);
            }
            lblGc.SetBounds(rx, top + 152, rw, 18);
            _txtGhiChu!.SetBounds(rx, top + 172, rw, 78);

            int btnY = top + 264;
            _btnLuu!.SetBounds(W - 12 - 260, btnY, 260, 36);
            btnLai.SetBounds(_btnLuu.Left - 10 - 150, btnY, 150, 36);
            lblTb.SetBounds(12, btnY + 6, Math.Max(100, btnLai.Left - 24), 24);
        }
        host.Resize += (s, e) => Bo();
        Bo();

        c.AddRow(host);
        return c;
    }

    // =====================================================================
    //  XỬ LÝ NGHIỆP VỤ
    // =====================================================================
    private async void Chay(Func<Task> viec)
    {
        try { await viec(); }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            if (!IsDisposed) MessageBox.Show(this, ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task KiemTraKetNoiAsync()
    {
        if (!IsDisposed)
        {
            lblKetNoi.Text = "● AI-SERVICE: ĐANG KẾT NỐI...";
            lblKetNoi.ForeColor = Color.Gold;
        }
        bool ok = await AiResultClient.PingAsync();
        if (IsDisposed) return;
        lblKetNoi.Text = ok ? "● AI-SERVICE: ĐÃ KẾT NỐI" : "● AI-SERVICE: KHÔNG KẾT NỐI ĐƯỢC";
        lblKetNoi.ForeColor = ok ? Color.LightGreen : Color.Salmon;
    }

    private void DatAnh(Bitmap? b) { _anh?.Dispose(); _anh = b; }

    private void ChonAnh()
    {
        if (!PermissionUi.Check(this, ResourceAiResult, ActionView)) return;
        using var dlg = new OpenFileDialog
        {
            Title = "Chọn ảnh hiện trường để phân tích",
            Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.webp;*.bmp)|*.jpg;*.jpeg;*.png;*.webp;*.bmp"
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        var path = dlg.FileName;
        ResetSessionAttachmentToInitial();
        Chay(() => PhanTichAsync(path));
    }

    private async Task ChonAnhTuKhoAsync()
    {
        if (!PermissionUi.Check(this, ResourceAiResult, ActionView)) return;
        if (!PermissionUi.Check(this, ResourceFile, ActionView)) return;

        using var db = Program.NewDb();
        var imgSvc = new ImageService(db);
        var images = await imgSvc.LayDanhSachHinhAnhAsync(
            new ImageFilterRequest(),
            AccessControl.CanPolicy(RequireSensitiveDataViewer));

        if (images.Count == 0)
        {
            MessageBox.Show(this, "Kho hình ảnh chưa có ảnh nào mà tài khoản của bạn được phép xem.", "Kho hình ảnh trống", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dlg = new Form
        {
            Text = "Chọn ảnh từ Kho hình ảnh để phân tích AI",
            Size = new Size(820, 480),
            StartPosition = FormStartPosition.CenterParent,
            BackColor = UITheme.Bg,
            Font = UITheme.FontRegular(9.5f)
        };
        var dgv = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White
        };
        dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaHinhAnh", HeaderText = "Mã ảnh", FillWeight = 12 });
        dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenGoc", HeaderText = "Tên tệp", FillWeight = 32 });
        dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "LoaiHinhAnh", HeaderText = "Phân loại", FillWeight = 22 });
        dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "NguoiTaiLen", HeaderText = "Người tải", FillWeight = 18 });
        dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "ThoiGian", HeaderText = "Ngày tải", FillWeight = 16 });

        foreach (var im in images)
        {
            var idx = dgv.Rows.Add($"IMG#{im.MaHinhAnh}", im.TenGoc, im.LoaiHinhAnh, im.NguoiTaiLen, im.ThoiGianTaiLen.ToString("dd/MM/yyyy HH:mm"));
            dgv.Rows[idx].Tag = im;
        }

        var pnlFoot = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 46, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(10, 6, 10, 6), BackColor = UITheme.PaperCard };
        var btnChon = new Button { Text = "Phân tích ảnh đã chọn", Size = new Size(175, 32), FlatStyle = FlatStyle.Flat, BackColor = UITheme.Blue, ForeColor = Color.White, Font = UITheme.FontBold(8.5f), Cursor = Cursors.Hand };
        btnChon.FlatAppearance.BorderSize = 0;
        var btnHuy = new Button { Text = "Hủy", Size = new Size(85, 32), FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = CNavy, Font = UITheme.FontBold(8.5f), Cursor = Cursors.Hand };
        btnHuy.FlatAppearance.BorderColor = CLine;

        ImageDto? selected = null;
        void Confirm()
        {
            if (dgv.SelectedRows.Count == 0 || dgv.SelectedRows[0].Tag is not ImageDto dto)
            {
                MessageBox.Show(dlg, "Vui lòng chọn một ảnh trong danh sách.", "Chưa chọn ảnh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            selected = dto;
            dlg.DialogResult = DialogResult.OK;
            dlg.Close();
        }
        btnChon.Click += (_, _) => Confirm();
        dgv.DoubleClick += (_, _) => Confirm();
        btnHuy.Click += (_, _) => { dlg.DialogResult = DialogResult.Cancel; dlg.Close(); };

        pnlFoot.Controls.AddRange(new Control[] { btnChon, btnHuy });
        dlg.Controls.Add(dgv);
        dlg.Controls.Add(pnlFoot);
        dlg.AcceptButton = btnChon;

        FormUi.Configure(dlg);
        if (dlg.ShowDialog(this) != DialogResult.OK || selected == null) return;

        var bytes = await RemoteImageClient.ReadImageBytesAsync(
            selected.MaHinhAnh,
            AccessControl.CanPolicy(RequireSensitiveDataViewer));
        if (bytes == null || bytes.Length == 0)
        {
            MessageBox.Show(this, "Không đọc được dữ liệu ảnh từ kho lưu trữ.", "Thiếu tệp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var ext = Path.GetExtension(selected.TenGoc);
        if (string.IsNullOrWhiteSpace(ext)) ext = ".jpg";
        var tempPath = Path.Combine(Path.GetTempPath(), $"dvi_ai_{selected.MaHinhAnh}_{Guid.NewGuid():N}{ext}");
        ResetSessionAttachmentToInitial();
        _linkedRecordId = $"IMG#{selected.MaHinhAnh}";
        try
        {
            await File.WriteAllBytesAsync(tempPath, bytes);
            await PhanTichAsync(tempPath);
        }
        finally
        {
            try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
        }
    }

    private async Task PhanTichAsync(string path)
    {
        var fi = new FileInfo(path);
        var ext = fi.Extension.ToLowerInvariant();
        if (ext is not (".jpg" or ".jpeg" or ".png" or ".webp" or ".bmp"))
        { MessageBox.Show(this, "Chỉ hỗ trợ ảnh JPG, PNG, WEBP, BMP.", "Sai định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (fi.Length > 10 * 1024 * 1024)
        { MessageBox.Show(this, "Ảnh vượt quá 10 MB.", "Tệp quá lớn", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        _cts?.Cancel();
        _cts = new CancellationTokenSource();
        var token = _cts.Token;

        try { using var tmp = new Bitmap(path); DatAnh(new Bitmap(tmp)); }
        catch { DatAnh(null); }

        _filePath = path; _busy = true; _ex = null; _data = null; _diaDiemChon = null;
        _pinnedBoxKey = null; _step2InitRequestId = null; _step2MsgText = null; _moThongTinKyThuat = false;
        Render();
        try
        {
            var kq = await AiResultClient.AnalyzeAsync(path, EffectiveLinkedRaw, token);
            if (token.IsCancellationRequested || IsDisposed) return;
            _data = kq;
            SyncAttachedFromRaw(kq.LinkedRecordId);
            lblKetNoi.Text = "● AI-SERVICE: ĐÃ KẾT NỐI";
            lblKetNoi.ForeColor = Color.LightGreen;
        }
        catch (OperationCanceledException) { return; }
        catch (AiServiceException ex) { _ex = ex; }
        _busy = false;
        Render();
    }

    private async Task MoTheoMaAsync(string id)
    {
        _busy = true; _ex = null; _data = null;
        _pinnedBoxKey = null; _step2InitRequestId = null; _step2MsgText = null; _moThongTinKyThuat = false;
        ResetSessionAttachmentToInitial();
        Render();
        try
        {
            _data = await AiResultClient.GetAsync(id);
            SyncAttachedFromRaw(_data.LinkedRecordId);
            if (_data.Image?.Url is string u)
            {
                try
                {
                    var bytes = await AiResultClient.DownloadAsync(u);
                    using var ms = new MemoryStream(bytes);
                    using var tmp = new Bitmap(ms);
                    DatAnh(new Bitmap(tmp));
                }
                catch { DatAnh(null); }
            }
        }
        catch (AiServiceException ex) { _ex = ex; }
        _busy = false;
        Render();
    }

    private async Task LamMoiAsync()
    {
        await KiemTraKetNoiAsync();
        if (_data == null || string.IsNullOrEmpty(_data.RequestId))
        {
            if (_filePath != null && File.Exists(_filePath)) await PhanTichAsync(_filePath);
            return;
        }
        var id = _data.RequestId;
        _busy = true; Render();
        try { _data = await AiResultClient.GetAsync(id); _ex = null; SyncAttachedFromRaw(_data.LinkedRecordId); }
        catch (AiServiceException ex) { _ex = ex; }
        _busy = false;
        Render();
    }

    private async Task MoHopThoaiLichSuAiAsync()
    {
        var items = await AiResultClient.GetHistoryAsync(25);
        if (IsDisposed) return;

        using var dlg = new Form
        {
            Text = "Lịch sử phân tích AI gần đây",
            Size = new Size(680, 420),
            StartPosition = FormStartPosition.CenterParent,
            BackColor = UITheme.Bg,
            Font = UITheme.FontRegular(9f)
        };
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.White,
            ReadOnly = true,
            AllowUserToAddRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã yêu cầu", FillWeight = 38 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Hồ sơ gắn", FillWeight = 24 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Trạng thái", FillWeight = 16 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Thời gian", FillWeight = 22 });

        foreach (var it in items)
            grid.Rows.Add(it.RequestId, it.LinkedRecordId ?? "Chưa gắn", it.Status, it.CreatedAt ?? "—");

        string? pickedId = null;
        grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0) { pickedId = grid.Rows[e.RowIndex].Cells[0].Value?.ToString(); dlg.DialogResult = DialogResult.OK; }
        };

        var pnlBtn = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 48, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(10, 8, 10, 8), BackColor = Color.White };
        var btnOpen = new Button { Text = "Mở kết quả đã chọn", Size = new Size(160, 32), FlatStyle = FlatStyle.Flat, BackColor = UITheme.Navy, ForeColor = Color.White, Font = UITheme.FontBold(8.5f) };
        btnOpen.FlatAppearance.BorderSize = 0;
        btnOpen.Click += (_, _) =>
        {
            if (grid.SelectedRows.Count > 0) { pickedId = grid.SelectedRows[0].Cells[0].Value?.ToString(); dlg.DialogResult = DialogResult.OK; }
        };
        pnlBtn.Controls.Add(btnOpen);
        dlg.Controls.Add(grid);
        dlg.Controls.Add(pnlBtn);

        FormUi.Configure(dlg);
        if (dlg.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(pickedId))
            await MoTheoMaAsync(pickedId);
    }

    private async Task PhanTichLaiAsync()
    {
        if (_filePath == null || !File.Exists(_filePath))
        {
            MessageBox.Show(this, "Không còn ảnh gốc trên máy để phân tích lại. Hãy chọn ảnh mới.", "Phân tích lại");
            return;
        }
        await PhanTichAsync(_filePath);
    }

    private async Task LuuThamDinhAsync()
    {
        if (_data == null || _clb == null || _txtGhiChu == null || _btnLuu == null || !_btnLuu.Enabled) return;
        if (!HasAttachedProfile)
        {
            MessageBox.Show(this, "Vui lòng gắn một Hồ sơ thi thể hoặc Tin báo ở Bước 2 trước khi lưu biên bản thẩm định.", "Chưa gắn hồ sơ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!PermissionUi.Check(this, ResourceAiResult, ActionConfirm)) return;

        string? qd = _rdoKl[0].Checked ? "confirm" : _rdoKl[1].Checked ? "need_more" : _rdoKl[2].Checked ? "reject" : null;
        if (qd == null)
        {
            MessageBox.Show(this, "Hãy chọn kết luận thẩm định (Xác nhận / Yêu cầu bổ sung / Bác bỏ).", "Thiếu kết luận", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var checkedIds = _clb.CheckedItems.OfType<KiemItem>().Select(x => x.Id).ToList();
        if (qd == "confirm" && _clb.Items.Count > 0 && checkedIds.Count == 0)
        {
            MessageBox.Show(this, "Hãy tích ít nhất một nhóm kết quả đạt yêu cầu trước khi xác nhận.", "Thiếu đối chiếu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var note = _txtGhiChu.Text.Trim();
        if (qd != "confirm" && note.Length == 0)
        {
            MessageBox.Show(this, "Cần ghi chú lý do khi chọn Yêu cầu bổ sung hoặc Bác bỏ kết quả.", "Thiếu ghi chú", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtGhiChu.Focus();
            return;
        }

        var rv = new AiReviewDto
        {
            Decision = qd,
            Note = note,
            Reviewer = Session.TaiKhoan?.HoTen,
            CheckedItems = checkedIds
        };

        var btn = _btnLuu;
        btn.Enabled = false;
        try
        {
            var kq = await AiResultClient.SaveReviewAsync(_data.RequestId, rv);
            _data.Review = kq;
            if (!IsDisposed)
            {
                MessageBox.Show(this, "Đã lưu biên bản thẩm định lúc " + Dt(kq.ReviewedAt) + ".", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (_lblStep3Status != null && !_lblStep3Status.IsDisposed)
                {
                    _lblStep3Status.Text = "Đã có biên bản lúc " + Dt(kq.ReviewedAt)
                        + (string.IsNullOrEmpty(kq.Reviewer) ? "" : " bởi " + kq.Reviewer)
                        + ". Lưu lại sẽ cập nhật.";
                }
            }
        }
        catch (AiServiceException ex)
        {
            if (!IsDisposed) MessageBox.Show(this, ex.Message, "Không lưu được biên bản", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally { if (!btn.IsDisposed) btn.Enabled = true; }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F5) { Chay(LamMoiAsync); return true; }
        if (keyData == (Keys.Control | Keys.S)) { Chay(LuuThamDinhAsync); return true; }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        Application.RemoveMessageFilter(_wheelFilter);
        _cts?.Cancel();
        _timer.Dispose();
        _anh?.Dispose();
        base.OnFormClosed(e);
    }
}
