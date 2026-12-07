using System.Runtime.InteropServices;
using System.Text;

namespace DeathManagement.API.Forms;

/// <summary>
/// TextBox hỗ trợ đọc chuỗi đang gõ trong bộ gõ IME tiếng Việt (Windows Telex/VNI)
/// để debounce tìm kiếm chạy ngay mà không cần đợi bấm dấu cách hoặc click ra ngoài.
/// </summary>
public class ImeSearchTextBox : TextBox
{
    private const int WM_IME_COMPOSITION = 0x010F;
    private const int WM_IME_ENDCOMPOSITION = 0x010E;
    private const int GCS_COMPSTR = 0x0008;
    private const int GCS_RESULTSTR = 0x0800;

    [DllImport("imm32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr ImmGetContext(IntPtr hWnd);

    [DllImport("imm32.dll", CharSet = CharSet.Unicode)]
    private static extern int ImmGetCompositionString(IntPtr hIMC, int dwIndex, byte[]? lpBuf, int dwBufLen);

    [DllImport("imm32.dll")]
    private static extern bool ImmReleaseContext(IntPtr hWnd, IntPtr hIMC);

    private string _imeComposition = string.Empty;
    private int _imeInsertPos;

    public event EventHandler? SearchInputChanged;

    public string EffectiveText
    {
        get
        {
            var committed = base.Text ?? string.Empty;
            if (string.IsNullOrEmpty(_imeComposition))
                return committed;

            var pos = Math.Clamp(_imeInsertPos, 0, committed.Length);
            return committed.Insert(pos, _imeComposition);
        }
    }

    public void ClearImeComposition()
    {
        _imeComposition = string.Empty;
        _imeInsertPos = 0;
    }

    protected override void OnTextChanged(EventArgs e)
    {
        _imeComposition = string.Empty;
        base.OnTextChanged(e);
        SearchInputChanged?.Invoke(this, EventArgs.Empty);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_IME_COMPOSITION)
        {
            var prevText = base.Text;
            base.WndProc(ref m);

            var flags = m.LParam.ToInt64();
            if ((flags & GCS_COMPSTR) != 0 && base.Text == prevText)
            {
                var comp = ReadCompositionString();
                if (_imeComposition != comp)
                {
                    _imeComposition = comp;
                    _imeInsertPos = Math.Clamp(SelectionStart, 0, base.Text.Length);
                    SearchInputChanged?.Invoke(this, EventArgs.Empty);
                }
            }
            else if ((flags & GCS_RESULTSTR) != 0)
            {
                _imeComposition = string.Empty;
            }
            return;
        }

        if (m.Msg == WM_IME_ENDCOMPOSITION)
        {
            var hadComposition = !string.IsNullOrEmpty(_imeComposition);
            _imeComposition = string.Empty;
            base.WndProc(ref m);
            if (hadComposition)
                SearchInputChanged?.Invoke(this, EventArgs.Empty);
            return;
        }

        base.WndProc(ref m);
    }

    private string ReadCompositionString()
    {
        if (!IsHandleCreated) return string.Empty;
        var hImc = IntPtr.Zero;
        try
        {
            hImc = ImmGetContext(Handle);
            if (hImc == IntPtr.Zero) return string.Empty;

            var byteLen = ImmGetCompositionString(hImc, GCS_COMPSTR, null, 0);
            if (byteLen <= 0) return string.Empty;

            var buffer = new byte[byteLen];
            var read = ImmGetCompositionString(hImc, GCS_COMPSTR, buffer, byteLen);
            if (read <= 0) return string.Empty;

            return Encoding.Unicode.GetString(buffer, 0, Math.Min(read, buffer.Length));
        }
        catch
        {
            return string.Empty;
        }
        finally
        {
            if (hImc != IntPtr.Zero)
                ImmReleaseContext(Handle, hImc);
        }
    }
}
