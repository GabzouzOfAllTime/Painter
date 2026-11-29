namespace Painter.PainterCode.Spirits;

public enum SpiritKind { Turtle = 0, Tiger = 1, Heron = 2, Dragon = 3 }

public static class SpiritInfo
{
    public static readonly SpiritKind[] All = { SpiritKind.Turtle, SpiritKind.Tiger, SpiritKind.Heron, SpiritKind.Dragon };

    public static string Name(SpiritKind k) => k switch
    {
        SpiritKind.Turtle => "Ink Turtle", SpiritKind.Tiger => "Ink Tiger", SpiritKind.Heron => "Ink Heron", _ => "Ink Dragon"
    };

    // Glyphe provisoire affiché tant qu'on n'a pas les illustrations
    public static string Glyph(SpiritKind k) => k switch
    {
        SpiritKind.Turtle => "亀", SpiritKind.Tiger => "虎", SpiritKind.Heron => "鷺", _ => "龍"
    };
}
