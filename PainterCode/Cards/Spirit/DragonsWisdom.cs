using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Painter.PainterCode.Kanji;
using Painter.PainterCode.Spirits;
using Painter.PainterCode.Character;

namespace Painter.PainterCode.Cards.Spirits;

public class DragonsWisdom() : PainterCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [PainterKeywords.SpiritDragon, CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("InkPer", 4M)
    ];

    // Amélioration : les cartes proposées sont améliorées (voir OnPlay), aucune valeur à modifier.
    protected override void OnUpgrade() { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int extra = 0;
        int ink = await SpiritsPower.Invoke(choiceContext, this.Owner, SpiritKind.Dragon, this);
        if (ink > 0)
        {
            extra = ink / this.DynamicVars["InkPer"].IntValue;
        }
        // 1 carte choisie + 1 de plus par tranche d'encre du Dragon
        await DragonOffer.Run(choiceContext, this.Owner, 1 + extra, this.IsUpgraded);
    }
}
