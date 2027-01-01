using Avalon.Common;
using Avalon.Common.Templates;
using Avalon.Data.Sets;
using Avalon.Dusts;
using Avalon.Items.Material;
using Avalon.Items.Placeable.HerbsAndSeeds;
using Avalon.Items.Vanity;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Tiles.Savanna;

public class SavannaPlants : PlantsTemplate
{
	public override int[] Anchors => TileSets.PlantsAndVines.Savanna_ValidAnchors;
	public override short MushroomFrameX => 18 * 8;
	public static int[] Flowers = [];
	public override bool ModifyGrow(int i, int j, ref int type, Tile tile, Tile below, out short tileFrameX)
	{
		tileFrameX = -1;
		if (!WorldGen.genRand.NextBool(10)) // 1/10 chance to grow anything at all
		{
			return false;
		}

		bool flag = j > Main.rockLayer || Main.remixWorld || WorldGen.remixWorldGen;
		if (WorldGen.genRand.NextBool(16) && j > Main.worldSurface)
		{
			return false; // Savanna thorns do not exist yet

			//type = ModContent.TileType<SavannaThornyBushes>(); // Replace with thorns
		}
		else if (WorldGen.genRand.NextBool(60) && flag)
		{
			tileFrameX = 8; // Jungle Spores alt
		}
		else if (WorldGen.genRand.NextBool(230) && flag)
		{
			tileFrameX = 9; // Nature's Gift (alt?)
		}
		else if (WorldGen.genRand.NextBool(15))
		{
			if (WorldGen.genRand.NextBool(3))
			{
				tileFrameX = (short)WorldGen.genRand.NextFromList(Flowers); // Flowers
			}
			else
			{
				tileFrameX = (short)WorldGen.genRand.NextFromList([6, 7]); // Jungle Rose alt
			}
		}
		else
		{
			tileFrameX = (short)WorldGen.genRand.NextFromList([.. AvalonUtils.Range(0, 5)]);
		}
		tileFrameX *= 18;
		return true;
	}
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		Flowers = [.. AvalonUtils.Range(10, Variants - 1)];

		Main.tileLighted[Type] = true;

		DustType = ModContent.DustType<SavannaGrassBladeDust>();
		AddMapEntry(new Color(118, 96, 42));
		AddMapEntry(new Color(118, 96, 42));
		AddMapEntry(new Color(118, 96, 42));
		AddMapEntry(new Color(118, 96, 42));
		AddMapEntry(new Color(118, 96, 42));
		AddMapEntry(new Color(118, 96, 42));
		AddMapEntry(new Color(118, 96, 42));
		AddMapEntry(new Color(118, 96, 42));
		AddMapEntry(new Color(277, 41, 75), this.GetLocalization("MapEntry1"));
		AddMapEntry(new Color(76, 150, 216));
		for (int i = 10; i < 23; i++)
		{
			AddMapEntry(new Color(118, 96, 42));
		}
	}
	//public override ushort GetMapOption(int i, int j)
	//{
	//    return (ushort)(Main.tile[i, j].TileFrameX / 18);
	//}
	public override IEnumerable<Item> GetItemDrops(int i, int j)
	{
		int frameX = Main.tile[i, j].TileFrameX / 18;
		if (frameX == MushroomFrameX / 18)
		{
			yield return new Item(ModContent.ItemType<TropicalShroomCap>());
		}
		else if (frameX == 9)
		{
			yield return new Item(ItemID.NaturesGift);
		}
		else if (frameX is 6 or 7 && Main.rand.NextBool(20))
		{
			yield return new Item(ModContent.ItemType<SavannaLily>());
		}
		else if (Main.rand.NextBool(100))
		{
			yield return new Item(ModContent.ItemType<SavannaSeeds>());
		}
	}
	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		if (Main.tile[i, j].TileFrameX == MushroomFrameX)
		{
			//Main.tileLighted[Type] = true;
			Color lightColor = new(227, 41, 75);
			r = lightColor.R / 200f;
			g = lightColor.G / 200f;
			b = lightColor.B / 200f;
		}
	}
}
