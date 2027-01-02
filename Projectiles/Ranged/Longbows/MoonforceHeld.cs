using Avalon.Common.Interfaces;
using Avalon.Common.ModTypes;
using Avalon.Common.Templates;
using Avalon.Core;
using Avalon.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Projectiles.Ranged.Longbows;

public class MoonforceHeld : LongbowTemplate
{
	public override void MakeNotificationFlash()
	{
		for (int i = 0; i < 4; i++)
		{
			var s = VanillaParticles.RequestPrettySparkleParticle();
			s.Velocity = new Vector2(4, 0).RotatedBy(i * MathHelper.PiOver2);
			s.Rotation = s.Velocity.ToRotation();
			s.Scale = new Vector2(6f, 0.75f);
			s.DrawVerticalAxis = false;
			s.FadeInEnd = 5;
			s.FadeOutStart = s.FadeInEnd;
			s.FadeOutEnd = 15;
			s.AdditiveAmount = 1f;
			s.ColorTint = Color.Lerp(Color.Magenta, Color.Red, Main.masterColor) with { A = 0 };
			s.LocalPosition = Projectile.Center + new Vector2(8, 0).RotatedBy(Projectile.rotation);
			Main.ParticleSystem_World_OverPlayers.Add(s);

			var s2 = VanillaParticles.RequestPrettySparkleParticle();
			s2.Velocity = new Vector2(2).RotatedBy(i * MathHelper.PiOver2);
			s2.Rotation = s2.Velocity.ToRotation();
			s2.Scale = new Vector2(4f, 0.5f);
			s2.DrawVerticalAxis = false;
			s2.FadeInEnd = 5;
			s2.FadeOutStart = s.FadeInEnd;
			s2.FadeOutEnd = 15;
			s2.AdditiveAmount = 1f;
			s2.ColorTint = Color.Lerp(Color.Blue, Color.Magenta, Main.masterColor) with { A = 0 };
			s2.LocalPosition = Projectile.Center + new Vector2(8, 0).RotatedBy(Projectile.rotation);
			Main.ParticleSystem_World_OverPlayers.Add(s2);

		}
		for (int i = 0; i < 15; i++)
		{
			Dust d = Dust.NewDustPerfect(Projectile.Center + new Vector2(8, 0).RotatedBy(Projectile.rotation), Main.rand.Next(DustID.CorruptTorch, DustID.JungleTorch));
			d.velocity = Main.rand.NextVector2Circular(8, 8);
			d.fadeIn = 1;
			d.noGravity = true;
		}
	}
	public override void PostAI()
	{
		if (Main.player[Projectile.owner].channel)
		{
			float spin = Main.rand.NextFloat(0, MathHelper.TwoPi);
			Dust d = Dust.NewDustPerfect(Projectile.Center + new Vector2(30 * Power, 0).RotatedBy(spin) + new Vector2(10 + (4 * (3 - Projectile.frame)), 0).RotatedBy(Projectile.rotation), Main.rand.Next(DustID.CorruptTorch, DustID.JungleTorch), new Vector2(-3 * Power, 0).RotatedBy(spin));
			d.noGravity = true;
			d.scale = 0.2f;
			d.scale += Power;
		}
	}
	public override void Shoot(IEntitySource source, Vector2 position, Vector2 velocity, int type, int damage, float knockback, float Power)
	{
		base.Shoot(source, position, velocity, type, damage, knockback, Power);
		SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
	}
	public override bool ArrowEffect(Projectile projectile, float Power, byte variant = 0)
	{
		if (Power > 0.3f)
		{
			SoundEngine.PlaySound(SoundID.Item9, Projectile.Center);
			projectile.extraUpdates++;
			float ScaleMod = 1 + (Power * 7.5f);
			projectile.Resize((int)(projectile.width * ScaleMod), (int)(projectile.height * ScaleMod));

			if (projectile.penetrate > 0)
				projectile.penetrate += (int)(Power * 6);

			projectile.GetGlobalProjectile<MoonlightArrowVisuals>().Moonlight = true;

			projectile.usesLocalNPCImmunity = true;
			projectile.localNPCHitCooldown = 30;
			return true;
		}
		return false;
	}
	public override bool PreDraw(ref Color lightColor)
	{
		if (Main.player[Projectile.owner].channel)
		{
			var sparkle = AssetReferences.Assets.Textures.SparklySingleEnd.Asset;
			float glowOpacity = Power * Power;
			float interval = 40;
			Vector2 glowScale = new Vector2(0.7f, Power);
			float amount = (float)(Main.timeForVisualEffects % interval) / interval;
			Vector2 glowPos = Projectile.Center + new Vector2(0, Main.player[Projectile.owner].gfxOffY) - Main.screenPosition + Projectile.velocity * 14;
			Main.EntitySpriteDraw(sparkle.Value, glowPos, null, new Color(1f, 0.1f, 0.7f, 0.3f) * (1f - amount) * amount * glowOpacity, Projectile.rotation + MathHelper.PiOver2, sparkle.Size() / 2, glowScale * (0.5f + amount) * 2, SpriteEffects.None);
			Main.EntitySpriteDraw(sparkle.Value, glowPos, null, new Color(1f, 1, 1, 0) * (1f - amount) * amount * glowOpacity, Projectile.rotation + MathHelper.PiOver2, sparkle.Size() / 2, glowScale * (0.25f + amount) * 1.5f, SpriteEffects.None);

			amount = (float)((Main.timeForVisualEffects + interval / 2) % interval) / interval;
			Main.EntitySpriteDraw(sparkle.Value, glowPos, null, new Color(0.3f, 0.1f, 1, 0.3f) * (1f - amount) * amount * glowOpacity, Projectile.rotation + MathHelper.PiOver2, sparkle.Size() / 2, glowScale * (0.5f + amount) * 2, SpriteEffects.None);
			Main.EntitySpriteDraw(sparkle.Value, glowPos, null, new Color(1f, 1, 1, 0) * (1f - amount) * amount * glowOpacity, Projectile.rotation + MathHelper.PiOver2, sparkle.Size() / 2, glowScale * (0.25f + amount) * 1.5f, SpriteEffects.None);
		}
		DrawData bow = BowDrawData(new Color(200, 200, 200, 128), Vector2.Zero);
		Main.EntitySpriteDraw(bow);
		if (FullPowerGlow > 0 && Main.myPlayer == Projectile.owner)
		{
			Main.EntitySpriteDraw(bow with { color = NotificationColor * FullPowerGlow });
		}
		if (Main.player[Projectile.owner].channel)
		{
			var arrow = ArrowDrawData(lightColor, new Vector2(0, -1));
			Main.EntitySpriteDraw(arrow);
			for (int i = 0; i < 4; i++)
			{
				Main.EntitySpriteDraw(arrow with { color = new Color(Main.masterColor, 0, 1f - Main.masterColor, 0) * 0.6f, position = arrow.position + new Vector2(Power * 2, 0).RotatedBy((i * MathHelper.PiOver2) + Main.timeForVisualEffects * 0.1f) });
			}
		}
		return false;
	}
}
public class MoonlightArrowVisuals : GlobalProjectile
{
	public override bool InstancePerEntity => true;
	public bool Moonlight;
	private float _glowAmount = 0;
	public override bool TileCollideStyle(Projectile projectile, ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		if (Moonlight)
		{
			width = 16;
			height = 16;
		}
		return base.TileCollideStyle(projectile, ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
	}

	public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity)
	{
		if (Moonlight && projectile.penetrate != 0)
		{
			SoundEngine.PlaySound(SoundID.Item118, projectile.position);
			projectile.penetrate--;
			if (projectile.velocity.Y != oldVelocity.Y) projectile.velocity.Y = -oldVelocity.Y;
			if (projectile.velocity.X != oldVelocity.X) projectile.velocity.X = -oldVelocity.X;
			return false;
		}
		return base.OnTileCollide(projectile, oldVelocity);
	}

	public override void PostAI(Projectile projectile)
	{
		if (Moonlight)
		{
			if(_glowAmount < 1)
			{
				_glowAmount += 0.04f;
			}
			Dust d = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height, Main.rand.Next(DustID.CorruptTorch, DustID.JungleTorch));
			d.velocity = projectile.velocity.RotatedByRandom(0.1f) * 0.5f * (projectile.extraUpdates + 1);
			d.scale = MathHelper.Clamp(projectile.width / 30, 0.2f, 100);
			d.fadeIn = 1;
			d.noGravity = true;
		}
	}
	public override void OnKill(Projectile projectile, int timeLeft)
	{
		if (Moonlight)
		{
			SoundEngine.PlaySound(SoundID.Item110, projectile.position);
			int iterations = projectile.width / 4;
			for (int i = 0; i < iterations; i++)
			{
				var p = VanillaParticles.RequestPrettySparkleParticle();
				p.ColorTint = Color.Lerp(Color.Blue, Color.Red, Main.rand.NextFloat());
				p.FadeInEnd = Main.rand.NextFloat(2, 7);
				p.FadeOutStart = p.FadeInEnd + Main.rand.NextFloat(7);
				p.FadeOutEnd = Main.rand.NextFloat(25, 47);
				p.Scale = new Vector2(3, 1) * (projectile.width / 64f);
				p.Velocity = new Vector2(projectile.width * Main.rand.NextFloat(0.04f, 0.08f)).RotatedBy((i * MathHelper.TwoPi / iterations) + Main.rand.NextFloat(-0.3f, 0.3f));
				p.AccelerationPerFrame = -p.Velocity / p.FadeOutEnd;
				p.Rotation = p.Velocity.ToRotation();
				p.DrawHorizontalAxis = true;
				p.LocalPosition = projectile.Center;
				Main.ParticleSystem_World_OverPlayers.Add(p);
			}
		}
	}
	public override bool PreDraw(Projectile projectile, ref Color lightColor)
	{
		if (Moonlight)
		{
			SpriteEffects Flip = projectile.direction == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
			Vector2 drawPos = projectile.Center - Main.screenPosition;

			//Texture2D texture = TextureAssets.Extra[91].Value;
			//int frameHeight = texture.Height;
			//Rectangle frame = new Rectangle(0, frameHeight * 0, texture.Width, frameHeight);
			//Main.EntitySpriteDraw(texture, drawPos, frame, new Color(255,64,200,0) * 0.6f, projectile.velocity.ToRotation() + MathHelper.PiOver2, new Vector2(texture.Width, frameHeight / 2f) / 2, projectile.width / 34f, Flip, 0);
			//Main.EntitySpriteDraw(texture, drawPos, frame, new Color(255, 255, 255, 0) * 0.4f, projectile.velocity.ToRotation() + MathHelper.PiOver2, new Vector2(texture.Width, frameHeight / 2f) / 2, projectile.width / 34f * 0.8f, Flip, 0);

			Color alpha3 = projectile.GetAlpha(lightColor);
			//Texture2D value21 = TextureAssets.Extra[91].Value;
			//Rectangle value22 = TextureAssets.Extra[91].Value.Frame();
			Vector2 origin10 = new Vector2(TextureAssets.Extra[91].Value.Width / 2f, 10f);
			Vector2 vector34 = Vector2.Normalize(projectile.velocity) * -4;
			Vector2 spinningpoint = new Vector2(0f, -6f);
			float num189 = (float)Main.timeForVisualEffects / 60f;
			Vector2 vector35 = projectile.Center + projectile.velocity;
			Color color44 = Color.Lerp(Color.Purple, Color.Red, Main.masterColor) * 0.3f;
			Color color45 = Color.White * 0.5f;
			color45.A = 0;
			float FlameScale = projectile.width / 34f * 1.2f * _glowAmount;
			Color color46 = color44 * _glowAmount;
			color46.A = 0;
			Color color47 = color44 * _glowAmount;
			color47.A = 0;
			Color color48 = color44 * _glowAmount;
			color48.A = 0;
			Main.EntitySpriteDraw(TextureAssets.Extra[91].Value, vector35 - Main.screenPosition + vector34 + spinningpoint.RotatedBy((float)Math.PI * 2f * num189), TextureAssets.Extra[91].Value.Frame(), color46, projectile.velocity.ToRotation() + (float)Math.PI / 2f, origin10, 1.1f * FlameScale, SpriteEffects.None);
			Main.EntitySpriteDraw(TextureAssets.Extra[91].Value, vector35 - Main.screenPosition + vector34 + spinningpoint.RotatedBy((float)Math.PI * 2f * num189 + (float)Math.PI * 2f / 3f), TextureAssets.Extra[91].Value.Frame(), color47, projectile.velocity.ToRotation() + (float)Math.PI / 2f, origin10, 0.8f * FlameScale, SpriteEffects.None);
			Main.EntitySpriteDraw(TextureAssets.Extra[91].Value, vector35 - Main.screenPosition + vector34 + spinningpoint.RotatedBy((float)Math.PI * 2f * num189 + 4.18879032f), TextureAssets.Extra[91].Value.Frame(), color48, projectile.velocity.ToRotation() + (float)Math.PI / 2f, origin10, 1f * FlameScale, SpriteEffects.None);
			for (float num191 = 0f; num191 < 1f; num191 += 0.5f)
			{
				float num192 = num189 % 0.5f / 0.5f;
				num192 = (num192 + num191) % 1f;
				float num193 = num192 * 2f;
				if (num193 > 1f)
				{
					num193 = 2f - num193;
				}
				Main.EntitySpriteDraw(TextureAssets.Extra[91].Value, vector35 - Main.screenPosition + vector34, TextureAssets.Extra[91].Value.Frame(), color45 * num193, projectile.velocity.ToRotation() + (float)Math.PI / 2f, origin10, 0.3f + num192 * 0.9f, SpriteEffects.None);
			}

			//Texture2D textureArrow = TextureAssets.Projectile[projectile.type].Value;
			int frameHeightArrow = TextureAssets.Projectile[projectile.type].Value.Height;
			Rectangle frameArrow = new Rectangle(0, frameHeightArrow * 0, TextureAssets.Projectile[projectile.type].Value.Width, frameHeightArrow);

			Main.EntitySpriteDraw(TextureAssets.Projectile[projectile.type].Value, drawPos, frameArrow, projectile.GetAlpha(Color.Lerp((lightColor * 0.75f) with { A = 255 }, Color.Lerp(Color.Red, Color.Blue, Main.masterColor), 0.3f)), projectile.velocity.ToRotation() + MathHelper.PiOver2, new Vector2(TextureAssets.Projectile[projectile.type].Value.Width, frameHeightArrow / 2f) / 2, projectile.scale, Flip, 0);
			return false;
		}
		return base.PreDraw(projectile, ref lightColor);
	}
	public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
	{
		if (Moonlight)
			SyncableParticleSpawner.Spawn<MoonforceParticle>(target.Hitbox.ClosestPointInRect(projectile.Center),uniqueInfoPiece: projectile.width);
	}
	public class MoonforceParticle : SyncableParticleSpawner
	{
		public override void Spawn(ParticleOrchestraSettings settings)
		{
			for (int i = 0; i < 3; i++)
			{
				var p = VanillaParticles.RequestPrettySparkleParticle();
				p.ColorTint = Color.Lerp(Color.Blue, Color.Red, Main.rand.NextFloat());
				p.Scale = new Vector2(3, 1) * (settings.UniqueInfoPiece / 64f);
				p.Rotation = Main.rand.NextFloatDirection();
				p.DrawHorizontalAxis = true;
				p.LocalPosition = settings.PositionInWorld;
				p.TimeToLive = Main.rand.Next(10, 40);
				Main.ParticleSystem_World_OverPlayers.Add(p);
			}
		}
	}
}
