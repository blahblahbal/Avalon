using Avalon.Common.Extensions;
using Avalon.Common.Templates;
using Avalon.Core;
using Avalon.Items.Accessories.PreHardmode;
using Avalon.Projectiles.Melee.Flails;
using Microsoft.Xna.Framework;
using System;
using System.IO;
using System.Reflection;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Avalon.Common;

public class FlailAccessoryEffectsPlayer : ModPlayer
{
	private FieldInfo[] _info;
	public FlailAccessoryEffectsPlayer() => _info = GetType().GetFields(BindingFlags.Instance | BindingFlags.Public);
	public bool SuperBall = false;
	public bool CloudBauble = false;
	public bool Velcro = false;
	public bool MeteorCrystal = false;
	public override void ResetEffects()
	{
		foreach(var i in _info)
			if(i.FieldType == typeof(bool))
			i.SetValue(this,false);
	}
}
public class FlailAccessoryEffectProjectile : GlobalProjectile
{
	public override bool InstancePerEntity => true;
	public override bool AppliesToEntity(Projectile entity, bool lateInstantiation)
	{
		return entity.aiStyle == ProjAIStyleID.Flail;
	}
	public bool shouldMakeBaubleLaunchEffect = true;
	public bool MeteorCrystalDashActive = false;
	public int VelcroTimer = 0;
	public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter)
	{
		bitWriter.WriteBit(shouldMakeBaubleLaunchEffect);
		bitWriter.WriteBit(MeteorCrystalDashActive);
		binaryWriter.Write(VelcroTimer);
	}
	public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader)
	{
		shouldMakeBaubleLaunchEffect = bitReader.ReadBit();
		MeteorCrystalDashActive = bitReader.ReadBit();
		VelcroTimer = binaryReader.ReadInt32();
	}
	public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
	{
		var modPlayer = projectile.Owner().GetModPlayer<FlailAccessoryEffectsPlayer>();
		if (modPlayer.Velcro && projectile.ai[0] != (float)FlailTemplate.AIState.Spinning)
		{
			projectile.velocity = projectile.Center.DirectionTo(target.Center) * MathF.Max(1,projectile.velocity.Length());
			VelcroTimer = projectile.localNPCHitCooldown / 2;
		}
	}
	public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
	{
		var modPlayer = projectile.Owner().GetModPlayer<FlailAccessoryEffectsPlayer>();
		//if (modPlayer.SuperBall && projectile.ai[0] == (float)FlailTemplate.AIState.Ricochet)
		//	modifiers.SourceDamage *= 2f;
		if(MeteorCrystalDashActive)
			modifiers.SourceDamage *= 1.15f;
	}
	public override void AI(Projectile projectile)
	{
		var modPlayer = projectile.Owner().GetModPlayer<FlailAccessoryEffectsPlayer>();
		bool cancelHorizontalDeceleration = false;

		if (MeteorCrystalDashActive)
		{
			for (int i = 0; i < 3; i++)
			{
				Dust d = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height, DustID.Torch);
				d.velocity += projectile.velocity * Main.rand.NextFloat(0.3f);
				d.customData = 1;
				d.scale += Main.rand.NextFloat(1.5f);
			}
			if (projectile.ai[0] is (float)FlailTemplate.AIState.Retracting or (float)FlailTemplate.AIState.ForcedRetracting)
				MeteorCrystalDashActive = false;
		}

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

		// drop effects
		if (projectile.ai[0] == (float)FlailTemplate.AIState.Dropping)
		{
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
						projectile.velocity = Vector2.UnitY * Math.Min(projectile.height,24);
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
					SoundEngine.PlaySound(Sounds.Item.FireballImpact.Asset with { MaxInstances = 3}, projectile.position);
					for (int i = 0; i < 15; i++)
					{
						Dust d = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height, DustID.Torch);
						d.velocity *= 2;
						d.velocity += projectile.velocity * Main.rand.NextFloat(0.6f);
						d.customData = 1;
						d.scale += Main.rand.NextFloat(1.5f);
					}
					for (int i = 0; i < 15; i++)
					{
						Dust d = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height, DustID.Torch);
						d.velocity = Main.rand.NextVector2CircularEdge(3, 8).RotatedBy(projectile.velocity.ToRotation());
						d.noGravity = true;
						d.fadeIn = Main.rand.NextFloat(1.5f,2.5f);
						d.scale += Main.rand.NextFloat(2);
					}
				}
			}
		}
		else if (projectile.ai[0] == (float)FlailTemplate.AIState.Ricochet)
			shouldMakeBaubleLaunchEffect = false;

		if (cancelHorizontalDeceleration && !Collision.SolidCollision(projectile.position + projectile.velocity,projectile.width,projectile.height))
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
				float bounceMultiplier = richo? 1 : 0.75f;
				float minBounce = modPlayer.SuperBall? 4 : 1;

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
					if(projectile.owner == Main.myPlayer)
					{
						Projectile.NewProjectile(projectile.GetSource_FromThis(),projectile.Center,Vector2.Zero,ModContent.ProjectileType<MeteorCrystalExplosion>(),projectile.damage,projectile.knockBack * 2, projectile.owner);
					}
				}
				return false;
			}
		}
		return base.OnTileCollide(projectile, oldVelocity);
	}
	public override bool ShouldUpdatePosition(Projectile projectile)
	{
		if(VelcroTimer > 0)
		{
			VelcroTimer--;
			return false;
		}
		return base.ShouldUpdatePosition(projectile);
	}
}
