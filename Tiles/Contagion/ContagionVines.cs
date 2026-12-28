using Avalon.Common.Templates;
using Avalon.Data.Sets;
using Avalon.Dusts;
using Avalon.Tiles.Savanna;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Tiles.Contagion;

public class ContagionVines : VineTemplate
{
	public override VineGrowthChanceSettings GrowChanceSettings => new(
		overgroundFromAnchor:
		TileID.Sets.Factory.CreateIntSet(0,
			ModContent.TileType<ContagionGrass>(), 60,
			ModContent.TileType<ContagionJungleGrass>(), 60,
			ModContent.TileType<ContagionSavannaGrass>(), 90),

		undergroundFromAnchor:
		TileID.Sets.Factory.CreateIntSet(0,
			ModContent.TileType<ContagionGrass>(), 0,
			ModContent.TileType<ContagionJungleGrass>(), 70,
			ModContent.TileType<ContagionSavannaGrass>(), 0),

		overgroundFromSelf: 20,
		undergroundFromSelf: 7
	);
	public override int[] Anchors => TileSets.PlantsAndVines.Contagion_ValidAnchors;
	public override bool IsTileBiomeSightable(int i, int j, ref Color sightColor)
	{
		sightColor = ExxoAvalonOrigins.ContagionBiomeSightColor;
		return true;
	}
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		DustType = ModContent.DustType<ContagionDust>();

		AddMapEntry(new Color(117, 131, 37));
	}
}
