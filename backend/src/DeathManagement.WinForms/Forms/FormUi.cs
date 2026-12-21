namespace DeathManagement.API.Forms;

internal static class FormUi
{
    public static bool Confirm(Form owner, string question) =>
        MessageBox.Show(owner, question, "Xác nhận thao tác", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    public static void ConfirmDiscard(Form form, string question)
    {
        form.FormClosing += (_, e) =>
        {
            if (!e.Cancel && e.CloseReason == CloseReason.UserClosing && form.DialogResult != DialogResult.OK)
                e.Cancel = !Confirm(form, question);
        };
    }

    public static void Configure(Form form)
    {
        form.Load += (_, _) => Fit(form, Screen.FromControl(form).WorkingArea);
        WatchDisabledButtons(form);
    }

    internal static void Fit(Form form, Rectangle work)
    {
        var minimum = form.MinimumSize;
        form.MinimumSize = Size.Empty;
        if (form.TopLevel)
        {
            if (form.FormBorderStyle == FormBorderStyle.FixedDialog) minimum = form.ClientSize;
            form.Size = new Size(Math.Min(form.Width, work.Width), Math.Min(form.Height, work.Height));
            form.Location = new Point(Math.Clamp(form.Left, work.Left, work.Right - form.Width),
                Math.Clamp(form.Top, work.Top, work.Bottom - form.Height));
        }

        // Keep the original docking order inside a scrollable viewport on small screens.
        var content = new Panel { Size = form.ClientSize, Padding = form.Padding };
        form.SuspendLayout();
        content.SuspendLayout();
        content.Controls.AddRange(form.Controls.Cast<Control>().ToArray());
        form.Padding = Padding.Empty;
        form.AutoScroll = true;
        form.Controls.Add(content);
        content.ResumeLayout();
        form.ResumeLayout();
        void ResizeContent()
        {
            var width = Math.Max(minimum.Width, form.ClientSize.Width);
            var height = Math.Max(minimum.Height, form.ClientSize.Height);
            if (content.Size != new Size(width, height)) content.Size = new Size(width, height);
        }
        form.ClientSizeChanged += (_, _) => ResizeContent();
        ResizeContent();
    }

    // Disabled controls do not receive MouseHover. Hit-test from the owning window.
    public static void WatchDisabledButtons(Form form)
    {
        var tip = new ToolTip { ShowAlways = true };
        var timer = new System.Windows.Forms.Timer { Interval = 300 };
        Button? last = null;
        timer.Tick += (_, _) =>
        {
            Control? hit = form;
            var point = Cursor.Position;
            while (hit != null)
            {
                var child = hit.GetChildAtPoint(hit.PointToClient(point), GetChildAtPointSkip.Invisible);
                if (child == null || child is Form) break;
                hit = child;
            }
            var button = hit is Button { Enabled: false } b && Form.ActiveForm == form.TopLevelControl ? b : null;
            if (button == last) return;
            tip.Hide(form);
            last = button;
            if (button == null) return;
            var pos = form.PointToClient(point);
            tip.Show(button.AccessibleDescription ?? "Đang xử lý. Vui lòng chờ thao tác hoàn tất.",
                form, pos.X, pos.Y + 20, 6000);
        };
        form.VisibleChanged += (_, _) => timer.Enabled = form.Visible;
        form.Disposed += (_, _) => { timer.Dispose(); tip.Dispose(); };
    }
}
