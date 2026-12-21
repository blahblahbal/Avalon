using Avalon.Common.Templates;
using Avalon.Data.Sets;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Tiles.Savanna;

public class SavannaGrass : GrassTemplate
{
	public override int[] SoilTypes => TileSets.SavannaGrassSoilTypes;
	public override bool SpreadsToSoil => false; // this is just for testing purposes
	public override int ShortPlants => ModContent.TileType<SavannaPlants>();
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		// Indicates that this tile is a grass tile that uses Loam as its "dirt" tile.
		TileID.Sets.NeedsGrassFraming[Type] = true;
		TileID.Sets.NeedsGrassFramingDirt[Type] = ModContent.TileType<Loam>();
		TileID.Sets.Infectable[Type] = true;

		AddMapEntry(new Color(159, 121, 57));
	}

	//public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
	//{
	//    if (fail && !effectOnly)
	//    {
	//        Main.tile[i, j].TileType = (ushort)ModContent.TileType<Loam>();
	//        WorldGen.SquareTileFrame(i, j);
	//    }
	//}
}
