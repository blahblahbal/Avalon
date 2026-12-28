using Avalon.Common.Templates;
using Avalon.Data.Sets;
using Avalon.Dusts;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace Avalon.Tiles.Savanna;

public class SavannaPlantsTall : PlantsTemplate
{
	public override int[] Anchors => TileSets.PlantsAndVines.Savanna_ValidAnchors;
	public override bool IsTallPlant => true;
	public override void ConversionTileFrameXAdjust(ref short tileFrameX, short finalFrameX = 162)
	{
		if (tileFrameX >= finalFrameX)
		{
			tileFrameX = 126;
		}
	}
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		DustType = ModContent.DustType<SavannaGrassBladeDust>();
		AddMapEntry(new Color(118, 96, 42));
	}
}
