using Avalon.Common;
using Avalon.Common.Extensions;
using Avalon.Data.Sets;
using Avalon.PlayerDrawLayers;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Items.Vanity.Dungeon;

[AutoloadEquip(EquipType.Head)]
[LegacyName("DungeonHelmet")]
public class MarchingBonesHelmet : ModItem
{
	public override void SetDefaults()
	{
		Item.DefaultToVanity();
		Item.rare = ItemRarityID.Yellow;
		Item.value = Item.sellPrice(0, 0, 90);
	}
	public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
	{
		drawData.sourceRect = AvalonUtils.SingleFrameHelmetSourceRect(drawInfo.drawPlayer);
		return base.ModifyEquipTextureDraw(ref drawInfo, ref drawData, equipTexture, methodName);
	}
}
[AutoloadEquip(EquipType.Head)]
public class MarchingBonesGreathelm : MarchingBonesHelmet { }
[AutoloadEquip(EquipType.Head)]
public class MarchingBonesSallet : MarchingBonesHelmet { }
[AutoloadEquip(EquipType.Head)]
public class MarchingBonesPickelhaube : MarchingBonesHelmet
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