using System;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Painter.PainterCode.Powers;

/// <summary>Amount = dégâts ET Block par stack de debuff. Chaque fois que tu appliques un debuff à un ennemi :
/// Amount × (stacks appliqués) dégâts à cet ennemi et autant de Block pour toi.</summary>
public sealed class UnbrokenFormPower : PainterPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (amount <= 0 || power.Type != PowerType.Debuff || applier != Owner || power.Owner == Owner
            || power.Owner.IsDead)
            return;

        decimal value = Amount * amount;
        Flash();
        await CreatureCmd.Damage(choiceContext, new[] { power.Owner }, value, ValueProp.Unpowered, Owner);
        await CreatureCmd.GainBlock(Owner, value, ValueProp.Unpowered, null);
    }
}
