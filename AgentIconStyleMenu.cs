namespace CodexTray;

internal sealed class AgentIconStyleMenu : ToolStripMenuItem
{
    private readonly List<Bitmap> _previews = [];

    internal AgentIconStyleMenu(LoadingIconStyle selectedStyle, Action<LoadingIconStyle> selectStyle)
        : base("Agent icon style")
    {
        DropDown = new ToolStripDropDownMenu
        {
            ImageScalingSize = new Size(32, 32),
            ShowImageMargin = true,
            ShowCheckMargin = true
        };
        foreach (var style in Enum.GetValues<LoadingIconStyle>())
        {
            if (style == LoadingIconStyle.Astra)
            {
                DropDownItems.Add(new ToolStripSeparator());
            }
            var preview = AgentIndicatorRenderer.CreateMenuPreview(style);
            _previews.Add(preview);
            var item = new ToolStripMenuItem(AgentIndicatorRenderer.Title(style), preview)
            {
                Checked = style == selectedStyle,
                ImageScaling = ToolStripItemImageScaling.SizeToFit,
                Tag = style
            };
            item.Click += (_, _) =>
            {
                foreach (var choice in DropDownItems.OfType<ToolStripMenuItem>())
                {
                    choice.Checked = Equals(choice.Tag, style);
                }
                selectStyle(style);
            };
            DropDownItems.Add(item);
        }
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            foreach (var preview in _previews)
            {
                preview.Dispose();
            }
            _previews.Clear();
        }
    }
}
