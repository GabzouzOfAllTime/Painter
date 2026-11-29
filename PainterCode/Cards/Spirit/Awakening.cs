using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Spirits;

namespace Painter.PainterCode.Cards.Spirits;

public class Awakening() : PainterCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self), ISpiritTargeted
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Max", 10M)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars["Max"].UpgradeValueBy(5M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var kind = await SpiritChoice.Pick(choiceContext, this.Owner);
        if (kind == null) return;
        int current = SpiritsPower.InkOf(this.Owner, kind.Value);
        SpiritsPower.AddInk(this.Owner, kind.Value, Math.Min(current, this.DynamicVars["Max"].IntValue));
    }
}
