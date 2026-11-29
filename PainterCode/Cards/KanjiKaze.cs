using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Painter.PainterCode.Kanji;
using Painter.PainterCode.Character;

namespace Painter.PainterCode.Cards;

public class KanjiKaze() : PainterTokenCard(0, CardType.Skill, CardRarity.Token, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust,PainterKeywords.Kaze];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        => await KanjiEffects.Play(KanjiType.Kaze, this.Owner, choiceContext);
}