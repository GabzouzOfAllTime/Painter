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

/// <summary>Attaque, puis remet une carte de la défausse sur le dessus de la pioche.</summary>
public class Retouch() : PainterCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(9M, ValueProp.Move)];

    protected override void OnUpgrade() => this.DynamicVars.Damage.UpgradeValueBy(3M);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).WithHitFx(VfxCmd.slashPath).Execute(choiceContext);
        var discard = PileType.Discard.GetPile(this.Owner);
        if (discard.Cards.Count == 0) return;
        var prefs = new CardSelectorPrefs(this.SelectionScreenPrompt, 1);
        var picked = (await CardSelectCmd.FromCombatPile(choiceContext, discard, this.Owner, prefs)).FirstOrDefault();
        if (picked != null)
            await CardPileCmd.Add(picked, PileType.Draw, CardPilePosition.Top, null, false);
    }
}
