using Avalon.Common;
using Avalon.Common.Extensions;
using Avalon.Core;
using Avalon.Data.Sets;
using Avalon.PlayerDrawLayers;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Items.Vanity;
[AutoloadEquip(EquipType.Head)]
public class BlockHead : ModItem
{
	public override void SetStaticDefaults()
	{
		ArmorSets.Head.LayerdAboveShoulder[Item.headSlot] = true;
	}
	public override void SetDefaults()
	{
		Item.DefaultToVanity();
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(0, 0, 1);
	}
	public override void AddRecipes()
	{
		CreateRecipe().AddTile(TileID.Furnaces).AddIngredient(ItemID.ClayBlock, 30).Register();
	}
	public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
	{
		if (methodName != OverShoulderHeads.METHOD_NAME)
			return false;
		drawData.sourceRect = AvalonUtils.SingleFrameHelmetSourceRect(drawInfo.drawPlayer);
		return true;
	}
}
