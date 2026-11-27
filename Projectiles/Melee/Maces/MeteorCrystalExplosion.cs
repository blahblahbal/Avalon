using Avalon.Core;
using Avalon.Items.Accessories.PreHardmode;
using Avalon.Particles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Projectiles.Melee.Flails;

public class MeteorCrystalExplosion : ModProjectile
{
	public override string Texture => ModContent.GetInstance<MeteorCrystal>().Texture;
	public override void SetDefaults()
	{
		Projectile.Size = new Vector2(128);
		Projectile.aiStyle = -1;
		Projectile.hide = true;
		Projectile.penetrate = -1;
		Projectile.DamageType = DamageClass.Melee;
		Projectile.friendly = true;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = -1;
		Projectile.tileCollide = false;
		Projectile.timeLeft = 5;
	}
	public override void AI()
	{
		if (Projectile.ai[0] != 0)
			return;
		Projectile.ai[0]++;
		var tex = AssetReferences.Assets.Textures.FlameExplosion.Asset;
		tex.Wait();
		var p = AnimatedParticle.Request();
		p.SetBasicInfo(tex, 7, Vector2.Zero, Projectile.Center);
		p.SetTypeInfo(Main.rand.Next(10, 20));
		p.ColorTint = Color.White with { A = 128 };
		p.Scale = Vector2.One * 1.25f;
		p.Rotation = Main.rand.NextFloatDirection();
		p.RotationVelocity = Main.rand.NextFloat(-0.05f, 0.05f);
		p.ScaleVelocity = Vector2.One * Main.rand.NextFloat(-0.01f, 0.01f);
		Main.ParticleSystem_World_OverPlayers.Add(p);

		SoundEngine.PlaySound(Sounds.Item.HellrazerShot.Asset with { MaxInstances = 3 }, Projectile.position);
		for (int i = 0; i < 15; i++)
		{
			Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch);
			d.velocity *= 5;
			d.customData = 1;
			d.scale += Main.rand.NextFloat(1.5f);
		}
	}
	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
	{
		modifiers.HitDirectionOverride = target.Center.X <= Projectile.Owner().Center.X ? -1 : 1;
	}
}