using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Character;
using Painter.PainterCode.Kanji;
using Painter.PainterCode.Kata;

namespace Painter.PainterCode.Cards.KanjiCards;

/// <summary>Gros coup ; coûte 1 de moins par combo de Kanji déclenché durant ce combat (voir BonsaiPower.TryModifyEnergyCostInCombat).</summary>
public class GrandFlourish() : PainterCard(4, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy), IComboCostReduction
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(24M, ValueProp.Move)
    ];

    protected override void OnUpgrade() => this.DynamicVars.Damage.UpgradeValueBy(6M);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).WithHitFx(VfxCmd.slashPath).Execute(choiceContext);
    }
}
