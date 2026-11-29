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

public class HauntingPresence() : PainterCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Base", 1M),
        new DynamicVar("PerSpirits", 2M)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars["Base"].UpgradeValueBy(1M);   // 2 de chaque de base (le ratio par Esprit ne change pas)
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        // +1 de chaque par tranche de 2 Esprits invoqués
        decimal n = this.DynamicVars["Base"].BaseValue + SpiritsPower.Count(this.Owner) / this.DynamicVars["PerSpirits"].IntValue;
        await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target, n, this.Owner.Creature, this);
        await PowerCmd.Apply<WeakPower>(choiceContext, cardPlay.Target, n, this.Owner.Creature, this);
    }
}
