using Avalon.Dusts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Tiles.Ores;

public class CaesiumOre : ModTile
{
	public override void SetStaticDefaults()
	{
		Main.tileSolid[Type] = true;
		Main.tileBlockLight[Type] = true;
		Main.tileSpelunker[Type] = true;
		Main.tileOreFinderPriority[Type] = 720;

		TileID.Sets.HellSpecial[Type] = true;
		TileID.Sets.DoesntGetReplacedWithTileReplacement[Type] = true;
		TileID.Sets.ChecksForMerge[Type] = true;
		TileID.Sets.OreMergesWithMud[Type] = true;
		TileID.Sets.Ore[Type] = true;

		HitSound = SoundID.Tink;
		MinPick = 200;
		MineResist = 5f;
		DustType = ModContent.DustType<CaesiumDust>();

		AddMapEntry(new Color(86, 190, 74), this.GetLocalization("MapEntry"));
	}

	public override bool CanExplode(int i, int j)
	{
		return false;
	}

	public override void NearbyEffects(int i, int j, bool closer)
	{
		if (j > Main.maxTilesY - 190 && i > Main.maxTilesX - (Main.maxTilesX / 5))
		{
			if ((Main.tile[i, j].HasTile && !Main.tile[i, j - 1].HasTile) ||
				(Main.tile[i, j].HasTile && !Main.tile[i, j + 1].HasTile) ||
				(Main.tile[i, j].HasTile && !Main.tile[i - 1, j].HasTile) ||
				(Main.tile[i, j].HasTile && !Main.tile[i + 1, j].HasTile))
			{
				if (Main.rand.NextBool(7000) && !Main.gamePaused && Main.hasFocus)
				{
					Projectile.NewProjectile(Entity.GetSource_None(), new Vector2(i, j) * 16,
						new Vector2(Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-2f, 2f)),
						ModContent.ProjectileType<Projectiles.Hostile.CaesiumGas>(), 0, 0);
				}
			}
		}
	}
	public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
	{
		//if (!fail && j > Main.maxTilesY - 190)
		//{
		//    AvalonWorld.AttemptCaesiumOreShattering(i, j, Main.tile[i, j], fail);

		//}
		if (j > Main.maxTilesY - 190 && i > Main.maxTilesX - (Main.maxTilesX / 5))
		{
			if (Main.rand.NextBool(27))
			{
				Projectile.NewProjectile(Entity.GetSource_None(), new Vector2(i, j) * 16,
					new Vector2(Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-2f, 2f)),
					ModContent.ProjectileType<Projectiles.Hostile.CaesiumGas>(), 0, 0);
			}
		}
	}
}
