using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Powers;

namespace Painter.PainterCode.Cards.Neutral;

/// <summary>Améliore une carte de la main (toute la main si améliorée) pour le combat.</summary>
public class TouchUp() : PainterCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override void OnUpgrade() { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (this.IsUpgraded)
        {
            var all = PileType.Hand.GetPile(this.Owner).Cards.Where(c => c.IsUpgradable).ToList();
            CardCmd.Upgrade(all, CardPreviewStyle.HorizontalLayout);
        }
        else
        {
            var picked = await CardSelectCmd.FromHandForUpgrade(choiceContext, this.Owner, this);
            if (picked != null) CardCmd.Upgrade(picked, CardPreviewStyle.HorizontalLayout);
        }
    }
}
