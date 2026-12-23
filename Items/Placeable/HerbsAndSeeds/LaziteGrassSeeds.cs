using Avalon.Common;
using Avalon.Tiles.Blastplains;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Items.Placeable.HerbsAndSeeds;

public class LaziteGrassSeeds : ModItem
{
	public override string Texture => ModContent.GetInstance<AvalonConfig>().VanillaTextureReplacement ? $"Avalon/Items/Placeable/HerbsAndSeeds/{Name}_Alt" : base.Texture;
	public override void SetStaticDefaults()
	{
		Item.ResearchUnlockCount = 25; // example mod is missing this

		ItemID.Sets.GrassSeeds[Type] = true;
		ItemID.Sets.GrassSeedDirtTiles[Type] = [ModContent.TileType<BlastedStone>()];

		ItemID.Sets.DisableAutomaticPlaceableDrop[Type] = true; // Seeds are not recovered when grass tiles are destroyed.
	}
	public override void SetDefaults()
	{
		Item.DefaultToPlaceableTile(ModContent.TileType<LaziteGrass>());
		Item.value = Item.buyPrice(copper: 20);
	}

	// Note: The OverridePlacementTile hook exists on both ModItem and ModTile. ExampleGrass.OverridePlacementTile handles changing the grass tile placed by this item depending on the existing "dirt" tile. We could have implemented that here, but there are some cases where OverridePlacementTile is called without any Item context, so in this case it is better to implement that logic in the ModTile instead of the ModItem.
}
