using Avalon.Data.Sets;
using Avalon.ModSupport.AltLib;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Projectiles;

public class VirulentPowder : ModProjectile
{
	public override void SetDefaults()
	{
		Projectile.CloneDefaults(ProjectileID.VilePowder);
		Projectile.aiStyle = 0;
	}
	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = Projectile.width + 32;
		height = Projectile.height + 32;
		return true;
	}
	public override void AI()
	{
		Projectile.velocity *= 0.95f;
		Projectile.ai[0] += 1f;
		if (Projectile.ai[0] == 180f)
		{
			Projectile.Kill();
		}
		if (Projectile.ai[1] == 0f)
		{
			Projectile.ai[1] = 1f;
			for (int i = 0; i < 30; i++)
			{
				Dust d = Dust.NewDustDirect(
					Projectile.position,
					Projectile.width,
					Projectile.height,
					ModContent.DustType<Dusts.ContagionPowder>(),
					Projectile.velocity.X,
					Projectile.velocity.Y,
					50
				);
				d.noGravity = true;
			}
		}
		if (Main.netMode != NetmodeID.MultiplayerClient)
		{
			Rectangle hitbox = Projectile.Hitbox;
			foreach (NPC target in Main.ActiveNPCs)
			{
				if (target.Hitbox.Intersects(hitbox) && NPCSets.BiomeNPCTransformations.TryGetValue(target.type, out int targetType))
				{
					target.Transform(targetType);
				}
			}
		}
		if (Main.myPlayer != Projectile.owner) return;
		int minX = (int)(Projectile.position.X / 16f) - 1;
		int maxX = (int)((Projectile.position.X + Projectile.width) / 16f) + 2;
		int minY = (int)(Projectile.position.Y / 16f) - 1;
		int maxY = (int)((Projectile.position.Y + Projectile.height) / 16f) + 2;
		if (minX < 0)
		{
			minX = 0;
		}
		if (maxX > Main.maxTilesX)
		{
			maxX = Main.maxTilesX;
		}
		if (minY < 0)
		{
			minY = 0;
		}
		if (maxY > Main.maxTilesY)
		{
			maxY = Main.maxTilesY;
		}
		Vector2 comparePos = default;
		for (int x = minX; x < maxX; x++)
		{
			for (int y = minY; y < maxY; y++)
			{
				comparePos.X = x * 16;
				comparePos.Y = y * 16;
				if ((Projectile.position.X + Projectile.width > comparePos.X) &&
					(Projectile.position.X < comparePos.X + 16f) &&
					(Projectile.position.Y + Projectile.height > comparePos.Y) &&
					(Projectile.position.Y < comparePos.Y + 16f)
					&& Main.tile[x, y].HasTile)
				{
					AltLibrary.Core.ALConvert.Convert<ContagionAltBiome>(x, y, 0);
				}
			}
		}
	}
	public override bool? CanCutTiles() => false;
}
