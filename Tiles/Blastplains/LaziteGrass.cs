using Avalon.Common.Templates;
using Avalon.Core;
using Avalon.Data.Sets;
using Avalon.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Tiles.Blastplains;

public class LaziteGrass : GrassTemplate
{
	public override int[] SoilTypes => TileSets.SavannaGrassSoilTypes;
	public override bool SpreadsToSoil => false; // this is just for testing purposes

	//public override int ShortGrass => ModContent.TileType<SavannaShortGrass>();
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();

		// Indicates that this tile is a grass tile that uses Loam as its "dirt" tile.
		TileID.Sets.NeedsGrassFraming[Type] = true;
		TileID.Sets.NeedsGrassFramingDirt[Type] = ModContent.TileType<BlastedStone>();

		DustType = DustID.GemSapphire;
		HitSound = SoundID.Tink;

		AddMapEntry(new Color(3, 2, 209));
	}
	public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
	{
		var colors = new List<Color> { new(80, 80, 80), new(145, 145, 145) };
		int index = (int)(Main.GameUpdateCount / 135 % colors.Count);
		int nextIndex = (index + 1) % colors.Count;
		Color colorShift = Color.Lerp(colors[index], colors[nextIndex], Main.GameUpdateCount % 135 / 135f);

		TileGlowDrawing.DrawGlowmask(i, j, colorShift, AssetReferences.Tiles.Blastplains.LaziteGrass_Glow.Asset);
	}
	//public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
	//{
	//	if (fail && !effectOnly)
	//	{
	//		Main.tile[i, j].TileType = (ushort)ModContent.TileType<BlastedStone>();
	//		WorldGen.SquareTileFrame(i, j);
	//	}
	//}
}
