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
		Main.tileMerge[Type][ModContent.TileType<Savanna.Pindan>()] = true;
		Main.tileMerge[ModContent.TileType<Savanna.Pindan>()][Type] = true;

		TileID.Sets.JungleSpecial[Type] = true;
		TileID.Sets.ChecksForMerge[Type] = true;
		TileID.Sets.Ore[Type] = true;
		TileID.Sets.FriendlyFairyCanLureTo[Type] = true;
		// Unlike chlorophyte
		TileID.Sets.OreMergesWithMud[Type] = true;

		HitSound = SoundID.Tink;
		DustType = DustID.Confetti_Yellow;
		MinPick = 200;
		MineResist = 5f;

		AddMapEntry(XanthophyteColor, this.GetLocalization("MapEntry"));
	}

	public override bool CanExplode(int i, int j)
	{
		return false;
	}
}
