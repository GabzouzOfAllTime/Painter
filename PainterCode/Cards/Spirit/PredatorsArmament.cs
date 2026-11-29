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

public class PredatorsArmament() : PainterCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [PainterKeywords.SpiritTiger];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Percent", 15M)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars["Percent"].UpgradeValueBy(5M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // Invoque le Tigre s'il n'existe pas ; le bonus (+1 %/encre du Tigre) est calculé par le pouvoir
        await SpiritsPower.Invoke(choiceContext, this.Owner, SpiritKind.Tiger, this);
        await PowerCmd.Apply<PredatorsArmamentPower>(choiceContext, this.Owner.Creature, this.DynamicVars["Percent"].BaseValue, this.Owner.Creature, this);
    }
}
