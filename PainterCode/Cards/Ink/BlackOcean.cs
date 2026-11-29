using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Powers;
using Painter.PainterCode.Spirits;

namespace Painter.PainterCode.Cards.Ink;

/// <summary>0 coût. Gagne de l'encre, puis en transfère une partie à un Esprit au choix.</summary>
public class BlackOcean() : PainterCard(0, CardType.Skill, CardRarity.Rare, TargetType.Self), ISpiritTargeted
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Ink", 5M),
        new DynamicVar("Transfer", 3M)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars["Ink"].UpgradeValueBy(3M);       // 5 -> 8
        this.DynamicVars["Transfer"].UpgradeValueBy(2M);  // 3 -> 5
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await BonsaiPower.Gain(this.Owner, this.DynamicVars["Ink"].IntValue, choiceContext);
        var kind = await SpiritChoice.Pick(choiceContext, this.Owner);
        if (kind != null) await SpiritsPower.Transfer(this.Owner, kind.Value, this.DynamicVars["Transfer"].IntValue);
    }
}
