using Avalon.Core;
using Avalon.Items.Accessories.Hardmode;
using Avalon.Particles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Projectiles.Melee.Flails;

public class SuperchargerExplosion : ModProjectile
{
	public override string Texture => ModContent.GetInstance<Supercharger>().Texture;
	public override void SetDefaults()
	{
		Projectile.Size = new Vector2(200);
		Projectile.aiStyle = -1;
		Projectile.hide = true;
		Projectile.penetrate = -1;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.friendly = true;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 5;
	}
	public override void AI()
	{
		if (Projectile.ai[0] != 0)
			return;
		Projectile.ai[0]++;

		for (int i = 0; i < 52; i++)
		{
			Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(16, 16), DustID.Electric);
			d.noGravity = true;
			d.velocity = Main.rand.NextVector2Circular(16,16) + Projectile.velocity;
		}
		for (int i = 0; i < 15; i++)
		{
			var p = VanillaParticles.RequestRandomizedFrameParticle();
			int tex = ProjectileID.ScytheWhipProj;
			Main.instance.LoadProjectile(tex);

			p.SetBasicInfo(TextureAssets.Projectile[tex], null, Main.rand.NextVector2Circular(12, 12) + Projectile.velocity, Projectile.Center);
			p.SetTypeInfo(Main.projFrames[tex], 2, Main.rand.Next(12, 24));
			p.ColorTint = Color.Lerp(Color.Cyan, Color.White, Main.rand.NextFloat()) with { A = 0 };
			p.FadeInNormalizedTime = 0.1f;
			p.FadeOutNormalizedTime = 0.5f;
			p.Scale = Vector2.One / 2;
			p.Rotation = p.Velocity.ToRotation();
			p.ScaleVelocity = new Vector2(2, 1) * Main.rand.NextFloat(0, 1) / p._timeTolive;
			Main.ParticleSystem_World_OverPlayers.Add(p);
		}

		Point center = (Projectile.Center + Projectile.velocity).ToTileCoordinates();
		for (int x = center.X - 3; x < center.X + 3; x++)
		{
			for (int y = center.Y - 3; y < center.Y + 3; y++)
			{
				if (Main.tile[x, y].HasTile && !Main.tile[x, y].IsActuated && (Main.tileSolid[Main.tile[x, y].TileType] || Main.tileSolidTop[Main.tile[x, y].TileType]))
				{
					for (int i = 0; i < 5; i++)
					{
						Dust d = Main.dust[WorldGen.KillTile_MakeTileDust(x, y, Main.tile[x, y])];
						d.velocity.Y -= Main.rand.NextFloat(4);
						d.velocity.X *= 3;
					}
				}
			}
		}
	}
	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
	{
		modifiers.HitDirectionOverride = target.Center.X <= Projectile.Owner().Center.X ? -1 : 1;
	}
}