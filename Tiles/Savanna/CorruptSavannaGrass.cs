using Avalon.Common.Templates;
using Avalon.Data.Sets;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Tiles.Savanna;

public class CorruptSavannaGrass : GrassTemplate
{
	public override int[] SoilToGrassTypes => TileSets.Grass.Corrupt_SoilToGrass;
	public override bool SpreadsToSoil => false; // this is just for testing purposes
	public override int ShortPlants => TileID.CorruptPlants;
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		// Indicates that this tile is a grass tile that uses Loam as its "dirt" tile.
		TileID.Sets.NeedsGrassFraming[Type] = true;
		TileID.Sets.NeedsGrassFramingDirt[Type] = ModContent.TileType<Pindan>();
		TileID.Sets.GrassNotKilledWhenSurrounded[Type] = true;

		AddMapEntry(new Color(141, 137, 223));
	}

	//public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
	//{
	//	if (fail && !effectOnly)
	//	{
	//		Main.tile[i, j].TileType = (ushort)ModContent.TileType<Loam>();
	//		WorldGen.SquareTileFrame(i, j);
	//	}
	//}
}
