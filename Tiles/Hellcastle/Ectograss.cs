using Avalon.Common.Templates;
using Avalon.Core;
using Avalon.Data.Sets;
using Avalon.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;

namespace Avalon.Tiles.Hellcastle;

public class Ectograss : GrassTemplate
{
	public override int[] SoilToGrassTypes => TileSets.Grass.Ectograss_SoilToGrass;
	public override bool SpreadsToSoil => false; // this is just for testing purposes
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		Main.tileLighted[Type] = true;

		// Indicates that this tile is a grass tile that uses Ash as its "dirt" tile.
		TileID.Sets.NeedsGrassFraming[Type] = true;
		TileID.Sets.NeedsGrassFramingDirt[Type] = TileID.Ash;

		DustType = DustID.Ash;
		AddMapEntry(new Color(27, 194, 254));
	}
	public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
	{
		TileGlowDrawing.DrawGlowmask(i, j, Color.White, AssetReferences.Tiles.Hellcastle.Ectograss_Glow.Asset);
	}
	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		r = 35f / 255f;
		g = 200f / 255f;
		b = 254f / 255f;
	}
}
