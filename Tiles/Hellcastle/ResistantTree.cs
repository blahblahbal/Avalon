using Avalon.Core;
using Avalon.Data.Sets;
using Avalon.Dusts;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Avalon.Tiles.Hellcastle
{
	public class ResistantTree : ModTree
	{
		public override Asset<Texture2D> GetTexture() => AssetReferences.Tiles.Hellcastle.ResistantTree.Asset;
		public override Asset<Texture2D> GetBranchTextures() => AssetReferences.Tiles.Hellcastle.ResistantTree_Branches.Asset;
		public override Asset<Texture2D> GetTopTextures() => AssetReferences.Tiles.Hellcastle.ResistantTree_Tops.Asset;

		// This is a blind copy-paste from Vanilla's PurityPalmTree settings.
		//TODO: This needs some explanations
		public override TreePaintingSettings TreeShaderSettings => new()
		{
			UseSpecialGroups = true,
			SpecialGroupMinimalHueValue = 11f / 72f,
			SpecialGroupMaximumHueValue = 0.25f,
			SpecialGroupMinimumSaturationValue = 0.88f,
			SpecialGroupMaximumSaturationValue = 1f
		};

		public override void SetStaticDefaults()
		{
			// Makes Example Tree grow on ExampleBlock
			GrowsOnTileId = TileSets.PlantsAndVines.Ectograss_ValidAnchors;
		}

		public override int DropWood() => ModContent.ItemType<Items.Placeable.Tile.ResistantWood>();

		public override int CreateDust() => ModContent.DustType<ResistantWoodDust>();

		//public override bool Shake(int x, int y, ref bool createLeaves)
		//{
		//    Item.NewItem(WorldGen.GetItemSource_FromTreeShake(x, y), new Vector2(x, y) * 16, ModContent.ItemType<Items.Placeable.ExampleBlock>());
		//    return false;
		//}

		public override int SaplingGrowthType(ref int style)
		{
			style = 0;
			return ModContent.TileType<ResistantSapling>();
		}
	}
}
