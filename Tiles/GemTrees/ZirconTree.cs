using Avalon.Common.Templates;
using Avalon.Dusts;
using Avalon.Items.Material.Ores;
using Avalon.Items.Placeable.Tile;
using Terraria.ModLoader;

namespace Avalon.Tiles.GemTrees;

public class ZirconTree : GemTreeTemplate
{
	public override int TreeLeaf() => ModContent.GoreType<ZirconGemLeaves>();
	public override int GemDust => ModContent.DustType<ZirconDust>();
	public override int GemItem => ModContent.ItemType<Zircon>();
	public override int GemcornItem => ModContent.ItemType<ZirconGemcorn>();
	public override string TexturePath => "Avalon/Tiles/GemTrees/ZirconTree";
}