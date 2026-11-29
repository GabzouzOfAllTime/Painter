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

public class SpiritCircle() : PainterCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Cards", 1M),
        new DynamicVar("Needed", 2M)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars["Needed"].UpgradeValueBy(-1M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardPileCmd.Draw(choiceContext, this.DynamicVars["Cards"].BaseValue, this.Owner);
        if (SpiritsPower.Count(this.Owner) >= this.DynamicVars["Needed"].IntValue)
            await PlayerCmd.GainEnergy(1M, this.Owner);
    }
}
