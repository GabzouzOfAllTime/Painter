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
using Painter.PainterCode.Spirits;
using Painter.PainterCode.Character;

namespace Painter.PainterCode.Cards.Spirits;

public class ThreeBeasts() : PainterCard(3, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [PainterKeywords.SpiritTurtle, PainterKeywords.SpiritTiger, PainterKeywords.SpiritHeron, CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CalculationBaseVar(14M),
        new ExtraDamageVar(1M),
        new CalculationExtraVar(1M),
        new DynamicVar("Cards", 2M),
        new DynamicVar("HeronInk", 4M),
        // dégâts = base + encre du Tigre × bonus ; bloc = base + encre de la Tortue × bonus (recalculés en direct)
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) =>
            (decimal)(Math.Max(0, SpiritsPower.InkOf(card.Owner, SpiritKind.Tiger)) / 2)),
        new CalculatedBlockVar(ValueProp.Move).WithMultiplier((card, _) =>
            (decimal)(Math.Max(0, SpiritsPower.InkOf(card.Owner, SpiritKind.Turtle)) / 2))
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars.CalculationBase.UpgradeValueBy(5M);
        this.DynamicVars["Cards"].UpgradeValueBy(1M);
        this.RemoveKeyword(CardKeyword.Exhaust);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(this.DynamicVars.CalculatedDamage).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).WithHitFx(VfxCmd.slashPath).Execute(choiceContext);
        await CreatureCmd.GainBlock(this.Owner.Creature, this.DynamicVars.CalculatedBlock.Calculate(null), ValueProp.Move, cardPlay);
        await CardPileCmd.Draw(choiceContext, this.DynamicVars["Cards"].BaseValue, this.Owner);
        await SpiritsPower.Invoke(choiceContext, this.Owner, SpiritKind.Tiger, this);
        await SpiritsPower.Invoke(choiceContext, this.Owner, SpiritKind.Turtle, this);
        int heron = await SpiritsPower.Invoke(choiceContext, this.Owner, SpiritKind.Heron, this);
        if (heron > 0)
        {
            int extra = heron / this.DynamicVars["HeronInk"].IntValue;
            if (extra > 0) await CardPileCmd.Draw(choiceContext, extra, this.Owner);
        }
    }
}
