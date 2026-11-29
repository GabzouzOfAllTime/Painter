using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Kanji;

namespace Painter.PainterCode.Cards.KanjiCards;

/// <summary>0 coût. Choisis un Kanji (山 風 火 月) et gagne-le, puis inflige 10 dégâts par TYPE de debuff présent dans le combat (ennemis + joueur, sans compter les cumuls)
/// (le Kanji est joué AVANT le calcul : un combo qui applique Faible / Vulnérable compte).</summary>
public class ReckoningStrike() : PainterCard(0, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CalculationBaseVar(0M),
        new ExtraDamageVar(7M),
        // dégâts = 10 × nombre de types de debuff distincts parmi tous les ennemis et le joueur
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, target) =>
            (decimal)DebuffTypes(card))
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars.ExtraDamage.UpgradeValueBy(3M);
    }

    // Infobulle sous la carte : "N Debuffs : weak, vulnerable, ..." (dynamique, recalculée à l'affichage)
    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            var names = ActiveDebuffs(this).Select(p => p.Title.GetFormattedText()).Distinct().ToList();
            var title = new LocString("cards", "PAINTER-RECKONING_STRIKE.debuffTip.title");
            title.Add("Count", names.Count);
            var desc = new LocString("cards", "PAINTER-RECKONING_STRIKE.debuffTip.description");
            desc.Add("List", names.Count == 0 ? "-" : string.Join(", ", names));
            return [new HoverTip(title, desc)];
        }
    }

    private static IEnumerable<PowerModel> ActiveDebuffs(CardModel card)
    {
        var all = new List<MegaCrit.Sts2.Core.Entities.Creatures.Creature>();
        if (card.Owner?.Creature != null) all.Add(card.Owner.Creature);
        if (card.CombatState != null) all.AddRange(card.CombatState.Enemies);
        return all.SelectMany(c => c.Powers).Where(p => p.Type == PowerType.Debuff)
            .GroupBy(p => p.Id.Entry).Select(g => g.First());
    }

    private static int DebuffTypes(CardModel card)
    {
        var all = new List<MegaCrit.Sts2.Core.Entities.Creatures.Creature> { card.Owner.Creature };
        if (card.CombatState != null) all.AddRange(card.CombatState.Enemies);
        return all.SelectMany(c => c.Powers).Where(p => p.Type == PowerType.Debuff)
            .Select(p => p.Id.Entry).Distinct().Count();
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var combat = this.CombatState;
        if (combat == null) return;

        // L'écran de choix accepte 3 cartes maximum : on propose 3 des 4 Kanji au hasard.
        var options = new List<CardModel>
        {
            combat.CreateCard<KanjiYama>(this.Owner),
            combat.CreateCard<KanjiKaze>(this.Owner),
            combat.CreateCard<KanjiHi>(this.Owner),
            combat.CreateCard<KanjiTsuki>(this.Owner),
        };
        options = options.OrderBy(_ => Random.Shared.Next()).Take(3).ToList();
        var chosen = await CardSelectCmd.FromChooseACardScreen(choiceContext, options, this.Owner);
        var kanji = chosen switch
        {
            KanjiYama => KanjiType.Yama,
            KanjiKaze => KanjiType.Kaze,
            KanjiHi => KanjiType.Hi,
            KanjiTsuki => KanjiType.Tsuki,
            _ => (KanjiType?)null
        };
        if (kanji != null)
            await KanjiEffects.Play(kanji.Value, this.Owner, choiceContext);

        // calcul APRES le Kanji (un combo peut avoir ajouté un debuff)
        decimal total = DebuffTypes(this) * this.DynamicVars.ExtraDamage.BaseValue;
        if (total <= 0M) return;
        await DamageCmd.Attack(total).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).WithHitFx(VfxCmd.slashPath).Execute(choiceContext);
    }
}
