using Avalon.Common;
using Avalon.Common.ModTypes;
using Avalon.Common.Templates;
using Avalon.Dusts;
using Avalon.Items.Weapons.Melee.Maces;
using Avalon.Particles;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Avalon.Projectiles.Melee.Maces;

public class CraniumCrusherProj : MaceTemplate
{
	public override LocalizedText DisplayName => ModContent.GetInstance<CraniumCrusher>().DisplayName;
	public override float MaxRotation => MathF.PI + MathHelper.PiOver2;
	public override float? StartRotationLimit => MathHelper.PiOver2;
	public override float SwingRadius => 83f;
	public override Vector2 VisualOffset => new(3, -3);
	public override float ScaleMult => CraniumCrusher.ScaleMult;
	public override Func<float, float> EasingFunc => rot => Easings.PowOut(rot, 2.5f);
	public override int TrailLength => 6;
	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
	{
		Player Owner = Projectile.Owner();
		if (hit.Crit)
		{
			target.AddBuff(BuffID.BrokenArmor, TimeUtils.SecondsToTicks(12));
			hit.Knockback *= 3f;
			SyncableParticleSpawner.Spawn<CraniumParticle>(target.Hitbox.ClosestPointInRect(target.Hitbox.Center.ToVector2()), ((Projectile.rotation + MathHelper.PiOver4) * Owner.direction * SwingDirection * Owner.gravDir).ToRotationVector2(),1);
		}
		else
			SyncableParticleSpawner.Spawn<CraniumParticle>(target.Hitbox.ClosestPointInRect(target.Hitbox.Center.ToVector2()), ((Projectile.rotation + MathHelper.PiOver4) * Owner.direction * SwingDirection * Owner.gravDir).ToRotationVector2(), 0);
	}

	public class CraniumParticle : SyncableParticleSpawner
	{
		public override void Spawn(ParticleOrchestraSettings settings)
		{
			bool crit = settings.UniqueInfoPiece == 1;
			Player player = Main.player[settings.IndexOfPlayerWhoInvokedThis];
			if (crit)
			{
				SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Pitch = -0.3f }, player.Center);
				for (int i = 0; i < 10; i++)
				{
					var s = VanillaParticles.RequestPrettySparkleParticle();
					s.Velocity = settings.MovementVector.RotatedBy(Main.rand.NextFloat(-1.5f, 1.5f)) * Main.rand.NextFloat(4, 7);
					s.Rotation = s.Velocity.ToRotation();
					s.Scale = new Vector2(4f, 0.7f);
					s.DrawVerticalAxis = false;
					s.FadeInEnd = Main.rand.Next(5, 8);
					s.FadeOutStart = s.FadeInEnd;
					s.FadeOutEnd = Main.rand.Next(15, 20);
					s.AdditiveAmount = 1f;
					s.ColorTint = new Color(0.3f, 0.5f, 0.85f);
					s.LocalPosition = settings.PositionInWorld + s.Velocity * 3;
					Main.ParticleSystem_World_OverPlayers.Add(s);
					Dust d = Dust.NewDustPerfect(settings.PositionInWorld, ModContent.DustType<SimpleColorableGlowyDust>(), Main.rand.NextVector2Circular(16, 16));
					d.noGravity = true;
					d.color = s.ColorTint;
					d.color.A = 0;
				}
			}
			else
			{
				for (int i = 0; i < 5; i++)
				{
					var s = VanillaParticles.RequestPrettySparkleParticle();
					s.Velocity = settings.MovementVector.RotatedBy(Main.rand.NextFloat(-0.5f, 0.5f)) * Main.rand.NextFloat(1, 7);
					s.Rotation = s.Velocity.ToRotation();
					s.Scale = new Vector2(3f, 0.3f);
					s.DrawVerticalAxis = false;
					s.FadeInEnd = Main.rand.Next(3, 5);
					s.FadeOutStart = s.FadeInEnd;
					s.FadeOutEnd = Main.rand.Next(10, 15);
					s.AdditiveAmount = 0.75f;
					s.ColorTint = new Color(0.3f, 0.5f, 0.85f);
					s.LocalPosition = settings.PositionInWorld;
					Main.ParticleSystem_World_OverPlayers.Add(s);
					Dust d = Dust.NewDustPerfect(settings.PositionInWorld, ModContent.DustType<SimpleColorableGlowyDust>(), Main.rand.NextVector2Circular(3, 3));
					d.noGravity = true;
					d.color = s.ColorTint;
					d.color.A = 0;
				}
			}
		}
	}
}
