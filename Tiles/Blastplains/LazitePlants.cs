using Avalon.Common.Templates;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Tiles.Blastplains;

public class LazitePlants : PlantsTemplate
{
	public override int[] Anchors => [ModContent.TileType<LaziteGrass>()];
	public override bool DropsHay => false;
	public override void ConversionTileFrameXAdjust(ref short tileFrameX, short finalFrameX = 162)
	{
		base.ConversionTileFrameXAdjust(ref tileFrameX, finalFrameX);
	}
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		DustType = DustID.GemSapphire;
		AddMapEntry(new Color(10, 40, 175));
	}
}
