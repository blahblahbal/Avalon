using Avalon.Common.Templates;
using Avalon.Dusts;
using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Avalon.Tiles.Hellcastle;

public class ResistantSapling : SaplingTemplate
{
	public override int[] Anchors => [ModContent.TileType<Ectograss>()];
	public override bool LavaDeath => false;
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		DustType = ModContent.DustType<ResistantWoodDust>();

		AddMapEntry(new Color(163, 116, 81), Language.GetText("MapObject.Sapling"));
	}
}
