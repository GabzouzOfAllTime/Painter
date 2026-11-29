using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using Painter.PainterCode.Character;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Kanji;
using Painter.PainterCode.Resources;

namespace Painter.PainterCode.Powers;

/// <summary>
/// Bonsai d'encre. L'encre elle-même est stockée dans InkResource (ressource de coût, comme les étoiles) ;
/// ce pouvoir est appliqué UNE fois au tour 1 (montant 1) et ne fait que :
///  - afficher l'encre actuelle (DisplayAmount) et le niveau (description par palier),
///  - porter les bonus par niveau.
/// </summary>
public sealed class BonsaiPower : PainterPowerBase
{
    public const int MaxInk = InkResource.MaxInk;                       // 30
    public static readonly int[] Thresholds = { 4, 8, 12, 18, 26 };    // niveaux 1..5

    public override PowerType Type => PowerType.Buff;
    // Counter : l'UI n'affiche le nombre (DisplayAmount = encre) que pour ce type de cumul ; le pouvoir n'est appliqué qu'une fois
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Ink", 0M),
        new DynamicVar("Max", (decimal)MaxInk),
        new DynamicVar("Next", (decimal)Thresholds[0])
    ];
    
    // ---------- État lu depuis la ressource ----------

    private int Ink => CurrentInk(Owner?.Player);
    public int Stage => StageFor(Ink);
    public static int NextThreshold(int ink)
    {
        foreach (var t in Thresholds) if (t > ink) return t;
        return MaxInk;   // niveau 5 atteint
    }
    public override int DisplayAmount => Ink;

    protected override string SmartDescriptionLocKey => $"{Id.Entry}.stage{Stage}.smartDescription";

    // ---------- API statique utilisée par les cartes ----------

    private static InkResource? Res(Player? player) => player?.PlayerCombatState?.GetResource<InkResource>();

    public static int CurrentInk(Player? player) => Res(player)?.Amount ?? 0;

    public static int StageFor(int ink)
    {
        int stage = 0;
        foreach (var t in Thresholds) if (ink >= t) stage++;
        return stage;
    }

    public static int CurrentStage(Player? player) => StageFor(CurrentInk(player));

    /// <summary>Génère de l'encre (l'excédent au-delà de 30 est perdu).</summary>
    public static async Task Gain(Player owner, int amount, PlayerChoiceContext? ctx = null)
    {
        var res = Res(owner);
        if (res == null || amount <= 0) return;

        int before = res.Amount;
        res.Gain(amount);

        // Living Ink : chaque gain d'encre réel donne du blocage
        if (res.Amount > before)
        {
            var living = owner.Creature.GetPower<LivingInkPower>();
            if (living != null)
                await CreatureCmd.GainBlock(owner.Creature, living.Amount, ValueProp.Unpowered, null);
        }
    }

    /// <summary>Appelé par InkResource à chaque changement d'encre : met à jour l'icône du pouvoir.</summary>
    public static void Refresh(Player owner)
    {
        owner.Creature.GetPower<BonsaiPower>()?.RefreshDisplay();
    }

    private void RefreshDisplay()
    {
        DynamicVars["Ink"].BaseValue = Ink;   // à vérifier : BaseValue modifiable sur DynamicVar
        DynamicVars["Next"].BaseValue = NextThreshold(Ink);
        InvokeDisplayAmountChanged();
        Flash();
    }

    // ---------- Bonus par niveau (bonus Kanji) ----------
    // Niv. 1 : jouer un Kanji donne 1 Block et inflige 1 dégât à tous les ennemis  -> KanjiEffects.Play
    // Niv. 2 : début de tour : choisis 1 Kanji parmi 2 (aléatoires) qui devient actif -> AfterPlayerTurnStart
    // Niv. 3 : après un combo, ta prochaine carte Kanji coûte 0                      -> KanjiEffects.Play + TryModifyEnergyCostInCombat
    // Niv. 4 : +1 énergie au début de chaque tour                                    -> AfterEnergyReset
    // Niv. 5 : un combo déclenche aussi les 2 autres combos du Kanji joué            -> KanjiEffects.Play

    // Niveau >= 2 : "Graine" - au début du tour, on choisit 1 Kanji parmi 2 qui devient actif (si aucun n'est actif)
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player || Stage < 2) return;
        await KanjiEffects.Seed(player, choiceContext);
    }

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner)) return;
        KanjiTurnCounter.Reset();          // remise à zéro du compteur de Kanji du tour (et du debuff du tour)
        await Task.CompletedTask;
    }

    // Wild Brushstrike : mémorise qu'un ennemi a reçu un debuff de ta part ce tour-ci
    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (amount > 0 && power.Type == PowerType.Debuff && applier == Owner && power.Owner != Owner
            && !KanjiTurnCounter.DebuffedThisTurn)
        {
            KanjiTurnCounter.MarkDebuff();
            var hand = Owner.Player?.PlayerCombatState?.Hand.Cards;
            if (hand != null) foreach (var c in hand) c.InvokeEnergyCostChanged();
        }
        await Task.CompletedTask;
    }

    private static bool IsKanjiCard(CardModel card)
    {
        var k = card.Keywords;
        return k.Contains(PainterKeywords.Yama) || k.Contains(PainterKeywords.Kaze)
            || k.Contains(PainterKeywords.Hi) || k.Contains(PainterKeywords.Tsuki);
    }

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (card.Owner != Owner.Player) return false;

        // Niveau >= 3 : après un combo, la prochaine carte Kanji coûte 0
        if (Stage >= 3 && KanjiTurnCounter.FreeKanji && IsKanjiCard(card))
        {
            modifiedCost = 0M;
            return originalCost > 0M;
        }

        // Cartes "coûte 1 de moins par Kanji joué ce tour"
        if (card is IKanjiCostReduction)
        {
            modifiedCost = Math.Max(0M, originalCost - KanjiTurnCounter.Count);
            return modifiedCost != originalCost;
        }

        // Cartes "coûte 1 de moins par combo de Kanji déclenché ce combat"
        if (card is IComboCostReduction)
        {
            modifiedCost = Math.Max(0M, originalCost - KanjiTurnCounter.ComboCount);
            return modifiedCost != originalCost;
        }

        // Cartes "coûte 1 de moins si un ennemi a reçu un debuff ce tour-ci"
        if (card is IDebuffCostReduction)
        {
            if (!KanjiTurnCounter.DebuffedThisTurn) return false;
            modifiedCost = Math.Max(0M, originalCost - 1M);
            return modifiedCost != originalCost;
        }

        return false;
    }

    // Niveau >= 4 : +1 énergie au début de chaque tour (pas au moment où le niveau est atteint)
    public override async Task AfterEnergyReset(Player player)
    {
        if (player != Owner.Player || Stage < 4) return;
        Flash();
        await PlayerCmd.GainEnergy(1M, player);
    }
}
