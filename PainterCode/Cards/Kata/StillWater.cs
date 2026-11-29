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

public class StillWater() : PainterCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Retain", 1M)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars["Retain"].UpgradeValueBy(1M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<StillWaterPower>(choiceContext, this.Owner.Creature, this.DynamicVars["Retain"].BaseValue, this.Owner.Creature, this);
    }
}
