using Avalon.Common.Templates;
using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Avalon.Tiles.Savanna;

public class SavannaSapling : SaplingTemplate
{
	public override int[] Anchors => [ModContent.TileType<SavannaGrass>()];
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		DustType = ModContent.DustType<Dusts.CoughwoodDust>();

		AddMapEntry(new Color(163, 116, 81), Language.GetText("MapObject.Sapling"));
	}
}
