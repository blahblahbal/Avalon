using Terraria.ModLoader;

namespace Avalon.Items.Placeable.Tile;

public class PindanstoneBrick : ModItem
{
	public override void SetStaticDefaults()
	{
		Item.ResearchUnlockCount = 100;
	}

	public override void SetDefaults()
	{
		Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.Savanna.Pindanstone>());
	}
}
