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

public class BottomlessWell() : PainterCard(1, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Ink", 2M),
        new DynamicVar("Transfer", 1M),
        new DynamicVar("Spread", 1M)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars["Ink"].UpgradeValueBy(1M);       // 2 -> 3
        this.DynamicVars["Transfer"].UpgradeValueBy(1M);  // 1 -> 2 (réparti)
        this.DynamicVars["Spread"].UpgradeValueBy(1M);    // 1 -> 2 Esprits
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var power = await PowerCmd.Apply<BottomlessWellPower>(choiceContext, this.Owner.Creature, this.DynamicVars["Ink"].BaseValue, this.Owner.Creature, this);
        power?.AddTransfer(this.DynamicVars["Transfer"].IntValue, this.DynamicVars["Spread"].IntValue);
    }
}
