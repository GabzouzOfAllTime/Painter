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

public class FlowingReturn() : PainterCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [PainterKeywords.Kyu, PainterKeywords.Jo];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(8M, ValueProp.Move),
        new DynamicVar("Cards", 2M),
        new DynamicVar("Energy", 1M)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars.Block.UpgradeValueBy(3M);
        this.DynamicVars["Cards"].UpgradeValueBy(1M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        bool active = KataEffects.Is(this.Owner, KataStage.Kyu) || KataEffects.Is(this.Owner, KataStage.Jo);   // double posture
        await CreatureCmd.GainBlock(this.Owner.Creature, this.DynamicVars.Block, cardPlay);
        if (active)
        {
            await CardPileCmd.Draw(choiceContext, this.DynamicVars["Cards"].BaseValue, this.Owner);
            await PlayerCmd.GainEnergy(this.DynamicVars["Energy"].BaseValue, this.Owner);
            await KataEffects.Advance(this.Owner, choiceContext);
        }
    }
}
