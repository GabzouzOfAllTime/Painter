using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Painter.PainterCode.Visuals;

namespace Painter.PainterCode.Spirits;

/// <summary>
/// Choisir un esprit invoqué (cartes de transfert) : on clique directement sur l'esprit, avec une flèche
/// de ciblage comme pour un ennemi (voir SpiritView.PickTarget). Un seul esprit invoqué = choix automatique.
/// </summary>
public static class SpiritChoice
{
    public static async Task<SpiritKind?> Pick(PlayerChoiceContext ctx, Player owner)
    {
        var p = SpiritsPower.Of(owner);
        if (p == null) return null;

        var kinds = SpiritInfo.All.Where(p.IsSummoned).ToList();
        if (kinds.Count == 0) return null;
        if (kinds.Count == 1) return kinds[0];

        // Esprit déjà choisi à la flèche au moment de jouer la carte (SpiritTargeting)
        var pending = SpiritTargeting.Pending;
        SpiritTargeting.Pending = null;
        if (pending != null && kinds.Contains(pending.Value)) return pending;

        return await SpiritView.PickTarget(owner, kinds);
    }
}
