using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Powers;
using Painter.PainterCode.Spirits;

namespace Painter.PainterCode.Cards.Spirits;

public class Libation() : PainterCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self), ISpiritTargeted
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Ink", 3M),
        new DynamicVar("Transfer", 1M)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars["Ink"].UpgradeValueBy(1M);
        this.DynamicVars["Transfer"].UpgradeValueBy(1M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await BonsaiPower.Gain(this.Owner, this.DynamicVars["Ink"].IntValue, choiceContext);
        var kind = await SpiritChoice.Pick(choiceContext, this.Owner);
        if (kind != null) await SpiritsPower.Transfer(this.Owner, kind.Value, this.DynamicVars["Transfer"].IntValue);
    }
}
