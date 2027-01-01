using Avalon.Dusts;
using Avalon.Tiles.Ores;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Tiles.Blastplains;

public class CaesiumCrystal : ModTile
{
	public override void SetStaticDefaults()
	{
		Main.tileSolid[Type] = true;
		Main.tileBrick[Type] = true;

		Main.tileMerge[ModContent.TileType<CaesiumOre>()][Type] = true;

		TileID.Sets.ChecksForMerge[Type] = true;

		DustType = ModContent.DustType<CaesiumDust>();
		HitSound = SoundID.Item27;

		AddMapEntry(new Color(10, 102, 32));
	}

	public override void ModifyFrameMerge(int i, int j, ref int up, ref int down, ref int left, ref int right, ref int upLeft, ref int upRight, ref int downLeft, ref int downRight)
	{
		// We use this method to set the merge values of the adjacent tiles to -2 if the tile nearby matches
		// -2 is what terraria uses to designate the tiles that will merge with ours using the custom frames
		WorldGen.TileMergeAttempt(-2, ModContent.TileType<CaesiumOre>(), ref up, ref down, ref left, ref right, ref upLeft, ref upRight, ref downLeft, ref downRight);
	}
}
