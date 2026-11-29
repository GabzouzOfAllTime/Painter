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

public class HeronsPatience() : PainterCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [PainterKeywords.SpiritHeron];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Energy", 1M)
    ];

    protected override void OnUpgrade()
    {
        this.EnergyCost.UpgradeBy(-1);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // Invoque l'esprit s'il n'existe pas ; le bonus d'encre est calculé en direct par le pouvoir
        await SpiritsPower.Invoke(choiceContext, this.Owner, SpiritKind.Heron, this);
        await PowerCmd.Apply<HeronsPatiencePower>(choiceContext, this.Owner.Creature, this.DynamicVars["Energy"].BaseValue, this.Owner.Creature, this);
    }
}
