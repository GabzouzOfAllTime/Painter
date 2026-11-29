using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Painter.PainterCode.Powers;
using Painter.PainterCode.Visuals;

namespace Painter.PainterCode.Kata;

/// <summary>Les 3 mouvements d'un kata, dans l'ordre. Après Kyu, on repart à Jo.</summary>
public enum KataStage { Jo = 0, Ha = 1, Kyu = 2 }

public static class KataEffects
{
    /// <summary>Mouvement actuel. Sans aucun pouvoir de mouvement, le Peintre est en Jo (garde).</summary>
    public static KataStage Current(Player owner)
    {
        var c = owner.Creature;
        if (c.HasPower<HaPower>()) return KataStage.Ha;
        if (c.HasPower<KyuPower>()) return KataStage.Kyu;
        return KataStage.Jo;
    }

    public static bool Is(Player owner, KataStage stage) => Current(owner) == stage;

    /// <summary>À appeler quand le bonus d'une carte vient de se déclencher : passe au mouvement suivant.</summary>
    public static async Task Advance(Player owner, PlayerChoiceContext ctx)
    {
        var cur = Current(owner);
        var next = (KataStage)(((int)cur + 1) % 3);
        await MoveTo(owner, next, ctx, completed: cur == KataStage.Kyu);
    }

    /// <summary>Passe directement au mouvement choisi (Kata Pivot). Ne compte pas comme un kata terminé.</summary>
    public static async Task Jump(Player owner, KataStage target, PlayerChoiceContext ctx)
    {
        if (Current(owner) == target) return;
        await MoveTo(owner, target, ctx, completed: false);
    }

    private static async Task MoveTo(Player owner, KataStage next, PlayerChoiceContext ctx, bool completed)
    {
        var c = owner.Creature;
        var cur = Current(owner);

        PowerModel? old = cur switch
        {
            KataStage.Jo => c.GetPower<JoPower>(),
            KataStage.Ha  => c.GetPower<HaPower>(),
            _               => c.GetPower<KyuPower>(),
        };
        if (old is not null) await PowerCmd.Remove(old);

        switch (next)
        {
            case KataStage.Jo: await PowerCmd.Apply<JoPower>(ctx, c, 1, c, null); break;
            case KataStage.Ha:  await PowerCmd.Apply<HaPower>(ctx, c, 1, c, null); break;
            case KataStage.Kyu:  await PowerCmd.Apply<KyuPower>(ctx, c, 1, c, null); break;
        }

        // Kata terminé (Kyu déclenché) : Endless Kata
        if (completed)
            await EndlessKataPower.OnComplete(owner, ctx);
        // Entrée en Ha : Rising Blade
        if (next == KataStage.Ha)
            await RisingBladePower.OnEnter(owner, ctx);

        // Change la pose du Peintre selon le nouveau mouvement
        PainterPose.Sync(c);
    }

    /// <summary>Optionnel : affiche Jo dès le début du combat (sinon il apparaît au premier mouvement).</summary>
    public static async Task EnsureStart(Player owner, PlayerChoiceContext ctx)
    {
        var c = owner.Creature;
        if (!c.HasPower<JoPower>() && !c.HasPower<HaPower>() && !c.HasPower<KyuPower>())
            await PowerCmd.Apply<JoPower>(ctx, c, 1, c, null);
        PainterPose.Sync(c);
    }
}
