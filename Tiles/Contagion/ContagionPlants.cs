using Avalon.Common.Templates;
using Avalon.Data.Sets;
using Avalon.Dusts;
using Avalon.Items.Material;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace Avalon.Tiles.Contagion;

[LegacyName("ContagionShortGrass")]
public class ContagionPlants : PlantsTemplate
{
	public override int[] Anchors => TileSets.PlantsAndVines.Contagion_ValidAnchors;
	public override short MushroomFrameX => 18 * 8;
	public override void ConversionTileFrameXAdjust(ref short tileFrameX, short finalFrameX = 396)
	{
		base.ConversionTileFrameXAdjust(ref tileFrameX, finalFrameX);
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
