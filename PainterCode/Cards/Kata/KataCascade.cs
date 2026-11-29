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

namespace Painter.PainterCode.Cards.KataCards;

/// <summary>
/// Coût X. Déroule X mouvements de kata à la suite (X+1 si améliorée) : à chaque fois, l'effet du mouvement
/// actuel se déclenche puis le kata avance. La boucle est interne : la carte ne se rejoue jamais elle-même.
/// Jo : Vulnérable 1 + Faible 1 à tous. Ha : 14 dégâts à tous. Kyu : +1 énergie, pioche 1.
/// </summary>
public class KataCascade() : PainterCard(-1, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
{
    protected override bool HasEnergyCostX => true;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [PainterKeywords.Jo, PainterKeywords.Ha, PainterKeywords.Kyu];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(14M, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int times = this.ResolveEnergyXValue() + (this.IsUpgraded ? 1 : 0);
        for (int i = 0; i < times; i++)
        {
            var combat = this.CombatState;
            if (combat == null) break;
            switch (KataEffects.Current(this.Owner))
            {
                case KataStage.Jo:
                    foreach (var enemy in combat.HittableEnemies.ToList())
                    {
                        await PowerCmd.Apply<VulnerablePower>(choiceContext, enemy, 1M, this.Owner.Creature, this);
                        await PowerCmd.Apply<WeakPower>(choiceContext, enemy, 1M, this.Owner.Creature, this);
                    }
                    break;
                case KataStage.Ha:
                    if (combat.HittableEnemies.Any())
                        await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay)
                            .TargetingAllOpponents(combat).WithHitFx(VfxCmd.slashPath).Execute(choiceContext);
                    break;
                default: // Kyu
                    await PlayerCmd.GainEnergy(1M, this.Owner);
                    await CardPileCmd.Draw(choiceContext, 1M, this.Owner);
                    break;
            }
            await KataEffects.Advance(this.Owner, choiceContext);
        }
    }
}
