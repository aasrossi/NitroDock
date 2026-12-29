namespace NitroDock.UI;

// Windows draws a light border and header strip around a TabControl, so the whole control is painted here.
public sealed class DarkTabControl : TabControl
{
    private const int AccentHeight = 2;

    private static readonly Color FallbackBack = Color.FromArgb(32, 32, 38);
    private static readonly Color SelectedBack = Color.FromArgb(42, 48, 60);
    private static readonly Color SelectedText = Color.FromArgb(0, 210, 240);
    private static readonly Color UnselectedBack = Color.FromArgb(26, 28, 34);
    private static readonly Color UnselectedText = Color.FromArgb(220, 224, 232);

    public DarkTabControl()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        using var back = new SolidBrush(Parent?.BackColor ?? FallbackBack);
        e.Graphics.FillRectangle(back, ClientRectangle);
        for (int index = 0; index < TabCount; index++)
        {
            DrawTab(e.Graphics, index);
        }
    }

    protected override void OnSelectedIndexChanged(EventArgs e)
    {
        base.OnSelectedIndexChanged(e);
        Invalidate();
    }

    private void DrawTab(Graphics graphics, int index)
    {
        bool selected = index == SelectedIndex;
        Rectangle tab = GetTabRect(index);
        using var back = new SolidBrush(selected ? SelectedBack : UnselectedBack);
        graphics.FillRectangle(back, tab);
        if (selected)
        {
            using var accent = new SolidBrush(SelectedText);
            graphics.FillRectangle(accent, tab.Left, tab.Bottom - AccentHeight, tab.Width, AccentHeight);
        }

        TextRenderer.DrawText(graphics, TabPages[index].Text, Font, tab, selected ? SelectedText : UnselectedText,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
    }
}
