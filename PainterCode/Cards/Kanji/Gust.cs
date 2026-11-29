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

public class Gust() : PainterCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [PainterKeywords.Kaze];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Cards", 3M)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars["Cards"].UpgradeValueBy(1M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await KanjiEffects.Play(KanjiType.Kaze, this.Owner, choiceContext);
        await CardPileCmd.Draw(choiceContext, this.DynamicVars["Cards"].BaseValue, this.Owner);
    }
}
