using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Painter.PainterCode.Powers;

namespace Painter.PainterCode.Cards.Neutral;

/// <summary>0 coût. Applique Mixed Colors à un ennemi.</summary>
public class MuddyPalette() : PainterCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    // Tooltip : affiche la description du pouvoir Mixed Colors au survol de la carte
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<MixedColorsPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("MixedColors", 2M)];

    protected override void OnUpgrade() => this.DynamicVars["MixedColors"].UpgradeValueBy(1M);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await PowerCmd.Apply<MixedColorsPower>(choiceContext, cardPlay.Target,
            this.DynamicVars["MixedColors"].BaseValue, this.Owner.Creature, this);
    }
}
