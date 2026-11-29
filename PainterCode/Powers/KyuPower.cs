using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace Painter.PainterCode.Powers;

/// <summary>Finisher : dernier mouvement du kata. Après lui, retour en Jo. Un seul des trois est actif à la fois (géré par KataEffects).</summary>
public sealed class KyuPower : PainterPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
}
