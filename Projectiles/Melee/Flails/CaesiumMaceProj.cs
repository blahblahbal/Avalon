using Avalon.Common;
using Avalon.Common.Templates;
using Avalon.Items.Weapons.Melee.Flails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Avalon.Projectiles.Melee.Flails;

public class CaesiumMaceProj : FlailTemplate
{
	public override LocalizedText DisplayName => ModContent.GetInstance<CaesiumMace>().DisplayName;
	public override int ChainFrames => 2;
	public override void FlailStats(ref int launchTimeLimit, ref float launchSpeed, ref float maxLaunchLength, ref float retractAcceleration, ref float maxRetractSpeed, ref float forcedRetractAcceleration, ref float maxForcedRetractSpeed, ref int ricochetTimeLimit, ref float spinVisualDistance)
	{
		launchTimeLimit = 20;
		launchSpeed = 24;
		maxLaunchLength = 1200;
		retractAcceleration = 5;
		maxRetractSpeed = 16;
		forcedRetractAcceleration = 6;
		maxForcedRetractSpeed = 48;
	}
	public override void SetStaticDefaults()
	{
		ProjectileID.Sets.TrailCacheLength[Projectile.type] = 6;
		ProjectileID.Sets.TrailingMode[Projectile.type] = 2;
		base.SetStaticDefaults();
	}

	public override void SetDefaults()
	{
		base.SetDefaults();
		Projectile.width = 28;
		Projectile.height = 28;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
	{
		SoundEngine.PlaySound(SoundID.Item14, target.position);
		Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center.X, target.Center.Y, 0, 0, ModContent.ProjectileType<CaesiumExplosion>(), Projectile.damage, 5f, Projectile.owner);
		target.AddBuff(BuffID.OnFire3, TimeUtils.SecondsToTicks(5));
		base.OnHitNPC(target, hit, damageDone);
	}

	public override void OnHitPlayer(Player target, Player.HurtInfo info)
	{
		SoundEngine.PlaySound(SoundID.Item14, target.position);
		Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center.X, target.Center.Y, 0, 0, ModContent.ProjectileType<CaesiumExplosion>(), Projectile.damage, 5f, Projectile.owner);
		target.AddBuff(BuffID.OnFire3, TimeUtils.SecondsToTicks(5));
		base.OnHitPlayer(target, info);
	}
}
