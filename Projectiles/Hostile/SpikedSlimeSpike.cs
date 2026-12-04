using Avalon.NPCs.EnemyGauntlets;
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

namespace Avalon.Projectiles.Hostile;

public class SpikedSlimeSpike : ModProjectile
{
	public override void SetDefaults()
	{
		Projectile.CloneDefaults(ProjectileID.SpikedSlimeSpike);
	}
	public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
	{
		if (ContentSamples.NpcsByNetId[(int)Projectile.ai[2]].ModNPC is BlackSpikedSlime && Main.rand.NextBool(4))
		{
			target.AddBuff(BuffID.Darkness, 15 * 60);
		}
	}
	public override void AI()
	{
		if (Projectile.alpha == 0 && Main.rand.Next(3) == 0)
		{
			int num70 = 4;
			NPC n = ContentSamples.NpcsByNetId[(int)Projectile.ai[2]];
			float num71 = 1.2f;
			bool noGravity = true;
			int num72 = 0;

			int num73 = Dust.NewDust(Projectile.position - new Vector2(num72, num72) + Projectile.velocity, Projectile.width + num72 * 2, Projectile.height + num72 * 2, num70, 0f, 0f, n.alpha, n.color, num71);
			Main.dust[num73].velocity *= 0.3f;
			Main.dust[num73].velocity += Projectile.velocity * 0.3f;
			Main.dust[num73].noGravity = noGravity;
		}
		Projectile.alpha -= 50;
		if (Projectile.alpha < 0)
		{
			Projectile.alpha = 0;
		}
		if (Projectile.ai[1] == 0)
		{
			Projectile.ai[1]++;
			SoundEngine.PlaySound(SoundID.Item154, Projectile.position);
		}
		if (Projectile.ai[0] >= 5f)
		{
			Projectile.ai[0] = 5f;
			Projectile.velocity.Y += 0.15f;
		}
	}
	public override bool PreDraw(ref Color lightColor)
	{
		var tex = TextureAssets.Projectile[Type].Value;
		NPC n = ContentSamples.NpcsByNetId[(int)Projectile.ai[2]];
		DrawData d = new(tex, Projectile.Center - Main.screenPosition, null, n.color.MultiplyRGBA(lightColor) * Projectile.Opacity, Projectile.rotation,tex.Size()/2,Projectile.scale,SpriteEffects.None);
		Main.EntitySpriteDraw(d with { color = lightColor * Projectile.Opacity * n.Opacity });
		Main.EntitySpriteDraw(d);
		return false;
	}
}
