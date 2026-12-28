using Avalon.Common.Templates;
using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Avalon.Tiles.Contagion;

public class ContagionSapling : SaplingTemplate
{
	public override int[] Anchors => [ModContent.TileType<ContagionGrass>(), ModContent.TileType<ContagionJungleGrass>()];
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		DustType = ModContent.DustType<Dusts.CoughwoodDust>();

		AddMapEntry(new Color(163, 116, 81), Language.GetText("MapObject.Sapling"));
	}
}
