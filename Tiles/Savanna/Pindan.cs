using Avalon.Common;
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

		TileID.Sets.ForcedDirtMerging[Type] = true;

		TileID.Sets.CanBeDugByShovel[Type] = true;
		TileID.Sets.CanBeClearedDuringOreRunner[Type] = true;
		TileID.Sets.ChecksForMerge[Type] = true;

		MineResist = 0.5f;
		DustType = ModContent.DustType<PindanDust>();

		AddMapEntry(new Color(113, 58, 29));
	}
	public override void PostSetupTileMerge()
	{
		for (int i = 0; i < TileLoader.TileCount; i++)
		{
			if (TileID.Sets.OreMergesWithMud[i])
			{
				TileMerge.MainTileMerge_BothWays(Type, i);
			}
		}
	}
}