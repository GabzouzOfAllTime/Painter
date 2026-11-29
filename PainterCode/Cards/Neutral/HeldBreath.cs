using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Character;
using Painter.PainterCode.Kanji;
using Painter.PainterCode.Kata;

namespace Painter.PainterCode.Cards.Neutral;

/// <summary>Bloc, +1 énergie au prochain tour, et garde (Retain) N cartes de la main pour ce tour.</summary>
public class HeldBreath() : PainterCard(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(8M, ValueProp.Move),
        new DynamicVar("Retain", 2M)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars.Block.UpgradeValueBy(3M);
        this.DynamicVars["Retain"].UpgradeValueBy(1M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(this.Owner.Creature, this.DynamicVars.Block, cardPlay);
        await PowerCmd.Apply<EnergyNextTurnPower>(choiceContext, this.Owner.Creature, 1M, this.Owner.Creature, this);

        int max = this.DynamicVars["Retain"].IntValue;
        int inHand = this.Owner.PlayerCombatState?.Hand.Cards.Count ?? 0;
        if (inHand == 0) return;
        var prefs = new CardSelectorPrefs(this.SelectionScreenPrompt, Math.Min(max, inHand), Math.Min(max, inHand));
        var picked = await CardSelectCmd.FromHand(choiceContext, this.Owner, prefs, null, this);
        foreach (var card in picked)
            CardCmd.ApplySingleTurnRetain(card);
    }
}
