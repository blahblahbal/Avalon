using Avalon.Common;
using Avalon.Common.Templates;
using Avalon.Items.Weapons.Melee.Flails;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Avalon.Projectiles.Melee.Flails;

public class SporalashProj : FlailTemplate
{
	public override LocalizedText DisplayName => ModContent.GetInstance<Sporalash>().DisplayName;
	public override void FlailStats(ref int launchTimeLimit, ref float launchSpeed, ref float maxLaunchLength, ref float retractAcceleration, ref float maxRetractSpeed, ref float forcedRetractAcceleration, ref float maxForcedRetractSpeed, ref int ricochetTimeLimit, ref float spinVisualDistance)
	{
		launchTimeLimit = 16;
		launchSpeed = 18;
		maxLaunchLength = 600;
		retractAcceleration = 5;
		maxRetractSpeed = 16;
		forcedRetractAcceleration = 6;
		maxForcedRetractSpeed = 16;
	}
	public override int ChainFrames => 16;
	public override void SetStaticDefaults()
	{
		ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
		ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
		base.SetStaticDefaults();
	}
	public override void SetDefaults()
	{
		base.SetDefaults();
		Projectile.width = 24;
		Projectile.height = 24;
		seed = Utils.RandomNextSeed((ulong)Main.timeForVisualEffects);
	}
	ulong seed = 0;
	public override int DecideChainFrame(int iteration)
	{
		ulong refseed = Utils.RandomNextSeed(seed + (ushort)iteration);
		return Utils.RandomInt(ref refseed,ChainFrames);
	}
	public override void AI()
	{
		if (CurrentAIState == AIState.Spinning)
			EmitDust(DustID.JunglePlants, fadeIn: Main.rand.NextFloat(0.7f, 1.2f), antecedent: 2, consequent: 3);
		else
			EmitDust(DustID.JunglePlants, CurrentAIState == AIState.Spinning ? null : Main.rand.NextVector2CircularEdge(12, 12) + Main.rand.NextVector2Circular(6, 6), fadeIn: Main.rand.NextFloat(0.9f, 1.3f), antecedent: 2, consequent: 14, velMult: 0.5f);
	}
	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
	{
		if (Main.rand.NextBool(3))
		{
			target.AddBuff(BuffID.Poisoned, TimeUtils.SecondsToTicks(3));
		}
		base.ModifyHitNPC(target, ref modifiers);
	}

	public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
	{
		if (Main.rand.NextBool(3))
		{
			target.AddBuff(BuffID.Poisoned, TimeUtils.SecondsToTicks(3));
		}
		base.ModifyHitPlayer(target, ref modifiers);
	}
}

