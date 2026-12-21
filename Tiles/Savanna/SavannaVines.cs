using Avalon.Common.Templates;
using Avalon.Dusts;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace Avalon.Tiles.Savanna;

public class SavannaVines : VineTemplate
{
	public override int[] Anchors => [ModContent.TileType<SavannaGrass>()];
	public override (int[], int[], int, int) GrowChanceDenominators => ([120], [0], 40, 0);
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		DustType = ModContent.DustType<SavannaGrassBladeDust>();
		AddMapEntry(new Color(118, 96, 42));
	}
}
