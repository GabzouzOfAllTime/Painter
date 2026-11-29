// Extending YourModCard (which will be named based on your mod's name) means the card will automatically
// be added to your character's card pool and will look for images in the right place. You can take a quick
// look at the YourModCard class to see what it does if you're curious.

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Painter.PainterCode.Cards;

public class StrikePainter() : PainterCard(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
{
    // This marks the card as a "strike" for effects like Perfected Strike. Most cards don't need any tags.
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
    // These are the variables that the card uses; almost every card has some (most numbers on cards come from these)
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6, ValueProp.Move)];
    // This is what changes when the card is upgraded
    protected override void OnUpgrade() => this.DynamicVars.Damage.UpgradeValueBy(3);

    // The OnPlay method is what happens when you play the card
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // For single-target cards like Strike, it's good to check that there actually is a target
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        // This gets the damage amount from the variables, sets up an attack with information from the card,
        // adds a slashing visual effect, and executes the attack
        await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx(VfxCmd.slashPath)
            .Execute(choiceContext);
    }
}