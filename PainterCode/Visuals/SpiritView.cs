using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Nodes.HoverTips;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using Painter.PainterCode.Spirits;

namespace Painter.PainterCode.Visuals;

/// <summary>
/// Affiche les esprits invoqués à côté du Painter : une image (images/spirits/spirit_<nom>.png)
/// + une barre d'encre noire, dans le style de la barre de PV (extrémités en pointe, contour, chiffre cerclé).
/// La barre part très petite et grandit avec l'encre : à ReferenceInk (30) elle a la largeur du sprite,
/// et elle continue de grandir au-delà.
/// </summary>
public partial class SpiritView : Node2D
{
    private const string NodeName = "SpiritView";

    // --- Réglages visuels (à ajuster à l'œil) ---
    // Disposition à GAUCHE du personnage (loin des ennemis), de l'arrière (gauche) vers l'avant (droite) :
    //            Dragon
    //   Héron
    //            Tigre   Tortue
    private static readonly Vector2 Origin = new(-440, 0);         // coin gauche de la grille par rapport au personnage
    private const float SlotWidth = 125f;                          // largeur d'une colonne
    private const float RowHeight = 190f;                          // hauteur d'une ligne (sprite + barre)
    // Position (colonne, ligne) de chaque esprit, dans l'ordre de l'enum : tortue, tigre, héron, dragon
    private static readonly Vector2[] Cells = { new(2, 0.6f), new(1, 0.85f), new(0, 0.5f), new(1, 0) };
    private static readonly float[] Heights = { 134.5f, 132f, 132f, 240f };   // hauteur des sprites : tortue (x1,3), tigre (x1,2), héron (x1,1), dragon (x1,5)
    private const float GrowFromInk = 0.88f;                       // taille du sprite à 0 encre
    private const float GrowthInk = 15f;                           // encre de référence de la croissance
    private const float GrowthVolume = 1.8f;                       // volume x 1,8 à GrowthInk ; continue de croître linéairement au-delà

    // --- Barre d'encre ---
    private const int ReferenceInk = 30;        // encre pour laquelle la barre = largeur du sprite
    private const float BarHeight = 16f;
    private const float BarMinWidth = 14f;      // largeur minimale (comme la barre de PV du jeu)
    private const float BarTip = 6f;            // longueur des pointes
    private const float BarFallbackWidth = 90f; // si pas d'image
    private static readonly Color BarFill = new(0.03f, 0.03f, 0.06f);
    private static readonly Color BarBack = new(0f, 0f, 0f, 0.45f);
    private static readonly Color BarOutline = new(0.82f, 0.78f, 0.68f, 0.95f);
    private static readonly Color TextColor = new(0.96f, 0.93f, 0.82f);

    private sealed class Slot
    {
        public Control Root = null!;
        public Node2D Art = null!;
        public Polygon2D Back = null!, Fill = null!;
        public Line2D Outline = null!;
        public Label Count = null!;
        public float CenterX, SpriteWidth = BarFallbackWidth, BaseScale = 1f, CurWidth;
        public int LastInk = -1;
        public float Height;
    }
    private readonly Slot[] _s = new Slot[4];

    // --- Ciblage (flèche) et tooltip ---
    private static readonly Color ArrowColor = new(0.95f, 0.30f, 0.20f, 0.95f);
    private const float ArrowStartY = -110f;               // hauteur du départ de la flèche (au-dessus du Painter)
    private bool _picking;
    private const string TargetMeta = "painter_spirit_target";
    private readonly Control?[] _areas = new Control?[4];   // zones de survol/clic des esprits, utilisées par le ciblage du jeu
    private NCardPlay? _play;                              // carte en cours de lancer (annulable)
    private List<SpiritKind> _valid = new();
    private Label _hint = null!;
    private Control _tipAnchor = null!;      // zone survolée, propriétaire de l'infobulle du jeu
    private SpiritKind? _tipKind;
    private string? _tipKey;

    public static void Sync(Creature creature)
    {
        var node = NCombatRoom.Instance?.GetCreatureNode(creature);
        if (node == null || creature.Player == null) return;
        var view = node.GetNodeOrNull<SpiritView>(NodeName);
        if (view == null) { view = new SpiritView { Name = NodeName }; node.AddChild(view); }
        view._owner = creature.Player;
        view.Apply(SpiritsPower.Of(creature.Player));
    }

    private static string ImagePath(SpiritKind k) => $"{MainFile.ResPath}/images/spirits/spirit_{k.ToString().ToLowerInvariant()}.png";

    public override void _Ready()
    {
        Position = Origin;
        foreach (var k in SpiritInfo.All)
        {
            int i = (int)k;
            var s = new Slot { CenterX = SlotWidth / 2f, Height = Heights[i] };
            s.Root = new Control { Position = new Vector2(Cells[i].X * SlotWidth, (Cells[i].Y - 1) * RowHeight), Visible = false, Modulate = new Color(1, 1, 1, 0), MouseFilter = Control.MouseFilterEnum.Ignore };

            var path = ImagePath(k);
            if (ResourceLoader.Exists(path))
            {
                var tex = GD.Load<Texture2D>(path);
                var sp = new Sprite2D { Texture = tex, Centered = false };
                sp.Offset = new Vector2(-tex.GetWidth() / 2f, -tex.GetHeight());   // pied de l'image à l'origine
                float k2 = Heights[i] / tex.GetHeight();
                sp.Scale = new Vector2(k2, k2);
                s.BaseScale = k2;
                s.SpriteWidth = tex.GetWidth() * k2;
                s.Art = sp;
            }
            else
            {
                var holder = new Node2D();
                var g = new Label { Text = SpiritInfo.Glyph(k), Position = new Vector2(-30, -80) };
                g.AddThemeFontSizeOverride("font_size", 64);
                holder.AddChild(g);
                s.Art = holder;
            }
            s.Art.Position = new Vector2(s.CenterX, -(BarHeight + 4));
            s.Root.AddChild(s.Art);

            s.Back = new Polygon2D { Color = BarBack };
            s.Fill = new Polygon2D { Color = BarFill };
            s.Outline = new Line2D { Width = 1.6f, DefaultColor = BarOutline, Closed = true, JointMode = Line2D.LineJointMode.Round };
            s.Root.AddChild(s.Back); s.Root.AddChild(s.Fill); s.Root.AddChild(s.Outline);

            s.Count = new Label { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
                                  MouseFilter = Control.MouseFilterEnum.Ignore };
            s.Count.AddThemeFontSizeOverride("font_size", 16);
            s.Count.AddThemeColorOverride("font_color", TextColor);
            s.Count.AddThemeColorOverride("font_outline_color", new Color(0, 0, 0, 1));
            s.Count.AddThemeConstantOverride("outline_size", 6);
            s.Root.AddChild(s.Count);

            AddChild(s.Root);
            _s[i] = s;
            DrawBar(s, BarMinWidth);
        }

        _hint = new Label { Text = "Choose a Spirit", Visible = false, MouseFilter = Control.MouseFilterEnum.Ignore,
                            Position = new Vector2(0, -2 * RowHeight - 50), ZIndex = 150 };
        _hint.AddThemeFontSizeOverride("font_size", 26);
        _hint.AddThemeColorOverride("font_color", TextColor);
        _hint.AddThemeColorOverride("font_outline_color", new Color(0, 0, 0, 1));
        _hint.AddThemeConstantOverride("outline_size", 8);
        AddChild(_hint);

        _tipAnchor = new Control { Name = "SpiritTipAnchor", MouseFilter = Control.MouseFilterEnum.Ignore };
        AddChild(_tipAnchor);
    }

    public override void _ExitTree()
    {
        HideTip();
        if (_picking) NTargetManager.Instance?.CancelTargeting();
    }

    private void HideTip()
    {
        if (_tipKey != null && _tipAnchor != null) NHoverTipSet.Remove(_tipAnchor);
        _tipKey = null;
        _tipKind = null;
    }

    // ---------------------------------------------------------------- ciblage / survol

    /// <summary>Rectangle cliquable d'un esprit, dans le repère de cette vue.</summary>
    private Rect2 HitRect(Slot s)
    {
        float w = Mathf.Max(s.SpriteWidth, 90f);
        float top = -(s.Height + BarHeight + 4f);
        return new Rect2(s.Root.Position + new Vector2(s.CenterX - w / 2f, top), new Vector2(w, s.Height + BarHeight + 4f));
    }

    private SpiritKind? HitTest()
    {
        var m = GetLocalMousePosition();
        foreach (var k in SpiritInfo.All)
        {
            var s = _s[(int)k];
            if (s != null && s.Root.Visible && HitRect(s).HasPoint(m)) return k;
        }
        return null;
    }

    /// <summary>Flèche de ciblage : l'esprit est choisi en cliquant dessus. Renvoie null si la vue a disparu.</summary>
    public static Task<SpiritKind?> PickTarget(Player owner, IReadOnlyList<SpiritKind> valid, NCardPlay? play = null)
    {
        var node = NCombatRoom.Instance?.GetCreatureNode(owner.Creature);
        var view = node?.GetNodeOrNull<SpiritView>(NodeName);
        if (view == null) return Task.FromResult<SpiritKind?>(valid.Count > 0 ? valid[0] : null);
        return view.BeginPick(valid, play);
    }

    private Control GetArea(SpiritKind k)
    {
        int i = (int)k;
        if (_areas[i] == null)
        {
            var a = new Control { Name = $"SpiritTarget{i}", MouseFilter = Control.MouseFilterEnum.Ignore, ZIndex = 100 };
            a.SetMeta(TargetMeta, i);
            a.MouseEntered += () => { var m = NTargetManager.Instance; if (m != null && m.IsInSelection) m.OnNodeHovered(a); };
            a.MouseExited += () => { var m = NTargetManager.Instance; if (m != null && m.IsInSelection) m.OnNodeUnhovered(a); };
            AddChild(a);
            _areas[i] = a;
        }
        return _areas[i]!;
    }

    private static SpiritKind? KindOf(Node? n)
        => n is Control c && c.HasMeta(TargetMeta) ? (SpiritKind)(int)c.GetMeta(TargetMeta) : null;

    /// <summary>
    /// Utilise la flèche de ciblage du jeu (grise tant qu'elle ne survole rien de valide, rouge sur un esprit),
    /// avec les esprits comme seules cibles autorisées.
    /// </summary>
    private async Task<SpiritKind?> BeginPick(IReadOnlyList<SpiritKind> valid, NCardPlay? play)
    {
        _play = play;
        _valid = valid.ToList();
        _picking = true;
        foreach (var k in _valid)
        {
            var s = _s[(int)k];
            if (s == null || !s.Root.Visible) continue;
            var a = GetArea(k);
            var r = HitRect(s);
            a.Position = r.Position;
            a.Size = r.Size;
            a.MouseFilter = Control.MouseFilterEnum.Stop;
        }

        Node? result = null;
        try
        {
            var mgr = NTargetManager.Instance;
            Func<bool> exitEarly = () => play != null && !SpiritTargeting.IsAlive(play);
            Func<Node, bool> filter = n => KindOf(n) is { } kk && _valid.Contains(kk);
            if (play?.CardNode != null)
                mgr.StartTargeting(TargetType.AnyEnemy, (Control)play.CardNode, TargetMode.ClickMouseToTarget, exitEarly, filter);
            else
                mgr.StartTargeting(TargetType.AnyEnemy, GetViewportRect().Size / 2f, TargetMode.ClickMouseToTarget, exitEarly, filter);
            result = await mgr.SelectionFinished();
        }
        catch (Exception e) { GD.PrintErr($"Spirit targeting: {e}"); }

        var kind = KindOf(result);
        EndPick();
        return kind != null && _valid.Contains(kind.Value) ? kind : null;
    }

    private void EndPick()
    {
        _picking = false;
        _play = null;
        foreach (var a in _areas) if (a != null) a.MouseFilter = Control.MouseFilterEnum.Ignore;
        foreach (var kind in SpiritInfo.All) if (_s[(int)kind] != null) _s[(int)kind].Art.Modulate = Colors.White;
    }

    public override void _Process(double delta)
    {
        // la carte a été annulée par le jeu (clic droit, etc.) : on abandonne le ciblage
        
        var hover = HitTest();

        // tooltip : "Ink Turtle. Holds X ink."
        if (hover != null && _owner != null && SpiritsPower.Of(_owner) is { } p && p.IsSummoned(hover.Value))
        {
            var kind = hover.Value;
            int ink = p.GetInk(kind);
            string key = $"{(int)kind}|{ink}";
            if (_tipKey != key)
            {
                HideTip();
                var slot = _s[(int)kind];
                var rect = HitRect(slot);
                _tipAnchor.Position = rect.Position;
                _tipAnchor.Size = rect.Size;
                var title = new LocString("cards", "PAINTER-SPIRIT_TIP.title");
                title.Add("Name", SpiritInfo.Name(kind));
                var body = new LocString("cards", "PAINTER-SPIRIT_TIP.description");
                body.Add("Ink", ink);
                NHoverTipSet.CreateAndShow(_tipAnchor, new HoverTip(title, body), HoverTipAlignment.Right);
                _tipKey = key;
                _tipKind = kind;
            }
        }
        else HideTip();

        if (!_picking) return;
        foreach (var k in SpiritInfo.All)
        {
            var s = _s[(int)k]; if (s == null) continue;
            bool valid = _valid.Contains(k);
            s.Art.Modulate = !valid ? Colors.White
                           : hover == k ? new Color(1.7f, 1.45f, 1.1f)
                           : new Color(1.15f, 1.15f, 1.15f);
        }
    }

    private Player? _owner;

    /// <summary>Barre en pointe (comme la barre de PV) de largeur w, centrée sous l'esprit.</summary>
    private static Vector2[] Shape(float x0, float w, float h, float inset)
    {
        float t = Mathf.Min(BarTip, w / 2f);
        float l = x0 + inset, r = x0 + w - inset, top = inset, bot = h - inset, mid = h / 2f;
        return new[] { new Vector2(l, mid), new Vector2(l + t, top), new Vector2(r - t, top),
                       new Vector2(r, mid), new Vector2(r - t, bot), new Vector2(l + t, bot) };
    }

    private void DrawBar(Slot s, float w)
    {
        s.CurWidth = w;
        float x0 = s.CenterX - w / 2f;
        s.Back.Polygon = Shape(x0, w, BarHeight, 0f);
        s.Fill.Polygon = Shape(x0, w, BarHeight, 2.5f);
        s.Outline.Points = Shape(x0, w, BarHeight, 0f);
        s.Count.Position = new Vector2(s.CenterX - 50f, -3f);
        s.Count.Size = new Vector2(100f, BarHeight + 6f);
    }

    /// <summary>Largeur de référence commune : celle du Dragon, pour que toutes les barres grandissent de la même façon.</summary>
    private float BarReferenceWidth()
    {
        var dragon = _s[(int)SpiritKind.Dragon];
        return dragon != null && dragon.SpriteWidth > 0f ? dragon.SpriteWidth : BarFallbackWidth;
    }

    private float TargetWidth(Slot s, int ink)
        => Mathf.Max(BarMinWidth, BarReferenceWidth() * ink / ReferenceInk);   // pas de plafond : continue au-delà de 30

    private void Apply(SpiritsPower? p)
    {
        foreach (var k in SpiritInfo.All)
        {
            int i = (int)k;
            var s = _s[i]; if (s == null) continue;
            int ink = p?.GetInk(k) ?? -1;
            if (ink < 0) { s.Root.Visible = false; s.LastInk = -1; continue; }

            if (!s.Root.Visible)
            {
                s.Root.Visible = true;
                CreateTween().TweenProperty(s.Root, "modulate:a", 1f, 0.5);
                DrawBar(s, BarMinWidth);          // repart petite à l'invocation
            }

            s.Count.Text = $"{ink}";
            float from = s.CurWidth, to = TargetWidth(s, ink);
            CreateTween().TweenMethod(Callable.From<float>(w => DrawBar(s, w)), from, to, 0.35)
                         .SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.Out);

            // le sprite grossit avec l'encre, sans plafond : volume = 1 + (GrowthVolume-1) * encre / GrowthInk (taille = racine cubique)
            float volume = 1f + (GrowthVolume - 1f) * ink / GrowthInk;
            float target = s.BaseScale * GrowFromInk * Mathf.Pow(volume, 1f / 3f);
            var t = CreateTween();
            if (s.LastInk >= 0 && ink != s.LastInk)
                t.TweenProperty(s.Art, "scale", Vector2.One * target * 1.12f, 0.1);
            t.TweenProperty(s.Art, "scale", Vector2.One * target, 0.25).SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
            s.LastInk = ink;
        }
    }
}