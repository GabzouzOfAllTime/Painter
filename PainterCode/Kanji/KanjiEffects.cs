using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Cards;
using Painter.PainterCode.Powers;
using Painter.PainterCode.Visuals;

namespace Painter.PainterCode.Kanji;

public static class KanjiEffects
{
    private const int WeakAmount = 1;
    private const int VulnerableAmount = 1;
    private const int BlockAmount = 8;
    private const int DrawAmount = 1;
    private const int DamageAmount = 8;
    private const int InkAmount = 4;

public static async Task Play(KanjiType kanji, Player owner, PlayerChoiceContext choiceContext)
{
    var creature = owner.Creature;
    KanjiTurnCounter.Add();
    KanjiTurnCounter.SetFreeKanji(false);   // Bonsai niv. 3 : le Kanji gratuit est consommé par ce Kanji
    // les coûts dépendent du nombre de Kanji joués : on rafraîchit les cartes en main
    var hand = owner.PlayerCombatState?.Hand.Cards;
    if (hand != null) foreach (var c in hand) c.InvokeEnergyCostChanged();
    // Bonsai niv. 1 : jouer un Kanji donne 1 Block et inflige 1 dégât à tous les ennemis
    if (BonsaiPower.CurrentStage(owner) >= 1)
    {
        await CreatureCmd.GainBlock(creature, 1M, ValueProp.Unpowered, null);
        if (creature.CombatState is { } cs1)
            await CreatureCmd.Damage(choiceContext, cs1.HittableEnemies, 1, ValueProp.Unpowered, creature);
    }
    // Sécurité : si un kanji est en attente sans son Power (combat précédent
    // interrompu, par exemple), on repart de zéro
    var stale = KanjiTracker.Pending;
    if (stale is not null && !HasKanjiPower(creature, stale.Value))
        KanjiTracker.Reset();

    var pending = KanjiTracker.Pending;
    var combo = KanjiTracker.Apply(kanji);

    if (combo is not null)
    {
        KanjiTurnCounter.AddCombo();   // compteur de combos du combat (Grand Flourish)
        if (BonsaiPower.CurrentStage(owner) >= 3) KanjiTurnCounter.SetFreeKanji(true);   // niv. 3 : prochain Kanji gratuit
        if (owner.PlayerCombatState?.Hand.Cards is { } handCards) foreach (var hc in handCards) hc.InvokeEnergyCostChanged();
        // Combo : le kanji en attente est consommé, le nouveau n'est pas ajouté
        await RemoveKanjiPower(creature, pending!.Value, choiceContext);

        // Bonsai niv. 5 : le Kanji joué déclenche aussi ses 2 autres combos
        var combos = new List<KanjiCombo> { combo.Value };
        if (BonsaiPower.CurrentStage(owner) >= 5)
            foreach (var other in new[] { KanjiType.Yama, KanjiType.Kaze, KanjiType.Hi, KanjiType.Tsuki })
                if (other != kanji && other != pending!.Value)
                    combos.Add(KanjiTracker.GetCombo(kanji, other));

        // Resonance : l'effet du combo se déclenche deux fois
        int times = ComboBonuses.Repeats(owner);
        for (int i = 0; i < times; i++)
            foreach (var c in combos)
                await Resolve(c, owner, choiceContext);

        // Harmony : gagne de l'encre après un combo
        await ComboBonuses.AfterCombo(owner, choiceContext);
    }
    else if (pending is null)
    {
        // Premier kanji du tour : on l'affiche
        await AddKanjiPower(creature, kanji, choiceContext);
    }
    // Même kanji rejoué : rien ne change

    // Met à jour l'affichage des Kanji au-dessus du personnage
    KanjiView.Sync(creature);
}

/// <summary>Bonsai niv. 2 "Graine" : choisis 1 Kanji parmi 2 tirés au hasard ; il devient actif (sans carte, sans bonus de niveau 1).</summary>
public static async Task Seed(Player owner, PlayerChoiceContext choiceContext)
{
    if (KanjiTracker.Pending is not null) return;   // un Kanji est déjà actif
    var combat = owner.Creature.CombatState;
    if (combat == null) return;

    var options = new List<CardModel>
    {
        combat.CreateCard<KanjiYama>(owner),
        combat.CreateCard<KanjiKaze>(owner),
        combat.CreateCard<KanjiHi>(owner),
        combat.CreateCard<KanjiTsuki>(owner),
    };
    options = options.OrderBy(_ => Random.Shared.Next()).Take(2).ToList();
    var chosen = await CardSelectCmd.FromChooseACardScreen(choiceContext, options, owner);
    KanjiType? kanji = chosen switch
    {
        KanjiYama => KanjiType.Yama,
        KanjiKaze => KanjiType.Kaze,
        KanjiHi   => KanjiType.Hi,
        KanjiTsuki => KanjiType.Tsuki,
        _ => null
    };
    if (kanji == null) return;

    KanjiTracker.Apply(kanji.Value);   // devient le Kanji en attente
    await AddKanjiPower(owner.Creature, kanji.Value, choiceContext);
    KanjiView.Sync(owner.Creature);
}

private static async Task AddKanjiPower(Creature c, KanjiType k, PlayerChoiceContext ctx)
{
    switch (k)
    {
        case KanjiType.Yama:  await PowerCmd.Apply<YamaPower>(ctx, c, 1, c, null); break;
        case KanjiType.Kaze:  await PowerCmd.Apply<KazePower>(ctx, c, 1, c, null); break;
        case KanjiType.Hi:    await PowerCmd.Apply<HiPower>(ctx, c, 1, c, null); break;
        case KanjiType.Tsuki: await PowerCmd.Apply<TsukiPower>(ctx, c, 1, c, null); break;
    }
}

private static async Task RemoveKanjiPower(Creature c, KanjiType k, PlayerChoiceContext ctx)
{
    PowerModel? power = k switch
    {
        KanjiType.Yama  => c.GetPower<YamaPower>(),   // à vérifier
        KanjiType.Kaze  => c.GetPower<KazePower>(),
        KanjiType.Hi    => c.GetPower<HiPower>(),
        KanjiType.Tsuki => c.GetPower<TsukiPower>(),
        _ => null
    };
    if (power is not null)
        await PowerCmd.Remove(power); // à vérifier
}

private static bool HasKanjiPower(Creature c, KanjiType k) => k switch
{
    KanjiType.Yama  => c.GetPower<YamaPower>() is not null,
    KanjiType.Kaze  => c.GetPower<KazePower>() is not null,
    KanjiType.Hi    => c.GetPower<HiPower>() is not null,
    KanjiType.Tsuki => c.GetPower<TsukiPower>() is not null,
    _ => false
};


    private static async Task Resolve(KanjiCombo combo, Player owner, PlayerChoiceContext choiceContext)
    {
        var combatState = owner.Creature.CombatState;
        if (combatState is null) return; // pas de combat en cours : rien à faire

        var enemies = combatState.HittableEnemies;

        int weak = WeakAmount, vuln = VulnerableAmount, block = BlockAmount, damage = DamageAmount;

        switch (combo)
        {
            case KanjiCombo.MontagneVent: // Faible sur tous les ennemis
                foreach (var enemy in enemies)
                    await PowerCmd.Apply<WeakPower>(choiceContext, enemy, weak, owner.Creature, null);
                break;

            case KanjiCombo.MontagneFeu: // Vulnérable sur tous les ennemis
                foreach (var enemy in enemies)
                    await PowerCmd.Apply<VulnerablePower>(choiceContext, enemy, vuln, owner.Creature, null);
                break;

            case KanjiCombo.MontagneLune: // +8 bloc, fixe
                await CreatureCmd.GainBlock(owner.Creature, block, ValueProp.Unpowered, null);
                break;

            case KanjiCombo.VentLune: // pioche 1 carte
                await CardPileCmd.Draw(choiceContext, DrawAmount, owner);
                break;

            case KanjiCombo.FeuLune: // 8 dégâts fixes à tous les ennemis
                await CreatureCmd.Damage(choiceContext, enemies, damage,
                    ValueProp.Unpowered, owner.Creature);
                break;
            
            case KanjiCombo.VentFeu: // gagne de l'encre
                await BonsaiPower.Gain(owner, InkAmount, choiceContext);
                break;
        }
    }
}