using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Kanji;
using Painter.PainterCode.Spirits;
using Painter.PainterCode.Character;

namespace Painter.PainterCode.Cards.Spirits;

public class MirrorShell() : PainterCard(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [PainterKeywords.SpiritTurtle];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CalculationBaseVar(12M),
        new CalculationExtraVar(1M),
        // Block affiché = base + encre de la Tortue × bonus (recalculé en direct)
        new CalculatedBlockVar(ValueProp.Move).WithMultiplier((card, _) =>
            (decimal)Math.Max(0, SpiritsPower.InkOf(card.Owner, SpiritKind.Turtle)))
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars.CalculationBase.UpgradeValueBy(4M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(this.Owner.Creature, this.DynamicVars.CalculatedBlock.Calculate(null), ValueProp.Move, cardPlay);
        await PowerCmd.Apply<ReflectPower>(choiceContext, this.Owner.Creature, 1M, this.Owner.Creature, this);
        // Invoque la Tortue si besoin (le bonus d'encre est déjà inclus dans CalculatedBlock)
        await SpiritsPower.Invoke(choiceContext, this.Owner, SpiritKind.Turtle, this);
    }
}
