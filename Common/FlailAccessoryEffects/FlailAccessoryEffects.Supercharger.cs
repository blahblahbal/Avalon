using Avalon.Common.ModTypes;
using Avalon.Common.Templates;
using Avalon.Particles;
using Avalon.Projectiles.Magic.Other;
using Avalon.Projectiles.Melee.Flails;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Common.FlailAccessoryEffects;

public partial class FlailAccessoryEffectProjectile : GlobalProjectile
{
	private void SuperchargerHit(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
	{
		float percent = SuperchargerTimer / (float)SuperchargerMaxTime;
		if (SuperchargerTimer > SuperchargerMaxTime)
		{
			//SoundEngine.PlaySound(Sounds.Item.SuperchargerExplode.Asset with { pitchVariance = 0.3f, volume = 1.5f });
			for (int i = 0; i < 5; i++)
			{
				Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, projectile.Center + Main.rand.NextVector2Circular(256, 256), ModContent.ProjectileType<SuperchargerZap>(), projectile.damage, projectile.knockBack / 2, projectile.owner, Main.rand.Next(255));
			}
			Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, projectile.velocity / 5, ModContent.ProjectileType<SuperchargerExplosion>(), projectile.damage * 5, projectile.knockBack, projectile.owner);
		}
		SyncableParticleSpawner.Spawn<SuperchargerHitParticle>(projectile.Center,projectile.velocity,SuperchargerTimer);
	}
	public class SuperchargerHitParticle : SyncableParticleSpawner
	{
		public override void Spawn(ParticleOrchestraSettings settings)
		{
			float percent = settings.UniqueInfoPiece / (float)SuperchargerMaxTime;
			if(percent >= 1)
			{
				SoundEngine.PlaySound(Sounds.Item.SuperchargerExplode.Asset with { pitchVariance = 0.3f, volume = 1.5f });
			}
			else
			{
				for (int i = 0; i < 32 * percent; i++)
				{
					Dust d = Dust.NewDustPerfect(settings.PositionInWorld + Main.rand.NextVector2Circular(16, 16), DustID.Electric);
					d.noGravity = true;
					d.velocity *= 3;
					d.velocity += settings.MovementVector * percent / 5;
				}
				for (int i = 0; i < 10 * percent; i++)
				{
					var p = VanillaParticles.RequestRandomizedFrameParticle();
					int tex = ProjectileID.ScytheWhipProj;
					Main.instance.LoadProjectile(tex);

					p.SetBasicInfo(TextureAssets.Projectile[tex], null, (Main.rand.NextVector2Circular(6, 6) + settings.MovementVector * 0.1f) * percent, settings.PositionInWorld);
					p.SetTypeInfo(Main.projFrames[tex], 2, Main.rand.Next(12, 24));
					p.ColorTint = Color.Lerp(Color.Cyan, Color.White, Main.rand.NextFloat()) with { A = 0 };
					p.FadeInNormalizedTime = 0.1f;
					p.FadeOutNormalizedTime = 0.5f;
					p.Scale = Vector2.One / 2;
					p.Rotation = p.Velocity.ToRotation();
					p.ScaleVelocity = new Vector2(2, 1) * Main.rand.NextFloat(0, 1) / p._timeTolive;
					Main.ParticleSystem_World_OverPlayers.Add(p);
				}
				SoundEngine.PlaySound(Sounds.Item.SuperchargerExplodeWeak.Asset with { pitchVariance = 0.3f });
			}
		}
	}
	private void UpdateSupercharger(Projectile projectile, FlailAccessoryEffectsPlayer modPlayer)
	{
		if (SuperchargerTimer > 0)
		{
			float percent = SuperchargerTimer / (float)SuperchargerMaxTime;
			if (percent > 1)
				percent = 1;
			if (Main.myPlayer == projectile.owner && SuperchargerTimer > 35)
			{
				if (Main.rand.NextBool((int)((1f - percent) * 1000 + 1) * 30))
				{
					Vector2 zapPos = projectile.Center;

					int n = projectile.FindClosestNPC(300, x => !x.CanBeChasedBy() || !Collision.CanHit(x, projectile));
					if (n != -1)
						zapPos = Main.rand.NextVector2FromRectangle(Main.npc[n].Hitbox);
					else
					{
						zapPos = projectile.Owner().FindSharpTearsSpot(projectile.Center).ToWorldCoordinates();
						if (zapPos == projectile.Owner().MountedCenter.ToTileCoordinates().ToWorldCoordinates())
							zapPos += Main.rand.NextVector2Circular(256, 256);
					}

					Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, zapPos, ModContent.ProjectileType<SuperchargerZap>(), projectile.damage / 2, projectile.knockBack / 2, projectile.owner, Main.rand.Next(255));
				}
			}
			if (SuperchargerTimer >= SuperchargerMaxTime)
			{
				Vector2 dustVector = projectile.ai[0] is (float)FlailTemplate.AIState.Spinning ? Vector2.UnitY.RotatedBy((projectile.Center - projectile.Owner().Center).ToRotation()) * projectile.Owner().direction * projectile.Owner().gravDir : projectile.oldVelocity.RotatedByRandom(0.2f);
				if (Main.rand.NextBool())
				{
					Dust d = Dust.NewDustPerfect(projectile.Center + Main.rand.NextVector2Circular(16, 16), DustID.Electric);
					d.noGravity = true;
					d.scale = 0.75f;
					d.velocity += dustVector;
				}
				if (Main.rand.NextBool(3))
				{
					var p = VanillaParticles.RequestRandomizedFrameParticle();
					int tex = ProjectileID.ScytheWhipProj;
					Main.instance.LoadProjectile(tex);

					p.SetBasicInfo(TextureAssets.Projectile[tex], null, dustVector + Main.rand.NextVector2Circular(3, 3), projectile.Center);
					p.SetTypeInfo(Main.projFrames[tex], 2, Main.rand.Next(12, 24));
					p.ColorTint = Color.Lerp(Color.Cyan, Color.White, Main.rand.NextFloat()) with { A = 0 };
					p.FadeInNormalizedTime = 0.1f;
					p.FadeOutNormalizedTime = 0.5f;
					p.Scale = Vector2.One / 2;
					p.Rotation = p.Velocity.ToRotation();
					p.ScaleVelocity = new Vector2(2, 1) * Main.rand.NextFloat(0, 1) / p._timeTolive;
					Main.ParticleSystem_World_OverPlayers.Add(p);
				}
			}
			SoundEngine.TryGetActiveSound(_superchargerLoop, out var sound);
			if (sound == null)
			{
				_superchargerLoop = SoundEngine.PlaySound(Sounds.Item.SuperchargerLoop.Asset with { IsLooped = true, volume = 0.01f }, projectile.Center);
			}
			SoundEngine.TryGetActiveSound(_superchargerLoop, out sound);
			if (sound != null)
			{
				if (percent <= 1)
					percent /= 2;
				sound.Volume = (percent * percent) / 0.005f;
				sound.Position = projectile.Center;
				if (projectile.ai[0] != (float)FlailTemplate.AIState.Spinning)
				{
					SuperchargerSoundLerp = float.Lerp(SuperchargerSoundLerp, projectile.velocity.Length(), 0.1f);
					sound.Pitch = Utils.Remap(SuperchargerSoundLerp, 0, 32, -1, 4);
				}
			}
			Lighting.AddLight(projectile.Center, new Vector3(1f, 1.25f, 1.5f) * SuperchargerTimer / (float)SuperchargerMaxTime);
		}
		if (projectile.ai[0] == (float)FlailTemplate.AIState.Spinning)
		{
			if (modPlayer.Supercharger)
			{
				if (SuperchargerTimer < SuperchargerMaxTime)
					SuperchargerTimer++;
				if (SuperchargerTimer == SuperchargerMaxTime)
				{
					for (int i = 0; i < 15; i++)
					{
						Dust d = Dust.NewDustPerfect(projectile.Center + Main.rand.NextVector2Circular(16, 16), DustID.Electric);
						d.noGravity = true;
						d.velocity *= 2;
					}
					SoundEngine.PlaySound(Sounds.Item.SuperchargerOn.Asset with { pitchVariance = 0.2f }, projectile.Center);
					SuperchargerTimer++;
				}
			}
			return;
		}
		else
		{
			if (SuperchargerTimer < 32)
			{
				SoundEngine.TryGetActiveSound(_superchargerLoop, out var sound);
				if (sound != null)
				{
					sound.Stop();
				}
				SuperchargerTimer = 0;
			}
		}
	}
}
