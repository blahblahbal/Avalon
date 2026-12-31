using Avalon.Common.Templates;
using Avalon.Items.Material.Herbs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Tiles.Herbs;

public class Holybird : HerbTemplate
{
	public override int HerbDrop => ModContent.ItemType<Items.Material.Herbs.Holybird>();
	public override int SeedDrop => ModContent.ItemType<HolybirdSeeds>();
	public override int[] ValidAnchorTiles =>
	[
		TileID.Pearlstone,
		TileID.HallowedGrass,
		TileID.GolfGrassHallowed
	];
	public override FlipSprite FlipSpriteStyle => FlipSprite.Custom;
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		DustType = DustID.EnchantedNightcrawler;

		AddMapEntry(new Color(98, 52, 228), this.GetLocalization("MapEntry"));
	}
	public override void RandomUpdate(int i, int j)
	{
		Tile tile = Framing.GetTileSafely(i, j); //Safe way of getting a tile instance
		PlantStage stage = GetStage(i, j); //The current stage of the herb

		if (stage == PlantStage.Planted && Main.rand.NextBool(8))
		{
			tile.TileFrameX += 18;
			if (Main.netMode != NetmodeID.SinglePlayer)
				NetMessage.SendTileSquare(-1, i, j, 1);
		}
		if (stage == PlantStage.Mature)
		{
			if (Main.rand.NextBool(12))
			{
				tile.TileFrameX = 36;
			}
			if (Main.netMode != NetmodeID.SinglePlayer)
				NetMessage.SendTileSquare(-1, i, j, 1);
		}
	}
}
