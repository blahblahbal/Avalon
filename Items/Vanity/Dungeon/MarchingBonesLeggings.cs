using Avalon.Common.Extensions;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Items.Vanity.Dungeon;

[AutoloadEquip(EquipType.Legs)]
[LegacyName("DungeonPants")]
public class MarchingBonesLeggings : ModItem
{
	public override void SetDefaults()
	{
		Item.DefaultToVanity();
		Item.rare = ItemRarityID.Yellow;
		Item.value = Item.sellPrice(0, 0, 90);
	}
}
