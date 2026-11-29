using BaseLib.Abstracts;
using BaseLib.Extensions;

namespace Painter.PainterCode.Powers;

/// <summary>Base des pouvoirs du Painter : icônes déduites du nom (images/powers/ et images/powers/big/).</summary>
public abstract class PainterPowerBase : CustomPowerModel
{
    private string IconName => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png";
    public override string? CustomPackedIconPath => $"{MainFile.ResPath}/images/powers/{IconName}";
    public override string? CustomBigIconPath => $"{MainFile.ResPath}/images/powers/big/{IconName}";
}
