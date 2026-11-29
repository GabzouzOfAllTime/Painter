using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Painter.PainterCode.Powers;
using Painter.PainterCode.Resources;
using Painter.PainterCode.Visuals;

namespace Painter.PainterCode.Spirits;

/// <summary>
/// État des 4 esprits : une réserve d'encre par esprit (-1 = pas invoqué).
/// Chaque début de tour, chaque esprit invoqué puise FeedPerTurn d'encre dans la réserve du bonsai.
/// Les esprits ne sont pas des créatures : pas de PV, pas attaquables.
/// </summary>
public sealed class SpiritsPower : PainterPowerBase
{
    public const int StartInk = 1;       // encre à l'invocation
    public const int FeedPerTurn = 1;    // encre puisée par tour et par esprit
    public const int MaxSpiritInk = 99;  // plafond par esprit (à régler)

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    // Le pouvoir reste actif mais sans icône : les esprits ont leur propre affichage et tooltip
    protected override bool IsVisibleInternal => false;

    private int[] _ink = { -1, -1, -1, -1 };
    public override int DisplayAmount => _ink.Count(i => i >= 0);

    // Le clone mutable ne doit pas partager le tableau du modèle canonique
    protected override void DeepCloneFields()
    {
        base.DeepCloneFields();
        _ink = (int[])_ink.Clone();
    }

    public static SpiritsPower? Of(Player p) => p.Creature.GetPower<SpiritsPower>();
    /// <summary>Nombre d'Esprits invoqués (0 à 4).</summary>
    public static int Count(Player p) => Of(p)?._ink.Count(i => i >= 0) ?? 0;
    public static int InkOf(Player p, SpiritKind k) => Of(p)?._ink[(int)k] ?? -1;
    public bool IsSummoned(SpiritKind k) => _ink[(int)k] >= 0;
    public int GetInk(SpiritKind k) => _ink[(int)k];

    /// <summary>
    /// Mot-clé "Esprit de X" : si l'esprit existe déjà, renvoie son encre (>= 0) pour que la carte
    /// applique son bonus ; sinon l'invoque (encre de départ) et renvoie -1. L'encre n'est jamais consommée.
    /// </summary>
    public static async Task<int> Invoke(PlayerChoiceContext ctx, Player owner, SpiritKind kind, CardModel? source)
    {
        var power = Of(owner) ?? await PowerCmd.Apply<SpiritsPower>(ctx, owner.Creature, 1M, owner.Creature, source);
        if (power == null) return -1;
        if (power.IsSummoned(kind)) return power._ink[(int)kind];
        power._ink[(int)kind] = StartInk;
        power.Refresh();
        return -1;
    }

    /// <summary>Ajoute de l'encre à un esprit invoqué, sans toucher au bonsai.</summary>
    public static void AddInk(Player owner, SpiritKind kind, int amount)
    {
        var p = Of(owner);
        if (p == null || !p.IsSummoned(kind) || amount <= 0) return;
        p._ink[(int)kind] = Math.Min(MaxSpiritInk, p._ink[(int)kind] + amount);
        p.Refresh();
    }

    /// <summary>Transfère de l'encre du bonsai vers un esprit invoqué. Renvoie la quantité réellement transférée.</summary>
    public static Task<int> Transfer(Player owner, SpiritKind kind, int amount)
    {
        var p = Of(owner);
        var res = owner.PlayerCombatState?.GetResource<InkResource>();
        if (p == null || res == null || !p.IsSummoned(kind)) return Task.FromResult(0);
        int moved = Math.Min(Math.Min(amount, res.Amount), MaxSpiritInk - p._ink[(int)kind]);
        if (moved <= 0) return Task.FromResult(0);
        res.Amount -= moved;      // à vérifier : Amount modifiable (InkResource l'écrit déjà dans Gain)
        p._ink[(int)kind] += moved;
        p.Refresh();
        return Task.FromResult(moved);
    }

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != Owner.Side || Owner.Player == null) return;
        var res = Owner.Player.PlayerCombatState?.GetResource<InkResource>();
        if (res == null) return;

        foreach (var kind in SpiritInfo.All)
        {
            int i = (int)kind;
            if (_ink[i] < 0) continue;
            int take = Math.Min(Math.Min(FeedPerTurn, res.Amount), MaxSpiritInk - _ink[i]);
            if (take <= 0) continue;
            res.Amount -= take;
            _ink[i] += take;
        }
        Refresh();
        await Task.CompletedTask;
    }

    private void Refresh()
    {
        InvokeDisplayAmountChanged();
        Owner?.GetPower<PredatorsArmamentPower>()?.RefreshDisplay();
        Owner?.GetPower<HeronsPatiencePower>()?.RefreshDisplay();
        Owner?.GetPower<TurtlesThornsPower>()?.RefreshDisplay();
        Owner?.GetPower<DragonsMightPower>()?.RefreshDisplay();
        Owner?.GetPower<GuardianSpiritsPower>()?.RefreshDisplay();
        if (Owner != null) SpiritView.Sync(Owner);
    }
}
