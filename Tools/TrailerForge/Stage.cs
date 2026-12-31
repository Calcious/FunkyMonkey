/// <summary>The night sky of the title screen with Funky's portrait, put together from the same pictures.</summary>
public static class Stage
{
    private static Picture Art(string name) => Picture.Load(Program.Root + "Assets/Art/Title/Resources/Title/title_" + name + ".png");
    private static readonly Picture sky = Art("sky"), far = Art("far"), funky = Art("funky");

    public static void Draw(Picture p, double t)
    {
        p.Draw(sky, (sky.W - 640) / 2, Math.Max(0, (sky.H - 360) / 2), 640, 360, 0, 0, 3);
        p.Draw(far, (far.W - 640) / 2, 0, 640, far.H, 0, 1080 - far.H * 3 + 120, 3);
    }
}
