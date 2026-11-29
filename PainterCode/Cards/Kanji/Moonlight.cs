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

public class Moonlight() : PainterCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [PainterKeywords.Tsuki];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(7M, ValueProp.Move)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars.Block.UpgradeValueBy(4M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await KanjiEffects.Play(KanjiType.Tsuki, this.Owner, choiceContext);
        await CreatureCmd.GainBlock(this.Owner.Creature, this.DynamicVars.Block, cardPlay);
        await CardPileCmd.Draw(choiceContext, 1M, this.Owner);
    }
}
