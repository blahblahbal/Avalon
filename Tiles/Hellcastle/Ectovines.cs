using Avalon.Common.Templates;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Tiles.Hellcastle;

public class Ectovines : VineTemplate
{
	public override bool DropsVineRope => true;
	public override int[] Anchors => [ModContent.TileType<Ectograss>()];
	public override int[][] GrowChances => [[70, 7, 35, 4]]; // Approximate values considering they fucked up the vanilla code
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		Main.tileLavaDeath[Type] = false;
		Main.tileLighted[Type] = true;

		DustType = DustID.DungeonSpirit;

		AddMapEntry(new Color(18, 176, 229));
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		r = 35f / 255f;
		g = 200f / 255f;
		b = 254f / 255f;
	}
}
