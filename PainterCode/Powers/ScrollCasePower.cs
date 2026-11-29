using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Kanji;
using Painter.PainterCode.Cards;

namespace Painter.PainterCode.Powers;

/// <summary>Au début de chaque tour : crée un token kanji aléatoire (Amount tokens). Les tokens ont Conserver.</summary>
public sealed class ScrollCasePower : PainterPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // À remplacer par le RNG du jeu pour la reproductibilité / le multijoueur.
    private static readonly System.Random Rng = new();

    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner) || Owner.Player == null) return;
        for (int i = 0; i < (int)Amount; i++)
        {
            switch (Rng.Next(4))
            {
                case 0: await KanjiTokens.Create<KanjiYama>(Owner.Player); break;
                case 1: await KanjiTokens.Create<KanjiKaze>(Owner.Player); break;
                case 2: await KanjiTokens.Create<KanjiHi>(Owner.Player); break;
                default: await KanjiTokens.Create<KanjiTsuki>(Owner.Player); break;
            }
        }
    }
}
