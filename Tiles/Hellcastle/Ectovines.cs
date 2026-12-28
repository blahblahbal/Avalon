using Avalon.Common.Templates;
using Avalon.Data.Sets;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Tiles.Hellcastle;

public class Ectovines : VineTemplate
{
	/// <summary>
	/// Approximate values to match the ash vines since they fucked up the vanilla code and copy pasted it for some vine types twice in different places in the same method
	/// </summary>
	public override VineGrowthChanceSettings GrowChanceSettings => new(
		overgroundFromAnchor:
		TileID.Sets.Factory.CreateIntSet(0, ModContent.TileType<Ectograss>(), 70),

		undergroundFromAnchor:
		TileID.Sets.Factory.CreateIntSet(0, ModContent.TileType<Ectograss>(), 35),

		overgroundFromSelf: 7,
		undergroundFromSelf: 4
	);
	public override bool DropsVineRope => true;
	public override int[] Anchors => TileSets.PlantsAndVines.Ectograss_ValidAnchors;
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
