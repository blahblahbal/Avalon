using Avalon.Common;
using Avalon.Common.Templates;
using Avalon.Data.Sets;
using Avalon.Dusts;
using Avalon.Items.Material;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Tiles.Contagion;

[LegacyName("ContagionShortGrass")]
public class ContagionPlants : PlantsTemplate
{
	public override int[] Anchors => TileSets.PlantsAndVines.Contagion_ValidAnchors;
	public override short MushroomFrameX => 18 * 8;
	public override bool ModifyGrow(int i, int j, ref int type, Tile tile, Tile below, out short tileFrameX)
	{
		tileFrameX = -1;
		if (!WorldGen.genRand.NextBool(10)) // 1/10 chance to grow anything at all
		{
			return false;
		}

		if (WorldGen.genRand.NextBool(13))
		{
			type = ModContent.TileType<ContagionThornyBushes>(); // Replace with thorns
			return true;
		}
		else if (WallID.Sets.AllowsPlantsToGrow[tile.WallType] && WallID.Sets.AllowsPlantsToGrow[below.WallType]) // Functionally the same as what vanilla does, just cut the extraneous checks that will always return true
		{
			if (WorldGen.genRand.NextBool(50) || WorldGen.genRand.NextBool(40)) // Has extra 1/40 check for corrupt and crimson plants in vanilla, I don't want to calculate the combined odds so we just do both
			{
				tileFrameX = MushroomFrameX;
			}
			else if (WorldGen.genRand.NextBool(35) && WallID.Sets.Conversion.Grass[tile.WallType]) // Not exactly the same as the vanilla check, but the vanilla check is wrong and dumb anyway
			{
				tileFrameX = (short)WorldGen.genRand.NextFromList([6, 7, .. AvalonUtils.Range(9, Variants - 1)]); // Flowers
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
	public override bool IsTileBiomeSightable(int i, int j, ref Color sightColor)
	{
		sightColor = ExxoAvalonOrigins.ContagionBiomeSightColor;
		return true;
	}
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		DustType = ModContent.DustType<ContagionDust>();
		AddMapEntry(new Color(133, 150, 39));
	}
	public override IEnumerable<Item> GetItemDrops(int i, int j)
	{
		if (Main.tile[i, j].TileFrameX == MushroomFrameX)
		{
			yield return new Item(ModContent.ItemType<VirulentMushroom>());
		}
	}
}
