using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Painter.PainterCode.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using Painter.PainterCode.Cards;
using Painter.PainterCode.Cards.KanjiCards;
using Painter.PainterCode.Cards.Spirits;
using Painter.PainterCode.Relics;

namespace Painter.PainterCode.Character;

public class Painter : PlaceholderCharacterModel
{
    public const string CharacterId = "Painter";

    public static readonly Color Color = new("715ECC");

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Neutral;
    public override int StartingHp => 78;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikePainter>(),
        ModelDb.Card<StrikePainter>(),
        ModelDb.Card<StrikePainter>(),
        ModelDb.Card<StrikePainter>(),
        ModelDb.Card<StrikePainter>(),
        ModelDb.Card<DefendPainter>(),
        ModelDb.Card<DefendPainter>(),
        ModelDb.Card<DefendPainter>(),
        ModelDb.Card<DefendPainter>(),
        ModelDb.Card<DefendPainter>(),
        ModelDb.Card<BrushKata>(),
        ModelDb.Card<FirstStroke>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<PaintersBrush>()
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<PainterCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<PainterRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<PainterPotionPool>();

    /*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
        override all the other methods that define those assets.
        These are just some of the simplest assets, given some placeholders to differentiate your character with.
        You don't have to, but you're suggested to rename these images. */
    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }

    public override string CustomIconTexturePath => "character_icon_painter.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_painter.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "map_marker_painter.png".CharacterUiPath();
    public override string CustomVisualPath  => $"{MainFile.ResPath}/scenes/painter_visuals.tscn";
    public override string CustomCharacterSelectBg  => $"{MainFile.ResPath}/scenes/character_select_background.tscn";
}