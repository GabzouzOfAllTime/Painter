using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Kanji;
using Painter.PainterCode.Powers;

namespace Painter.PainterCode.Cards.KanjiCards;

public class FourSeasons() : PainterCard(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override void OnUpgrade()
    {
        this.EnergyCost.UpgradeBy(-1);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await KanjiTokens.Create<KanjiYama>(this.Owner);
        await KanjiTokens.Create<KanjiKaze>(this.Owner);
        await KanjiTokens.Create<KanjiHi>(this.Owner);
        await KanjiTokens.Create<KanjiTsuki>(this.Owner);
    }
}
