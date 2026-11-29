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

public class HeronsGaze() : PainterCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [PainterKeywords.SpiritHeron];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Debuff", 1M),
        new DynamicVar("InkPer", 4M)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars["InkPer"].UpgradeValueBy(-1M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target, this.DynamicVars["Debuff"].BaseValue, this.Owner.Creature, this);
        await PowerCmd.Apply<WeakPower>(choiceContext, cardPlay.Target, this.DynamicVars["Debuff"].BaseValue, this.Owner.Creature, this);
        int ink = await SpiritsPower.Invoke(choiceContext, this.Owner, SpiritKind.Heron, this);
        if (ink > 0)
        {
            int extra = ink / this.DynamicVars["InkPer"].IntValue;
            if (extra > 0)
            {
                await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target!, extra, this.Owner.Creature, this);
                await PowerCmd.Apply<WeakPower>(choiceContext, cardPlay.Target!, extra, this.Owner.Creature, this);
            }
        }
    }
}
