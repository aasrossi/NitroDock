namespace NitroDock.UI;

public sealed class DarkContextMenuRenderer : ToolStripProfessionalRenderer
{
    private static readonly Color MenuBg = Color.FromArgb(24, 29, 37);
    private static readonly Color MenuBorder = Color.FromArgb(56, 66, 82);
    private static readonly Color ItemHover = Color.FromArgb(44, 58, 78);
    private static readonly Color SeparatorColor = Color.FromArgb(54, 64, 78);
    private static readonly Color TextColor = Color.FromArgb(236, 241, 248);
    private static readonly Color DisabledText = Color.FromArgb(128, 138, 152);
    private static readonly Color CheckAccent = Color.FromArgb(0, 210, 240);

    public DarkContextMenuRenderer() : base(new DarkColorTable())
    {
        RoundedEdges = true;
    }

    protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
    {
        var rect = new Rectangle(4, 1, e.Item.Width - 8, e.Item.Height - 2);
        using var brush = new SolidBrush(e.Item.Selected && e.Item.Enabled ? ItemHover : MenuBg);
        e.Graphics.FillRectangle(brush, rect);
    }

    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        e.TextColor = e.Item.Enabled ? TextColor : DisabledText;
        base.OnRenderItemText(e);
    }

    protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
    {
        int y = e.Item.Height / 2;
        using var pen = new Pen(SeparatorColor);
        e.Graphics.DrawLine(pen, 10, y, e.Item.Width - 10, y);
    }

    protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
    {
        using var pen = new Pen(MenuBorder);
        e.Graphics.DrawRectangle(pen, 0, 0, e.AffectedBounds.Width - 1, e.AffectedBounds.Height - 1);
    }

    protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
    {
        var rect = new Rectangle(e.ImageRectangle.X + 2, e.ImageRectangle.Y + 2, e.ImageRectangle.Width - 4, e.ImageRectangle.Height - 4);
        using var brush = new SolidBrush(CheckAccent);
        e.Graphics.FillEllipse(brush, rect);
    }

    private sealed class DarkColorTable : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground => MenuBg;
        public override Color ImageMarginGradientBegin => MenuBg;
        public override Color ImageMarginGradientMiddle => MenuBg;
        public override Color ImageMarginGradientEnd => MenuBg;
        public override Color MenuBorder => Color.FromArgb(56, 66, 82);
        public override Color MenuItemBorder => Color.Transparent;
        public override Color MenuItemSelected => ItemHover;
        public override Color MenuItemSelectedGradientBegin => ItemHover;
        public override Color MenuItemSelectedGradientEnd => ItemHover;
        public override Color SeparatorDark => SeparatorColor;
        public override Color SeparatorLight => SeparatorColor;
    }
}
