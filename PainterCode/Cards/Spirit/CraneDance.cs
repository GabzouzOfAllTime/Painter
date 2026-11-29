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

public class CraneDance() : PainterCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [PainterKeywords.SpiritHeron, CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Energy", 2M),
        new DynamicVar("Cards", 2M),
        new DynamicVar("InkPer", 3M)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars["Cards"].UpgradeValueBy(1M);
        this.DynamicVars["InkPer"].UpgradeValueBy(-1M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayerCmd.GainEnergy(this.DynamicVars["Energy"].BaseValue, this.Owner);
        await CardPileCmd.Draw(choiceContext, this.DynamicVars["Cards"].BaseValue, this.Owner);
        int ink = await SpiritsPower.Invoke(choiceContext, this.Owner, SpiritKind.Heron, this);
        if (ink > 0)
        {
            int extra = ink / this.DynamicVars["InkPer"].IntValue;
            if (extra > 0) await CardPileCmd.Draw(choiceContext, extra, this.Owner);
        }
    }
}
