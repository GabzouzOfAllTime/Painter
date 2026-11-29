using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Spirits;

namespace Painter.PainterCode.Powers;

/// <summary>Au début de chaque tour : gagne Amount d'encre, puis transfère du bonsai vers des Esprits invoqués tirés au hasard :
/// <c>Transfer</c> encre répartie (1 chacun) sur au plus <c>Spread</c> Esprits ; s'il n'y a qu'un Esprit, il reçoit tout.</summary>
public sealed class BottomlessWellPower : PainterPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private int _transfer;
    private int _spread = 1;
    private static readonly Random Rng = new();

    /// <summary>Appelé à chaque lecture de la carte : les transferts se cumulent, la répartition garde le plus large choix.</summary>
    public void AddTransfer(int transfer, int spread)
    {
        _transfer += transfer;
        _spread = Math.Max(_spread, spread);
    }

    // Après le nettoyage du Block en début de tour, sinon le Block de Living Ink serait effacé
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player) return;
        await BonsaiPower.Gain(player, Amount, choiceContext);

        var spirits = SpiritInfo.All.Where(k => SpiritsPower.Of(player)?.IsSummoned(k) == true).ToList();
        if (_transfer <= 0 || spirits.Count == 0) return;
        var chosen = spirits.OrderBy(_ => Rng.Next()).Take(Math.Min(_spread, spirits.Count)).ToList();
        var share = new int[chosen.Count];
        for (int n = 0; n < _transfer; n++) share[n % chosen.Count]++;
        for (int n = 0; n < chosen.Count; n++)
            if (share[n] > 0) await SpiritsPower.Transfer(player, chosen[n], share[n]);
    }
}
