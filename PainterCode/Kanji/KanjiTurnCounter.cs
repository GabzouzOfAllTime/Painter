namespace Painter.PainterCode.Kanji;

/// <summary>Compteurs gardés en mémoire (pas de pouvoir) : Kanji joués ce tour, combos du combat, debuff infligé ce tour.</summary>
public static class KanjiTurnCounter
{
    /// <summary>Nombre de Kanji joués ce tour. Sert à Crashing Stroke / Flame Crescendo.</summary>
    public static int Count { get; private set; }

    /// <summary>Nombre de combos de Kanji déclenchés durant ce combat. Sert à Grand Flourish.</summary>
    public static int ComboCount { get; private set; }

    /// <summary>Un ennemi a reçu un debuff (de ta part) ce tour-ci. Sert à Wild Brushstroke.</summary>
    public static bool DebuffedThisTurn { get; private set; }

    /// <summary>Bonsai niv. 3 : la prochaine carte Kanji coûte 0 (armé par un combo, consommé par le Kanji suivant, remis à zéro en fin de tour).</summary>
    public static bool FreeKanji { get; private set; }

    public static void SetFreeKanji(bool value) => FreeKanji = value;

    public static void Add() => Count++;
    public static void AddCombo() => ComboCount++;
    public static void MarkDebuff() => DebuffedThisTurn = true;

    /// <summary>À appeler à la fin de chaque tour du joueur.</summary>
    public static void Reset()
    {
        Count = 0;
        DebuffedThisTurn = false;
        FreeKanji = false;
    }

    /// <summary>À appeler au tout début du combat.</summary>
    public static void ResetCombat()
    {
        Reset();
        ComboCount = 0;
    }
}
