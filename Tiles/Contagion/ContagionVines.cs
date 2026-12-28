using Avalon.Common.Templates;
using Avalon.Data.Sets;
using Avalon.Dusts;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace Avalon.Tiles.Contagion;

public class ContagionVines : VineTemplate
{
	public override VineGrowthChanceSettings GrowthChanceSettings { get => TileSets.PlantsAndVines.Contagion_VineGrowthChanceSettings; }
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
