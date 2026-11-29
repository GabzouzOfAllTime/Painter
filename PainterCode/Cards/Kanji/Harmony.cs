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

public class Harmony() : PainterCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Ink", 3M)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars["Ink"].UpgradeValueBy(1M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<HarmonyPower>(choiceContext, this.Owner.Creature, this.DynamicVars["Ink"].BaseValue, this.Owner.Creature, this);
    }
}
