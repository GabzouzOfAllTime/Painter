using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Combat;
using Painter.PainterCode.Visuals;

namespace Painter.PainterCode.Spirits;

/// <summary>Marque une carte qui cible un Esprit : flèche de ciblage au moment de la jouer.</summary>
public interface ISpiritTargeted { }

public static class SpiritTargeting
{
    /// <summary>Esprit choisi à la flèche, lu (une seule fois) par SpiritChoice.Pick pendant l'effet de la carte.</summary>
    public static SpiritKind? Pending;
    public static bool Bypass;
    public static bool Active;

    private static readonly MethodInfo? CenterCard = AccessTools.Method(typeof(NCardPlay), "CenterCard");
    private static readonly MethodInfo? TryPlay = AccessTools.Method(typeof(NCardPlay), "TryPlayCard");
    private static readonly MethodInfo? CancelPlay = AccessTools.Method(typeof(NCardPlay), "CancelPlayCard");

    public static bool IsAlive(NCardPlay? play) => play != null && GodotObject.IsInstanceValid(play) && !play.IsQueuedForDeletion();

    public static void Cancel(NCardPlay play)
    {
        if (IsAlive(play)) CancelPlay?.Invoke(play, null);
    }

    /// <summary>La carte est lâchée dans la zone de jeu : on affiche la flèche, et on ne la joue qu'une fois l'esprit cliqué.</summary>
    public static async void Run(NCardPlay play, Player owner, List<SpiritKind> kinds)
    {
        Active = true;
        SpiritKind? chosen = null;
        try
        {
            CenterCard?.Invoke(play, null);
            chosen = await SpiritView.PickTarget(owner, kinds, play);
        }
        catch (Exception e) { GD.PrintErr($"Spirit targeting: {e}"); }
        finally { Active = false; }

        if (!IsAlive(play)) return;                       // déjà annulée par le jeu
        if (chosen == null) { Cancel(play); return; }     // clic droit / Échap : la carte retourne en main

        Pending = chosen;
        Bypass = true;
        try { TryPlay?.Invoke(play, new object?[] { null }); }
        finally { Bypass = false; }
    }
}

[HarmonyPatch(typeof(NCardPlay), "TryPlayCard")]
public static class SpiritTargetingPatch
{
    public static bool Prefix(NCardPlay __instance)
    {
        if (SpiritTargeting.Bypass || __instance.Card is not ISpiritTargeted) return true;
        if (SpiritTargeting.Active) return false;

        var owner = __instance.Card.Owner;
        var p = SpiritsPower.Of(owner);
        SpiritTargeting.Pending = null;
        var kinds = p == null ? new List<SpiritKind>() : SpiritInfo.All.Where(p.IsSummoned).ToList();
        if (kinds.Count <= 1) return true;               // 0 ou 1 esprit : pas de choix à faire

        SpiritTargeting.Run(__instance, owner, kinds);
        return false;
    }
}
