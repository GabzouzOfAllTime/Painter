namespace Painter.PainterCode.Kanji;

public enum KanjiType { Yama, Kaze, Hi, Tsuki }

public static class KanjiTypeExtensions
{
    public static string Glyph(this KanjiType k) => k switch
    {
        KanjiType.Yama  => "山",
        KanjiType.Kaze  => "風",
        KanjiType.Hi    => "火",
        KanjiType.Tsuki => "月",
        _ => "?"
    };
}