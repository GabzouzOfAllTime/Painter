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

public class SearingStrike() : PainterCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [PainterKeywords.Hi];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CalculationBaseVar(8M),
        new ExtraDamageVar(5M),
        // dégâts affichés = base, + bonus (affiché en vert) si un Kanji est déjà actif (recalculé en direct)
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) => KanjiActive(card.Owner.Creature) ? 1M : 0M)
    ];

    private static bool KanjiActive(MegaCrit.Sts2.Core.Entities.Creatures.Creature me)
        => me.HasPower<YamaPower>() || me.HasPower<KazePower>() || me.HasPower<HiPower>() || me.HasPower<TsukiPower>();

    protected override void OnUpgrade()
    {
        this.DynamicVars.CalculationBase.UpgradeValueBy(2M);
        this.DynamicVars.ExtraDamage.UpgradeValueBy(1M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var me = this.Owner.Creature;
        // évalué AVANT d'appliquer le Kanji de cette carte, sinon il serait toujours actif
        bool active = KanjiActive(me);
        await KanjiEffects.Play(KanjiType.Hi, this.Owner, choiceContext);
        decimal total = this.DynamicVars.CalculationBase.BaseValue + (active ? this.DynamicVars.ExtraDamage.BaseValue : 0M);
        await DamageCmd.Attack(total).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).WithHitFx(VfxCmd.slashPath).Execute(choiceContext);
    }
}
