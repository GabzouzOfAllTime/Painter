using System.Collections.Generic;
using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Nodes.HoverTips;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using Painter.PainterCode.Kanji;
using Painter.PainterCode.Powers;

namespace Painter.PainterCode.Visuals;

/// <summary>
/// Affiche les 4 Kanji au-dessus du Painter :
///  - le Kanji actif (en attente d'un combo) est en haut, agrandi, bordure dorée ;
///  - les 3 autres sont en dessous (s'il n'y a aucun Kanji actif, les 4 sont en ligne).
/// Survol : un Kanji non actif décrit ses 3 combos (celui qui se déclencherait maintenant est marqué) ;
/// le Kanji actif explique qu'il faut jouer un autre Kanji pour déclencher un combo.
/// L'état vient de KanjiTracker.Pending ; KanjiEffects.Play appelle Sync après chaque changement.
/// </summary>
public partial class KanjiView : Node2D
{
    private const string NodeName = "KanjiView";

    // --- Réglages visuels (par rapport aux pieds du personnage ; Y négatif = vers le haut) ---
    private static readonly Vector2 ActivePos = new(-10f, -450f);   // centre du Kanji actif
    private static readonly Vector2 RowCenter = new(-10f, -335f);   // centre de la ligne des autres Kanji
    private const float Spacing = 92f;        // écart entre deux Kanji de la ligne
    private const float BoxSize = 76f;        // côté d'une case
    private const float ActiveScale = 1.5f;   // taille du Kanji actif
    private const float MoveTime = 0.3f;

    private static readonly Color PanelFill = new(0.04f, 0.04f, 0.07f, 0.78f);
    private static readonly Color BorderIdle = new(0.82f, 0.78f, 0.68f, 0.55f);
    private static readonly Color BorderActive = new(1f, 0.82f, 0.30f, 1f);
    private static readonly Color TextColor = new(0.96f, 0.93f, 0.82f);

    private static readonly Color[] GlyphColors =
    {
        new(0.95f, 0.92f, 0.85f),   // Yama (montagne)
        new(0.55f, 0.90f, 0.65f),   // Kaze (vent)
        new(1.00f, 0.55f, 0.30f),   // Hi (feu)
        new(0.65f, 0.78f, 1.00f),   // Tsuki (lune)
    };

    private static readonly string[] IconNames = { "yama", "kaze", "hi", "tsuki" };
    private static readonly string[] Names = { "Yama", "Kaze", "Hi", "Tsuki" };
    private static readonly string[] Meanings = { "Mountain", "Wind", "Fire", "Moon" };

    private sealed class Slot
    {
        public Control Root = null!;
        public Vector2 Center;
        public float Scale = 1f;
    }
    private readonly Slot[] _s = new Slot[4];

    private Player? _owner;
    private bool _shown;

    // ---------------------------------------------------------------- création / mise à jour

    public static void Sync(Creature creature)
    {
        var node = NCombatRoom.Instance?.GetCreatureNode(creature);
        if (node == null || creature.Player == null) return;
        var view = node.GetNodeOrNull<KanjiView>(NodeName);
        if (view == null) { view = new KanjiView { Name = NodeName }; node.AddChild(view); }
        view._owner = creature.Player;
        view.Layout(true);
    }

    public override void _Ready()
    {
        for (int i = 0; i < 4; i++)
        {
            var k = (KanjiType)i;
            var s = new Slot();

            s.Root = new Control { Size = new Vector2(BoxSize, BoxSize), MouseFilter = Control.MouseFilterEnum.Ignore };
            s.Root.PivotOffset = s.Root.Size / 2f;

            // Icône du Kanji (ancien icône de pouvoir) à la place d'une case
            var path = $"{MainFile.ResPath}/images/powers/big/{IconNames[i]}_power.png";
            if (ResourceLoader.Exists(path))
            {
                var icon = new TextureRect
                {
                    ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                    StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                    MouseFilter = Control.MouseFilterEnum.Ignore,
                };
                icon.Texture = GD.Load<Texture2D>(path);
                icon.CustomMinimumSize = new Vector2(BoxSize, BoxSize);
                icon.Size = new Vector2(BoxSize, BoxSize);
                s.Root.AddChild(icon);
            }
            else
            {
                var glyph = new Label { Text = k.Glyph(), Size = new Vector2(BoxSize, BoxSize),
                    HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
                    MouseFilter = Control.MouseFilterEnum.Ignore };
                glyph.AddThemeFontSizeOverride("font_size", 48);
                glyph.AddThemeColorOverride("font_color", GlyphColors[i]);
                s.Root.AddChild(glyph);
            }

            AddChild(s.Root);
            _s[i] = s;
        }

        Layout(false);
    }

    /// <summary>Place les cases : actif en haut, les autres en ligne dessous (les 4 en ligne s'il n'y a pas de Kanji actif).</summary>
    private void Layout(bool animate)
    {
        if (_s[0] == null) return;
        var active = KanjiTracker.Pending;

        // Rien d'affiché sans Kanji actif ; à l'apparition, placement direct (pas d'animation depuis l'origine).
        bool show = active != null;
        if (show && !_shown) animate = false;
        _shown = show;
        for (int i = 0; i < 4; i++) _s[i].Root.Visible = show;
        if (!show) { HideTip(); return; }

        var others = new List<int>();
        for (int i = 0; i < 4; i++) if (active == null || (int)active.Value != i) others.Add(i);

        for (int j = 0; j < others.Count; j++)
        {
            var s = _s[others[j]];
            s.Center = RowCenter + new Vector2((j - (others.Count - 1) / 2f) * Spacing, 0);
            s.Scale = 1f;
        }
        if (active != null)
        {
            var s = _s[(int)active.Value];
            s.Center = ActivePos;
            s.Scale = ActiveScale;
        }

        for (int i = 0; i < 4; i++)
        {
            var s = _s[i];
            bool isActive = active != null && (int)active.Value == i;
            s.Root.ZIndex = isActive ? 5 : 0;
            var pos = s.Center - s.Root.Size / 2f;
            var scale = Vector2.One * s.Scale;
            if (animate)
            {
                var t = CreateTween().SetParallel(true).SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.Out);
                t.TweenProperty(s.Root, "position", pos, MoveTime);
                t.TweenProperty(s.Root, "scale", scale, MoveTime);
            }
            else
            {
                s.Root.Position = pos;
                s.Root.Scale = scale;
            }
        }
    }

    // ---------------------------------------------------------------- survol / infobulle

    private int? HitTest()
    {
        var m = GetLocalMousePosition();
        for (int i = 0; i < 4; i++)
        {
            var s = _s[i];
            if (s == null || !s.Root.Visible) continue;
            float half = BoxSize * s.Scale / 2f;
            if (Mathf.Abs(m.X - s.Center.X) <= half && Mathf.Abs(m.Y - s.Center.Y) <= half) return i;
        }
        return null;
    }

    private Control? _tipOwner;
    private string? _tipKey;

    private void HideTip()
    {
        if (_tipOwner != null) NHoverTipSet.Remove(_tipOwner);
        _tipOwner = null;
        _tipKey = null;
    }

    public override void _ExitTree() => HideTip();

    public override void _Process(double delta)
    {
        var hover = HitTest();
        if (hover == null) { HideTip(); return; }

        var root = _s[hover.Value].Root;
        var text = TipText((KanjiType)hover.Value);
        string key = hover.Value + "|" + text;
        if (_tipOwner == root && _tipKey == key) return;   // déjà affichée et à jour

        HideTip();
        int nl = text.IndexOf('\n');
        var title = new LocString("cards", "PAINTER-KANJI_TIP.title");
        title.Add("Name", nl < 0 ? text : text[..nl]);
        var body = new LocString("cards", "PAINTER-KANJI_TIP.description");
        body.Add("Body", nl < 0 ? "" : text[(nl + 1)..]);
        NHoverTipSet.CreateAndShow(root, new HoverTip(title, body), HoverTipAlignment.Right);
        _tipOwner = root;
        _tipKey = key;
    }

    private string TipText(KanjiType k)
    {
        var active = KanjiTracker.Pending;
        string head = $"{k.Glyph()} {Names[(int)k]} ({Meanings[(int)k]})";

        if (active != null && active.Value == k)
            return $"{head} active.\nPlay a different Kanji to trigger a combo.";

        var sb = new System.Text.StringBuilder(head);
        if (active == null) sb.Append("\nPlay a different Kanji to trigger a combo.");
        for (int i = 0; i < 4; i++)
        {
            var o = (KanjiType)i;
            if (o == k) continue;
            string mark = active != null && active.Value == o ? "> " : "";
            sb.Append($"\n{mark}{k.Glyph()} + {o.Glyph()}: {ComboText(k, o)}");
        }
        return sb.ToString();
    }

    /// <summary>Texte d'un combo, avec les valeurs actuelles (Bonsai niveau 2+ : +50 %). Même valeurs que KanjiEffects.Resolve.</summary>
    private string ComboText(KanjiType a, KanjiType b)
    {
        int weak = 1, vuln = 1, block = 8, damage = 8;
        return KanjiTracker.GetCombo(a, b) switch
        {
            KanjiCombo.MontagneVent => $"Apply {weak} Weak to all enemies.",
            KanjiCombo.MontagneFeu => $"Apply {vuln} Vulnerable to all enemies.",
            KanjiCombo.MontagneLune => $"Gain {block} Block.",
            KanjiCombo.VentLune => "Draw 1 card.",
            KanjiCombo.FeuLune => $"Deal {damage} damage to all enemies.",
            KanjiCombo.VentFeu => "Gain 4 Ink.",
            _ => "",
        };
    }
}
