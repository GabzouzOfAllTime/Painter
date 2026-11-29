using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using Painter.PainterCode.Powers;

namespace Painter.PainterCode.Kanji;

/// <summary>Crée un token kanji dans la main du joueur (avec Conserver si Scroll Case est actif).</summary>
public static class KanjiTokens
{
    public static async Task Create<T>(Player owner) where T : CardModel
    {
        var combatState = owner.Creature.CombatState;
        if (combatState is null) return;

        var card = combatState.CreateCard<T>(owner);

        // à vérifier : nom exact de la méthode qui ajoute un mot-clé à une carte
        if (owner.Creature.HasPower<ScrollCasePower>())
            card.AddKeyword(CardKeyword.Retain);

        await CardPileCmd.AddGeneratedCardsToCombat(new List<CardModel> { card }, PileType.Hand, owner);
    }
}