using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Avalon.Common.Templates;

public abstract class FlailTemplate : ModProjectile
{
	public enum HeadRotationStyle : byte
	{
		None = 0,
		Circular = 1,
		Asymmetric = 2,
		AlwaysFacePlayer = 3
	}
	public virtual HeadRotationStyle CurrentRotationStyle => HeadRotationStyle.Circular;
	public enum AIState
	{
		Spinning,
		LaunchingForward,
		Retracting,
		UnusedState,
		ForcedRetracting,
		Ricochet,
		Dropping
	}

	// These properties wrap the usual ai and localAI arrays for cleaner and easier to understand code.
	public AIState CurrentAIState
	{
		get => (AIState)Projectile.ai[0];
		set => Projectile.ai[0] = (float)value;
	}
	public ref float StateTimer => ref Projectile.ai[1];
	public ref float CollisionCounter => ref Projectile.localAI[0];
	public ref float SpinningStateTimer => ref Projectile.localAI[1];
	public virtual bool HasChainTexture => true;
	private static Dictionary<int, Asset<Texture2D>> ChainTextures = [];
	public virtual int ChainFrames => 1;
	public float RotationOverride = 0;
	public override void SetStaticDefaults()
	{
		if (!Main.dedServ && HasChainTexture)
		{
			ChainTextures.Add(Type, ModContent.Request<Texture2D>(Texture + "_Chain"));
		}
	}
	public override bool PreDrawExtras()
	{
		return false;
	}
	public override void SetDefaults()
	{
		Projectile.netImportant = true; // This ensures that the projectile is synced when other players join the world.
		Projectile.width = 28; // The width of your projectile
		Projectile.height = 28; // The height of your projectile
		Projectile.friendly = true; // Deals damage to enemies
		Projectile.penetrate = -1; // Infinite pierce
		Projectile.DamageType = DamageClass.Melee; // Deals melee damage
		Projectile.usesLocalNPCImmunity = true; // Used for hit cooldown changes in the ai hook
		Projectile.localNPCHitCooldown = 10; // This facilitates custom hit cooldown logic
		Projectile.aiStyle = ProjAIStyleID.Flail;
		RotationOverride = 0;
		// Vanilla flails all use aiStyle 15, but the code isn't customizable so an adaption of that aiStyle is used in the AI method
	}
	public override void PostAI()
	{
		if (CurrentRotationStyle == HeadRotationStyle.None)
			return;
		Vector2 mountedCenter = Main.player[Projectile.owner].MountedCenter;
		switch (CurrentRotationStyle)
		{
			case HeadRotationStyle.Circular:
				bool freeRotation = CurrentAIState == AIState.Ricochet || CurrentAIState == AIState.Dropping;
				if (freeRotation)
				{
					if (Projectile.velocity.Length() > 1f)
					{
						RotationOverride = Projectile.velocity.ToRotation() + Projectile.velocity.X * 0.1f; // skid
					}
					else
					{
						RotationOverride += Projectile.velocity.X * 0.1f; // roll
					}
				}
				else
				{
					RotationOverride = Projectile.SafeDirectionTo(mountedCenter).ToRotation() + MathHelper.PiOver2;
				}
				break;

			case HeadRotationStyle.Asymmetric:
				if (Projectile.velocity.Length() > 1f)
				{
					RotationOverride = Projectile.velocity.ToRotation() + Projectile.velocity.X * 0.1f; // skid
				}
				else
				{
					RotationOverride += Projectile.velocity.X * 0.1f; // roll
				}
				break;

			case HeadRotationStyle.AlwaysFacePlayer:
				RotationOverride = Projectile.SafeDirectionTo(mountedCenter).ToRotation() + MathHelper.PiOver2;
				break;
		}
		Projectile.rotation = RotationOverride;
	}
	public void EmitDust(int dustType = -1, Vector2? posMod = null, Vector2? velMod = null, float velMaxRadians = 1f, float velMult = 0.2f, int antecedent = 1, int consequent = 1, float fadeIn = 1f, bool noGravity = true, float scale = 1f, byte alpha = 0)
	{
		if (dustType == -1 || !Main.rand.NextBool(antecedent, consequent)) return;

		Player player = Main.player[Projectile.owner];

		Dust dust = Dust.NewDustPerfect((Vector2)(Projectile.Center + (posMod.HasValue ? posMod : Main.rand.NextVector2Circular(6, 6))), dustType, ((Vector2)(Projectile.velocity + (velMod.HasValue ? velMod : Vector2.Zero))).RotatedByRandom(velMaxRadians) * velMult, alpha);
		dust.fadeIn = fadeIn;
		dust.noGravity = noGravity;
		dust.scale = scale;
		if (CurrentAIState == AIState.Spinning)
		{
			dust.velocity = ((Vector2)(new Vector2(0, -2 * player.direction) + (velMod.HasValue ? velMod : Vector2.Zero))).RotatedBy(Projectile.Center.DirectionTo(player.Center).ToRotation());
		}
	}

	public virtual int DecideChainFrame(int iteration)
	{
		return iteration % ChainFrames;
	}

	// PreDraw is used to draw a chain and trail before the projectile is drawn normally.
	public override bool PreDraw(ref Color lightColor)
	{
		Vector2 playerArmPosition = Main.GetPlayerArmPosition(Projectile);

		// This fixes a vanilla GetPlayerArmPosition bug causing the chain to draw incorrectly when stepping up slopes. The flail itself still draws incorrectly due to another similar bug. This should be removed once the vanilla bug is fixed.
		playerArmPosition.Y -= Main.player[Projectile.owner].gfxOffY;

		if (ChainTextures.TryGetValue(Type, out Asset<Texture2D> chainTexture))
		{
			Rectangle chainSourceRectangle = chainTexture.Frame(1,ChainFrames,0,0,0,ChainFrames == 1? 0 : -2);
			// Drippler Crippler customizes sourceRectangle to cycle through sprite frames: sourceRectangle = asset.Frame(1, 6);
			float chainHeightAdjustment = 0f; // Use this to adjust the chain overlap. 

			Vector2 chainOrigin = chainSourceRectangle.Size() / 2;
			//Vector2 chainOrigin = chainSourceRectangle.HasValue ? (chainSourceRectangle.Value.Size() / 2f) : (Main.Assets.Request<Texture2D>("Images/Chain_"));
			Vector2 chainDrawPosition = Projectile.Center;
			Vector2 vectorFromProjectileToPlayerArms = playerArmPosition.MoveTowards(chainDrawPosition, 4f) - chainDrawPosition;
			Vector2 unitVectorFromProjectileToPlayerArms = vectorFromProjectileToPlayerArms.SafeNormalize(Vector2.Zero);
			float chainSegmentLength = chainSourceRectangle.Height;
			if (chainSegmentLength == 0)
			{
				chainSegmentLength = 10; // When the chain texture is being loaded, the height is 0 which would cause infinite loops.
			}
			float chainRotation = unitVectorFromProjectileToPlayerArms.ToRotation() + MathHelper.PiOver2;
			int chainCount = 0;
			float chainLengthRemainingToDraw = vectorFromProjectileToPlayerArms.Length() + chainSegmentLength / 2f;

			// This while loop draws the chain texture from the projectile to the player, looping to draw the chain texture along the path
			while (chainLengthRemainingToDraw > 0f)
			{
				// This code gets the lighting at the current tile coordinates
				Color chainDrawColor = Lighting.GetColor((int)chainDrawPosition.X / 16, (int)(chainDrawPosition.Y / 16f));

				chainSourceRectangle = chainTexture.Frame(1,ChainFrames,0,DecideChainFrame(chainCount));
				// Here, we draw the chain texture at the coordinates
				Main.spriteBatch.Draw(chainTexture.Value, chainDrawPosition - Main.screenPosition, chainSourceRectangle, chainDrawColor, chainRotation, chainOrigin, 1f, SpriteEffects.None, 0f);

				// chainDrawPosition is advanced along the vector back to the player by the chainSegmentLength
				chainDrawPosition += unitVectorFromProjectileToPlayerArms * chainSegmentLength;
				chainCount++;
				chainLengthRemainingToDraw -= chainSegmentLength;
			}
		}

		Texture2D projectileTexture = TextureAssets.Projectile[Projectile.type].Value;
		Vector2 drawOrigin = projectileTexture.Size() * 0.5f;
		SpriteEffects spriteEffects = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
		Vector2 drawPos;

		// Add a motion trail when moving forward, like most flails do (don't add trail if already hit a tile)
		if (CurrentAIState == AIState.LaunchingForward)
		{
			for (int k = 0; k < Projectile.oldPos.Length && k < StateTimer; k++)
			{
				float trailRemap = ((float)(Projectile.oldPos.Length - k) / (float)Projectile.oldPos.Length);
				Color color = Projectile.GetAlpha(lightColor);
				color.A = 127;
				color *= 0.5f;
				color *= trailRemap;
				drawPos = Projectile.oldPos[k] + Projectile.Size * 0.5f - Main.screenPosition;
				float scale = Projectile.scale * 1.15f * MathHelper.Lerp(0.5f, 1f, trailRemap);
				DrawTrail(projectileTexture, drawPos, drawOrigin, color, scale, k, spriteEffects);
			}
		}
		drawPos = Projectile.Center - Main.screenPosition;
		DrawHead(projectileTexture, drawPos, drawOrigin, lightColor, spriteEffects);
		return false;
	}
	public virtual void DrawTrail(Texture2D projectileTexture, Vector2 drawPos, Vector2 drawOrigin, Color color, float scale, int loopIteration, SpriteEffects spriteEffects)
	{
		Main.spriteBatch.Draw(projectileTexture, drawPos, null, color, Projectile.rotation, drawOrigin, scale, spriteEffects, 0f);
	}
	public virtual void DrawHead(Texture2D projectileTexture, Vector2 drawPos, Vector2 drawOrigin, Color color, SpriteEffects spriteEffects)
	{
		Main.spriteBatch.Draw(projectileTexture, drawPos, null, color, Projectile.rotation, drawOrigin, Projectile.scale, spriteEffects, 0f);
	}
}
