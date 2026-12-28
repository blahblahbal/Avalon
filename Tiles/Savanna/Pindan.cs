using Avalon.Dusts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Tiles.Savanna;

public class Pindan : ModTile
{
	public override void SetStaticDefaults()
	{
		Main.tileBrick[Type] = true;
		Main.tileSolid[Type] = true;
		Main.tileBlockLight[Type] = true;

		Main.tileMerge[TileID.Dirt][Type] = true;
		Main.tileMerge[Type][TileID.Dirt] = true;

		TileID.Sets.CanBeDugByShovel[Type] = true;
		TileID.Sets.CanBeClearedDuringOreRunner[Type] = true;
		TileID.Sets.ChecksForMerge[Type] = true;

		MineResist = 0.5f;
		DustType = ModContent.DustType<TropicalMudDust>();

		AddMapEntry(new Color(113, 58, 29));
	}
}
