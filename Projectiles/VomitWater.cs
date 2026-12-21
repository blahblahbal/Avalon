using Avalon.ModSupport.AltLib;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Projectiles;

public class VomitWater : ModProjectile
{
	public override void SetDefaults()
	{
		Projectile.CloneDefaults(ProjectileID.UnholyWater);
	}
	public override void OnKill(int timeLeft)
	{
		AltLibrary.Core.ALConvert.Convert<ContagionAltBiome>((int)Projectile.Center.X / 16, (int)Projectile.Center.Y / 16);

		SoundEngine.PlaySound(SoundID.Shatter, Projectile.position);
		for (int i = 0; i < 5; i++)
		{
			Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Glass);
		}
		for (int i = 0; i < 30; i++)
		{
			Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, ModContent.DustType<Dusts.VomitWaterDust>(), 0f, -2f, 0, default, 1.1f);
			dust.alpha = 100;
			dust.velocity.X *= 1.5f;
			dust.velocity *= 3f;
		}
	}
}
