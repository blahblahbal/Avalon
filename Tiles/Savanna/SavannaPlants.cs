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
	public override void ConversionTileFrameXAdjust(ref short tileFrameX, short finalFrameX = 126)
	{
		base.ConversionTileFrameXAdjust(ref tileFrameX, finalFrameX);
	}
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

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
	public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
	{
		if (Main.tile[i, j].TileFrameX / 18 == 8)
			Item.NewItem(WorldGen.GetItemSource_FromTileBreak(i, j), i * 16, j * 16, 16, 16, ModContent.ItemType<TropicalShroomCap>());
		if (Main.tile[i, j].TileFrameX / 18 == 9)
			Item.NewItem(WorldGen.GetItemSource_FromTileBreak(i, j), i * 16, j * 16, 16, 16, ItemID.NaturesGift);
		if (Main.tile[i, j].TileFrameX / 18 is 6 or 7 && Main.rand.NextBool(25))
			Item.NewItem(WorldGen.GetItemSource_FromTileBreak(i, j), i * 16, j * 16, 16, 16, ModContent.ItemType<SavannaLily>());
	}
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
