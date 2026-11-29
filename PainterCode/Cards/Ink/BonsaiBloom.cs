using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Powers;

namespace Painter.PainterCode.Cards.Ink;

public class BonsaiBloom() : PainterCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Cards", 1M),
        new DynamicVar("Level", 3M)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars["Cards"].UpgradeValueBy(1M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardPileCmd.Draw(choiceContext, this.DynamicVars["Cards"].BaseValue, this.Owner);
        if (BonsaiPower.CurrentStage(this.Owner) >= this.DynamicVars["Level"].IntValue)
            await PlayerCmd.GainEnergy(1M, this.Owner);
    }
}
