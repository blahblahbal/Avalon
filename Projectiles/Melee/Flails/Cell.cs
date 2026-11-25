using Avalon.Common.Templates;
using Avalon.Dusts;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Projectiles.Melee.Flails;

public class Cell : FlailTemplate
{
	public override void FlailStats(ref int launchTimeLimit, ref float launchSpeed, ref float maxLaunchLength, ref float retractAcceleration, ref float maxRetractSpeed, ref float forcedRetractAcceleration, ref float maxForcedRetractSpeed, ref int ricochetTimeLimit, ref float spinVisualDistance)
	{
		launchTimeLimit = 16;
		launchSpeed = 14;
		maxLaunchLength = 700;
		retractAcceleration = 3;
		maxRetractSpeed = 13;
		forcedRetractAcceleration = 6;
		maxForcedRetractSpeed = 16;
	}

	public override void SetStaticDefaults()
	{
		ProjectileID.Sets.TrailCacheLength[Projectile.type] = 8;
		ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
		base.SetStaticDefaults();
	}
	public override void SetDefaults()
	{
		base.SetDefaults();
		Projectile.width = 20;
		Projectile.height = 20;
	}
	public override void AI()
	{
		if (CurrentAIState == AIState.Spinning)
			EmitDust(ModContent.DustType<ContagionWeapons>(), scale: 1.5f, alpha: 128, consequent: 2, posMod: Main.rand.NextVector2CircularEdge(8,8));
		else
			EmitDust(ModContent.DustType<ContagionWeapons>(), scale: 1.5f, alpha: 128, velMaxRadians: 0.3f, velMult: 0.3f, consequent: 2, posMod: Main.rand.NextVector2CircularEdge(8, 8));
	}
}

