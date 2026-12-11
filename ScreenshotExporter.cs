using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace CodexTray;

internal static class ScreenshotExporter
{
    private const int CardWidth = 280;
    private const int CardHeight = 92;
    private const int ColumnCount = 3;
    private static readonly Color TaskbarColor = Color.FromArgb(31, 31, 31);

    public static int Run(string outputDirectory)
    {
        try
        {
            Directory.CreateDirectory(outputDirectory);
            var styles = Enum.GetValues<DisplayStyle>();
            var rows = (int)Math.Ceiling(styles.Length / (double)ColumnCount);
            using var gallery = new Bitmap(CardWidth * ColumnCount, CardHeight * rows);
            using var galleryGraphics = Graphics.FromImage(gallery);
            galleryGraphics.Clear(Color.FromArgb(20, 20, 22));
            galleryGraphics.SmoothingMode = SmoothingMode.AntiAlias;

            var targetScreen = Screen.PrimaryScreen ?? Screen.AllScreens.First();
            var now = DateTimeOffset.Now;
            var snapshot = new UsageSnapshot(
                new UsageWindow(32, 300, now.AddHours(2).AddMinutes(18)),
                new UsageWindow(66, 10_080, now.AddDays(3).AddHours(7)),
                "plus");

            RenderGallery(
                outputDirectory,
                styles,
                snapshot,
                LabelContentMode.Static,
                "styles-gallery.png",
                DrawCard,
                exportIndividualStyles: true);
            RenderGallery(
                outputDirectory,
                styles,
                snapshot,
                LabelContentMode.TimeToReset,
                "time-left-gallery.png",
                DrawCountdownCard,
                exportIndividualStyles: false);
            RenderAgentGallery(outputDirectory, snapshot);
            RenderRobotPortraitGallery(outputDirectory);
            RenderAgentStyleMenuPreview(outputDirectory);
            RenderAgentLayoutGallery(outputDirectory, snapshot);
            RenderProjectColorGallery(outputDirectory, snapshot);
            RenderProjectColorGallery(outputDirectory, snapshot, showProjectIcons: true);
            RenderTaskTooltipGallery(outputDirectory, snapshot);
            RenderFinishedAgentGallery(outputDirectory, snapshot);
            RenderBarTextPreview(outputDirectory);
            RenderTokenLimitPreview(Path.Combine(outputDirectory, "token-limit-sound.png"));
            RenderRefreshIntervalPreview(Path.Combine(outputDirectory, "refresh-interval.png"));
            TokenReportForm.ExportPreview(Path.Combine(outputDirectory, "usage-report.png"));
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception);
            return 1;
        }
    }

    internal static void RenderRefreshIntervalPreview(string path)
    {
        using var menu = new ContextMenuStrip();
        menu.Items.Add(TrayApplicationContext.CreateRefreshIntervalItem());
        menu.PerformLayout();
        menu.Size = menu.PreferredSize;
        using var menuImage = new Bitmap(menu.Width, menu.Height);
        menu.DrawToBitmap(menuImage, menu.ClientRectangle);
        using var preview = new Bitmap(Math.Max(520, menu.Width + 24), menu.Height + 64);
        using var graphics = Graphics.FromImage(preview);
        graphics.Clear(Color.FromArgb(245, 245, 245));
        using var font = new Font("Segoe UI", 12, FontStyle.Regular, GraphicsUnit.Pixel);
        graphics.DrawString("Display → refresh interval · static synthetic preview", font, Brushes.Black, 12, 12);
        graphics.DrawImageUnscaled(menuImage, 12, 40);
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        preview.Save(path, ImageFormat.Png);
    }

    internal static void RenderTokenLimitPreview(string path)
    {
        // Use the real menu builder with synthetic preferences, without reading or writing settings.
        using var root = new ContextMenuStrip();
        using var item = TrayApplicationContext.CreateSoundMenu("Token limit sound", AgentCompletionSound.Choices,
            () => "06_confirmation_short", _ => { }, Path.Combine(Path.GetTempPath(), "CodexTray-preview", "custom-token-limit.wav"),
            () => string.Empty, _ => { }, string.Empty, (_, _) => { });
        root.Items.Add(item);
        var menu = item.DropDown;
        menu.PerformLayout();
        menu.Size = menu.PreferredSize;
        using var menuImage = new Bitmap(menu.Width, menu.Height);
        menu.DrawToBitmap(menuImage, menu.ClientRectangle);
        using var preview = new Bitmap(Math.Max(520, menu.Width + 32), menu.Height + 104);
        using var graphics = Graphics.FromImage(preview);
        graphics.Clear(Color.FromArgb(245, 245, 245));
        using var font = new Font("Segoe UI", 12, FontStyle.Regular, GraphicsUnit.Pixel);
        graphics.DrawString("Display → Token limit sound · static synthetic preview", font, Brushes.Black, 12, 12);
        graphics.DrawString("5-hour: 1% → 0% remaining · one cue; repeated 0% polls stay silent", font, Brushes.Black, 12, 36);
        graphics.DrawImageUnscaled(menuImage, 12, 64);
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        preview.Save(path, ImageFormat.Png);
    }

    private static void RenderBarTextPreview(string outputDirectory)
    {
        using var gallery = new Bitmap(960, 502);
        using var graphics = Graphics.FromImage(gallery);
        graphics.Clear(Color.FromArgb(20, 20, 22));
        using var captionFont = new Font("Segoe UI", 11, FontStyle.Regular, GraphicsUnit.Pixel);
        graphics.DrawString("Percentage text · static synthetic previews · 43% / 45% remaining", captionFont, Brushes.White, 12, 10);
        var now = DateTimeOffset.UnixEpoch;
        var snapshot = new UsageSnapshot(new UsageWindow(57, 300, now.AddHours(2)),
            new UsageWindow(55, 10080, now.AddDays(3)), null);
        float[] scales = [1f, 1.25f, 1.5f, 2f];
        for (var row = 0; row < scales.Length; row++)
            for (var column = 0; column < 3; column++)
            {
                var position = new[] { PercentagePosition.Center, PercentagePosition.Left, PercentagePosition.Right }[column];
                var card = new Rectangle(column * 320 + 8, row * 116 + 30, 304, 112);
                using var background = new SolidBrush(TaskbarColor);
                graphics.FillRectangle(background, card);
                graphics.DrawString($"{scales[row]:0.##}× · {position}", captionFont, Brushes.White, card.X + 8, card.Y + 4);
                using var menu = new ContextMenuStrip();
                using var widget = new TaskbarWidgetForm(menu, Screen.PrimaryScreen ?? Screen.AllScreens.First(), loadSettings: false);
                widget.ApplyDisplaySettings(DisplayStyle.Neon, false, true, LabelContentMode.Static, LabelPosition.Right, position);
                widget.SetSnapshot(snapshot);
                using var preview = widget.RenderPreview(TaskbarColor, scales[row]);
                graphics.DrawImageUnscaled(preview, card.X + 8, card.Y + 19);
            }
        gallery.Save(Path.Combine(outputDirectory, "bar-text-preview.png"), ImageFormat.Png);
    }

    private static void RenderFinishedAgentGallery(string outputDirectory, UsageSnapshot snapshot)
    {
        var styles = Enum.GetValues<LoadingIconStyle>();
        using var gallery = new Bitmap(840, 82 + (styles.Length + 2) / 2 * 108);
        using var graphics = Graphics.FromImage(gallery);
        graphics.Clear(Color.FromArgb(20, 20, 22));
        using var titleFont = new Font("Segoe UI", 12, FontStyle.Bold);
        using var captionFont = new Font("Segoe UI", 9);
        using var text = new SolidBrush(Color.White);
        graphics.DrawString("Finished agents · static synthetic previews", titleFont, text, 18, 12);
        graphics.DrawString("Working / finished pairs · project-colored badges · 40% opacity · static examples", captionFont, text, 18, 40);
        for (var index = 0; index <= styles.Length; index++)
        {
            var allFinished = index == styles.Length;
            var style = allFinished ? LoadingIconStyle.Robot : styles[index];
            var side = index % 2 == 0 ? AgentIndicatorPosition.Right : AgentIndicatorPosition.Left;
            var card = new Rectangle(12 + index % 2 * 414, 70 + index / 2 * 108, 402, 100);
            using var background = new SolidBrush(TaskbarColor);
            graphics.FillRectangle(background, card);
            graphics.DrawString(allFinished ? "All finished · animation timer stopped" :
                $"{AgentIndicatorRenderer.Title(style)} · {side.ToString().ToLowerInvariant()}", captionFont, text, card.X + 12, card.Y + 8);
            using var menu = new ContextMenuStrip();
            using var widget = new TaskbarWidgetForm(menu, Screen.PrimaryScreen ?? Screen.AllScreens.First(), loadSettings: false);
            widget.ApplyDisplaySettings(DisplayStyle.Classic, true, true, LabelContentMode.Static, LabelPosition.Right, PercentagePosition.Center);
            widget.ApplyAgentSettings(true, false, style, side, AgentIndicatorMode.RepeatedIcons,
                useProjectColors: true, showProjectIcons: true);
            widget.SetSnapshot(snapshot);
            var finished = new WorkingTask("sample-finished", null, ProjectColorMap.ParseColor("purple"), new ProjectMarker("code-brackets"),
                "Example project", DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch.AddMinutes(2));
            widget.SetWorkingTasks([
                finished with { ThreadId = "sample-first", ProjectColor = ProjectColorMap.ParseColor("green"),
                    ProjectMarker = new ProjectMarker("code-brackets"), FinishedAt = allFinished ? finished.FinishedAt : null }, finished]);
            using var preview = widget.RenderPreview(TaskbarColor, 1.6f);
            graphics.DrawImageUnscaled(preview, card.X + 10, card.Y + 34);
        }
        gallery.Save(Path.Combine(outputDirectory, "finished-agents-gallery.png"), ImageFormat.Png);
        var robotStripWidth = AgentIndicatorRenderer.WidthFor(6, AgentIndicatorMode.RepeatedIcons);
        var robotSurfaceWidth = (int)Math.Ceiling(robotStripWidth * 1.6f);
        var robotCardWidth = robotSurfaceWidth + 56;
        using var robotPreview = new Bitmap(2 * (robotCardWidth + 12) + 12, 170);
        using var robotGraphics = Graphics.FromImage(robotPreview);
        robotGraphics.Clear(Color.FromArgb(20, 20, 22));
        robotGraphics.DrawString("Robot heads · normal / finished pairs · 40% opacity · static synthetic previews", captionFont, text, 18, 10);
        using var robotSurface = new Bitmap(robotSurfaceWidth, 68, PixelFormat.Format32bppPArgb);
        using (var surfaceGraphics = Graphics.FromImage(robotSurface))
        {
            surfaceGraphics.ScaleTransform(1.6f, 1.6f);
            var red = ProjectColorMap.ParseColor("red");
            var blue = AgentIndicatorRenderer.DefaultColor;
            var green = ProjectColorMap.ParseColor("green");
            AgentIndicatorRenderer.Draw(surfaceGraphics, new Rectangle(0, 0, robotStripWidth, 42), 6, LoadingIconStyle.Robot, 0.25f,
                AgentIndicatorMode.RepeatedIcons, synchronizeAnimations: true,
                projectColors: [red, red, blue, blue, green, green], finishedTasks: [false, true, false, true, false, true]);
        }
        for (var index = 0; index < 2; index++)
        {
            var card = new Rectangle(12 + index * (robotCardWidth + 12), 36, robotCardWidth, 122);
            using var background = new SolidBrush(index == 0 ? TaskbarColor : Color.FromArgb(230, 220, 205));
            using var foreground = new SolidBrush(index == 0 ? Color.White : Color.Black);
            robotGraphics.FillRectangle(background, card);
            robotGraphics.DrawString(index == 0 ? "Dark background" : "Light background", captionFont, foreground, card.X + 12, card.Y + 10);
            robotGraphics.DrawImageUnscaled(robotSurface, card.X + 28, card.Y + 40);
        }
        robotPreview.Save(Path.Combine(outputDirectory, "finished-robots-preview.png"), ImageFormat.Png);
    }

    private static void RenderTaskTooltipGallery(string outputDirectory, UsageSnapshot snapshot)
    {
        using var gallery = new Bitmap(840, 226);
        using var graphics = Graphics.FromImage(gallery);
        graphics.Clear(Color.FromArgb(20, 20, 22));
        using var titleFont = new Font("Segoe UI", 12, FontStyle.Bold);
        using var captionFont = new Font("Segoe UI", 9);
        using var text = new SolidBrush(Color.White);
        graphics.DrawString("Working agents · project and elapsed time", titleFont, text, 18, 12);
        graphics.DrawString("Static tooltip examples · synthetic project · native tooltip appearance follows Windows", captionFont, text, 18, 40);
        var now = DateTimeOffset.UnixEpoch.AddHours(1);
        int[] elapsedSeconds = [42, 135, 383];
        string[] captions = ["Below one minute", "One through five minutes", "Above five minutes"];
        for (var index = 0; index < elapsedSeconds.Length; index++)
        {
            var card = new Rectangle(12 + index * 276, 70, 264, 144);
            using var background = new SolidBrush(TaskbarColor);
            graphics.FillRectangle(background, card);
            graphics.DrawString(captions[index], captionFont, text, card.X + 12, card.Y + 8);
            var task = new WorkingTask("sample", null, ProjectColorMap.ParseColor("green"), ProjectMarker.Folder,
                "Example project", now.AddSeconds(-elapsedSeconds[index]));
            using var menu = new ContextMenuStrip();
            using var widget = new TaskbarWidgetForm(menu, Screen.PrimaryScreen ?? Screen.AllScreens.First(), loadSettings: false);
            widget.ApplyDisplaySettings(DisplayStyle.Classic, true, true, LabelContentMode.Static, LabelPosition.Right, PercentagePosition.Center);
            widget.ApplyAgentSettings(true, false, LoadingIconStyle.Robot, AgentIndicatorPosition.Right,
                AgentIndicatorMode.RepeatedIcons, useProjectColors: true, showProjectIcons: true);
            widget.SetSnapshot(snapshot);
            widget.SetWorkingTasks([task]);
            using var preview = widget.RenderPreview(TaskbarColor, 1.4f);
            graphics.DrawImageUnscaled(preview, card.X + 10, card.Y + 32);
            var tooltipBounds = new Rectangle(card.X + 12, card.Y + 100, 240, 30);
            using var tooltipBackground = new SolidBrush(SystemColors.Info);
            using var tooltipBorder = new Pen(SystemColors.InfoText);
            using var tooltipText = new SolidBrush(SystemColors.InfoText);
            graphics.FillRectangle(tooltipBackground, tooltipBounds);
            graphics.DrawRectangle(tooltipBorder, tooltipBounds);
            graphics.DrawString(task.ToTooltip(now), captionFont, tooltipText, tooltipBounds.X + 8, tooltipBounds.Y + 6);
        }
        gallery.Save(Path.Combine(outputDirectory, "task-tooltips-gallery.png"), ImageFormat.Png);
    }

    private static void RenderProjectColorGallery(string outputDirectory, UsageSnapshot snapshot, bool showProjectIcons = false)
    {
        using var gallery = new Bitmap(840, 360);
        using var graphics = Graphics.FromImage(gallery);
        graphics.Clear(Color.FromArgb(20, 20, 22));
        using var titleFont = new Font("Segoe UI", 12, FontStyle.Bold);
        using var captionFont = new Font("Segoe UI", 9);
        using var text = new SolidBrush(Color.White);
        graphics.DrawString(showProjectIcons ? "Working agents · project icon badges" : "Working agents · project colors", titleFont, text, 18, 12);
        graphics.DrawString("Three main tasks · sample green, yellow, and purple projects", captionFont, text, 18, 40);
        WorkingTask[] tasks =
        [
            new("sample-1", null, ProjectColorMap.ParseColor("green"), ProjectMarker.Folder),
            new("sample-2", null, ProjectColorMap.ParseColor("yellow"), new ProjectMarker("plane")),
            new("sample-3", null, ProjectColorMap.ParseColor("purple"), new ProjectMarker("wrench"))
        ];
        for (var row = 0; row < 2; row++)
            for (var column = 0; column < 2; column++)
            {
                var colored = column == 1;
                var side = row == 0 ? AgentIndicatorPosition.Right : AgentIndicatorPosition.Left;
                var card = new Rectangle(12 + column * 414, 70 + row * 138, 402, 126);
                using var background = new SolidBrush(TaskbarColor);
                graphics.FillRectangle(background, card);
                graphics.DrawString($"Project colors {(colored ? "on" : "off")} · {side.ToString().ToLowerInvariant()}",
                    captionFont, text, card.X + 12, card.Y + 8);
                using var menu = new ContextMenuStrip();
                using var widget = new TaskbarWidgetForm(menu, Screen.PrimaryScreen ?? Screen.AllScreens.First(), loadSettings: false);
                widget.ApplyDisplaySettings(DisplayStyle.Classic, true, true, LabelContentMode.Static, LabelPosition.Right, PercentagePosition.Center);
                widget.ApplyAgentSettings(true, false, LoadingIconStyle.Robot, side,
                    mode: AgentIndicatorMode.RepeatedIcons, useProjectColors: colored, showProjectIcons: showProjectIcons);
                widget.SetSnapshot(snapshot);
                widget.SetWorkingTasks(tasks);
                using var preview = widget.RenderPreview(TaskbarColor, 1.4f);
                graphics.DrawImageUnscaled(preview, card.X + 10, card.Y + 38);
            }
        gallery.Save(Path.Combine(outputDirectory, showProjectIcons ? "project-icons-gallery.png" : "project-colors-gallery.png"), ImageFormat.Png);
    }

    private static void RenderAgentLayoutGallery(string outputDirectory, UsageSnapshot snapshot)
    {
        using var gallery = new Bitmap(840, 360);
        using var graphics = Graphics.FromImage(gallery);
        graphics.Clear(Color.FromArgb(20, 20, 22));
        using var titleFont = new Font("Segoe UI", 12, FontStyle.Bold);
        using var captionFont = new Font("Segoe UI", 9);
        using var text = new SolidBrush(Color.White);
        graphics.DrawString("Working agents · display modes", titleFont, text, 18, 12);
        graphics.DrawString("Fixed large size · three main tasks · icons grow outward", captionFont, text, 18, 40);
        for (var row = 0; row < 2; row++)
            for (var column = 0; column < 2; column++)
            {
                var mode = column == 0 ? AgentIndicatorMode.IconAndNumber : AgentIndicatorMode.RepeatedIcons;
                var side = row == 0 ? AgentIndicatorPosition.Right : AgentIndicatorPosition.Left;
                var card = new Rectangle(12 + column * 414, 70 + row * 138, 402, 126);
                using var background = new SolidBrush(TaskbarColor);
                graphics.FillRectangle(background, card);
                var modeTitle = column == 0 ? "Icon + number" : "One icon per task";
                graphics.DrawString($"{modeTitle} · {side.ToString().ToLowerInvariant()}", captionFont, text, card.X + 12, card.Y + 8);
                using var menu = new ContextMenuStrip();
                using var widget = new TaskbarWidgetForm(menu, Screen.PrimaryScreen ?? Screen.AllScreens.First(), loadSettings: false);
                widget.ApplyDisplaySettings(DisplayStyle.Classic, true, true, LabelContentMode.Static, LabelPosition.Right, PercentagePosition.Center);
                widget.ApplyAgentSettings(true, false, LoadingIconStyle.Robot, side, mode);
                widget.SetSnapshot(snapshot);
                widget.SetWorkingAgentCount(3);
                using var preview = widget.RenderPreview(TaskbarColor, 1.4f);
                graphics.DrawImageUnscaled(preview, card.X + 10, card.Y + 38);
            }
        gallery.Save(Path.Combine(outputDirectory, "agent-layout-gallery.png"), ImageFormat.Png);
    }

    private static void RenderAgentGallery(string outputDirectory, UsageSnapshot snapshot)
    {
        var styles = Enum.GetValues<LoadingIconStyle>();
        var rows = (styles.Length + 1) / 2;
        using var gallery = new Bitmap(680, 70 + rows * 138 + 12);
        using var graphics = Graphics.FromImage(gallery);
        graphics.Clear(Color.FromArgb(20, 20, 22));
        using var titleFont = new Font("Segoe UI", 12, FontStyle.Bold);
        using var captionFont = new Font("Segoe UI", 9);
        using var titleBrush = new SolidBrush(Color.White);
        using var captionBrush = new SolidBrush(Color.FromArgb(170, 178, 190));
        graphics.DrawString("Working agents · agent icon options", titleFont, titleBrush, 18, 12);
        graphics.DrawString("Static synthetic previews · running count excludes finished shortcuts", captionFont, captionBrush, 18, 39);
        for (var index = 0; index < styles.Length; index++)
        {
            var card = new Rectangle(12 + index % 2 * 334, 70 + index / 2 * 138, 322, 126);
            using var brush = new SolidBrush(TaskbarColor);
            graphics.FillRectangle(brush, card);
            graphics.DrawString(AgentIndicatorRenderer.Title(styles[index]), captionFont, titleBrush, card.X + 12, card.Y + 8);
            using var menu = new ContextMenuStrip();
            using var widget = new TaskbarWidgetForm(menu, Screen.PrimaryScreen ?? Screen.AllScreens.First(), loadSettings: false);
            widget.ApplyDisplaySettings(DisplayStyle.Classic, true, true, LabelContentMode.Static, LabelPosition.Right, PercentagePosition.Center);
            widget.ApplyAgentSettings(true, false, styles[index], AgentIndicatorPosition.Right);
            widget.SetSnapshot(snapshot);
            widget.SetWorkingAgentCount(3);
            using var preview = widget.RenderPreview(TaskbarColor);
            graphics.DrawImage(preview, new Rectangle(card.X + 20, card.Y + 30, preview.Width, preview.Height));
            if (styles[index] == LoadingIconStyle.Robot)
            {
                preview.Save(Path.Combine(outputDirectory, "robot-head.png"), ImageFormat.Png);
            }
        }

        gallery.Save(Path.Combine(outputDirectory, "working-agents-gallery.png"), ImageFormat.Png);
    }

    private static void RenderRobotPortraitGallery(string outputDirectory)
    {
        var portraits = Enum.GetValues<LoadingIconStyle>().Where(RobotPortraits.Contains).ToArray();
        using var gallery = new Bitmap(840, 82 + (portraits.Length + 1) / 2 * 156);
        using var graphics = Graphics.FromImage(gallery);
        graphics.Clear(Color.FromArgb(20, 20, 22));
        using var titleFont = new Font("Segoe UI", 12, FontStyle.Bold);
        using var captionFont = new Font("Segoe UI", 9);
        graphics.DrawString("Robot portraits · static synthetic previews", titleFont, Brushes.White, 18, 12);
        graphics.DrawString("Folder behind agent · dark / light · working / finished · 100% and 200% rendering", captionFont, Brushes.White, 18, 40);
        for (var index = 0; index < portraits.Length; index++)
        {
            var x = 12 + index % 2 * 414;
            var y = 70 + index / 2 * 156;
            graphics.DrawString(AgentIndicatorRenderer.Title(portraits[index]), captionFont, Brushes.White, x + 8, y);
            for (var backgroundIndex = 0; backgroundIndex < 2; backgroundIndex++)
            {
                var card = new Rectangle(x + backgroundIndex * 198, y + 24, 192, 120);
                using var background = new SolidBrush(backgroundIndex == 0 ? TaskbarColor : Color.FromArgb(235, 239, 244));
                graphics.FillRectangle(background, card);
                foreach (var scale in new[] { 1f, 2f })
                {
                    var state = graphics.Save();
                    graphics.TranslateTransform(card.X + 8, card.Y + (scale == 1 ? 2 : 36));
                    graphics.ScaleTransform(scale, scale);
                    AgentIndicatorRenderer.Draw(graphics, new Rectangle(0, 0,
                        AgentIndicatorRenderer.WidthFor(2, AgentIndicatorMode.RepeatedIcons), 42), 2, portraits[index], 0.25f,
                        AgentIndicatorMode.RepeatedIcons, synchronizeAnimations: true,
                        projectColors: [ProjectColorMap.ParseColor("green"), ProjectColorMap.ParseColor("green")],
                        projectMarkers: [ProjectMarker.Folder, ProjectMarker.Folder], finishedTasks: [false, true]);
                    graphics.Restore(state);
                }
            }
        }
        gallery.Save(Path.Combine(outputDirectory, "robot-portraits-gallery.png"), ImageFormat.Png);
    }

    private static void RenderAgentStyleMenuPreview(string outputDirectory)
    {
        using var menu = new AgentIconStyleMenu(LoadingIconStyle.Astra, _ => { });
        var dropDown = menu.DropDown;
        dropDown.Size = dropDown.GetPreferredSize(Size.Empty);
        dropDown.CreateControl();
        dropDown.PerformLayout();
        using var preview = new Bitmap(dropDown.Width, dropDown.Height);
        dropDown.DrawToBitmap(preview, new Rectangle(Point.Empty, preview.Size));
        using var gallery = new Bitmap(Math.Max(340, preview.Width + 24), preview.Height + 64);
        using var graphics = Graphics.FromImage(gallery);
        graphics.Clear(TaskbarColor);
        using var captionFont = new Font("Segoe UI", 9);
        graphics.DrawString("Agent icon style · static menu preview", captionFont, Brushes.White, 12, 10);
        graphics.DrawImageUnscaled(preview, 12, 44);
        gallery.Save(Path.Combine(outputDirectory, "loading-icon-menu.png"), ImageFormat.Png);
    }

    private static void RenderGallery(
        string outputDirectory,
        DisplayStyle[] styles,
        UsageSnapshot snapshot,
        LabelContentMode labelMode,
        string galleryFileName,
        Action<Graphics, Rectangle, string, Bitmap> drawCard,
        bool exportIndividualStyles)
    {
        var rows = (int)Math.Ceiling(styles.Length / (double)ColumnCount);
        using var gallery = new Bitmap(CardWidth * ColumnCount, CardHeight * rows);
        using var galleryGraphics = Graphics.FromImage(gallery);
        galleryGraphics.Clear(Color.FromArgb(20, 20, 22));
        galleryGraphics.SmoothingMode = SmoothingMode.AntiAlias;

        var targetScreen = Screen.PrimaryScreen ?? Screen.AllScreens.First();
        for (var index = 0; index < styles.Length; index++)
        {
            var style = styles[index];
            using var menu = new ContextMenuStrip();
            using var widget = new TaskbarWidgetForm(menu, targetScreen, loadSettings: false);
            widget.ApplyDisplaySettings(
                style,
                showLabels: true,
                showPercentages: true,
                labelMode,
                LabelPosition.Right,
                PercentagePosition.Center);
            widget.SetSnapshot(snapshot);
            using var preview = widget.RenderPreview(TaskbarColor);

            var column = index % ColumnCount;
            var row = index / ColumnCount;
            var card = new Rectangle(column * CardWidth, row * CardHeight, CardWidth, CardHeight);
            drawCard(galleryGraphics, card, StyleTitle(style), preview);

            if (exportIndividualStyles)
            {
                var fileName = $"style-{style.ToString().ToLowerInvariant()}.png";
                preview.Save(Path.Combine(outputDirectory, fileName), ImageFormat.Png);
            }
        }

        gallery.Save(Path.Combine(outputDirectory, galleryFileName), ImageFormat.Png);
    }

    private static string StyleTitle(DisplayStyle style) => style switch
    {
        DisplayStyle.HighContrast => "High contrast",
        DisplayStyle.Pencil => "Pencil sketch",
        _ => style.ToString()
    };

    private static void DrawCard(Graphics graphics, Rectangle card, string title, Bitmap preview)
    {
        using var cardBrush = new SolidBrush(Color.FromArgb(31, 32, 36));
        using var borderPen = new Pen(Color.FromArgb(57, 59, 65));
        graphics.FillRectangle(cardBrush, card);
        graphics.DrawRectangle(borderPen, card.X, card.Y, card.Width - 1, card.Height - 1);

        using var titleFont = new Font("Segoe UI", 11, FontStyle.Bold, GraphicsUnit.Point);
        using var titleBrush = new SolidBrush(Color.FromArgb(235, 235, 238));
        graphics.DrawString(title, titleFont, titleBrush, card.X + 14, card.Y + 10);

        var scale = 0.8f;
        var width = (int)Math.Round(preview.Width * scale);
        var height = (int)Math.Round(preview.Height * scale);
        var destination = new Rectangle(
            card.X + card.Width - width - 14,
            card.Y + (card.Height - height) / 2,
            width,
            height);
        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        graphics.DrawImage(preview, destination);
    }

    private static void DrawCountdownCard(Graphics graphics, Rectangle card, string title, Bitmap preview)
    {
        using var cardBrush = new SolidBrush(Color.FromArgb(31, 32, 36));
        using var borderPen = new Pen(Color.FromArgb(57, 59, 65));
        graphics.FillRectangle(cardBrush, card);
        graphics.DrawRectangle(borderPen, card.X, card.Y, card.Width - 1, card.Height - 1);

        using var titleFont = new Font("Segoe UI", 11, FontStyle.Bold, GraphicsUnit.Point);
        using var titleBrush = new SolidBrush(Color.FromArgb(235, 235, 238));
        graphics.DrawString(title, titleFont, titleBrush, card.X + 14, card.Y + 7);

        const float scale = 0.7f;
        var width = (int)Math.Round(preview.Width * scale);
        var height = (int)Math.Round(preview.Height * scale);
        var destination = new Rectangle(
            card.X + (card.Width - width) / 2,
            card.Bottom - height - 6,
            width,
            height);
        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        graphics.DrawImage(preview, destination);
    }
}
