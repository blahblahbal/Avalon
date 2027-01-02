using Avalon.Common.Interfaces;
using Avalon.Common.ModTypes;
using Avalon.Items.Weapons.Melee.Swords;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Avalon.Projectiles.Melee.Shortsword;

public class GoblinDaggerProj : ModProjectile
{
	public override string Texture => ModContent.GetInstance<GoblinDagger>().Texture;
	public override LocalizedText DisplayName => ModContent.GetInstance<GoblinDagger>().DisplayName;
	public override void SetDefaults()
	{
		Projectile.CloneDefaults(ProjectileID.GoldShortswordStab);
	}
	public override void AI()
	{
		Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2 - MathHelper.PiOver4 * Projectile.spriteDirection * Main.player[Projectile.owner].gravDir;
		SetVisualOffsets();
		Projectile.position += Vector2.Normalize(Projectile.velocity) * 16;
	}
	private void SetVisualOffsets()
	{
		int HalfSpriteWidth = TextureAssets.Projectile[Type].Value.Width / 2;

		int HalfProjWidth = Projectile.width / 2;

		if (Projectile.spriteDirection == 1)
		{
			DrawOriginOffsetX = -(HalfProjWidth - HalfSpriteWidth) * Main.player[Projectile.owner].gravDir;
			DrawOffsetX = (int)-DrawOriginOffsetX * 2;
			DrawOffsetX -= Main.player[Projectile.owner].gravDir == 1 ? 0 : HalfSpriteWidth;
		}
		else
		{
			DrawOriginOffsetX = (HalfProjWidth - HalfSpriteWidth) * Main.player[Projectile.owner].gravDir;
			DrawOffsetX = Main.player[Projectile.owner].gravDir == 1 ? 0 : -HalfSpriteWidth;
		}
		DrawOriginOffsetY = -(TextureAssets.Projectile[Type].Value.Width / 6);
		DrawOffsetX -= Projectile.spriteDirection * 4;
	}
	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
	{
		if (target.life <= 0)
		{
			target.value *= Main.rand.NextFloat(1.5f, 3f);
			if (hit.Crit)
			{
				target.value *= 2;
			}
			SyncableParticleSpawner.Spawn<GoblinDaggerParticle>(target.Hitbox.ClosestPointInRect(Projectile.Center), Projectile.velocity, hit.Crit ? 3 : 2);
		}
		else
			SyncableParticleSpawner.Spawn<GoblinDaggerParticle>(target.Hitbox.ClosestPointInRect(Projectile.Center), Projectile.velocity, hit.Crit ? 1 : 0);
	}
	public class GoblinDaggerParticle : SyncableParticleSpawner
	{
		public override void Spawn(ParticleOrchestraSettings settings)
		{
			bool crit = settings.UniqueInfoPiece is 1 or 3;
			bool dead = settings.UniqueInfoPiece > 1;

			if (crit)
			{
				Gore.NewGore(new EntitySource_Misc("GoblinDagger"), settings.PositionInWorld, settings.MovementVector, GoreID.ShadowMimicCoins, 1);
			}
			if (Main.rand.NextBool(5))
			{
				Gore.NewGore(new EntitySource_Misc("GoblinDagger"), settings.PositionInWorld, settings.MovementVector, GoreID.ShadowMimicCoins, 1);
			}
			if (dead)
			{
				for (int i = 0; i < 15; i++)
				{
					Dust d = Dust.NewDustPerfect(settings.PositionInWorld, DustID.GoldCoin);
					d.noGravity = true;
					d.scale = 2;
					d.fadeIn = Main.rand.NextFloat(1, 1.5f);
				}
			}
		}
	}
}

