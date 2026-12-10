using Avalon.Common;
using Avalon.Common.Extensions;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Items.Vanity.Dungeon;

[AutoloadEquip(EquipType.Head)]
public class PhantomMask : ModItem
{
	public override void SetStaticDefaults()
	{
		ArmorIDs.Head.Sets.IsTallHat[Item.headSlot] = true;
	}
	public override void SetDefaults()
	{
		Item.DefaultToVanity();
		Item.rare = ItemRarityID.Cyan;
		Item.value = Item.sellPrice(0, 1, 10);
	}
	public override Color? GetAlpha(Color lightColor) => Color.White;
	public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
	{
		drawData.color = AvalonUtils.PlayerGlowColor(ref drawInfo, Color.White);
		return base.ModifyEquipTextureDraw(ref drawInfo, ref drawData, equipTexture, methodName);
	}
}
