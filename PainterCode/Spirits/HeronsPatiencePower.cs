using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Powers;

namespace Painter.PainterCode.Spirits;

/// <summary>Chaque début de tour : gagne Total énergie (Amount + 1 par 4 encre du Héron).</summary>
public sealed class HeronsPatiencePower : PainterPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>Total réel : Amount + (encre de l'esprit / 4). Recalculé à chaque usage.</summary>
    public int Total
    {
        get
        {
            int ink = Owner?.Player != null ? SpiritsPower.InkOf(Owner.Player, SpiritKind.Heron) : -1;
            return (int)Amount + Math.Max(0, ink) / 4;
        }
    }

    public override int DisplayAmount => Total;

    /// <summary>Appelé quand l'encre de l'esprit change, pour mettre à jour l'affichage.</summary>
    public void RefreshDisplay() => InvokeDisplayAmountChanged();

    public override async Task AfterEnergyReset(Player player)
    {
        if (player != Owner.Player) return;
        Flash();
        await PlayerCmd.GainEnergy(Total, player);
    }
}
