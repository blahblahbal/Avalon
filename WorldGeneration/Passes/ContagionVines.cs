using Avalon.Tiles.Contagion;
using Terraria;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace Avalon.WorldGeneration.Passes;

internal class ContagionVines(string name, double loadWeight) : GenPass(name, loadWeight)
{
	protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
	{
		for (int x = 0; x < Main.maxTilesX; x++)
		{
			int vineLength = 0;
			for (int y = 0; y < Main.maxTilesY; y++)
			{
				if (vineLength > 0 && !Main.tile[x, y].HasTile)
				{
					Tile t = Main.tile[x, y];
					t.HasTile = true;
					t.TileType = (ushort)ModContent.TileType<Tiles.Contagion.ContagionVines>();
					vineLength--;
				}
				else
				{
					vineLength = 0;
				}
				if (Main.tile[x, y].HasTile && Main.tile[x, y].TileType == (ushort)ModContent.TileType<ContagionGrass>() && !Main.tile[x, y].BottomSlope && WorldGen.genRand.Next(5) < 3)
				{
					vineLength = WorldGen.genRand.Next(1, 10);
				}
			}
		}
	}
}
