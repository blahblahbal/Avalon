using Avalon.Common;
using Avalon.Common.Extensions;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Items.Vanity.Dungeon;

[AutoloadEquip(EquipType.Legs)]
[LegacyName("HellArmoredGreaves")]
public class MoltenLegionGreaves : ModItem
{
	public override void SetDefaults()
	{
		Item.DefaultToVanity();
		Item.rare = ItemRarityID.Yellow;
		Item.value = Item.sellPrice(0, 0, 90);
	}
	public override Color? GetAlpha(Color lightColor) => new Color(255, Math.Max(lightColor.G, (byte)175), lightColor.B);
	public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
	{
		drawData.color = drawData.color = AvalonUtils.PlayerGlowColor(ref drawInfo, drawInfo.drawPlayer.isFullbright ? Color.White : GetAlpha(drawInfo.colorArmorHead).Value);
		return base.ModifyEquipTextureDraw(ref drawInfo, ref drawData, equipTexture, methodName);
	}
}

[AutoloadEquip(EquipType.Legs)]
public class MoltenLegionLeggings : MoltenLegionGreaves { }
