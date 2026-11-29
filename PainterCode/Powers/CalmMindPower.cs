using System;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Character;
using Painter.PainterCode.Kata;

namespace Painter.PainterCode.Powers;

/// <summary>Les cartes de Kata (mot-clé Jo / Ha / Kyu) gagnent Retain : on leur donne un Retain pour le tour juste avant la défausse.</summary>
public sealed class CalmMindPower : PainterPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    private static bool IsKataCard(MegaCrit.Sts2.Core.Models.CardModel c) =>
        c.Keywords.Contains(PainterKeywords.Jo) || c.Keywords.Contains(PainterKeywords.Ha) || c.Keywords.Contains(PainterKeywords.Kyu);

    public override async Task BeforeFlush(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player) return;
        var hand = player.PlayerCombatState?.Hand.Cards;
        if (hand == null) return;
        foreach (var card in hand.Where(IsKataCard)) card.GiveSingleTurnRetain();
        await Task.CompletedTask;
    }
}
