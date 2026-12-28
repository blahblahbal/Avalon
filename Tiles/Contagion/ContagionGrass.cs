using Avalon.Common.Templates;
using Avalon.Data.Sets;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Tiles.Contagion;

[LegacyName("Ickgrass")]
public class ContagionGrass : GrassTemplate
{
	public override int[] SoilToGrassTypes => TileSets.Grass.Contagion_SoilToGrass;
	public override bool SpreadsToSoil => false; // this is just for testing purposes
	public override int ShortPlants => ModContent.TileType<ContagionPlants>();
	public override bool IsTileBiomeSightable(int i, int j, ref Color sightColor)
	{
		sightColor = ExxoAvalonOrigins.ContagionBiomeSightColor;
		return true;
	}
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		TileID.Sets.Conversion.Grass[Type] = true; // Indicates that this tile converts with other grass tiles. Also affects tile frameing and merging.
		TileID.Sets.Grass[Type] = true; // Indicates that this tile is a grass tile that uses TileID.Dirt as its "dirt" tile.
		TileID.Sets.Conversion.MergesWithDirtInASpecialWay[Type] = true; // Facilitates tile framing and merging with dirt.

		AddMapEntry(new Color(147, 166, 42));
	}

	//public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
	//{
	//	if (fail && !effectOnly)
	//	{
	//		if (Main.tile[i, j - 1].TileType == ModContent.TileType<ContagionPlants>())
	//		{
	//			WorldGen.KillTile(i, j - 1);
	//		}
	//		if (Main.tile[i, j + 1].TileType == ModContent.TileType<ContagionVines>())
	//		{
	//			WorldGen.KillTile(i, j + 1);
	//		}
	//		noItem = true;
	//		Main.tile[i, j].TileType = TileID.Dirt;
	//		WorldGen.SquareTileFrame(i, j);
	//	}
	//}
}
