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

/// <summary>Reprend une carte de la défausse en main ; elle coûte 0 ce tour.</summary>
public class SecondDraft() : PainterCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override void OnUpgrade() => this.EnergyCost.UpgradeBy(-1);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var discard = PileType.Discard.GetPile(this.Owner);
        if (discard.Cards.Count == 0) return;
        var prefs = new CardSelectorPrefs(this.SelectionScreenPrompt, 1);
        var picked = (await CardSelectCmd.FromCombatPile(choiceContext, discard, this.Owner, prefs)).FirstOrDefault();
        if (picked == null) return;
        await CardPileCmd.Add(picked, PileType.Hand, CardPilePosition.Bottom, null, false);
        picked.SetToFreeThisTurn();
    }
}
