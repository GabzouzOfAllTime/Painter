using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Character;
using Painter.PainterCode.Kanji;
using Painter.PainterCode.Powers;

namespace Painter.PainterCode.Cards.KanjiCards;

public class EmberRain() : PainterCard(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(7M, ValueProp.Move),
        new DynamicVar("Bonus", 4M)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(2M);
        this.DynamicVars["Bonus"].UpgradeValueBy(2M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        decimal total = this.DynamicVars.Damage.BaseValue
            + (this.Owner.Creature.HasPower<HiPower>() ? this.DynamicVars["Bonus"].BaseValue : 0M);
        await DamageCmd.Attack(total).FromCard(this, cardPlay)
            .TargetingAllOpponents(this.CombatState!).WithHitFx(VfxCmd.slashPath).Execute(choiceContext);
    }
}
