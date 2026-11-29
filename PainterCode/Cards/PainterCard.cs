using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using Painter.PainterCode.Character;
using Painter.PainterCode.Extensions;
using Painter.PainterCode.Resources;

namespace Painter.PainterCode.Cards;

/// <summary>
/// Base de toutes les cartes du Painter.
/// Coût en encre optionnel :
///   : PainterCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy, inkCost: 3)   // coûte 3 encre
///   : PainterCard(2, CardType.Attack, CardRarity.Rare,   TargetType.AnyEnemy, inkX: true)    // coût X (toute l'encre)
/// Sans paramètre d'encre, la carte ne coûte pas d'encre.
/// </summary>
[Pool(typeof(PainterCardPool))]
public abstract class PainterCard : CustomCardModel
{
    protected PainterCard(int cost, CardType type, CardRarity rarity, TargetType target,
                          int inkCost = -1, bool inkX = false)
        : base(cost, type, rarity, target)
    {
        if (inkX)
            CustomResources<InkResource>.SetXCost(this);
        else if (inkCost >= 0)
            CustomResources<InkResource>.SetCanonicalCost(this, inkCost);
    }

    //Image size:
    //Normal art: 1000x760 (Using 500x380 should also work, it will simply be scaled.)
    //Full art: 606x852
    public override string CustomPortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath();

    //Smaller variants of card images for efficiency:
    //Smaller variant of fullart: 250x350
    //Smaller variant of normalart: 250x190

    //Uses card_portraits/card_name.png as image path. These should be smaller images.
    public override string PortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
    public override string BetaPortraitPath => $"beta/{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();

    /// <summary>Dans OnUpgrade : modifie le coût en encre (ex. -1 pour payer 1 encre de moins).</summary>
    protected void UpgradeInkCostBy(int delta) =>
        CustomResources<InkResource>.Cost(this)?.UpgradeCostBy(delta);

    /// <summary>Dans OnPlay d'une carte à coût X : encre dépensée (modificateurs de X pris en compte).</summary>
    protected int InkSpentX =>
        CustomResources<InkResource>.Cost(this)?.ResolveXValue() ?? 0;
}