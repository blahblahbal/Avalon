using Avalon.Common;
using Avalon.Tiles.Contagion;
using MonoMod.Cil;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Hooks
{
	internal class BacciliteReplacement : ModHook
	{
		public override void Load()
		{
			IL_WorldGen.ShimmerMakeBiome += AddShimmerAlternativeChecks;
			IL_WorldGen.badOceanCaveTiles += IL_WorldGen_badOceanCaveTiles;
			IL_WorldGen.GERunner += IL_WorldGen_GERunner;
			On_WorldGen.PlacePot += On_WorldGen_PlacePot;
		}

		private bool On_WorldGen_PlacePot(On_WorldGen.orig_PlacePot orig, int x, int y, ushort type, int style)
		{
			if (Main.tile[x, y + 1].TileType == ModContent.TileType<Chunkstone>() ||
				Main.tile[x, y + 1].TileType == ModContent.TileType<Snotsand>() ||
				Main.tile[x, y + 1].TileType == ModContent.TileType<ContagionGrass>())
			{
				style = 0;
				type = (ushort)ModContent.TileType<ContagionPot>();
			}
			if (Main.tile[x, y + 1].TileType == ModContent.TileType<Tiles.Savanna.SavannaGrass>() ||
				Main.tile[x, y + 1].TileType == ModContent.TileType<Tiles.Savanna.Pindan>())
			{
				style = 0;
				type = (ushort)ModContent.TileType<Tiles.Savanna.SavannaPot>();
			}
			if (Main.tile[x, y + 1].TileType == ModContent.TileType<Tiles.Savanna.TuhrtlBrick>())
			{
				style = 0;
				type = (ushort)ModContent.TileType<Tiles.Savanna.TuhrtlPot>();
			}
			return orig.Invoke(x, y, type, style);
		}

		private void IL_WorldGen_GERunner(ILContext il)
		{
			Utilities.AddAlternativeIdChecks(il, TileID.Crimstone, id => Data.Sets.TileSets.Chunkstone[id]);
		}

		private void IL_WorldGen_badOceanCaveTiles(ILContext il)
		{
			Utilities.AddAlternativeIdChecks(il, TileID.Ebonstone, id => Data.Sets.TileSets.Chunkstone[id]);
			Utilities.AddAlternativeIdChecks(il, TileID.DemonAltar, id => Data.Sets.TileSets.Altar[id]);
			Utilities.AddAlternativeIdChecks(il, TileID.ShadowOrbs, id => Data.Sets.TileSets.Orb[id]);
			Utilities.AddAlternativeIdChecks(il, WallID.EbonstoneUnsafe, id => Data.Sets.WallSets.Chunkstone[id]);
		}

		public static void AddShimmerAlternativeChecks(ILContext il) => Utilities.AddAlternativeIdChecks(il, TileID.Ebonstone, id => Data.Sets.TileSets.Chunkstone[id]);
	}
}
