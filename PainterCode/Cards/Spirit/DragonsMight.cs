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

public class DragonsMight() : PainterCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [PainterKeywords.SpiritDragon];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Strength", 1M),
        new DynamicVar("InkPer", 4M)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars["Strength"].UpgradeValueBy(1M);
        this.DynamicVars["InkPer"].UpgradeValueBy(-1M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await SpiritsPower.Invoke(choiceContext, this.Owner, SpiritKind.Dragon, this);
        // Force immédiate
        await PowerCmd.Apply<StrengthPower>(choiceContext, this.Owner.Creature, this.DynamicVars["Strength"].BaseValue, this.Owner.Creature, this);
        // Puis un gain de Force à chaque début de tour selon l'encre du Dragon
        var power = await PowerCmd.Apply<DragonsMightPower>(choiceContext, this.Owner.Creature, 1M, this.Owner.Creature, this);
        power?.SetDivisor(this.DynamicVars["InkPer"].IntValue);
    }
}
