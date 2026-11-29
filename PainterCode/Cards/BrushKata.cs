using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Character;
using Painter.PainterCode.Kata;

namespace Painter.PainterCode.Cards;

/// <summary>
/// Carte de base : joue l'effet du mouvement de kata en cours, puis avance toujours au mouvement suivant.
/// </summary>
public class BrushKata() : PainterCard(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
{
    // Cible selon l'étape du kata : Jo = personne (bloc), Ha = un ennemi, Kyu = tous les ennemis
    public override TargetType TargetType
    {
        get
        {
            try
            {
                if (this.Owner == null) return TargetType.AnyEnemy;
                return KataEffects.Current(this.Owner) switch
                {
                    KataStage.Ha => TargetType.AnyEnemy,
                    KataStage.Kyu => TargetType.AllEnemies,
                    _ => TargetType.Self
                };
            }
            catch { return TargetType.AnyEnemy; }
        }
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [PainterKeywords.Jo, PainterKeywords.Ha, PainterKeywords.Kyu];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar("Block1", 6M, ValueProp.Move),                                    // Jo : bloc
        new DamageVar("Damage2", 8M, ValueProp.Move),                                   // Ha : dégâts
        new DamageVar("Damage3", 9M, ValueProp.Move)                                    // Kyu : dégâts de zone
    ];

    protected override void OnUpgrade()
    {
        this.DynamicVars["Block1"].UpgradeValueBy(3M);
        this.DynamicVars["Damage2"].UpgradeValueBy(2M);
        this.DynamicVars["Damage3"].UpgradeValueBy(3M);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var stage = KataEffects.Current(this.Owner);

        if (stage == KataStage.Jo)
            await CreatureCmd.GainBlock(this.Owner.Creature, this.DynamicVars["Block1"].BaseValue, ValueProp.Move, cardPlay);
        else if (stage == KataStage.Ha)
            await DamageCmd.Attack(this.DynamicVars["Damage2"].BaseValue).FromCard(this, cardPlay)
                .Targeting(cardPlay.Target!).WithHitFx(VfxCmd.slashPath).Execute(choiceContext);
        else
            await DamageCmd.Attack(this.DynamicVars["Damage3"].BaseValue).FromCard(this, cardPlay)
                .TargetingAllOpponents(this.CombatState!).WithHitFx(VfxCmd.slashPath).Execute(choiceContext);

        await KataEffects.Advance(this.Owner, choiceContext);
    }
}
