using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Painter.PainterCode.Powers;

namespace Painter.PainterCode.Kanji;

/// <summary>Effets des pouvoirs Resonance et Harmony, appelés par KanjiEffects.Play.</summary>
public static class ComboBonuses
{
    /// <summary>Nombre de fois que l'effet d'un combo se déclenche (2 avec Resonance).</summary>
    public static int Repeats(Player owner) => owner.Creature.HasPower<ResonancePower>() ? 2 : 1;

    /// <summary>Après un combo : Harmony donne de l'encre.</summary>
    public static async Task AfterCombo(Player owner, PlayerChoiceContext ctx)
    {
        var harmony = owner.Creature.GetPower<HarmonyPower>();
        if (harmony != null) await BonsaiPower.Gain(owner, (int)harmony.Amount, ctx);
    }
}
