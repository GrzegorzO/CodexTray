using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace CodexTray;

internal static class RobotPortraits
{
    internal const int FrameSize = 128;
    internal const int FrameCount = 16;
    internal const int PlaybackFrameCount = FrameCount * 2 - 2;
    internal const int FrameMilliseconds = 150;
    internal const int CycleMilliseconds = PlaybackFrameCount * FrameMilliseconds;
    private const int Columns = 4;

    // Decode once; keep the small embedded atlases for the process lifetime.
    // No disk reads, downloads, or image-generation requests occur at runtime.
    private static readonly Dictionary<LoadingIconStyle, Lazy<Bitmap>> Atlases = new()
    {
        [LoadingIconStyle.Astra] = new(() => Load("astra")),
        [LoadingIconStyle.Mimo] = new(() => Load("mimo")),
        [LoadingIconStyle.Forge] = new(() => Load("forge")),
        [LoadingIconStyle.Reaper] = new(() => Load("reaper")),
        [LoadingIconStyle.Kite] = new(() => Load("kite"))
    };

    internal static bool Contains(LoadingIconStyle style) => Atlases.ContainsKey(style);

    internal static int FrameIndex(float phase)
    {
        if (!float.IsFinite(phase)) { return 0; }
        var step = Math.Min(PlaybackFrameCount - 1, (int)((phase - MathF.Floor(phase)) * PlaybackFrameCount));
        // Reverse at each end without repeating endpoints or jumping 15 -> 0.
        return step < FrameCount ? step : PlaybackFrameCount - step;
    }

    internal static void Draw(Graphics graphics, RectangleF destination, LoadingIconStyle style, float phase)
    {
        var atlas = Atlases[style].Value;
        var frame = FrameIndex(phase);
        var state = graphics.Save();
        PointF[] corners = [new(destination.Left, destination.Top), new(destination.Right, destination.Top),
            new(destination.Left, destination.Bottom)];
        graphics.TransformPoints(CoordinateSpace.Device, CoordinateSpace.World, corners);
        for (var index = 0; index < corners.Length; index++)
        {
            // Equivalent left/right slot transforms can differ by a few float
            // bits. Stabilize device coordinates before GDI+ samples the atlas.
            corners[index] = new PointF(MathF.Round(corners[index].X * 256) / 256,
                MathF.Round(corners[index].Y * 256) / 256);
        }
        graphics.ResetTransform();
        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        graphics.DrawImage(atlas, corners, new RectangleF(frame % Columns * FrameSize,
            frame / Columns * FrameSize, FrameSize, FrameSize), GraphicsUnit.Pixel);
        graphics.Restore(state);
    }

    private static Bitmap Load(string name)
    {
        using var stream = typeof(RobotPortraits).Assembly.GetManifestResourceStream($"CodexTray.assets.robots.{name}.png")
            ?? throw new InvalidOperationException($"Missing embedded robot portrait: {name}");
        using var source = new Bitmap(stream);
        if (source.Width != Columns * FrameSize || source.Height != Columns * FrameSize)
        {
            throw new InvalidOperationException($"Invalid robot portrait dimensions: {name}");
        }
        // Detach from the stream and convert alpha once, rather than per icon/frame.
        return source.Clone(new Rectangle(0, 0, source.Width, source.Height), PixelFormat.Format32bppPArgb);
    }
}
