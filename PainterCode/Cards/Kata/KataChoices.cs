using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Character;
using Painter.PainterCode.Kanji;
using Painter.PainterCode.Kata;
using Painter.PainterCode.Extensions;

namespace Painter.PainterCode.Cards.KataCards;

// Cartes jetons proposées par Kata Pivot (jamais jouées : seul leur choix compte).
// Illustration provisoire : les icônes des pouvoirs de mouvement. À remplacer par de vraies images
// (kata_choice_jo.png, kata_choice_ha.png, kata_choice_kyu.png) en retirant les 2 overrides.
public class KataChoiceJo() : PainterTokenCard(0, CardType.Skill, CardRarity.Token, TargetType.Self)
{
    public override string CustomPortraitPath => "jo_power.png".BigPowerImagePath();
    public override string PortraitPath => "jo_power.png".PowerImagePath();
    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) => Task.CompletedTask;
}

public class KataChoiceHa() : PainterTokenCard(0, CardType.Skill, CardRarity.Token, TargetType.Self)
{
    public override string CustomPortraitPath => "ha_power.png".BigPowerImagePath();
    public override string PortraitPath => "ha_power.png".PowerImagePath();
    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) => Task.CompletedTask;
}

public class KataChoiceKyu() : PainterTokenCard(0, CardType.Skill, CardRarity.Token, TargetType.Self)
{
    public override string CustomPortraitPath => "kyu_power.png".BigPowerImagePath();
    public override string PortraitPath => "kyu_power.png".PowerImagePath();
    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) => Task.CompletedTask;
}
