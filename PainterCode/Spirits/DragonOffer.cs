using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Painter.PainterCode.Cards.Spirits;

namespace Painter.PainterCode.Spirits;

/// <summary>Dragon's Wisdom : propose 3 cartes d'esprit au hasard, ajoute les choisies à la main (coût 0 ce tour).</summary>
public static class DragonOffer
{
    // Cartes proposées (pas de cartes Dragon, pas de ThreeBeasts)
    private static readonly Func<Player, CardModel>[] Pool =
    {
        p => p.Creature.CombatState!.CreateCard<ProtectionOfTheTurtle>(p),
        p => p.Creature.CombatState!.CreateCard<TurtlesThorns>(p),
        p => p.Creature.CombatState!.CreateCard<MirrorShell>(p),
        p => p.Creature.CombatState!.CreateCard<TigerStrike>(p),
        p => p.Creature.CombatState!.CreateCard<StripesOfInk>(p),
        p => p.Creature.CombatState!.CreateCard<PredatorsArmament>(p),
        p => p.Creature.CombatState!.CreateCard<HeronDance>(p),
        p => p.Creature.CombatState!.CreateCard<HeronsGaze>(p),
        p => p.Creature.CombatState!.CreateCard<CraneDance>(p),
    };

    // À améliorer : utiliser le RNG du jeu au lieu de System.Random (cohérence multi / seed)
    private static readonly Random Rng = new();

    /// <summary>Propose 3 cartes d'esprit (améliorées si <paramref name="upgraded"/>) ; le joueur en choisit <paramref name="choices"/> (max 3),
    /// elles sont ajoutées à la main et coûtent 0 ce tour. L'écran de choix du jeu accepte 3 cartes maximum.</summary>
    public static async Task Run(PlayerChoiceContext ctx, Player owner, int choices, bool upgraded)
    {
        if (owner.Creature.CombatState == null) return;
        var picks = Pool.OrderBy(_ => Rng.Next()).Take(3).Select(f => f(owner)).ToList();
        if (upgraded)
        {
            foreach (var c in picks)
            {
                if (!c.IsUpgradable) continue;
                c.UpgradeInternal();          // à vérifier : API d'amélioration d'une carte hors pile
                c.FinalizeUpgradeInternal();
            }
        }
        for (int i = 0; i < Math.Max(1, choices) && picks.Count > 0; i++)
        {
            var chosen = await CardSelectCmd.FromChooseACardScreen(ctx, picks, owner);
            if (chosen == null) break;
            picks.Remove(chosen);
            chosen.SetToFreeThisTurn();
            await CardPileCmd.AddGeneratedCardsToCombat(new List<CardModel> { chosen }, PileType.Hand, owner);
        }
    }
}
