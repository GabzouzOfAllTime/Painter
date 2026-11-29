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
using Painter.PainterCode.Extensions;

namespace Painter.PainterCode.Cards.KataCards;

/// <summary>
/// 0 coût, Exhaust (amélioration : sans Exhaust). Choisis un mouvement du kata (Jo, Ha ou Kyu) et passes-y directement.
/// Le mouvement actuel n'est pas proposé. Déclenche Rising Blade (Ha) / Still Water (Jo) comme une entrée normale.
/// </summary>
public class KataPivot() : PainterCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override void OnUpgrade() => this.RemoveKeyword(CardKeyword.Exhaust);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var combat = this.CombatState;
        if (combat == null) return;
        var cur = KataEffects.Current(this.Owner);

        var options = new List<CardModel>();
        if (cur != KataStage.Jo) options.Add(combat.CreateCard<KataChoiceJo>(this.Owner));
        if (cur != KataStage.Ha)  options.Add(combat.CreateCard<KataChoiceHa>(this.Owner));
        if (cur != KataStage.Kyu)  options.Add(combat.CreateCard<KataChoiceKyu>(this.Owner));

        var chosen = await CardSelectCmd.FromChooseACardScreen(choiceContext, options, this.Owner);
        var target = chosen switch
        {
            KataChoiceJo => KataStage.Jo,
            KataChoiceHa  => KataStage.Ha,
            KataChoiceKyu  => KataStage.Kyu,
            _ => (KataStage?)null
        };
        if (target != null)
            await KataEffects.Jump(this.Owner, target.Value, choiceContext);
    }
}
