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

public class MountainStance() : PainterCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [PainterKeywords.Yama];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(9M, ValueProp.Move)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars.Block.UpgradeValueBy(5M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await KanjiEffects.Play(KanjiType.Yama, this.Owner, choiceContext);
        await CreatureCmd.GainBlock(this.Owner.Creature, this.DynamicVars.Block, cardPlay);
    }
}
