using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Painter.PainterCode.Extensions;

namespace Painter.PainterCode.Powers;

public abstract class KanjiPowerBase : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    // Les Kanji sont affichés par KanjiView (au-dessus du personnage) : pas d'icône de pouvoir
    protected override bool IsVisibleInternal => false;

    private string IconName => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png";

    public override string CustomPackedIconPath => IconName.PowerImagePath();       // à vérifier
    public override string CustomBigIconPath => IconName.BigPowerImagePath();       // à vérifier
    public override string CustomBigBetaIconPath => IconName.BigPowerImagePath();   // à vérifier
    
}