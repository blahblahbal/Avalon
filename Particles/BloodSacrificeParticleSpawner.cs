using Avalon.Common.ModTypes;
using Avalon.Core;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Particles;

public class BloodSacrificeParticleSpawner : SyncableParticleSpawner
{
	public override void Spawn(ParticleOrchestraSettings settings)
	{
		Player player = Main.player[settings.IndexOfPlayerWhoInvokedThis];
		SoundEngine.PlaySound(Sounds.Item.BloodSacrifice.Asset with { pitchVariance = 0.2f}, player.Center);
		if(settings.UniqueInfoPiece > 0)
			CombatText.NewText(player.Hitbox, CombatText.DamagedFriendly, settings.UniqueInfoPiece, dramatic: false, dot: false);

		player.eyeHelper.BlinkBecausePlayerGotHurt();
		float rotation = (MathHelper.PiOver4 + Main.rand.NextFloat(-0.3f, 0.3f)) * player.direction * player.gravDir;
		for (int i = 0; i < 4; i++)
		{
			var p = VanillaParticles.RequestFadingParticle();
			p.SetBasicInfo(AssetReferences.Assets.Textures.TinySparkle.Asset, null, Vector2.Zero, settings.PositionInWorld);
			p.SetTypeInfo(10);
			p.Scale = new Vector2(2,1);
			p.ScaleVelocity = new Vector2(p.Scale.X, 0) / -p._timeTolive;
			p.ColorTint = Color.Red;
			p.FadeInNormalizedTime = 0.1f;
			p.FadeOutNormalizedTime = 0.8f;
			p.Rotation = rotation;
			if (i % 2 == 0)
				p.Rotation += MathHelper.PiOver2;
			p.Velocity = (p.Rotation - MathHelper.PiOver2).ToRotationVector2() * 3;
			p.LocalPosition -= p.Velocity * p._timeTolive / 2;
			if (i >= 2 )
			{
				p.ColorTint = Color.Black;
				p.Scale *= Main.rand.NextFloat(0.7f,0.9f);
			}
			else
			{
				for(int x = 0; x < 5; x++)
				{
					Dust d = Dust.NewDustPerfect(p.LocalPosition, DustID.Blood);
					d.noGravity = false;
					d.velocity = p.Velocity.RotatedByRandom(0.5f) * Main.rand.NextFloat(1.5f);
				}
			}
			Main.ParticleSystem_World_OverPlayers.Add(p);
		}
		var p2 = VanillaParticles.RequestFadingParticle();
		var tex = AssetReferences.Assets.Textures.WarpyCircleThing.Asset;
		tex.Wait();
		p2.SetBasicInfo(tex, null, Vector2.Zero, settings.PositionInWorld);
		p2.SetTypeInfo(15);
		p2.Scale = Vector2.One;
		p2.ScaleVelocity = -p2.Scale / p2._timeTolive / 2;
		p2.FadeInNormalizedTime = 0.1f;
		p2.FadeOutNormalizedTime = 0.1f;
		p2.ColorTint = Color.Red * 0.2f;
		p2.Rotation = Main.rand.NextFloat(MathHelper.TwoPi);
		p2.RotationVelocity = Main.rand.NextFloat(-0.1f, 0.1f);
		Main.ParticleSystem_World_OverPlayers.Add(p2);

		// replace this with the method player has for playing the hurt sound in 1.4.5
		if (player.stoned)
		{
			SoundEngine.PlaySound(0, (int)player.position.X, (int)player.position.Y);
		}
		else if ((player.wereWolf || player.forceWerewolf) && !player.hideWolf)
		{
			SoundEngine.PlaySound(3, (int)player.position.X, (int)player.position.Y, 6);
		}
		else if (player.frostArmor)
		{
			SoundEngine.PlaySound(in SoundID.Item27, player.position);
		}
		else if (player.boneArmor)
		{
			SoundEngine.PlaySound(3, (int)player.position.X, (int)player.position.Y, 2);
		}
		else if (Main.dontStarveWorld)
		{
			SoundStyle style = (player.Male ? SoundID.DSTMaleHurt : SoundID.DSTFemaleHurt);
			SoundEngine.PlaySound(in style, player.position);
		}
		else
		{
			SoundEngine.PlaySound(player.Male ? 1 : 20, player.position);
		}
	}
}
