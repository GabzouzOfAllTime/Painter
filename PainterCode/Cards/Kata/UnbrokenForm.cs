using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Painter.PainterCode.Powers;
using Painter.PainterCode.Character;

namespace Painter.PainterCode.Cards.KataCards;

/// <summary>Pouvoir : chaque fois que tu appliques un debuff à un ennemi, inflige 2 dégâts à cet ennemi et gagne 2 Block par stack appliqué.</summary>
public class UnbrokenForm() : PainterCard(3, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Amount", 2M)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars["Amount"].UpgradeValueBy(1M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<UnbrokenFormPower>(choiceContext, this.Owner.Creature, this.DynamicVars["Amount"].BaseValue, this.Owner.Creature, this);
    }
}
