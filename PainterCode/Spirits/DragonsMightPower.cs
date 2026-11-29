using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Powers;

namespace Painter.PainterCode.Spirits;

/// <summary>Au début de ton tour : gagne 1 Force par X encre dans le Dragon (X = 4, ou 3 améliorée).</summary>
public sealed class DragonsMightPower : PainterPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Divisor", 3M)];

    /// <summary>Garde le meilleur (le plus petit) diviseur si la carte est jouée plusieurs fois.</summary>
    public void SetDivisor(int divisor)
    {
        var v = DynamicVars["Divisor"];
        v.BaseValue = _set ? Math.Min(v.BaseValue, divisor) : divisor;
        _set = true;
    }
    private bool _set;

    // Conservé pour SpiritsPower.Refresh() : plus d'affichage dynamique nécessaire
    public void RefreshDisplay() { }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player) return;
        int ink = SpiritsPower.InkOf(player, SpiritKind.Dragon);
        int div = Math.Max(1, (int)DynamicVars["Divisor"].BaseValue);
        int gain = ink > 0 ? ink / div : 0;
        if (gain <= 0) return;
        Flash();
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner, gain, Owner, null);
    }
}
