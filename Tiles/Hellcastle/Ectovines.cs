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
	public override (int[], int[], int, int) GrowChanceDenominators => ([70], [35], 7, 4); // Approximate values to match the ash vines since they fucked up the vanilla code and copy pasted it for some vine types twice in different places in the same method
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
