using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Tiles;

public class GreenIce : ModTile
{
	public override void SetStaticDefaults()
	{
		Main.tileBrick[Type] = true;
		Main.tileSolid[Type] = true;
		Main.tileBlockLight[Type] = true;

		TileID.Sets.Conversion.Ice[Type] = true;
		TileID.Sets.SnowBiome[Type] = 1;
		TileID.Sets.Ices[Type] = true;
		TileID.Sets.IcesSlush[Type] = true;
		TileID.Sets.IcesSnow[Type] = true;
		TileID.Sets.IceSkateSlippery[Type] = true;
		TileID.Sets.ChecksForMerge[Type] = true;
		TileID.Sets.CanBeClearedDuringOreRunner[Type] = true;

		HitSound = SoundID.Item50;
		DustType = DustID.TerraBlade;

		AddMapEntry(new Color(41, 200, 0));
	}
}
