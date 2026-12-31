using Avalon.Common.Templates;
using Avalon.Dusts;
using Avalon.Items.Material.Herbs;
using Avalon.Tiles.Savanna;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Tiles.Herbs;

//A plant with 3 stages, planted, growing and grown.
//Sadly, modded plants are unable to be grown by the flower boots
public class TwilightPlume : HerbTemplate
{
	public override int HerbDrop => ModContent.ItemType<Items.Material.Herbs.TwilightPlume>();
	public override int SeedDrop => ModContent.ItemType<TwilightPlumeSeeds>();
	public override int[] ValidAnchorTiles =>
	[
		ModContent.TileType<SavannaGrass>()
	];
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		DustType = ModContent.DustType<SavannaGrassBladeDust>();

		AddMapEntry(new Color(191, 0, 81), this.GetLocalization("MapEntry"));
	}

	public override void RandomUpdate(int i, int j)
	{
		Tile tile = Framing.GetTileSafely(i, j); //Safe way of getting a tile instance
		PlantStage stage = GetStage(i, j); //The current stage of the herb

		//Only grow to the next stage if there is a next stage. We dont want our tile turning pink!
		if (stage != PlantStage.Blooming && Main.rand.NextBool(13))
		{
			//Increase the x frame to change the stage
			tile.TileFrameX += 18;

			//If in multiplayer, sync the frame change
			if (Main.netMode != NetmodeID.SinglePlayer)
				NetMessage.SendTileSquare(-1, i, j, 1);
		}
	}
}
