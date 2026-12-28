using Avalon.Common.Templates;
using Avalon.Dusts;
using Avalon.Items.Material.Ores;
using Avalon.Items.Placeable.Tile;
using Terraria.ModLoader;

namespace Avalon.Tiles.GemTrees;

public class TourmalineTree : GemTreeTemplate
{
	public override int TreeLeaf() => ModContent.GoreType<TourmalineGemLeaves>();
	public override int GemDust => ModContent.DustType<TourmalineDust>();
	public override int GemItem => ModContent.ItemType<Tourmaline>();
	public override int GemcornItem => ModContent.ItemType<TourmalineGemcorn>();
	public override string TexturePath => "Avalon/Tiles/GemTrees/TourmalineTree";
}