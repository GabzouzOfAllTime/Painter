using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Kanji;
using Painter.PainterCode.Kata;
using Painter.PainterCode.Powers;
using Painter.PainterCode.Character;

namespace Painter.PainterCode.Cards.KataCards;

public class FinalCut() : PainterCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [PainterKeywords.Kyu];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(9M, ValueProp.Move),
        new DamageVar("Bonus", 5M, ValueProp.Move)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(3M);
        this.DynamicVars["Bonus"].UpgradeValueBy(3M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        bool active = KataEffects.Is(this.Owner, KataStage.Kyu);
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        decimal dmg = this.DynamicVars.Damage.BaseValue + (active ? this.DynamicVars["Bonus"].BaseValue : 0M);
        await DamageCmd.Attack(dmg).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).WithHitFx(VfxCmd.slashPath).Execute(choiceContext);
        if (active)
        {
            await KataEffects.Advance(this.Owner, choiceContext);
        }
    }
}
