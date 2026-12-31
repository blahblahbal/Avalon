using Avalon.Common.Templates;
using Avalon.Data.Sets;
using Avalon.Dusts;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace Avalon.Tiles.Savanna;

public class SavannaVines : VineTemplate
{
	public override VineGrowthChanceSettings GrowthChanceSettings { get => TileSets.PlantsAndVines.Savanna_VineGrowthChanceSettings; }
	public override bool DropsVineRope => true;
	public override int[] Anchors => TileSets.PlantsAndVines.Savanna_ValidAnchors;
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		DustType = ModContent.DustType<SavannaGrassBladeDust>();
		AddMapEntry(new Color(118, 96, 42));
	}
}
