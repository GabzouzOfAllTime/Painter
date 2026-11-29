using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Painter.PainterCode.Cards.Spirits;

/// <summary>Carte d'affichage uniquement : sert à choisir un esprit dans l'écran de choix.</summary>
public class SpiritChoiceDragon() : PainterTokenCard(0, CardType.Skill, CardRarity.Token, TargetType.Self)
{
    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) => Task.CompletedTask;
}
