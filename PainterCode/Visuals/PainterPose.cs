using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using Painter.PainterCode.Kata;

namespace Painter.PainterCode.Visuals;

/// <summary>
/// Change l'image du Peintre selon le mouvement de Kata en cours (Kamae / Uchi / Tome).
/// Images : images/charui/painter_character_kamae.png, _uchi.png, _tome.png (433 x 576).
/// Appelé par KataEffects (début de combat + à chaque changement de mouvement).
/// </summary>
public static class PainterPose
{
    private static readonly string[] Names = { "kamae", "uchi", "tome" };

    // Décalage vertical du sprite par pose, pour que les pieds restent au même endroit
    // (les trois images n'ont pas leurs pieds à la même hauteur). À ajuster à l'oeil.
    private static readonly float[] OffsetY = { -231f, -232f, -197f };

    private static string ImagePath(KataStage stage) =>
        $"{MainFile.ResPath}/images/charui/painter_character_{Names[(int)stage]}.png";

    public static void Sync(Creature creature)
    {
        if (creature.Player == null) return;
        var node = NCombatRoom.Instance?.GetCreatureNode(creature);
        if (node == null) return;

        var body = node.FindChild("Body", true, false);
        var sprite = body?.GetNodeOrNull<Sprite2D>("Sprite2D");
        if (sprite == null) return;

        var stage = KataEffects.Current(creature.Player);
        var path = ImagePath(stage);
        if (!ResourceLoader.Exists(path)) return;

        sprite.Texture = GD.Load<Texture2D>(path);
        sprite.Offset = new Vector2(0f, OffsetY[(int)stage]);
    }
}
