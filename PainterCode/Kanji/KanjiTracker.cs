using Painter.PainterCode.Kanji;

public enum KanjiCombo
{
    MontagneVent,  // 山 + 風
    MontagneFeu,   // 山 + 火
    MontagneLune,  // 山 + 月
    VentFeu,       // 風 + 火
    VentLune,      // 風 + 月
    FeuLune        // 火 + 月
}

public static class KanjiTracker
{
    // Kanji en attente (null = état à 0)
    private static KanjiType? _pending;

    public static KanjiType? Pending => _pending;

    public static void Reset() => _pending = null;

    /// <summary>
    /// Enregistre le kanji joué. Retourne le combo déclenché, ou null.
    /// </summary>
    public static KanjiCombo? Apply(KanjiType incoming)
    {
        // Aucun état : on sauvegarde
        if (_pending is null)
        {
            _pending = incoming;
            return null;
        }

        // Même kanji : rien ne se passe, l'état reste
        if (_pending == incoming)
            return null;

        // Kanji différent : combo, et retour à 0
        var combo = GetCombo(_pending.Value, incoming);
        _pending = null;
        return combo;
    }

    // L'ordre de jeu n'a pas d'importance (山 puis 風 = 風 puis 山)
    public static KanjiCombo GetCombo(KanjiType a, KanjiType b)
    {
        var first  = a < b ? a : b;
        var second = a < b ? b : a;

        return (first, second) switch
        {
            (KanjiType.Yama, KanjiType.Kaze)  => KanjiCombo.MontagneVent,
            (KanjiType.Yama, KanjiType.Hi)    => KanjiCombo.MontagneFeu,
            (KanjiType.Yama, KanjiType.Tsuki) => KanjiCombo.MontagneLune,
            (KanjiType.Kaze, KanjiType.Hi)    => KanjiCombo.VentFeu,
            (KanjiType.Kaze, KanjiType.Tsuki) => KanjiCombo.VentLune,
            (KanjiType.Hi,   KanjiType.Tsuki) => KanjiCombo.FeuLune,
            _ => throw new System.InvalidOperationException("Combo inconnu")
        };
    }
}