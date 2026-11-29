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

public class DragonsGaze() : PainterCard(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [PainterKeywords.SpiritDragon];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CalculationBaseVar(14M),
        new ExtraDamageVar(2M),
        // dégâts affichés = base + encre de l'esprit × bonus (recalculé en direct, comme Perfected Strike)
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) =>
            (decimal)Math.Max(0, SpiritsPower.InkOf(card.Owner, SpiritKind.Dragon)))
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars.CalculationBase.UpgradeValueBy(5M);
        this.DynamicVars.ExtraDamage.UpgradeValueBy(1M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(this.DynamicVars.CalculatedDamage).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).WithHitFx(VfxCmd.slashPath).Execute(choiceContext);
        // Invoque l'esprit s'il n'existe pas (le bonus d'encre est déjà inclus dans CalculatedDamage)
        await SpiritsPower.Invoke(choiceContext, this.Owner, SpiritKind.Dragon, this);
    }
}
