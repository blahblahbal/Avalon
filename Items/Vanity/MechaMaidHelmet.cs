using Avalon.Buffs.AdvancedBuffs;
using Avalon.Common;
using Avalon.Common.Extensions;
using Avalon.Core;
using Avalon.Data.Sets;
using Avalon.PlayerDrawLayers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Items.Vanity;

[AutoloadEquip(EquipType.Head)]

public class MechaMaidHelmet(int defaultHeadFrame = 0, int itemFrame = 0) : ModItem
{
	const int ITEM_HEAD_FRAMES = 4;
	public override void SetStaticDefaults()
	{
		ArmorSets.Head.LayerdAboveShoulder[Item.headSlot] = true;
		Main.RegisterItemAnimation(Type, new DrawAnimationVertical(-1, ITEM_HEAD_FRAMES));
	}
	public virtual int TransformItem => 0;
	public override string Texture => AssetReferences.Items.Vanity.MechaMaidHelmet.KEY;
	public override void SetDefaults()
	{
		Item.DefaultToVanity();
		Item.value = Item.sellPrice(0, 0, 1);
		Item.rare = ItemRarityID.Green;
	}

	public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle fakeframe, Color drawColor, Color itemColor, Vector2 origin, float scale)
	{
		var texture = TextureAssets.Item[Item.type];
		Rectangle frame = texture.Frame(1, ITEM_HEAD_FRAMES, 0, itemFrame, 0,-2);
		spriteBatch.Draw(texture.Value, position, frame, drawColor, 0, origin, scale, SpriteEffects.None, 0);
		return false;
	}
	public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
	{
		var texture = TextureAssets.Item[Item.type];
		Rectangle frame = texture.Frame(1, ITEM_HEAD_FRAMES, 0, itemFrame, 0, -2);
		Vector2 vector = frame.Size() / 2f;
		Vector2 value = new((float)(Item.width / 2) - vector.X, Item.height - frame.Height);
		Vector2 vector2 = Item.position - Main.screenPosition + vector + value;
		spriteBatch.Draw(texture.Value, vector2, frame, lightColor, rotation, vector, scale, SpriteEffects.None, 0f);
		return false;
	}
	public override bool CanRightClick() => true;
	public override void RightClick(Player player)
	{
		Item.SetDefaults(TransformItem);
	}
	public override bool ConsumeItem(Player player) => false;
	private bool IsBehindFace(Player p, Vector2 vector)
	{
		return MathF.Abs(MathHelper.WrapAngle(Utils.AngleTo(p.Center, vector) - MathHelper.WrapAngle((p.direction == 1 ? 0 : MathHelper.Pi) + p.fullRotation))) > MathHelper.PiOver2;
	}
	public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
	{
		if (methodName != OverShoulderHeads.METHOD_NAME)
			return false;
		DrawData d = drawData;
		Player p = drawInfo.drawPlayer;
		int frameWidth = d.texture.Width / 9;
		int frameHeight = d.texture.Height / 5;
		Rectangle originFrame = new Rectangle(0, 0, 44, 34);
		Vector2[] offsets = { new Vector2(2, 0), new Vector2(0, 2), new Vector2(-2, 0), new Vector2(0, -2) };
		Color lightColor = Color.Transparent;
		int headFrame = defaultHeadFrame;
		int eyeFrame = 0;
		int eyeXFrame = 2;
		int disinterestTime = 60 * 15;
		bool lowestHealth = !drawInfo.drawPlayer.isDisplayDollOrInanimate && (p.statLife < p.statLifeMax * 0.2f || p.lifeRegen < -4);
		bool unhealthy = !drawInfo.drawPlayer.isDisplayDollOrInanimate && (p.statLife < p.statLifeMax * 0.8f || p.lifeRegenTime < 300);

		d.origin += new Vector2(2, 4) - Main.OffsetsPlayerHeadgear[p.bodyFrame.Y / p.bodyFrame.Height];

		Color glowColor = AvalonUtils.PlayerGlowColor(ref drawInfo, Color.White);

		if (p.dead || p.afkCounter > disinterestTime * 3 || p.sleeping.timeSleeping > 160)
		{
			headFrame = 0;
			goto SkipFace;
		}
		else if (p.CCed)
		{
			headFrame = 3;
			goto SkipFace;
		}
		// find what/who to look at
		Entity closest = null;
		if (!p.channel)
		{
			int npc = p.FindClosestNPC(800, x => !Collision.CanHit(x, p) || !x.CanBeChasedBy());
			int proj = p.FindClosestProjectile(300, x => !Collision.CanHit(x, p) || x.friendly);
			if (npc != -1)
			{
				closest = Main.npc[npc];

				if (proj != -1 && Main.projectile[proj].Center.Distance(p.Center) < p.Center.Distance(closest.Center))
					closest = Main.projectile[proj];
			}
			else if (proj != -1)
				closest = Main.projectile[proj];
			else
			{
				int play = p.FindClosestPlayer(200, x => !Collision.CanHit(x, p) || x.afkCounter > disinterestTime);
				if (play != -1)
				{
					closest = Main.player[play];
				}
				else
				{
					npc = p.FindClosestNPC(200, x => !Collision.CanHit(x, p) || x.aiStyle != NPCAIStyleID.Passive);
					if (npc != -1)
					{
						closest = Main.npc[npc];
					}
				}
			}
		}

		// facial expressions

		if (lowestHealth || p.immune || p.gross || p.panic)
			eyeFrame = 3;
		else if ((p.ItemAnimationActive && p.HeldItem.damage > 0 && !p.HeldItem.IsTool()))
			eyeFrame = 2;
		else if (unhealthy || p.afkCounter > disinterestTime)
			eyeFrame = 1;

		if (closest != null)
		{
			if (IsBehindFace(p, closest.Center))
				eyeXFrame = 5;
			if (eyeFrame != 3 && (closest is NPC n && !n.friendly || closest is Projectile pro && !pro.friendly || closest is Player play && play.hostile && play.InOpposingTeam(p)))
			{
				eyeFrame = 2;
			}
		}
		else if (IsBehindFace(p, Main.MouseWorld))
			eyeXFrame = 5;
		if (p.confused || p.dazed)
		{
			eyeFrame = 3;
			eyeXFrame = 3 + (int)(Main.timeForVisualEffects * 0.1f) % 4;
		}
		else if (eyeFrame != 3)
		{
			if (eyeFrame == 0)
			{
				if (p.tipsy || p.loveStruck)
					eyeFrame = 4;
				//else
				//{
				//	int advRage = ModContent.BuffType<AdvRage>();
				//	for (int i = 0; i < p.buffType.Length; i++)
				//	{
				//		if (p.buffTime[Type] > 0 && p.buffType[i] == BuffID.Rage || p.buffType[i] == advRage)
				//		{
				//			eyeFrame = 2;
				//			break;
				//		}
				//	}
				//}
			}
			eyeXFrame += (int)p.eyeHelper.CurrentEyeFrame;
		}
		else
		{
			eyeXFrame = 2;
		}

	SkipFace:


		if (lowestHealth || p.confused || headFrame == 3) // danger lights
		{
			lightColor = Color.Lerp(Color.Red, d.color.MultiplyRGBA(new Color(0.1f, 0.1f, 0.2f)), Utils.Remap((float)Math.Sin(Main.timeForVisualEffects * 0.2f), -0.3f, 0.3f, 0, 1));
		}

		d.sourceRect = originFrame with { Y = frameHeight * headFrame };
		drawInfo.DrawDataCache.Add(d); // base

		if (headFrame == 0)
		{
			return false;
		}

		DrawData headGlow = d with { sourceRect = d.sourceRect.Value with { X = frameWidth }, color = glowColor };
		for (int i = 0; i < 4; i++)
		{
			drawInfo.DrawDataCache.Add(headGlow with { origin = headGlow.origin + offsets[i], color = headGlow.color with { A = (byte)(headGlow.color.A / 4) } * 0.15f });
		}
		drawInfo.DrawDataCache.Add(headGlow);
		if (p.tipsy || p.loveStruck)
		{
			drawInfo.DrawDataCache.Add(headGlow with { sourceRect = d.sourceRect.Value with {X = frameWidth * 8, Y = frameHeight * 2 } });
		}
		if (headFrame != 3)
		{
			DrawData face = d with { sourceRect = d.sourceRect.Value with { X = frameWidth * eyeXFrame, Y = frameHeight * eyeFrame }, color = glowColor };
			if (eyeFrame != 3 && p.silence)
				face.sourceRect = face.sourceRect.Value with { Height = 24 };
			drawInfo.DrawDataCache.Add(face); // face
		}
		DrawData light = d with { sourceRect = d.sourceRect.Value with { X = frameWidth * 8, Y = 0 }, color = glowColor };
		if(lightColor != Color.Transparent)
		{
			light.color = AvalonUtils.PlayerGlowColor(ref drawInfo,lightColor);
			light.sourceRect = d.sourceRect.Value with { X = frameWidth * 8, Y = frameHeight };
		}
		drawInfo.DrawDataCache.Add(light);
		for (int i = 0; i < 4; i++)
		{
			drawInfo.DrawDataCache.Add(light with { origin = light.origin + offsets[i], color = light.color with { A = 0 } * 0.15f });
		}
		return false;
	}
}
[AutoloadEquip(EquipType.Head)]
public class MechaMaidHelmetSunset() : MechaMaidHelmet(1,0)
{
	public override int TransformItem => ModContent.ItemType<MechaMaidHelmetBliss>();
	public override void AddRecipes()
	{
		CreateRecipe().AddIngredient(ItemID.Glass, 10).AddRecipeGroup(RecipeGroupID.IronBar, 10).AddIngredient(ItemID.Wire, 10).AddTile(TileID.Anvils).Register();
	}
}
[AutoloadEquip(EquipType.Head)]
public class MechaMaidHelmetBliss() : MechaMaidHelmet(2,1) { public override int TransformItem => ModContent.ItemType<MechaMaidHelmetWhite>(); }
[AutoloadEquip(EquipType.Head)]
public class MechaMaidHelmetWhite() : MechaMaidHelmet(4,2) { public override int TransformItem => ModContent.ItemType<MechaMaidHelmetOff>(); }
[AutoloadEquip(EquipType.Head)]
public class MechaMaidHelmetOff() : MechaMaidHelmet(0,3) { public override int TransformItem => ModContent.ItemType<MechaMaidHelmetSunset>(); }