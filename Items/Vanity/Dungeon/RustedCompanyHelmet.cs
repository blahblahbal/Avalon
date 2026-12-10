using Avalon.Common;
using Avalon.Common.Extensions;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Items.Vanity.Dungeon;

[AutoloadEquip(EquipType.Head)]
[LegacyName("RustyHelmet")]
public class RustedCompanyHelmet : ModItem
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
public class RustedCompanyHood : RustedCompanyHelmet { }