using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Tiles.CrystalMines;

public class CrystalStoneCrystals : ModTile
{
	public override void SetStaticDefaults()
	{
		Main.tileSolid[Type] = true;
		Main.tileLighted[Type] = true;

		Main.tileMerge[ModContent.TileType<CrystalStone>()][Type] = true;

		TileID.Sets.ChecksForMerge[Type] = true;

		HitSound = SoundID.Tink;
		DustType = ModContent.DustType<Dusts.CrystalDust>();
		MinPick = 400;

		AddMapEntry(new Color(184, 179, 255));
	}
	public override void ModifyFrameMerge(int i, int j, ref int up, ref int down, ref int left, ref int right, ref int upLeft, ref int upRight, ref int downLeft, ref int downRight)
	{
		// We use this method to set the merge values of the adjacent tiles to -2 if the tile nearby matches
		// -2 is what terraria uses to designate the tiles that will merge with ours using the custom frames
		WorldGen.TileMergeAttempt(-2, ModContent.TileType<CrystalStone>(), ref up, ref down, ref left, ref right, ref upLeft, ref upRight, ref downLeft, ref downRight);
	}
	public override void NearbyEffects(int i, int j, bool closer)
	{
		if (Main.rand.NextBool(4000))
		{
			int num162 = Dust.NewDust(new Vector2(i * 16, j * 16), 16, 16, ModContent.DustType<Dusts.CrystalDust>(), 0f, 0f, 128, default,
				0.75f);
			Main.dust[num162].noGravity = true;
			Main.dust[num162].velocity *= 0.1f;
			Main.dust[num162].fadeIn = 1f;
			//Main.dust[num162].scale;
		}
	}
	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		r = 0.06f;
		g = 0.04f;
		b = 0.08f;
	}
}
