using Avalon;
using Avalon.Common.Extensions;
using Avalon.Common.Interfaces;
using Avalon.Common.Templates;
using Avalon.Core;
using Avalon.Data.Sets;
using Avalon.Particles;
using Avalon.Projectiles.Magic.Other;
using Avalon.Projectiles.Melee.Flails;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;
using System;
using System.IO;
using System.Reflection;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Avalon.Common.FlailAccessoryEffects;

public class FlailAccessoryEffectsPlayer : ModPlayer
{
	private FieldInfo[] _info;
	public FlailAccessoryEffectsPlayer() => _info = GetType().GetFields(BindingFlags.Instance | BindingFlags.Public);
	public bool SuperBall = false;
	public bool CloudBauble = false;
	public bool Velcro = false;
	public bool MeteorCrystal = false;
	public bool Supercharger = false;
	public override void ResetEffects()
	{
		foreach (var i in _info)
			if (i.FieldType == typeof(bool))
				i.SetValue(this, false);
	}
}
public partial class FlailAccessoryEffectProjectile : GlobalProjectile, ISyncedOnHitEffect
{
	public override bool InstancePerEntity => true;
	public override bool AppliesToEntity(Projectile entity, bool lateInstantiation)
	{
		return entity.aiStyle == ProjAIStyleID.Flail;
	}
	public bool shouldMakeBaubleLaunchEffect = true;
	public bool MeteorCrystalDashActive = false;
	public int VelcroTimer = 0;
	public int SuperchargerTimer = 0;

	private float SuperchargerSoundLerp = 0;
	private static int SuperchargerMaxTime = 180;
	private SlotId _superchargerLoop;
	public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter)
	{
		bitWriter.WriteBit(shouldMakeBaubleLaunchEffect);
		bitWriter.WriteBit(MeteorCrystalDashActive);
		binaryWriter.Write(VelcroTimer);
		binaryWriter.Write(SuperchargerTimer);
	}
	public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader)
	{
		shouldMakeBaubleLaunchEffect = bitReader.ReadBit();
		MeteorCrystalDashActive = bitReader.ReadBit();
		VelcroTimer = binaryReader.ReadInt32();
		SuperchargerTimer = binaryReader.ReadInt32();
	}

	public override void OnKill(Projectile projectile, int timeLeft)
	{
		SoundEngine.TryGetActiveSound(_superchargerLoop, out var sound);
		if (sound != null)
		{
			sound.Stop();
		}
	}
	public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
	{
		var modPlayer = projectile.Owner().GetModPlayer<FlailAccessoryEffectsPlayer>();
		if (modPlayer.Velcro && projectile.ai[0] != (float)FlailTemplate.AIState.Spinning)
		{
			//projectile.velocity = projectile.Center.DirectionTo(target.Center) * MathF.Max(1,projectile.velocity.Length());
			VelcroTimer = (int)(projectile.localNPCHitCooldown * 0.75f);
			if (projectile.ai[0] == (float)FlailTemplate.AIState.LaunchingForward)
			{
				projectile.ai[1] -= VelcroTimer;
			}
		}
	}
	public bool SyncedOnHitNPC(Player player, NPC target, Rectangle attackHitbox, int damage, float knockback, bool crit, int hitDirection, Projectile? projectile)
	{
		if (SuperchargerTimer > 0 && projectile.ai[0] != (float)FlailTemplate.AIState.Spinning)
		{
			float percent = SuperchargerTimer / (float)SuperchargerMaxTime;
			if (SuperchargerTimer > SuperchargerMaxTime)
			{
				SoundEngine.PlaySound(Sounds.Item.SuperchargerExplode.Asset with { pitchVariance = 0.3f, volume = 1.5f });
				if (Main.myPlayer == projectile.owner)
				{
					for (int i = 0; i < 5; i++)
					{
						Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, projectile.Center + Main.rand.NextVector2Circular(256, 256), ModContent.ProjectileType<SuperchargerZap>(), projectile.damage, projectile.knockBack / 2, projectile.owner, Main.rand.Next(255));
					}
					Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, projectile.velocity / 5, ModContent.ProjectileType<SuperchargerExplosion>(), projectile.damage * 5, projectile.knockBack, projectile.owner);
				}
			}
			else
			{
				for (int i = 0; i < 32 * percent; i++)
				{
					Dust d = Dust.NewDustPerfect(projectile.Center + Main.rand.NextVector2Circular(16, 16), DustID.Electric);
					d.noGravity = true;
					d.velocity *= 3;
					d.velocity += projectile.velocity * percent / 5;
				}
				for (int i = 0; i < 10 * percent; i++)
				{
					var p = VanillaParticles.RequestRandomizedFrameParticle();
					int tex = ProjectileID.ScytheWhipProj;
					Main.instance.LoadProjectile(tex);

					p.SetBasicInfo(TextureAssets.Projectile[tex], null, (Main.rand.NextVector2Circular(6, 6) + projectile.velocity * 0.1f) * percent, projectile.Center);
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
			SuperchargerTimer = 0;
			SoundEngine.TryGetActiveSound(_superchargerLoop, out var sound);
			if (sound != null)
			{
				sound.Stop();
			}
			return true;
		}
		return false;
	}
	public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
	{
		var modPlayer = projectile.Owner().GetModPlayer<FlailAccessoryEffectsPlayer>();
		//if (modPlayer.SuperBall && projectile.ai[0] == (float)FlailTemplate.AIState.Ricochet)
		//	modifiers.SourceDamage *= 2f;
		if (MeteorCrystalDashActive)
			modifiers.SourceDamage *= 1.15f;
		if (projectile.ai[0] != (float)FlailTemplate.AIState.Spinning)
			modifiers.SourceDamage *= Utils.Remap(SuperchargerTimer, 0, SuperchargerMaxTime, 1, 6);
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
			if (SuperchargerTimer is > 0 and < 32)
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
	private void UpdateMeteorCrystalDash(Projectile projectile)
	{
		bool MeteorAltColor = ProjectileSets.MeteorCrystalAlternateColor[projectile.type];
		int dustType = MeteorAltColor ? DustID.IceTorch : DustID.Torch;
		if (MeteorCrystalDashActive)
		{
			MeteorGlowOpacity = 1f;
			for (int i = 0; i < 3; i++)
			{
				Dust d = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height, dustType);
				d.velocity += projectile.velocity * Main.rand.NextFloat(0.3f);
				d.customData = 1;
				d.scale += Main.rand.NextFloat(1.5f);
			}
			if (projectile.ai[0] is (float)FlailTemplate.AIState.Retracting or (float)FlailTemplate.AIState.ForcedRetracting)
				MeteorCrystalDashActive = false;
		}
		else if (MeteorGlowOpacity > 0.02f)
		{
			MeteorGlowOpacity *= 0.985f;
		}
		else
		{
			MeteorGlowOpacity = 0;
		}
		if (MeteorGlowOpacity > 0)
		{
			if(MeteorAltColor)
				Lighting.AddLight(projectile.Center, new Vector3(0, MeteorGlowOpacity * MeteorGlowOpacity, 1.5f * MeteorGlowOpacity));
			else
				Lighting.AddLight(projectile.Center, new Vector3(1.5f * MeteorGlowOpacity, MeteorGlowOpacity * MeteorGlowOpacity, 0));
		}
	}
	private void Drop(Projectile projectile, FlailAccessoryEffectsPlayer modPlayer, ref bool cancelHorizontalDeceleration)
	{
		bool MeteorAltColor = ProjectileSets.MeteorCrystalAlternateColor[projectile.type];
		if (modPlayer.CloudBauble)
		{
			projectile.velocity.Y -= 0.3f;
			cancelHorizontalDeceleration = true;
		}
		if (shouldMakeBaubleLaunchEffect)
		{
			shouldMakeBaubleLaunchEffect = false;
			if (modPlayer.MeteorCrystal)
			{
				if (projectile.owner == Main.myPlayer)
				{
					MeteorCrystalDashActive = true;
					projectile.velocity = Vector2.UnitY * Math.Min(projectile.height, 24);
					projectile.netUpdate = true;
				}
			}
			if (modPlayer.CloudBauble)
			{
				SoundEngine.PlaySound(SoundID.DoubleJump, projectile.position);
				if (projectile.owner == Main.myPlayer)
				{
					projectile.velocity = projectile.Center.DirectionTo(Main.MouseWorld) * MathF.Max(projectile.velocity.Length(), 10);
					projectile.netUpdate = true;
				}
				for (int i = 0; i < 15; i++)
				{
					Dust d = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height, DustID.Cloud);
					d.velocity += projectile.velocity * Main.rand.NextFloat(0.3f);
				}
				for (int i = 0; i < 3; i++)
				{
					Gore g = Gore.NewGoreDirect(projectile.Center + Main.rand.NextVector2Circular(projectile.width, projectile.height), Vector2.Zero, Main.rand.Next(11, 14));
					g.velocity = projectile.velocity * Main.rand.NextFloat(0.3f);
				}
			}
			if (modPlayer.MeteorCrystal) // meteor crystal visuals come later so the cloud bauble can affect them properly
			{
				MeteorGlowOpacity = 1f;
				SoundEngine.PlaySound(new SoundStyle("Terraria/Sounds/Custom/meteor_shower_", [1, 2, 3]) with { MaxInstances = 15, volume = 0.8f, pitch = 0.5f }, projectile.Center);
				//SoundEngine.PlaySound(Sounds.Item.MeteorCrystalLaunch.Asset with { MaxInstances = 3}, projectile.position);
				for (int i = 0; i < 3; i++)
				{
					var p = VanillaParticles.RequestFadingParticle();
					AssetReferences.Assets.Textures.WarpyCircleThing.Asset.Wait();
					p.SetBasicInfo(AssetReferences.Assets.Textures.WarpyCircleThing.Asset, null, p.Velocity * 0.1f, projectile.Center);
					int time = 20 + i * 5;
					p.Scale = Vector2.Zero;
					p.SetTypeInfo(time);
					p.ScaleVelocity = new Vector2(1, Main.rand.NextFloat(0.4f, 0.8f)) / time * (i * 0.5f + 1) * 1.5f;
					p.ScaleAcceleration = -p.ScaleVelocity / time;
					p.FadeInNormalizedTime = 0.1f;
					p.FadeOutNormalizedTime = 0.1f;
					if (MeteorAltColor)
						switch (i)
						{
							case 0:
								p.ColorTint = Color.DodgerBlue with { A = 64 };
								break;
							case 1:
								p.ColorTint = Color.MediumTurquoise with { A = 32 };
								break;
							case 2:
								p.ColorTint = Color.SlateGray with { A = 200 };
								break;
						}
					else
						switch (i)
						{
							case 0:
								p.ColorTint = Color.OrangeRed with { A = 64 };
								break;
							case 1:
								p.ColorTint = Color.IndianRed with { A = 32 };
								break;
							case 2:
								p.ColorTint = Color.SlateGray with { A = 200 };
								break;
						}
					p.ColorTint *= 0.5f;
					p.Rotation = projectile.velocity.ToRotation() + Main.rand.NextFloat(-0.1f, 0.1f) + MathHelper.PiOver2;
					p.RotationVelocity = Main.rand.NextFloat(-0.01f, 0.01f);
					Main.ParticleSystem_World_OverPlayers.Add(p);
				}
				for (int i = 0; i < 5; i++)
				{
					var p = VanillaParticles.RequestPrettySparkleParticle();
					p.LocalPosition = projectile.Center + Main.rand.NextVector2Circular(16, 16) - projectile.velocity;
					p.Velocity = projectile.velocity * Main.rand.NextFloat(0.1f, 0.3f);
					p.ColorTint = (MeteorAltColor? Color.DodgerBlue : Color.OrangeRed) with { A = 64 };
					p.Scale = new Vector2(2, 1);
					p.DrawHorizontalAxis = false;
					p.Rotation = projectile.velocity.ToRotation() + Main.rand.NextFloat(-0.1f, 0.1f) + MathHelper.PiOver2;
					p.TimeToLive = Main.rand.Next(20, 40);
					p.FadeInNormalizedTime = 0.1f;
					p.FadeOutNormalizedTime = 0.2f;
					Main.ParticleSystem_World_OverPlayers.Add(p);
				}
				int dustType = MeteorAltColor ? DustID.IceTorch : DustID.Torch;
				for (int i = 0; i < 15; i++)
				{
					Dust d = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height, dustType);
					d.velocity = Main.rand.NextVector2CircularEdge(3, 8).RotatedBy(projectile.velocity.ToRotation());
					d.noGravity = true;
					d.scale += Main.rand.NextFloat(2);

					Dust d2 = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height, DustID.Smoke);
					d2.velocity = Main.rand.NextVector2CircularEdge(5, 10).RotatedBy(projectile.velocity.ToRotation());
					d2.noGravity = true;
					d2.scale += Main.rand.NextFloat();
					d2.alpha = Main.rand.Next(128);
				}
			}
		}
	}
	public override void AI(Projectile projectile)
	{
		var modPlayer = projectile.Owner().GetModPlayer<FlailAccessoryEffectsPlayer>();
		bool cancelHorizontalDeceleration = false;
		UpdateSupercharger(projectile, modPlayer);
		UpdateMeteorCrystalDash(projectile);
		// superball reel in
		if (modPlayer.SuperBall)
		{
			projectile.GetFlailStats(out _, out _, out float launchLength, out _, out _, out _, out _, out int richoTime, out _);
			if (projectile.ai[0] is (float)FlailTemplate.AIState.Ricochet or (float)FlailTemplate.AIState.Dropping)
			{
				cancelHorizontalDeceleration = true;
			}
			if (projectile.Center.Distance(projectile.Owner().Center) > launchLength || projectile.Owner().controlUseItem)
			{
				projectile.ai[1] = richoTime + 1;
				projectile.netUpdate = true;
			}
		}

		if (projectile.ai[0] == (float)FlailTemplate.AIState.Dropping)
		{
			Drop(projectile, modPlayer, ref cancelHorizontalDeceleration);
		}
		else if (projectile.ai[0] == (float)FlailTemplate.AIState.Ricochet)
			shouldMakeBaubleLaunchEffect = false;

		if (cancelHorizontalDeceleration && !Collision.SolidCollision(projectile.position + projectile.velocity, projectile.width, projectile.height))
			projectile.velocity.X /= 0.95f;
	}
	public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity)
	{
		var modPlayer = projectile.Owner().GetModPlayer<FlailAccessoryEffectsPlayer>();
		if (modPlayer.SuperBall || MeteorCrystalDashActive)
		{
			if (projectile.ai[0] is (float)FlailTemplate.AIState.Ricochet or (float)FlailTemplate.AIState.Dropping)
			{
				bool richo = projectile.ai[0] == (float)FlailTemplate.AIState.Ricochet;
				float bounceMultiplier = richo ? 1 : 0.75f;
				float minBounce = modPlayer.SuperBall ? 4 : 1;

				if (MeteorCrystalDashActive && !modPlayer.SuperBall)
					bounceMultiplier = 0.25f;
				int impactIntensity = 0;
				Vector2 velocity = projectile.velocity;
				if (projectile.velocity.X != oldVelocity.X)
				{
					projectile.localAI[0]++;
					if (Math.Abs(oldVelocity.X) > 4)
						impactIntensity = 1;
					projectile.velocity.X = -oldVelocity.X * bounceMultiplier;

					if (Math.Abs(oldVelocity.X) < minBounce)
						projectile.velocity.X = Math.Sign(projectile.velocity.X) * minBounce;
				}
				if (projectile.velocity.Y != oldVelocity.Y)
				{
					projectile.localAI[0]++;
					if (Math.Abs(oldVelocity.Y) > 4)
						impactIntensity = 1;
					projectile.velocity.Y = -oldVelocity.Y * bounceMultiplier;
					if (Math.Abs(oldVelocity.Y) < minBounce)
						projectile.velocity.Y = Math.Sign(projectile.velocity.Y) * minBounce;
				}
				if (impactIntensity > 0)
				{
					projectile.netUpdate = true;
					for (int i = 0; i < impactIntensity; i++)
					{
						Collision.HitTiles(projectile.position, velocity, projectile.width, projectile.height);
					}

					SoundEngine.PlaySound(SoundID.Dig, projectile.position);
				}
				if (MeteorCrystalDashActive)
				{
					MeteorCrystalDashActive = false;
					if (projectile.owner == Main.myPlayer)
					{
						Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, Vector2.Zero, ModContent.ProjectileType<MeteorCrystalExplosion>(), projectile.damage, projectile.knockBack * 2, projectile.owner, ai1: projectile.type);
					}
				}
				//return false;
			}
		}
		return base.OnTileCollide(projectile, oldVelocity);
	}
	public override bool ShouldUpdatePosition(Projectile projectile)
	{
		if (VelcroTimer > 0)
		{
			VelcroTimer--;
			return false;
		}
		return base.ShouldUpdatePosition(projectile);
	}
}
