using Avalon.Dusts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Tiles.Contagion;

public class YellowIce : ModTile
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
		DustType = ModContent.DustType<YellowIceDust>();

		AddMapEntry(new Color(234, 204, 0));
	}
	public override bool IsTileBiomeSightable(int i, int j, ref Color sightColor)
	{
		sightColor = ExxoAvalonOrigins.ContagionBiomeSightColor;
		return true;
	}
}
