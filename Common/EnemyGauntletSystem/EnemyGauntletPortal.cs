using Avalon.Core;
using Avalon.Dusts;
using Avalon.Particles;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Common.EnemyGauntletSystem;
public enum EnemySpawnPortalType : int
{
	Normal,
	Boss,
}
public class EnemyGauntletPortal : EnemyGauntletEnemySpawner
{
	public override string Texture => $"Terraria/Images/Extra_50";
	public EnemySpawnPortalType PortalType { get => (EnemySpawnPortalType)NPC.ai[2]; set => NPC.ai[2] = (float)value; }
	private Color DustColor()
	{
		Color dustColor = new Color(133, 102, 255, 0);
		switch (PortalType)
		{
			case EnemySpawnPortalType.Boss:
				dustColor = new Color(255, 64, 0, 0);
				break;
		}
		return dustColor;
	}
	public override void AI()
	{
		NPC n = ContentSamples.NpcsByNetId[(int)NPC.ai[0]];
		Vector2 flamePos = NPC.Center + (Vector2.UnitY * n.height / -2);
		int dust = ModContent.DustType<SimpleColorableGlowyDust>();
		float maxTime = 80;
		Color dustColor = DustColor();

		if (NPC.localAI[0] == 0)
		{
			//Main.ParticleSystem_World_OverPlayers.Add(new EnemyGauntletFlame(NPC.Center + new Vector2(0, n.height / -2) + Main.rand.NextVector2Circular(6, 6)));

			var p = VanillaParticles.RequestFadingParticle();
			AssetReferences.Assets.Textures.WarpyCircleThing.Asset.Wait();
			p.SetBasicInfo(AssetReferences.Assets.Textures.WarpyCircleThing.Asset, null, Vector2.Zero, flamePos);
			int time = 20;
			p.Scale = Vector2.One;
			p.SetTypeInfo(time);
			p.ScaleVelocity = -p.Scale / time;
			p.FadeInNormalizedTime = 0.1f;
			p.FadeOutNormalizedTime = 0.1f;
			p.ColorTint = dustColor * 0.5f;
			p.Rotation = Main.rand.NextFloatDirection();
			p.RotationVelocity = Main.rand.NextFloat(-0.1f, 0.1f);
			Main.ParticleSystem_World_OverPlayers.Add(p);
		}

		float growth = NPC.localAI[0] / maxTime;
		for (int i = 0; i < Math.Max(1, n.width * n.height / (256 * (2f - growth))); i++)
		{
			EnemyGauntletParticles.Add(flamePos + Main.rand.NextVector2Square(-2,2), -Vector2.UnitY * growth + (Main.rand.NextVector2Circular(n.width, n.height) * growth * 0.15f), PortalType, growth * 2);
			//if (Main.rand.NextBool(6))
			//{
			//	Dust d = Dust.NewDustPerfect(flamePos, dust, -Vector2.UnitY * growth + (Main.rand.NextVector2Circular(n.width, n.height) * growth * 0.25f));
			//	d.noGravity = true;
			//	d.color = dustColor;
			//	d.scale *= Main.rand.NextFloat(1f, 2f);
			//}
		}

		NPC.localAI[0]++;
		if (NPC.localAI[0] > maxTime && Main.netMode != NetmodeID.MultiplayerClient)
		{
				NPC.StrikeInstantKill();
		}
	}
	public override void HitEffect(NPC.HitInfo hit)
	{
		NPC n = ContentSamples.NpcsByNetId[(int)NPC.ai[0]];
		Vector2 flamePos = NPC.Center + (Vector2.UnitY * n.height / -2);
		int dust = ModContent.DustType<SimpleColorableGlowyDust>();
		Color dustColor = DustColor();

		SoundEngine.PlaySound(SoundID.DD2_EtherianPortalSpawnEnemy, NPC.Center);

		for (int i = 0; i < 15; i++)
		{
			EnemyGauntletParticles.Add(flamePos, Main.rand.NextVector2Circular(12, 12), PortalType);
		}

		for (int i = 0; i < 5; i++)
		{
			EnemyGauntletParticles.Add(flamePos, Main.rand.NextVector2Circular(5, 5), PortalType);
		}
		for (int i = 0; i < 25; i++)
		{
			Dust d = Dust.NewDustPerfect(flamePos, dust, Main.rand.NextVector2Circular(n.width, n.height) * 0.5f);
			d.noGravity = true;
			d.color = dustColor;
			d.scale *= Main.rand.NextFloat(1f, 2f);
		}

		var p = VanillaParticles.RequestFadingParticle();
		AssetReferences.Assets.Textures.WarpyCircleThing.Asset.Wait();
		p.SetBasicInfo(AssetReferences.Assets.Textures.WarpyCircleThing.Asset, null, Vector2.Zero, flamePos);
		int time = 20;
		p.Scale = Vector2.Zero;
		p.SetTypeInfo(time);
		p.ScaleVelocity = Vector2.One / time * 2;
		p.FadeInNormalizedTime = 0.1f;
		p.FadeOutNormalizedTime = 0.5f;
		p.ColorTint = dustColor * 0.75f;
		p.Rotation = Main.rand.NextFloatDirection();
		p.RotationVelocity = Main.rand.NextFloat(-0.1f, 0.1f);
		Main.ParticleSystem_World_OverPlayers.Add(p);

		if (PortalType == EnemySpawnPortalType.Boss)
		{
			var p2 = VanillaParticles.RequestFadingParticle();
			p2.SetBasicInfo(AssetReferences.Assets.Textures.WarpyCircleThing.Asset, null, Vector2.Zero, flamePos);
			int time2 = 30;
			p2.Scale = Vector2.Zero;
			p2.SetTypeInfo(time2);
			p2.ScaleVelocity = Vector2.One / time2 * 4;
			p2.FadeInNormalizedTime = 0.1f;
			p2.FadeOutNormalizedTime = 0.5f;
			p2.ColorTint = Color.Gray * 0.5f;
			p2.Rotation = Main.rand.NextFloatDirection();
			p2.RotationVelocity = Main.rand.NextFloat(-0.1f, 0.1f);
			Main.ParticleSystem_World_OverPlayers.Add(p2);
		}
	}
}
