using Avalon.Common;
using Avalon.Common.Templates;
using Avalon.Items.Weapons.Melee.Flails;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Avalon.Projectiles.Melee.Flails;

public class MoonfuryProj : FlailTemplate
{
	public override LocalizedText DisplayName => ModContent.GetInstance<Moonfury>().DisplayName;
	public override HeadRotationStyle CurrentRotationStyle => HeadRotationStyle.AlwaysFacePlayer;

	public override void SetStaticDefaults()
	{
		ProjectileID.Sets.TrailCacheLength[Projectile.type] = 15;
		ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
		base.SetStaticDefaults();
	}

	public override void SetDefaults()
	{
		base.SetDefaults();
		Projectile.width = Projectile.height = 40;
	}
	public override void FlailSpinCollisionRange(ref float range)
	{
		range *= 1.75f;
	}
	public override void FlailStats(ref int launchTimeLimit, ref float launchSpeed, ref float maxLaunchLength, ref float retractAcceleration, ref float maxRetractSpeed, ref float forcedRetractAcceleration, ref float maxForcedRetractSpeed, ref int ricochetTimeLimit, ref float spinVisualDistance)
	{
		launchTimeLimit = 19;
		launchSpeed = 18;
		maxLaunchLength = 800;
		retractAcceleration = 5;
		maxRetractSpeed = 16;
		forcedRetractAcceleration = 5;
		maxForcedRetractSpeed = 16;
		spinVisualDistance *= 1.75f;
	}
	public override void AI()
	{
		Player player = Main.player[Projectile.owner];

		if (Projectile.velocity.Length() > 3 || CurrentAIState == AIState.Spinning)
		{
			Dust dust = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(22, 22), DustID.Shadowflame, Projectile.velocity.RotatedByRandom(0.1f) * 0.7f, 128);
			dust.fadeIn = 1.5f;
			dust.noGravity = true;
			dust.scale = 1.5f;
			Dust dust2 = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(22, 22), DustID.ShadowbeamStaff, Projectile.velocity.RotatedByRandom(0.1f), 128);
			dust2.fadeIn = 1.5f;
			dust2.noGravity = true;
			dust2.scale = 1.5f;
			if (CurrentAIState == AIState.Spinning)
			{
				dust.velocity = new Vector2(0, -3 * player.direction).RotatedBy(Projectile.Center.DirectionTo(player.Center).ToRotation()).RotatedByRandom(0.1f);
				dust2.velocity = new Vector2(0, -5 * player.direction).RotatedBy(Projectile.Center.DirectionTo(player.Center).ToRotation()).RotatedByRandom(0.1f);
			}
		}
		//if(CurrentAIState == AIState.LaunchingForward)
		//{
		//	Dust dust = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(22, 22), DustID.Shadowflame, Projectile.velocity.RotatedByRandom(0.5f) * Main.rand.NextFloat(2), Alpha: 255);
		//	dust.scale = 1.5f;
		//	dust.noGravity = true;
		//	dust.color.A = 128;
		//}
		if(!(CurrentAIState is AIState.LaunchingForward or AIState.Spinning) && Projectile.localAI[2] == 0 && Main.myPlayer == Projectile.owner)
		{
			Projectile.localAI[2]++;
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Normalize(Projectile.velocity) * 8, ModContent.ProjectileType<MoonfuryBlade>(), Projectile.damage, Projectile.knockBack, Main.myPlayer);
		}
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
	{
		ParticleOrchestraSettings particleOrchestraSettings = default;
		particleOrchestraSettings.PositionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox);
		ParticleOrchestraSettings settings = particleOrchestraSettings;
		base.OnHitNPC(target, hit, damageDone);
		ParticleOrchestrator.RequestParticleSpawn(clientOnly: false, ParticleOrchestraType.NightsEdge, settings, Projectile.owner);

		target.AddBuff(BuffID.ShadowFlame, TimeUtils.SecondsToTicks(2));
	}

	public override void OnHitPlayer(Player target, Player.HurtInfo info)
	{
		if (!info.PvP)
		{
			return;
		}
		ParticleOrchestraSettings particleOrchestraSettings = default;
		particleOrchestraSettings.PositionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox);
		ParticleOrchestraSettings settings = particleOrchestraSettings;
		base.OnHitPlayer(target, info);
		ParticleOrchestrator.RequestParticleSpawn(clientOnly: false, ParticleOrchestraType.NightsEdge, settings, Projectile.owner);

		target.AddBuff(BuffID.ShadowFlame, TimeUtils.SecondsToTicks(2));
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = Projectile.width - 28;
		height = Projectile.height - 28;
		return true;
	}
	public override void DrawTrail(Texture2D projectileTexture, Vector2 drawPos, Vector2 drawOrigin, Color color, float scale, int loopIteration, SpriteEffects spriteEffects)
	{
		color = new Color(55, 33, 75, 0) * ((float)(Projectile.oldPos.Length - loopIteration) / (float)Projectile.oldPos.Length);
		drawPos += Vector2.Normalize(Projectile.velocity) * 8;
		scale = (Projectile.scale + 0.1f) - loopIteration / (float)Projectile.oldPos.Length;
		scale *= 1.4f;
		base.DrawTrail(projectileTexture, drawPos, drawOrigin, color, scale, loopIteration, spriteEffects);
	}
}
