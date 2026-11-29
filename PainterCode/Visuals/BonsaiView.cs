using System;
using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using Painter.PainterCode.Powers;

namespace Painter.PainterCode.Visuals;

/// <summary>
/// Bonsai d'encre affiché derrière le personnage.
/// - Une image par niveau (bonsai_stage0..5.png), fondu enchaîné entre les niveaux.
/// - La silhouette du niveau 5 reste visible en fantôme pour montrer l'objectif.
/// - L'arbre grossit légèrement avec l'encre entre deux seuils, pulse au gain, s'assombrit à la perte.
/// </summary>
public partial class BonsaiView : Node2D
{
    private const string NodeName = "BonsaiView";

    // Réglages visuels
    private static readonly Vector2 ViewOffset = new(0, -40);   // position par rapport au personnage
    private const float TargetHeight = 600f;                    // hauteur affichée de l'arbre
    private const float GhostAlpha = 0.25f;                     // opacité de la silhouette fantôme
    private static readonly Color GhostColor = new(0.55f, 0.65f, 0.8f, GhostAlpha);

    private readonly Sprite2D?[] _sprites = new Sprite2D?[6];
    private readonly Node2D _grow = new();   // conteneur qui grandit (le fantôme reste fixe)
    private Sprite2D? _ghost;
    private Label? _fallback;
    private int _stage = -1;
    private int _ink;
    private Tween? _scaleTween;

    /// <summary>Crée la vue si besoin et la synchronise avec l'état du Bonsai.</summary>
    public static void Sync(Creature creature)
    {
        // à vérifier : nom exact de l'accesseur du nœud d'une créature
        var node = NCombatRoom.Instance?.GetCreatureNode(creature);
        if (node == null) return;

        var view = node.GetNodeOrNull<BonsaiView>(NodeName);
        if (view == null)
        {
            view = new BonsaiView { Name = NodeName };
            node.AddChild(view);
        }

        // à vérifier : creature.Player (sinon passer le Player en paramètre)
        view.SetInk(BonsaiPower.CurrentInk(creature.Player), BonsaiPower.CurrentStage(creature.Player));
    }

    public override void _Ready()
    {
        ShowBehindParent = true;   // dessiné derrière le personnage (sinon essayer ZIndex = -1)
        Position = ViewOffset;

        // 1) Fantôme (derrière tout) : silhouette du niveau 5
        var ghostPath = $"{MainFile.ResPath}/images/bonsai/bonsai_stage5.png";
        if (ResourceLoader.Exists(ghostPath))
        {
            var gt = GD.Load<Texture2D>(ghostPath);
            _ghost = new Sprite2D { Texture = gt, Centered = false, Modulate = GhostColor };
            _ghost.Offset = new Vector2(-gt.GetWidth() / 2f, -gt.GetHeight());   // base du pot à l'origine
            float gk = TargetHeight / gt.GetHeight();
            _ghost.Scale = new Vector2(gk, gk);
            AddChild(_ghost);
        }

        // 2) Conteneur des niveaux (au-dessus du fantôme)
        AddChild(_grow);

        for (int i = 0; i <= 5; i++)
        {
            var path = $"{MainFile.ResPath}/images/bonsai/bonsai_stage{i}.png";
            if (!ResourceLoader.Exists(path)) continue;

            var tex = GD.Load<Texture2D>(path);
            var s = new Sprite2D { Texture = tex, Centered = false, Modulate = new Color(1, 1, 1, 0) };
            s.Offset = new Vector2(-tex.GetWidth() / 2f, -tex.GetHeight());
            float k = TargetHeight / tex.GetHeight();
            s.Scale = new Vector2(k, k);
            _grow.AddChild(s);
            _sprites[i] = s;
        }

        // Aucun PNG trouvé : texte de secours pour tester
        if (_sprites[0] == null)
        {
            _fallback = new Label { Text = "Bonsai 0" };
            _fallback.AddThemeFontSizeOverride("font_size", 48);
            AddChild(_fallback);
        }
    }

    public void SetInk(int ink, int stage)
    {
        stage = Math.Clamp(stage, 0, 5);
        bool up = ink > _ink;
        bool down = ink < _ink;
        _ink = ink;

        // Fondu enchaîné entre niveaux
        if (stage != _stage)
        {
            var old = _stage >= 0 ? _sprites[_stage] : null;
            var next = _sprites[stage];
            var t = CreateTween().SetParallel();
            if (old != null) t.TweenProperty(old, "modulate:a", 0f, 0.6f);
            if (next != null) t.TweenProperty(next, "modulate:a", 1f, 0.6f);
            _stage = stage;
            if (_fallback != null) _fallback.Text = $"Bonsai {stage}";
        }

        // Croissance continue entre deux seuils : 92 % -> 100 % de la taille
        float p = StageProgress(ink, stage);
        float target = 0.92f + 0.08f * p;
        _scaleTween?.Kill();
        _scaleTween = CreateTween();
        if (up) _scaleTween.TweenProperty(_grow, "scale", Vector2.One * (target * 1.05f), 0.12f);
        if (down) _grow.Modulate = new Color(0.6f, 0.6f, 0.6f);
        _scaleTween.TweenProperty(_grow, "scale", Vector2.One * target, 0.3f)
                   .SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
        if (down) CreateTween().TweenProperty(_grow, "modulate", Colors.White, 0.4f);

        // Le fantôme s'efface quand l'arbre est complet
        if (_ghost != null)
            CreateTween().TweenProperty(_ghost, "modulate:a", stage >= 5 ? 0f : GhostAlpha, 0.6f);
    }

    private static float StageProgress(int ink, int stage)
    {
        int[] th = BonsaiPower.Thresholds;
        int lower = stage == 0 ? 0 : th[stage - 1];
        int upper = stage < th.Length ? th[stage] : BonsaiPower.MaxInk;
        return Math.Clamp((ink - lower) / (float)Math.Max(1, upper - lower), 0f, 1f);
    }
}