using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Entities.Players;
using Painter.PainterCode.Powers;
using Painter.PainterCode.Visuals;
using PainterCharacter = Painter.PainterCode.Character.Painter;

namespace Painter.PainterCode.Resources;

/// <summary>Encre : ressource de coût (comme les étoiles). Max 30, remise à 0 à chaque combat.</summary>
public sealed class InkResource : BasicCustomResource
{
    public const int MaxInk = 30;
    // L'encre s'affiche maintenant sur l'icône du pouvoir Bonsai : plus de compteur de ressource à l'écran
    public override bool ShouldShowDisplay() => false;
    // setEachTurn = -1 : pas de remise à zéro par tour ; BasicCustomResource remet Amount à 0 au début du combat.
    public InkResource() : base("PAINTER-INK") { }

    public override string TexturePath => $"{MainFile.ResPath}/images/ink_icon.png";
    public override string? IconPath => TexturePath;
    public override Color MainColor => new(0.1f, 0.1f, 0.25f);   // contour du chiffre sur les cartes

    public override void PrepForCombat<T>(PlayerCombatState playerCombatState)
    {
        base.PrepForCombat<T>(playerCombatState);
        AmountChanged += (_, _) =>
        {
            if (Owner == null) return;
            BonsaiView.Sync(Owner.Creature);   // arbre derrière le personnage
            BonsaiPower.Refresh(Owner);        // icône du pouvoir
        };
    }

    /// <summary>Génère de l'encre ; l'excédent au-delà de 30 est perdu.</summary>
    public void Gain(int amount) => Amount = Math.Min(MaxInk, Amount + Math.Max(0, amount));
}
