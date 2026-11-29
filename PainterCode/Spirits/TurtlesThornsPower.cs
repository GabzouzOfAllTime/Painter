using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Powers;

namespace Painter.PainterCode.Spirits;

/// <summary>Épines : quand une attaque te touche, inflige Total dégâts à l'attaquant (Amount + 1 par 2 encre de la Tortue).</summary>
public sealed class TurtlesThornsPower : PainterPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>Total réel : Amount + (encre de l'esprit / 2). Recalculé à chaque usage.</summary>
    public int Total
    {
        get
        {
            int ink = Owner?.Player != null ? SpiritsPower.InkOf(Owner.Player, SpiritKind.Turtle) : -1;
            return (int)Amount + Math.Max(0, ink) / 2;
        }
    }

    public override int DisplayAmount => Total;

    /// <summary>Appelé quand l'encre de l'esprit change, pour mettre à jour l'affichage.</summary>
    public void RefreshDisplay() => InvokeDisplayAmountChanged();

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result,
                                                   ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner || dealer == null || dealer == Owner || !props.IsPoweredAttack()) return;
        Flash();
        await CreatureCmd.Damage(choiceContext, new[] { dealer }, Total, ValueProp.Unpowered, Owner);
    }
}
