using Avalon.Common;
using Avalon.Tiles.Hellcastle;
using Terraria;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace Avalon.WorldGeneration.Passes;

internal class Ectovines : GenPass
{
	public Ectovines() : base("Ectovines", 897.331f) { }

	protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
	{
		if (ModContent.GetInstance<AvalonClientConfig>().UnimplementedStructureGen)
		{
			for (int x = 0; x < Main.maxTilesX; x++)
			{
				int vineLength = 0;
				for (int y = 0; y < Main.maxTilesY; y++)
				{
					if (vineLength > 0 && !Main.tile[x, y].HasTile)
					{
						Main.tile[x, y].TileType = (ushort)ModContent.TileType<Tiles.Hellcastle.Ectovines>();
						Tile t = Main.tile[x, y];
						t.HasTile = true;
						vineLength--;
					}
					else
					{
						vineLength = 0;
					}

					if (Main.tile[x, y].HasTile &&
						Main.tile[x, y].TileType == (ushort)ModContent.TileType<Ectograss>() &&
						!Main.tile[x, y].BottomSlope && WorldGen.genRand.Next(5) < 3)
					{
						vineLength = WorldGen.genRand.Next(1, 10);
					}
				}
			}
		}
	}
}
