using Avalon.Core;
using Avalon.Data.Sets;
using Avalon.Dusts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Avalon.Tiles.Savanna;

public class SavannaTree : ModTree
{
	public override Asset<Texture2D> GetTexture() => AssetReferences.Tiles.Savanna.SavannaTree.Asset;
	public override Asset<Texture2D> GetBranchTextures() => AssetReferences.Tiles.Savanna.SavannaTreeBranches.Asset;
	public override Asset<Texture2D> GetTopTextures() => AssetReferences.Tiles.Savanna.SavannaTreeTop.Asset;

	public override TreePaintingSettings TreeShaderSettings => new();

	public override void SetStaticDefaults()
	{
		GrowsOnTileId = TileSets.PlantsAndVines.Savanna_ValidAnchors;
	}
	public override void SetTreeFoliageSettings(int i, int j, Tile tile, int xoffset, ref int treeFrame, int floorY, ref int topTextureFrameWidth, ref int topTextureFrameHeight)
	{
		topTextureFrameWidth = 116;
		topTextureFrameHeight = 96;
	}

	public override int DropWood() => ModContent.ItemType<Items.Placeable.Tile.BleachedEbony>();

	public override int CreateDust() => ModContent.DustType<BleachedEbonyDust>();

	public override int TreeLeaf() => ModContent.GoreType<SavannaTreeLeaf>();

	public override bool Shake(int x, int y, ref bool createLeaves)
	{
		if (Main.rand.NextBool(10))
		{
			if (Main.rand.NextBool(2))
			{
				Item.NewItem(WorldGen.GetItemSource_FromTreeShake(x, y), new Vector2(x, y) * 16, ModContent.ItemType<Items.Food.Mangosteen>());
			}
			else Item.NewItem(WorldGen.GetItemSource_FromTreeShake(x, y), new Vector2(x, y) * 16, ModContent.ItemType<Items.Food.Raspberry>());
			return false;
		}
		return true;
	}

	public override int SaplingGrowthType(ref int style)
	{
		style = 0;
		return ModContent.TileType<SavannaSapling>();
	}
}
