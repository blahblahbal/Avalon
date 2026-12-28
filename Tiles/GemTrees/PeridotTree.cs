using Avalon.Common.Templates;
using Avalon.Dusts;
using Avalon.Items.Material.Ores;
using Avalon.Items.Placeable.Tile;
using Terraria.ModLoader;

namespace Avalon.Tiles.GemTrees;

public class PeridotTree : GemTreeTemplate
{
	public override int TreeLeaf() => ModContent.GoreType<PeridotGemLeaves>();
	public override int GemDust => ModContent.DustType<PeridotDust>();
	public override int GemItem => ModContent.ItemType<Peridot>();
	public override int GemcornItem => ModContent.ItemType<PeridotGemcorn>();
	public override string TexturePath => "Avalon/Tiles/GemTrees/PeridotTree";
}
