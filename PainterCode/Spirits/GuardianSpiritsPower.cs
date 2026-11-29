using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Powers;

namespace Painter.PainterCode.Spirits;

/// <summary>Amount = Block par Esprit. À la fin de ton tour, gagne Amount × (nb d'Esprits) Block.</summary>
public sealed class GuardianSpiritsPower : PainterPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public int Total => Owner?.Player != null ? (int)Amount * SpiritsPower.Count(Owner.Player) : 0;

    public override int DisplayAmount => Total;

    public void RefreshDisplay() => InvokeDisplayAmountChanged();

    // Avant les effets des cartes en main (Wither, etc.) : le Block est gagné d'abord
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != Owner.Side || Total <= 0) return;
        Flash();
        await CreatureCmd.GainBlock(Owner, Total, ValueProp.Unpowered, null);
    }
}
