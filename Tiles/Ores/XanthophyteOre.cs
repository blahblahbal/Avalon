using Avalon.Data.Sets;
using Avalon.Dusts;
using Avalon.Tiles.Savanna;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Tiles.Ores;

public class XanthophyteOre : ModTile
{
	private readonly Color XanthophyteColor = new(210, 217, 0);

	public override void SetStaticDefaults()
	{
		Main.tileSolid[Type] = true;
		Main.tileShine2[Type] = true;
		Main.tileShine[Type] = 775;
		Main.tileSpelunker[Type] = true;
		Main.tileBlockLight[Type] = true;
		Main.tileOreFinderPriority[Type] = 705;

		Main.tileMerge[ModContent.TileType<SavannaGrass>()][Type] = true;

		//TileID.Sets.JungleSpecial[Type] = true;
		TileID.Sets.ChecksForMerge[Type] = true;
		TileID.Sets.Ore[Type] = true;
		TileID.Sets.FriendlyFairyCanLureTo[Type] = true;
		// Unlike chlorophyte
		TileID.Sets.OreMergesWithMud[Type] = true;

		HitSound = SoundID.Tink;
		DustType = ModContent.DustType<XanthophyteDust>();
		MinPick = 200;
		MineResist = 5f;

		AddMapEntry(XanthophyteColor, this.GetLocalization("MapEntry"));
	}

	public override void PostSetupTileMerge()
	{
		for (int i = 0; i < TileLoader.TileCount; i++)
		{
			if (TileSets.Pindan[i])
			{
				Main.tileMerge[i][Type] = true;
			}
		}
	}

	public override void ModifyFrameMerge(int i, int j, ref int up, ref int down, ref int left, ref int right, ref int upLeft, ref int upRight, ref int downLeft, ref int downRight)
	{
		// We use this method to set the merge values of the adjacent tiles to -2 if the tile nearby matches
		// -2 is what terraria uses to designate the tiles that will merge with ours using the custom frames
		WorldGen.TileMergeAttempt(-2, TileSets.Pindan, ref up, ref down, ref left, ref right, ref upLeft, ref upRight, ref downLeft, ref downRight);
		WorldGen.TileMergeAttempt(-2, ModContent.TileType<SavannaGrass>(), ref up, ref down, ref left, ref right, ref upLeft, ref upRight, ref downLeft, ref downRight);
	}

	public override bool CanExplode(int i, int j)
	{
		return false;
	}
}
