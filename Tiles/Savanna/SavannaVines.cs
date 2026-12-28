using Avalon.Common.Templates;
using Avalon.Data.Sets;
using Avalon.Dusts;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Tiles.Savanna;

public class SavannaVines : VineTemplate
{
	public override VineGrowthChanceSettings GrowChanceSettings => new(
		overgroundFromAnchor:
		TileID.Sets.Factory.CreateIntSet(0, ModContent.TileType<SavannaGrass>(), 120),

		undergroundFromAnchor:
		TileID.Sets.Factory.CreateIntSet(0, ModContent.TileType<SavannaGrass>(), 0),

		overgroundFromSelf: 40,
		undergroundFromSelf: 0
	);
	public override int[] Anchors => TileSets.PlantsAndVines.Savanna_ValidAnchors;
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		DustType = ModContent.DustType<SavannaGrassBladeDust>();
		AddMapEntry(new Color(118, 96, 42));
	}
}
