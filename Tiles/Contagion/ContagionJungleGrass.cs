using Avalon.Common.Templates;
using Avalon.Data.Sets;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Tiles.Contagion;

public class ContagionJungleGrass : GrassTemplate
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

		TileID.Sets.Conversion.JungleGrass[Type] = true;
		TileID.Sets.GrassSpecial[Type] = true; // Indicates that this tile is a grass tile that uses TileID.Mud as its soil tile.
		TileID.Sets.GrassNotKilledWhenSurrounded[Type] = true;

		AddMapEntry(new Color(147, 166, 42));
	}

	//public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
	//{
	//	if (fail && !effectOnly)
	//	{
	//		noItem = true;
	//		Main.tile[i, j].TileType = TileID.Mud;
	//		WorldGen.SquareTileFrame(i, j);
	//	}
	//}
}
