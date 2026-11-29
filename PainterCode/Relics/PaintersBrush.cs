using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Painter.PainterCode.Character;
using Painter.PainterCode.Kanji;
using Painter.PainterCode.Kata;
using Painter.PainterCode.Powers;
using Painter.PainterCode.Extensions;
using BaseLib.Extensions;
using Painter.PainterCode.Visuals;

namespace Painter.PainterCode.Relics;

[Pool(typeof(PainterRelicPool))]
public sealed class PaintersBrush : CustomRelicModel
{
    private string IconName => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png";

    public override string PackedIconPath => IconName.RelicImagePath();               // à vérifier
    protected override string PackedIconOutlinePath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".RelicImagePath(); // à vérifier
    protected override string BigIconPath => IconName.BigRelicImagePath(); 
    
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(this.Owner.Creature)) return;
        int turn = this.Owner.PlayerCombatState.TurnNumber;
        if (turn > 2) return;

        var c = this.Owner.Creature;

        if (turn == 1)
        {
            KanjiTurnCounter.ResetCombat();   // compteurs de Kanji / combos / debuff
            KanjiTracker.Reset();             // aucun Kanji en attente au début du combat

            // Tableau à l'étape 0 (montant interne 1)
            await PowerCmd.Apply<BonsaiPower>(choiceContext, c, 1, c, null);
            BonsaiView.Sync(c);
            KanjiView.Sync(c);                // Kanji affichés au-dessus du personnage

            // Kata : affiche Jo (garde) dès le début du combat
            await KataEffects.EnsureStart(this.Owner, choiceContext);
        }

        // 2 encres au début de chacun de tes 2 premiers tours
        await BonsaiPower.Gain(this.Owner, 2, choiceContext);
    }
}