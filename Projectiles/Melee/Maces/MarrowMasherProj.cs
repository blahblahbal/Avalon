using Avalon.Common;
using Avalon.Common.Interfaces;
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
using Terraria.Graphics.Renderers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using static Avalon.Projectiles.Melee.Maces.CraniumCrusherProj;

namespace Avalon.Projectiles.Melee.Maces;

public class MarrowMasherProj : MaceTemplate
{
	public override LocalizedText DisplayName => ModContent.GetInstance<MarrowMasher>().DisplayName;
	public override float MaxRotation => MathF.PI + MathHelper.PiOver4;
	public override float? StartRotationLimit => MathHelper.PiOver2;
	public override float SwingRadius => 58f;
	public override float ScaleMult => MarrowMasher.ScaleMult;
	public override float EndScaleTime => 0.167f;
	public override Func<float, float> EasingFunc => rot => Easings.PowOut(rot, 2f);
	public override int TrailLength => 4;
	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
	{
		if (hit.Crit)
		{
			hit.Knockback *= 1.5f;
			SyncableParticleSpawner.Spawn<MarrowMasherParticle>(target.Hitbox.ClosestPointInRect(target.Hitbox.Center.ToVector2()), ((Projectile.rotation + MathHelper.PiOver4) * Owner.direction * SwingDirection * Owner.gravDir).ToRotationVector2(), 1);
		}
		else
			SyncableParticleSpawner.Spawn<MarrowMasherParticle>(target.Hitbox.ClosestPointInRect(target.Hitbox.Center.ToVector2()), ((Projectile.rotation + MathHelper.PiOver4) * Owner.direction * SwingDirection * Owner.gravDir).ToRotationVector2(), 0);
	}
	public class MarrowMasherParticle : SyncableParticleSpawner
	{
		public override void Spawn(ParticleOrchestraSettings settings)
		{
			bool crit = settings.UniqueInfoPiece == 1;
			Player player = Main.player[settings.IndexOfPlayerWhoInvokedThis];

			if (crit)
			{
				SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundMiss, player.Center);
				for (int i = 0; i < 5; i++)
				{
					var s = VanillaParticles.RequestPrettySparkleParticle();
					s.Velocity = settings.MovementVector.RotatedBy(Main.rand.NextFloat(-2f, 2f)) * Main.rand.NextFloat(3, 6);
					s.Rotation = s.Velocity.ToRotation();
					s.Scale = new Vector2(4f, 0.7f);
					s.DrawVerticalAxis = false;
					s.FadeInEnd = Main.rand.Next(5, 8);
					s.FadeOutStart = s.FadeInEnd;
					s.FadeOutEnd = Main.rand.Next(15, 20);
					s.AdditiveAmount = 1f;
					s.ColorTint = new Color(0.85f, 0.5f, 0.5f);
					s.LocalPosition = settings.PositionInWorld + s.Velocity;
					Main.ParticleSystem_World_OverPlayers.Add(s);
					Dust d = Dust.NewDustPerfect(settings.PositionInWorld, ModContent.DustType<SimpleColorableGlowyDust>(), Main.rand.NextVector2Circular(3, 3));
					d.noGravity = true;
					d.color = s.ColorTint;
					d.color.A = 0;
				}
			}
			else
			{
				for (int i = 0; i < 3; i++)
				{
					var s = VanillaParticles.RequestPrettySparkleParticle();
					s.Velocity = settings.MovementVector.RotatedBy(Main.rand.NextFloat(-1.5f, 1.5f)) * Main.rand.NextFloat(3, 5);
					s.Rotation = s.Velocity.ToRotation();
					s.Scale = new Vector2(3f, 0.3f);
					s.DrawVerticalAxis = false;
					s.FadeInEnd = Main.rand.Next(3, 5);
					s.FadeOutStart = s.FadeInEnd;
					s.FadeOutEnd = Main.rand.Next(10, 15);
					s.AdditiveAmount = 0.25f;
					s.ColorTint = new Color(0.85f, 0.5f, 0.5f);
					s.LocalPosition = settings.PositionInWorld;
					Main.ParticleSystem_World_OverPlayers.Add(s);
				}
			}
		}
	}
}
