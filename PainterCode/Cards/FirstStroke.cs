using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Character;
using Painter.PainterCode.Kanji;
using Painter.PainterCode.Powers;

namespace Painter.PainterCode.Cards;

/// <summary>
/// Carte de base : choisir un Kanji parmi Yama / Kaze / Hi, et gagner du blocage.
/// Sert d'introduction à la mécanique Kanji et à ses combos.
/// </summary>
public class FirstStroke() : PainterCard(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [PainterKeywords.Yama, PainterKeywords.Kaze, PainterKeywords.Hi];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(6M, ValueProp.Move)
    ];

    protected override void OnUpgrade() => this.DynamicVars.Block.UpgradeValueBy(3M);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var cs = this.CombatState!;
        var options = new List<CardModel>
        {
            cs.CreateCard<KanjiYama>(this.Owner),
            cs.CreateCard<KanjiKaze>(this.Owner),
            cs.CreateCard<KanjiHi>(this.Owner)
        };
        var chosen = await CardSelectCmd.FromChooseACardScreen(choiceContext, options, this.Owner);
        KanjiType? type = chosen switch
        {
            KanjiYama => KanjiType.Yama,
            KanjiKaze => KanjiType.Kaze,
            KanjiHi   => KanjiType.Hi,
            _ => null
        };

        // Le Kanji est joue avant le reste des effets
        if (type != null) await KanjiEffects.Play(type.Value, this.Owner, choiceContext);
        await CreatureCmd.GainBlock(this.Owner.Creature, this.DynamicVars.Block, cardPlay);
    }
}
