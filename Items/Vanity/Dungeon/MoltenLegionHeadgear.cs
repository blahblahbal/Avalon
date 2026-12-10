using Avalon.Common;
using Avalon.Common.Extensions;
using Avalon.Data.Sets;
using Avalon.PlayerDrawLayers;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Items.Vanity.Dungeon;

[AutoloadEquip(EquipType.Head)]
[LegacyName("HellArmoredHelmet")]
public class MoltenLegionHeadgear : ModItem
{
	public override void SetDefaults()
	{
		Item.DefaultToVanity();
		Item.rare = ItemRarityID.Yellow;
		Item.value = Item.sellPrice(0, 0, 90);
	}
	public override Color? GetAlpha(Color lightColor) => new Color(255,Math.Max(lightColor.G,(byte)175),lightColor.B);
	public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
	{
		drawData.color = drawData.color = AvalonUtils.PlayerGlowColor(ref drawInfo, drawInfo.drawPlayer.isFullbright ? Color.White : GetAlpha(drawInfo.colorArmorHead).Value);
		drawData.sourceRect = AvalonUtils.SingleFrameHelmetSourceRect(drawInfo.drawPlayer);
		return base.ModifyEquipTextureDraw(ref drawInfo, ref drawData, equipTexture, methodName);
	}
}
[AutoloadEquip(EquipType.Head)]
public class MoltenLegionHelmet : MoltenLegionHeadgear 
{
	public override void SetStaticDefaults()
	{
		ArmorSets.Head.LayerdAboveShoulder[Item.headSlot] = true;
	}
	public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
	{
		if (methodName != OverShoulderHeads.METHOD_NAME)
			return false;
		return base.ModifyEquipTextureDraw(ref drawInfo, ref drawData, equipTexture, methodName);
	}
}
[AutoloadEquip(EquipType.Head)]
public class MoltenLegionKabuto : MoltenLegionHeadgear
{
	public override void SetStaticDefaults()
	{
		ArmorSets.Head.LayerdAboveShoulder[Item.headSlot] = true;
	}
	public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
	{
		if (methodName != OverShoulderHeads.METHOD_NAME)
			return false;
		drawData.origin.Y += 2;
		return base.ModifyEquipTextureDraw(ref drawInfo, ref drawData, equipTexture, methodName);
	}
}