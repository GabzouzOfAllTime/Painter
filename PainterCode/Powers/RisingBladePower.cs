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

/// <summary>Amount = dégâts. Chaque fois que tu entres en Ha, inflige Amount dégâts à tous les ennemis (appelé par KataEffects.Advance).</summary>
public sealed class RisingBladePower : PainterPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public static async Task OnEnter(Player owner, PlayerChoiceContext ctx)
    {
        var p = owner.Creature.GetPower<RisingBladePower>();
        var combat = owner.Creature.CombatState;
        if (p == null || combat == null) return;
        p.Flash();
        await CreatureCmd.Damage(ctx, combat.HittableEnemies, p.Amount, ValueProp.Unpowered, owner.Creature);
    }
}
