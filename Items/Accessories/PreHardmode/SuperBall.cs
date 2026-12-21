using Avalon.Common.Extensions;
using Avalon.Common.FlailAccessoryEffects;
using Avalon.Common.Templates;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Items.Accessories.PreHardmode;

public class SuperBall : ModItem
{
	public override void SetDefaults()
	{
		Item.DefaultToAccessory();
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(0, 2);
	}
	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.AvalonPlayer.FlailRichochetTime *= 5;
		player.GetModPlayer<FlailAccessoryEffectsPlayer>().SuperBall = true;
	}
	public override void AddRecipes()
	{
		CreateRecipe().AddTile(TileID.Solidifier).AddIngredient(ItemID.PinkGel, 25).AddIngredient(ItemID.Gel, 50).AddIngredient(ItemID.Bone,15).AddIngredient(ItemID.FallenStar,5).Register();
	}
}
/*
public class SuperBallPlayer : ModPlayer
{
	public bool Active = false;
	public override void ResetEffects()
	{
		Active = false;
	}
}
public class SuperBallProjectile : GlobalProjectile
{
	public override bool InstancePerEntity => true;
	public override bool AppliesToEntity(Projectile entity, bool lateInstantiation)
	{
		return entity.aiStyle == ProjAIStyleID.Flail;
	}
	public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
	{
		if (projectile.ai[0] == (float)FlailTemplate.AIState.Ricochet)
			modifiers.SourceDamage *= 2f;
	}
	public override void AI(Projectile projectile)
	{
		if (projectile.Owner().GetModPlayer<SuperBallPlayer>().Active)
		{
			projectile.GetFlailStats(out _, out _, out float launchLength, out _, out _, out _, out _, out int richoTime, out _);
			if (projectile.ai[0] == (float)FlailTemplate.AIState.Ricochet)
			{
				projectile.velocity.X /= 0.95f;
			}
			if (projectile.Center.Distance(projectile.Owner().Center) > launchLength || projectile.Owner().controlUseItem)
			{
				projectile.ai[1] = richoTime + 1;
				projectile.netUpdate = true;
			}
		}
	}
	public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity)
	{
		if (projectile.Owner().GetModPlayer<SuperBallPlayer>().Active)
		{
			if (projectile.ai[0] == (float)FlailTemplate.AIState.Ricochet)
			{
				int impactIntensity = 0;
				Vector2 velocity = projectile.velocity;

				//NPC n = projectile.FindTargetWithinRange(900, true);
				//if (n != null)
				//{
				//	projectile.velocity = projectile.Center.DirectionTo(n.Center) * oldVelocity.Length();
				//	if (Math.Abs(oldVelocity.Y) > 4 || Math.Abs(oldVelocity.X) > 4)
				//		impactIntensity = 1;
				//	projectile.localAI[0]++;
				//}
				//else
				//{
				if (projectile.velocity.X != oldVelocity.X)
				{
					projectile.localAI[0]++;
					if (Math.Abs(oldVelocity.X) > 4)
						impactIntensity = 1;
					projectile.velocity.X = -oldVelocity.X;
					if (Math.Abs(oldVelocity.X) < 1)
						projectile.velocity.X = Math.Sign(projectile.velocity.X);
				}
				if (projectile.velocity.Y != oldVelocity.Y)
				{
					projectile.localAI[0]++;
					if (Math.Abs(oldVelocity.Y) > 4)
						impactIntensity = 1;
					projectile.velocity.Y = -oldVelocity.Y;
					if (Math.Abs(oldVelocity.Y) < 1)
						projectile.velocity.Y = Math.Sign(projectile.velocity.Y);
				}
				//}
				if (impactIntensity > 0)
				{
					projectile.netUpdate = true;
					for (int i = 0; i < impactIntensity; i++)
					{
						Collision.HitTiles(projectile.position, velocity, projectile.width, projectile.height);
					}

					SoundEngine.PlaySound(SoundID.Dig, projectile.position);
				}

				return false;
			}
		}
		return base.OnTileCollide(projectile, oldVelocity);
	}
}
*/