using Avalon.Common;
using Avalon.Common.Extensions;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Items.Vanity.Dungeon;

[AutoloadEquip(EquipType.Legs)]
public class PhantomPants : ModItem
{
	public override void SetDefaults()
	{
		Item.DefaultToVanity();
		Item.rare = ItemRarityID.Cyan;
		Item.value = Item.sellPrice(0, 1);
	}
	public override Color? GetAlpha(Color lightColor) => Color.White;
	public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
	{
		drawData.color = AvalonUtils.PlayerGlowColor(ref drawInfo, Color.White);
		return base.ModifyEquipTextureDraw(ref drawInfo, ref drawData, equipTexture, methodName);
	}
}
