using Avalon.Common;
using Avalon.Common.Templates;
using Avalon.Data.Sets;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace Avalon.Tiles.Blastplains;

public class LazitePlants : PlantsTemplate
{
	public override int[] Anchors => TileSets.PlantsAndVines.Lazite_ValidAnchors;
	public override bool DropsHay => false;
	public override short Variants => 10;
	public override bool ModifyGrow(int i, int j, ref int type, Tile tile, Tile below, out short tileFrameX)
	{
		tileFrameX = -1;
		if (!WorldGen.genRand.NextBool(10)) // 1/10 chance to grow anything at all
		{
			return false;
		}

		if (WallID.Sets.AllowsPlantsToGrow[tile.WallType] && WallID.Sets.AllowsPlantsToGrow[below.WallType]) // Functionally the same as what vanilla does, just cut the extraneous checks that will always return true
		{
			if (WorldGen.genRand.NextBool(35) && WallID.Sets.Conversion.Grass[tile.WallType]) // Not exactly the same as the vanilla check, but the vanilla check is wrong and dumb anyway
			{
				tileFrameX = (short)WorldGen.genRand.NextFromList([.. AvalonUtils.Range(6, Variants - 1)]); // Flowers
			}
			else
			{
				tileFrameX = (short)WorldGen.genRand.NextFromList([.. AvalonUtils.Range(0, 5)]);
			}
			tileFrameX *= 18;
			return true;
		}
		return false;
	}
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		DustType = DustID.GemSapphire;
		AddMapEntry(new Color(10, 40, 175));
	}
}
