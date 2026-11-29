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
using MegaCrit.Sts2.Core.Models.Powers;
using Painter.PainterCode.Powers;

namespace Painter.PainterCode.Cards.KanjiCards;

public class CuttingWind() : PainterCard(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [PainterKeywords.Kaze];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(9M, ValueProp.Move),
        new DynamicVar("Weak", 1M)
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(3M);
        this.DynamicVars["Weak"].UpgradeValueBy(1M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // évalué AVANT d'appliquer le Kaze de cette carte, sinon il serait toujours actif
        bool kazeActive = this.Owner.Creature.HasPower<KazePower>();
        await KanjiEffects.Play(KanjiType.Kaze, this.Owner, choiceContext);
        await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay)
            .TargetingAllOpponents(this.CombatState!).WithHitFx(VfxCmd.slashPath).Execute(choiceContext);
        if (kazeActive)
        {
            foreach (var enemy in this.CombatState!.HittableEnemies)
                await PowerCmd.Apply<WeakPower>(choiceContext, enemy, this.DynamicVars["Weak"].IntValue, this.Owner.Creature, this);
        }
    }
}
