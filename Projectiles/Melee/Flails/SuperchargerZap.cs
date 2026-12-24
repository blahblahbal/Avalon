using Avalon;
using Avalon.Common;
using Avalon.Core;
using Avalon.Items.Weapons.Magic.Other;
using Avalon.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.Graphics;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Projectiles.Magic.Other;

public class SuperchargerZap : ModProjectile
{
	public override string Texture => ModContent.GetInstance<Zapshock>().Texture;
	private List<Vector2> _points = [];
	private List<float> _rotations = [];
	public override bool ShouldUpdatePosition()
	{
		return false;
	}
	public override void SetDefaults()
	{
		Projectile.friendly = true;
		Projectile.width = Projectile.height = 8;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 20;
		Projectile.idStaticNPCHitCooldown = 11;
		Projectile.usesIDStaticNPCImmunity = true;
		Projectile.penetrate = -1;
		Projectile.DamageType = DamageClass.Melee;
	}
	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		if (Projectile.timeLeft < 10)
			return false;
		for (int i = 1; i < _points.Count; i++)
		{
			float collsionPoint = 0;
			if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), _points[i], _points[i - 1], 16, ref collsionPoint))
				return true;
		}
		return base.Colliding(projHitbox, targetHitbox);
	}
	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
	{
		modifiers.HitDirectionOverride = Math.Sign(target.Center.X - Main.player[Projectile.owner].Center.X);
	}
	public override void AI()
	{
		if (Projectile.ai[2] == 0)
		{
			SoundEngine.PlaySound(SoundID.DD2_LightningAuraZap with { MaxInstances = 10, pitchVariance = 0.3f }, Projectile.position);
			for (int i = 0; i < 2; i++)
			{
				var p = VanillaParticles.RequestPrettySparkleParticle();
				p.ColorTint = Color.Lerp(Color.Cyan, Color.Blue, Main.rand.NextFloat(0.5f));
				p.TimeToLive = Main.rand.Next(10, 15);
				p.Scale = new Vector2(3, 0.75f);
				p.Rotation = Main.rand.NextFloatDirection();
				p.LocalPosition = Projectile.velocity;
				Main.ParticleSystem_World_OverPlayers.Add(p);

				var p2 = VanillaParticles.RequestPrettySparkleParticle();
				p2.ColorTint = Color.Lerp(Color.Cyan, Color.Blue, Main.rand.NextFloat(0.5f));
				p2.TimeToLive = Main.rand.Next(10, 15);
				p2.Scale = new Vector2(3, 0.75f) * 0.66f;
				p2.Rotation = Main.rand.NextFloatDirection();
				p2.LocalPosition = Projectile.Center;
				Main.ParticleSystem_World_OverPlayers.Add(p2);
			}

			for (int i = 0; i < 15; i++)
			{
				Dust d = Dust.NewDustPerfect(Projectile.velocity, DustID.Electric);
				d.noGravity = true;
				d.scale = Main.rand.NextFloat(0.15f, 0.5f);
				d.velocity += Main.rand.NextVector2Circular(5, 5);
			}
		}
		Projectile.ai[2]++;
		if (Projectile.ai[2] == 7)
		{
			Projectile.ai[2] = 5;
			Projectile.ai[0] = Utils.RandomNextSeed((ulong)(Projectile.ai[0] * 0.3f));
		}
		var seed = (ulong)Projectile.ai[0];
		_points.Clear();
		_rotations.Clear();
		float iterations = Math.Abs(Projectile.Center.X - Projectile.velocity.X) / 30 + 5;
		float warpAmount = Utils.Remap(Projectile.timeLeft, 5, 20, 4, 0f);
		for (int i = 0; i < iterations; i++)
		{
			float percent = i / iterations;
			float sin = MathF.Sin(percent * MathHelper.Pi);
			Vector2 mainPoint = Vector2.Lerp(Projectile.Center, Projectile.velocity, percent) - new Vector2(0, sin * 30);

			if (i != 0)
			{
				mainPoint = mainPoint.RotatedBy((Utils.RandomFloat(ref seed) - 0.5f) * warpAmount * sin, _points[i - 1]);

			}
			_points.Add(mainPoint);
			if (i != 0)
			{
				_rotations.Add(mainPoint.DirectionTo(_points[i - 1]).ToRotation());
			}
		}
		_rotations.Add(_rotations[_rotations.Count - 1]);
		_points.Add(Projectile.velocity);
		_rotations.Add(_rotations[_rotations.Count - 1]);
	}
	public override bool PreDraw(ref Color lightColor)
	{
		Main.spriteBatch.End();
		StripRenderer.SetTexturesForTrail(AssetReferences.Projectiles.Melee.Flails.SuperchargerZapGradient.Asset, AssetReferences.Projectiles.Melee.Flails.SuperchargerZapShape.Asset, TextureAssets.MagicPixel);
		StripRenderer.BeginSpriteBatchForBasicTrail(0f, 0, Projectile.Opacity * 4 * MathF.Pow(Projectile.timeLeft / 20f, 5));
		StripRenderer.DrawStripPadded(_points.ToArray(), _rotations.ToArray(), StripColors, StripWidth, -Main.screenPosition + Projectile.Size / 2f);
		Main.spriteBatch.End();
		Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.Transform);
		return false;
	}
	private static Color StripColors(float progressOnStrip)
	{
		return Color.White with { A = 0 };
	}
	private float StripWidth(float progressOnStrip)
	{
		float width = 20 * MathF.Pow(Projectile.timeLeft / 20f, 2 + progressOnStrip * 4) * MathHelper.Clamp(progressOnStrip * 10, 0.5f, 1) * (Projectile.ai[1] == 0 ? 1.3f : 0.7f);
		return width * MathHelper.Clamp((1f - progressOnStrip) * 9,0,1);
	}
}
