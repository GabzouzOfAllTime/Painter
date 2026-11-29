using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using Painter.PainterCode.Character;

namespace Painter.PainterCode.Powers;

/// <summary>Amount = nombre de cartes Kanji (mot-clé Yama / Kaze / Hi / Tsuki) que tu peux conserver (Retain) à la fin du tour.
/// S'il y a plus de candidates que Amount, le joueur choisit lesquelles.</summary>
public sealed class StillWaterPower : PainterPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private static bool IsKanjiCard(CardModel c) =>
        c.Keywords.Contains(PainterKeywords.Yama) || c.Keywords.Contains(PainterKeywords.Kaze)
        || c.Keywords.Contains(PainterKeywords.Hi) || c.Keywords.Contains(PainterKeywords.Tsuki);

    public override async Task BeforeFlush(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player) return;
        var hand = player.PlayerCombatState?.Hand.Cards;
        if (hand == null) return;

        // Les cartes déjà conservées (Retain) ne comptent pas dans la limite
        var candidates = hand.Where(c => IsKanjiCard(c) && !c.Keywords.Contains(CardKeyword.Retain)).ToList();
        int n = Math.Min((int)Amount, candidates.Count);
        if (n <= 0) return;

        IEnumerable<CardModel> chosen = candidates;
        if (candidates.Count > n)
        {
            // à vérifier : LocString(table, clé) et signature de FromHand (filtre)
            var prefs = new CardSelectorPrefs(new LocString("cards", "PAINTER-STILL_WATER.selectionScreenPrompt"), n, n);
            chosen = await CardSelectCmd.FromHand(choiceContext, player, prefs, c => candidates.Contains(c), this);
        }
        foreach (var card in chosen) card.GiveSingleTurnRetain();
    }
}
