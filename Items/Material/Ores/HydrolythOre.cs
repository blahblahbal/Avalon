using Avalon.Rarities;
using Terraria;
using Terraria.ModLoader;

namespace Avalon.Items.Material.Ores;

public class HydrolythOre : ModItem
{
	public override void SetDefaults()
	{
		Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.Ores.HydrolythOre>());
		Item.rare = ModContent.RarityType<PostMoonlordRarities.Teal_14>();
		Item.value = Item.sellPrice(0, 0, 15);
	}
}
