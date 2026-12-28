using Avalon.Common.Templates;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using static Terraria.WorldGen;

namespace Avalon.Tiles.GemTrees;

public class TourmalineSapling : GemSaplingTemplate
{
	public override GrowTreeSettings GemTreeSettings => new()
	{
		GroundTest = GemTreeGroundTest,
		WallTest = GemTreeWallTest,
		TreeHeightMax = 12,
		TreeHeightMin = 7,
		TreeTileType = (ushort)ModContent.TileType<TourmalineTree>(),
		TreeTopPaddingNeeded = 4,
		SaplingTileType = (ushort)ModContent.TileType<TourmalineSapling>()
	};
	public override int LeavesGoreID => ModContent.GoreType<TourmalineGemLeaves>();
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		TileID.Sets.TreeSapling[Type] = false;

		DustType = DustID.Stone;

		AddMapEntry(new Color(128, 128, 128), Language.GetText("MapObject.Sapling"));
	}
}
