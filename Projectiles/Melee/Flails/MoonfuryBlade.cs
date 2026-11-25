using Avalon.Common;
using Avalon.Core;
using Avalon.Data.Sets;
using Avalon.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Projectiles.Melee.Flails;

public class MoonfuryBlade : ModProjectile
{
	public override void SetStaticDefaults()
	{
		ProjectileSets.CanBeReflected[Type] = true;
		ProjectileID.Sets.TrailCacheLength[Type] = 35;
	}
	public override void SetDefaults()
	{
		Projectile.width = 48;
		Projectile.height = 48;
		Projectile.aiStyle = -1;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.penetrate = 10;
		Projectile.friendly = true;
		Projectile.extraUpdates = 2;
		Projectile.timeLeft = 400;
	}
	public override void AI()
	{
		if (Projectile.ai[0] == 0)
		{
			SoundEngine.PlaySound(AssetReferences.Sounds.Item.OsmiumSwordShot.Asset with { pitchVariance = 0.2f, pitch = 0.25f}, Projectile.Center);
			for(int i = 0; i < 25; i++)
			{
				Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(22, 22), DustID.ShadowbeamStaff, Projectile.velocity.RotatedByRandom(2) * Main.rand.NextFloat(6), 255);
				d.noGravity = true;
				d.scale += Main.rand.NextFloat();
			}
			for (int i = 1; i <= 2; i++)
			{
				var p = VanillaParticles.RequestFadingParticle();
				p.SetBasicInfo(AssetReferences.Assets.Textures.InverseGlowRing.Asset, null, Vector2.Zero, Projectile.Center);
				int time = 20;
				p.Scale = new Vector2(0.5f, 1) * 0.25f * i;
				p.Rotation = Projectile.velocity.ToRotation();
				p.SetTypeInfo(time);
				p.ScaleVelocity = p.Scale / time * 4 / i;
				p.FadeInNormalizedTime = 0.2f;
				p.FadeOutNormalizedTime = 0.5f;
				p.ColorTint = new Color(128, 32, 255, 64) * (1f / i);
				p.Velocity = Projectile.velocity * (1 - i * 0.25f);
				Main.ParticleSystem_World_OverPlayers.Add(p);
			}
		}
		for (int num16 = Projectile.oldPos.Length - 1; num16 > 0; num16--)
		{
			Projectile.oldPos[num16] = Projectile.oldPos[num16 - 1];
			Projectile.oldRot[num16] = Projectile.oldRot[num16 - 1];
		}
		Projectile.oldPos[0] = Projectile.position;
		Projectile.oldRot[0] = Projectile.rotation;
		if (Projectile.timeLeft < 60)
		{
			Projectile.Opacity = Projectile.timeLeft / 60f;
		}
		Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		Projectile.ai[0]++;
		Projectile.velocity *= 0.99f;
		if (Main.rand.NextBool((int)Utils.Remap(Projectile.velocity.Length(),0,1.5f,60,5)))
		{
			Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(22, 22), DustID.Shadowflame, Projectile.velocity * 3, 255);
			d.noGravity = true;
			Dust d2 = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(22, 22), DustID.ShadowbeamStaff, Projectile.velocity * 3, 255);
			d2.noGravity = true;
		}
	}
	public override bool PreDraw(ref Color lightColor)
	{
		var tex = TextureAssets.Projectile[Type].Value;
		int frameInterval = 6;
		DrawData d = new(tex, Projectile.Center - Main.screenPosition, tex.Frame(1,4,0,((int)Main.timeForVisualEffects / frameInterval) % 4), Color.White with { A = 128 } * Projectile.Opacity, Projectile.rotation, tex.Size() / new Vector2(2,8), Projectile.scale, SpriteEffects.None);

		Color afterimageColor = d.color with { A = 0 } * Utils.Remap(Projectile.velocity.Length(),1,3,0,0.25f);
		for (int i = Projectile.oldPos.Length - 1; i >= 0; i--)
		{
			float percent = 1f - i / (float)Projectile.oldPos.Length;
			Main.EntitySpriteDraw(d with {sourceRect = tex.Frame(1, 4, 0, (((int)Main.timeForVisualEffects - i) / frameInterval) % 4), position = Projectile.oldPos[i] + Projectile.Size / 2 - Main.screenPosition, color = afterimageColor * percent, scale = d.scale * (0.2f + percent * 0.8f)});
		}
		//for(int i = 0; i < 4; i++)
		//{
		//	Main.EntitySpriteDraw(d with { position = d.position + new Vector2(4 * Projectile.scale,0).RotatedBy(i * MathHelper.PiOver2), color = Color.SlateBlue with { A = 0} * Projectile.Opacity * 0.75f });
		//}
		Main.EntitySpriteDraw(d);
		return false;
	}
	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = 16;
		height = 16;
		return base.TileCollideStyle(ref width, ref height, ref fallThrough, ref hitboxCenterFrac);
	}
	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
	{
		target.AddBuff(BuffID.ShadowFlame, TimeUtils.SecondsToTicks(2));
	}
	public override void OnHitPlayer(Player target, Player.HurtInfo info)
	{
		target.AddBuff(BuffID.ShadowFlame, TimeUtils.SecondsToTicks(2));
	}
	public override void OnKill(int timeLeft)
	{
		SoundEngine.PlaySound(SoundID.Item10, Projectile.position);
		for (int i = 0; i < 10; i++)
		{
			Dust d = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(22, 22), DustID.Shadowflame, Main.rand.NextVector2Circular(8, 8), 128);
			d.fadeIn = 1.5f;
			d.noGravity = true;
			d.scale = 1.5f;
			Dust d2 = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(22, 22), DustID.ShadowbeamStaff, Main.rand.NextVector2Circular(8, 8), 128);
			d2.fadeIn = 1.5f;
			d2.noGravity = true;
			d2.scale = 1.5f;
		}
	}
}
