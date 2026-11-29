using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Painter.PainterCode.Powers;

/// <summary>
/// Debuff (durée en tours). Affaibli : +25 % de dégâts d'attaque subis. Vulnérable : -15 % de dégâts infligés.
/// Additif avec Vulnérable/Affaibli : on corrige le multiplicateur pour que les pourcentages s'additionnent.
/// </summary>
public sealed class MixedColorsPower : PainterPowerBase
{
    private const decimal VulnBase = 1.5M;   // Vulnerable du jeu : x1.5
    private const decimal WeakBase = 0.75M;  // Weak du jeu : x0.75

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyDamageMultiplicative(
        Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (!props.IsPoweredAttack()) return 1M;
        decimal m = 1M;
        // Ennemi affaibli : prend +25 % des attaques
        if (target == Owner && Owner.GetPower<WeakPower>() != null)
        {
            decimal vuln = Owner.GetPower<VulnerablePower>() != null ? VulnBase : 1M;
            m *= (vuln + 0.25M) / vuln;
        }
        // Ennemi vulnérable : inflige -15 %
        if (dealer == Owner && Owner.GetPower<VulnerablePower>() != null)
        {
            decimal weak = Owner.GetPower<WeakPower>() != null ? WeakBase : 1M;
            m *= (weak - 0.15M) / weak;
        }
        return m;
    }

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner)) await PowerCmd.TickDownDuration(this);
    }
}
