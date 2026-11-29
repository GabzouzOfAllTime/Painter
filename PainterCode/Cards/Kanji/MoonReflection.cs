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

public class MoonReflection() : PainterCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [PainterKeywords.Tsuki];

    protected override void OnUpgrade()
    {
        this.AddKeyword(CardKeyword.Retain);   // à vérifier : nom exact de la méthode
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await KanjiEffects.Play(KanjiType.Tsuki, this.Owner, choiceContext);
        await PowerCmd.Apply<MoonReflectionPower>(choiceContext, this.Owner.Creature, 1M, this.Owner.Creature, this);
    }
}
