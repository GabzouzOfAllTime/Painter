using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Character;
using Painter.PainterCode.Kanji;
using Painter.PainterCode.Powers;

namespace Painter.PainterCode.Cards.KanjiCards;

public class Tailwind() : PainterCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust, PainterKeywords.Kaze];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Ink", 1M)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars["Ink"].UpgradeValueBy(2M);   // 1 -> 3 Ink ; + choix du Kanji (voir OnPlay)
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        KanjiType type = KanjiType.Kaze;
        if (this.IsUpgraded)
        {
            // Amélioré : choix entre Yama, Kaze et Hi
            var cs = this.CombatState!;
            var options = new List<CardModel>
            {
                cs.CreateCard<KanjiYama>(this.Owner),
                cs.CreateCard<KanjiKaze>(this.Owner),
                cs.CreateCard<KanjiHi>(this.Owner)
            };
            var chosen = await CardSelectCmd.FromChooseACardScreen(choiceContext, options, this.Owner);
            type = chosen switch
            {
                KanjiYama => KanjiType.Yama,
                KanjiHi   => KanjiType.Hi,
                _         => KanjiType.Kaze
            };
        }
        await KanjiEffects.Play(type, this.Owner, choiceContext);
        await BonsaiPower.Gain(this.Owner, this.DynamicVars["Ink"].IntValue, choiceContext);
        await CardPileCmd.Draw(choiceContext, 1M, this.Owner);
    }
}
