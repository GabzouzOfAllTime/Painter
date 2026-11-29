using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Kanji;
using Painter.PainterCode.Spirits;
using Painter.PainterCode.Character;

namespace Painter.PainterCode.Cards.Spirits;

public class TurtlesThorns() : PainterCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [PainterKeywords.SpiritTurtle];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Thorns", 2M)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars["Thorns"].UpgradeValueBy(1M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // Invoque l'esprit s'il n'existe pas ; le bonus d'encre est calculé en direct par le pouvoir
        await SpiritsPower.Invoke(choiceContext, this.Owner, SpiritKind.Turtle, this);
        await PowerCmd.Apply<TurtlesThornsPower>(choiceContext, this.Owner.Creature, this.DynamicVars["Thorns"].BaseValue, this.Owner.Creature, this);
    }
}
