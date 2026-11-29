using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Powers;

namespace Painter.PainterCode.Spirits;

/// <summary>Amount = pourcentage de base. Total = Amount + 1 % par encre de l'esprit Tigre.
/// Gagne du Block égal à Total % des dégâts d'attaque non bloqués infligés.</summary>
public sealed class PredatorsArmamentPower : PainterPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>Pourcentage réel : Amount + encre du Tigre. Recalculé à chaque usage.</summary>
    public int Total
    {
        get
        {
            int ink = Owner?.Player != null ? SpiritsPower.InkOf(Owner.Player, SpiritKind.Tiger) : -1;
            return (int)Amount + Math.Max(0, ink);
        }
    }

    public override int DisplayAmount => Total;

    /// <summary>Appelé quand l'encre de l'esprit change, pour mettre à jour l'affichage.</summary>
    public void RefreshDisplay() => InvokeDisplayAmountChanged();

    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result,
                                                ValueProp props, Creature target, CardModel? cardSource)
    {
        if (dealer != Owner || !props.IsPoweredAttack() || result.UnblockedDamage <= 0) return;
        int block = (int)Math.Ceiling(result.UnblockedDamage * Total / 100.0);
        if (block <= 0) return;
        Flash();
        await CreatureCmd.GainBlock(Owner, block, ValueProp.Unpowered, null);
    }
}
