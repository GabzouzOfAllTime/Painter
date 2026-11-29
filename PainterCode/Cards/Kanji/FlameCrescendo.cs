using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Character;
using Painter.PainterCode.Kanji;
using Painter.PainterCode.Powers;

namespace Painter.PainterCode.Cards.KanjiCards;

public class FlameCrescendo() : PainterCard(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [PainterKeywords.Hi];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CalculationBaseVar(16M),
        new ExtraDamageVar(6M),
        // dégâts affichés = base + bonus × nombre d'AUTRES Kanji joués ce tour (recalculé en direct)
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) => (decimal)KanjiTurnCounter.Count)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars.CalculationBase.UpgradeValueBy(5M);
        this.DynamicVars.ExtraDamage.UpgradeValueBy(2M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        // Les autres Kanji sont comptés AVANT que celui de cette carte soit joué
        decimal total = this.DynamicVars.CalculatedDamage.Calculate(cardPlay.Target);
        await KanjiEffects.Play(KanjiType.Hi, this.Owner, choiceContext);
        await DamageCmd.Attack(total).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).WithHitFx(VfxCmd.slashPath).Execute(choiceContext);
    }
}
