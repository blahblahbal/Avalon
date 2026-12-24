using Avalon.Core;
using Avalon.Data.Sets;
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

		bool MeteorAltColor = ProjectileSets.MeteorCrystalAlternateColor[(int)Projectile.ai[1]];
		int dustType = MeteorAltColor ? DustID.IceTorch : DustID.Torch;

		Point center = (Projectile.Center + Projectile.velocity).ToTileCoordinates();
		for (int x = center.X - 3; x < center.X + 3; x++)
		{
			for (int y = center.Y - 3; y < center.Y + 3; y++)
			{
				if (Main.tile[x, y].HasTile && !Main.tile[x, y].IsActuated && (Main.tileSolid[Main.tile[x, y].TileType] || Main.tileSolidTop[Main.tile[x, y].TileType]))
				{
					for (int i = 0; i < 5; i++)
					{
						Dust d = Main.dust[WorldGen.KillTile_MakeTileDust(x, y, Main.tile[x, y])];
						d.velocity.Y -= Main.rand.NextFloat(4);
						d.velocity.X *= 3;
					}
				}
			}
		}

		for (int i = 0; i < 3; i++)
		{
			var p = VanillaParticles.RequestFadingParticle();
			AssetReferences.Assets.Textures.WarpyCircleThing.Asset.Wait();
			p.SetBasicInfo(AssetReferences.Assets.Textures.WarpyCircleThing.Asset, null, p.Velocity * 0.1f, Projectile.Center);
			int time = 15 + i * 5;
			p.Scale = Vector2.Zero;
			p.SetTypeInfo(time);
			p.ScaleVelocity = Vector2.One.RotatedByRandom(0.2f) / time * (i * 0.5f + 1) * 1.5f;
			p.ScaleAcceleration = -p.ScaleVelocity / time;
			p.FadeInNormalizedTime = 0.1f;
			p.FadeOutNormalizedTime = 0.5f;
			if (MeteorAltColor)
				switch (i)
				{
					case 0:
						p.ColorTint = Color.DodgerBlue with { A = 64 };
						break;
					case 1:
						p.ColorTint = Color.MediumTurquoise with { A = 32 };
						break;
					case 2:
						p.ColorTint = Color.SlateGray with { A = 200 };
						break;
				}
			else
				switch (i)
				{
					case 0:
						p.ColorTint = Color.OrangeRed with { A = 64 };
						break;
					case 1:
						p.ColorTint = Color.IndianRed with { A = 32 };
						break;
					case 2:
						p.ColorTint = Color.SlateGray with { A = 200 };
						break;
				}
			p.Rotation = Main.rand.NextFloatDirection();
			p.RotationVelocity = Main.rand.NextFloat(-0.1f, 0.1f);
			p.RotationAcceleration = -p.RotationVelocity / time;
			Main.ParticleSystem_World_OverPlayers.Add(p);
		}

		var tex = !MeteorAltColor ? AssetReferences.Assets.Textures.FlameExplosion.Asset : AssetReferences.Assets.Textures.FrostflameExplosion.Asset;
		tex.Wait();
		var p2 = AnimatedParticle.Request();
		p2.SetBasicInfo(tex, 7, Vector2.Zero, Projectile.Center);
		p2.SetTypeInfo(Main.rand.Next(10, 20));
		p2.ColorTint = Color.White;
		p2.Scale = Vector2.One * 1.25f;
		p2.Rotation = Main.rand.NextFloatDirection();
		p2.RotationVelocity = Main.rand.NextFloat(-0.05f, 0.05f);
		p2.ScaleVelocity = Vector2.One * Main.rand.NextFloat(-0.01f, 0.01f);
		Main.ParticleSystem_World_OverPlayers.Add(p2);

		SoundEngine.PlaySound(new SoundStyle("Terraria/Sounds/Custom/meteor_shower_", [1, 2, 3]) with { MaxInstances = 3, volume = 0.8f, pitch = 0.5f }, Projectile.Center);
		SoundEngine.PlaySound(SoundID.Item14, Projectile.position);
		for (int i = 0; i < 15; i++)
		{
			Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, dustType);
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