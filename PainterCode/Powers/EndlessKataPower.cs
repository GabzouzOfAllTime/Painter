using System;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Character;
using Painter.PainterCode.Kata;

namespace Painter.PainterCode.Powers;

/// <summary>Amount = énergie et cartes. Chaque fois que tu termines un Kata (Kyu déclenché), gagne Amount énergie et pioche Amount carte(s) (appelé par KataEffects.Advance).</summary>
public sealed class EndlessKataPower : PainterPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public static async Task OnComplete(Player owner, PlayerChoiceContext ctx)
    {
        var p = owner.Creature.GetPower<EndlessKataPower>();
        if (p == null) return;
        p.Flash();
        await PlayerCmd.GainEnergy(p.Amount, owner);
        await CardPileCmd.Draw(ctx, p.Amount, owner);
    }
}
