using Avalon.Common.Templates;
using Avalon.Core;
using Avalon.Projectiles.Hostile;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.NPCs.EnemyGauntlets;

public class SpikedSlime(int BaseSlime = NPCID.BlueSlime) : ModNPC
{
	public override string Texture => AssetReferences.NPCs.EnemyGauntlets.SpikedSlime.KEY;
	public override void SetStaticDefaults()
	{
		Main.npcFrameCount[Type] = 2;
		NPCID.Sets.NPCBestiaryDrawOffset.Add(NPC.type, new() { Hide = true });
	}
	public override void SetDefaults()
	{
		NPC.CloneDefaults(BaseSlime);
		Banner = Item.NPCtoBanner(BaseSlime);
		BannerItem = Item.BannerToItem(Banner);
		NPC.aiStyle = -1;
		AnimationType = NPCID.SlimeSpiked;
		NPC.lifeMax *= 2;
		NPC.damage *= 2;
	}
	public override void AI()
	{
		AIStyles.Slime(NPC, true);

		if (NPC.localAI[0] > 0f)
		{
			NPC.localAI[0] -= 1f;
		}
		if (!NPC.wet && Main.player[NPC.target].active && !Main.player[NPC.target].dead && !Main.player[NPC.target].npcTypeNoAggro[NPC.type])
		{
			Vector2 vector5 = new Vector2(NPC.position.X + (float)NPC.width * 0.5f, NPC.position.Y + (float)NPC.height * 0.5f);
			float num37 = Main.player[NPC.target].position.X + (float)Main.player[NPC.target].width * 0.5f - vector5.X;
			float num38 = Main.player[NPC.target].position.Y - vector5.Y;
			float num39 = (float)Math.Sqrt(num37 * num37 + num38 * num38);
			int attackDamage_ForProjectiles2 = NPC.GetAttackDamage_ForProjectiles(NPC.damage / 3f, NPC.damage / 3f);
			if (Main.expertMode && num39 < 120f && Collision.CanHit(NPC.position, NPC.width, NPC.height, Main.player[NPC.target].position, Main.player[NPC.target].width, Main.player[NPC.target].height) && NPC.velocity.Y == 0f)
			{
				NPC.ai[0] = -40f;
				if (NPC.velocity.Y == 0f)
				{
					NPC.velocity.X *= 0.9f;
				}
				if (Main.netMode != 1 && NPC.localAI[0] == 0f)
				{
					for (int l = 0; l < 5; l++)
					{
						Vector2 vector6 = new Vector2(l - 2, -4f);
						vector6.X *= 1f + (float)Main.rand.Next(-50, 51) * 0.005f;
						vector6.Y *= 1f + (float)Main.rand.Next(-50, 51) * 0.005f;
						vector6.Normalize();
						vector6 *= 4f + (float)Main.rand.Next(-50, 51) * 0.01f;
						Projectile.NewProjectile(NPC.GetSpawnSource_ForProjectile(), vector5.X, vector5.Y, vector6.X, vector6.Y, ModContent.ProjectileType<SpikedSlimeSpike>(), attackDamage_ForProjectiles2, 0f, Main.myPlayer, ai2: Type);
						NPC.localAI[0] = 30f;
					}
				}
			}
			else if (num39 < 200f && Collision.CanHit(NPC.position, NPC.width, NPC.height, Main.player[NPC.target].position, Main.player[NPC.target].width, Main.player[NPC.target].height) && NPC.velocity.Y == 0f)
			{
				NPC.ai[0] = -40f;
				if (NPC.velocity.Y == 0f)
				{
					NPC.velocity.X *= 0.9f;
				}
				if (Main.netMode != 1 && NPC.localAI[0] == 0f)
				{
					num38 = Main.player[NPC.target].position.Y - vector5.Y - (float)Main.rand.Next(0, 200);
					num39 = (float)Math.Sqrt(num37 * num37 + num38 * num38);
					num39 = 4.5f / num39;
					num37 *= num39;
					num38 *= num39;
					NPC.localAI[0] = 50f;
					Projectile.NewProjectile(NPC.GetSpawnSource_ForProjectile(), vector5.X, vector5.Y, num37, num38, ModContent.ProjectileType<SpikedSlimeSpike>(), attackDamage_ForProjectiles2, 0f, Main.myPlayer, ai2: Type);
				}
			}
		}
	}
	public override void HitEffect(NPC.HitInfo hit)
	{
		if (NPC.life > 0)
		{
			for (int num330 = 0; (double)num330 < hit.Damage / (double)NPC.lifeMax * 100.0; num330++)
			{
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.TintableDust, hit.HitDirection, -1f, NPC.alpha, NPC.color);
			}
		}
		else
		{
			for (int num331 = 0; num331 < 50; num331++)
			{
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.TintableDust, 2 * hit.HitDirection, -2f, NPC.alpha, NPC.color);
			}
		}
	}
}
public class BlueSpikedSlime() : SpikedSlime(NPCID.BlueSlime);
public class GreenSpikedSlime() : SpikedSlime(NPCID.GreenSlime);
public class PurpleSpikedSlime() : SpikedSlime(NPCID.PurpleSlime);
public class RedSpikedSlime() : SpikedSlime(NPCID.RedSlime);
public class YellowSpikedSlime() : SpikedSlime(NPCID.YellowSlime);
public class BlackSpikedSlime() : SpikedSlime(NPCID.BlackSlime)
{
	public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
	{
		if (Main.rand.NextBool(4))
		{
			target.AddBuff(BuffID.Darkness, 15 * 60);
		}
	}
}