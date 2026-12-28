using Avalon.Common.Templates;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using static Terraria.WorldGen;

namespace Avalon.Tiles.GemTrees;

public class PeridotSapling : GemSaplingTemplate
{
	public override GrowTreeSettings GemTreeSettings => new()
	{
		GroundTest = GemTreeGroundTest,
		WallTest = GemTreeWallTest,
		TreeHeightMax = 12,
		TreeHeightMin = 7,
		TreeTileType = (ushort)ModContent.TileType<PeridotTree>(),
		TreeTopPaddingNeeded = 4,
		SaplingTileType = (ushort)ModContent.TileType<PeridotSapling>()
	};
	public override int LeavesGoreID => ModContent.GoreType<PeridotGemLeaves>();
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		TileID.Sets.TreeSapling[Type] = false;

		DustType = DustID.Stone;

		AddMapEntry(new Color(128, 128, 128), Language.GetText("MapObject.Sapling"));
	}
}
