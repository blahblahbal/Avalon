using Avalon.Common.Templates;
using Avalon.Dusts;
using Avalon.Tiles.Savanna;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace Avalon.Tiles.Contagion;

public class ContagionVines : VineTemplate
{
	public override int[] Anchors => [ModContent.TileType<ContagionGrass>(), ModContent.TileType<ContagionJungleGrass>(), ModContent.TileType<ContagionSavannaGrass>()];
	public override (int[], int[], int, int) GrowChanceDenominators => ([60, 60, 90], [0, 70, 0], 20, 7);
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
