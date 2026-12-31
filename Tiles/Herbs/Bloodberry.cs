using Avalon.Common.Templates;
using Avalon.Items.Material.Herbs;
using Avalon.Tiles.Savanna;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Tiles.Herbs;

public class Bloodberry : HerbTemplate
{
	public override int HerbDrop => ModContent.ItemType<Items.Material.Herbs.Bloodberry>();
	public override int SeedDrop => ModContent.ItemType<BloodberrySeeds>();
	public override int[] ValidAnchorTiles =>
	[
		TileID.Crimstone,
		TileID.CrimsonGrass,
		TileID.CrimsonJungleGrass,
		ModContent.TileType<CrimsonSavannaGrass>()
	];
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		DustType = DustID.Crimson;

		AddMapEntry(Color.IndianRed, this.GetLocalization("MapEntry"));
	}
	public override void RandomUpdate(int i, int j)
	{
		Tile tile = Framing.GetTileSafely(i, j); //Safe way of getting a tile instance
		PlantStage stage = GetStage(i, j); //The current stage of the herb

		//Only grow to the next stage if there is a next stage. We dont want our tile turning pink!
		if (stage == PlantStage.Planted && Main.rand.NextBool(8))
		{
			tile.TileFrameX += 18;
			if (Main.netMode != NetmodeID.SinglePlayer)
				NetMessage.SendTileSquare(-1, i, j, 1);
		}
		if (stage == PlantStage.Mature)
		{
			if (Main.bloodMoon || Main.moonPhase == 0)
			{
				tile.TileFrameX = 36;
			}
			else tile.TileFrameX = 18;
			if (Main.netMode != NetmodeID.SinglePlayer)
				NetMessage.SendTileSquare(-1, i, j, 1);
		}
		if (stage == PlantStage.Blooming && (!Main.bloodMoon || Main.moonPhase != 0))
		{
			tile.TileFrameX = 18;
			if (Main.netMode != NetmodeID.SinglePlayer)
				NetMessage.SendTileSquare(-1, i, j, 1);
		}
		//if (stage != PlantStage.Grown)
		//{
		//    //Increase the x frame to change the stage
		//    tile.frameX += FrameWidth;

		//    //If in multiplayer, sync the frame change
		//    if (Main.netMode != NetmodeID.SinglePlayer)
		//        NetMessage.SendTileSquare(-1, i, j, 1);
		//}
	}
}
