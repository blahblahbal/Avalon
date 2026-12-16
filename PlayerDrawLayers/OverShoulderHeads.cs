using Avalon.Data.Sets;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.PlayerDrawLayers;

public class OverShoulderHeads : ILoadable
{
	public const string METHOD_NAME = "HeadOverShoulder";
	public void Load(Mod mod)
	{
		On_PlayerDrawLayers.DrawCompositeArmorPiece += On_PlayerDrawLayers_DrawCompositeArmorPiece;
		On_PlayerDrawLayers.DrawPlayer_27_HeldItem += On_PlayerDrawLayers_DrawPlayer_27_HeldItem;
		On_PlayerDrawLayers.DrawHeldProj += On_PlayerDrawLayers_DrawHeldProj;
		On_PlayerDrawLayers.DrawPlayer_28_ArmOverItemComposite += On_PlayerDrawLayers_DrawPlayer_28_ArmOverItemComposite;
	}

	private static bool _ActuallyDrawTheItemThisTime = false;
	private static bool _ActuallyDrawTheProjThisTime = false;
	private static bool _Original_armorHidesArms = false;
	private static bool _Original_armorHidesHands = false;
	private void On_PlayerDrawLayers_DrawHeldProj(On_PlayerDrawLayers.orig_DrawHeldProj orig, PlayerDrawSet drawinfo, Projectile proj)
	{
		if (_ActuallyDrawTheProjThisTime || (drawinfo.drawPlayer.head > 0 && !ArmorSets.Head.LayerdAboveShoulder[drawinfo.drawPlayer.head]) || drawinfo.drawPlayer.head <= 0)
		{
			orig(drawinfo, proj);
		}
		else
		{
			Main.instance.PrepareDrawnProjectileDrawing(proj);
		}
	}
	private void On_PlayerDrawLayers_DrawPlayer_27_HeldItem(On_PlayerDrawLayers.orig_DrawPlayer_27_HeldItem orig, ref PlayerDrawSet drawinfo)
	{
		if (_ActuallyDrawTheItemThisTime || (drawinfo.drawPlayer.head >= 0 && !ArmorSets.Head.LayerdAboveShoulder[drawinfo.drawPlayer.head]) || drawinfo.drawPlayer.head <= 0)
		{
			_ActuallyDrawTheItemThisTime = false;
			orig(ref drawinfo);
		}
	}
	private void On_PlayerDrawLayers_DrawPlayer_28_ArmOverItemComposite(On_PlayerDrawLayers.orig_DrawPlayer_28_ArmOverItemComposite orig, ref PlayerDrawSet drawinfo)
	{
		if (drawinfo.drawPlayer.head != -1 && ArmorSets.Head.LayerdAboveShoulder[drawinfo.drawPlayer.head])
		{
			if (drawinfo.drawPlayer.body <= 0)
			{
				if(!drawinfo.compShoulderOverFrontArm)
					DrawTheThing(ref drawinfo);
				_ActuallyDrawTheItemThisTime = true;
				_ActuallyDrawTheProjThisTime = true;

				Terraria.DataStructures.PlayerDrawLayers.DrawPlayer_27_HeldItem(ref drawinfo);
				if (drawinfo.drawPlayer.heldProj != -1)
					Terraria.DataStructures.PlayerDrawLayers.DrawHeldProj(drawinfo, Main.projectile[drawinfo.drawPlayer.heldProj]);
				orig(ref drawinfo);
				if (drawinfo.compShoulderOverFrontArm)
					DrawTheThing(ref drawinfo);
				return;
			}
			else
			{
				_Original_armorHidesArms = drawinfo.armorHidesArms;
				_Original_armorHidesHands = drawinfo.armorHidesHands;
				drawinfo.armorHidesArms = true;
				drawinfo.armorHidesHands = true;
			}
		}
		orig(ref drawinfo);
	}
	private void DrawSkinHands(ref PlayerDrawSet drawinfo)
	{
		Vector2 vector = new Vector2((int)(drawinfo.Position.X - Main.screenPosition.X - (float)(drawinfo.drawPlayer.bodyFrame.Width / 2) + (float)(drawinfo.drawPlayer.width / 2)), (int)(drawinfo.Position.Y - Main.screenPosition.Y + (float)drawinfo.drawPlayer.height - (float)drawinfo.drawPlayer.bodyFrame.Height + 4f)) + drawinfo.drawPlayer.bodyPosition + new Vector2(drawinfo.drawPlayer.bodyFrame.Width / 2, drawinfo.drawPlayer.bodyFrame.Height / 2);
		Vector2 vector2 = Main.OffsetsPlayerHeadgear[drawinfo.drawPlayer.bodyFrame.Y / drawinfo.drawPlayer.bodyFrame.Height];
		vector2.Y -= 2f;
		vector += vector2 * -((drawinfo.playerEffect & SpriteEffects.FlipVertically) != 0).ToDirectionInt();
		float bodyRotation = drawinfo.drawPlayer.bodyRotation;
		float rotation = drawinfo.drawPlayer.bodyRotation + drawinfo.compositeFrontArmRotation;
		Vector2 bodyVect = drawinfo.bodyVect;
		Vector2 compositeOffset_FrontArm = Terraria.DataStructures.PlayerDrawLayers.GetCompositeOffset_FrontArm(ref drawinfo);
		bodyVect += compositeOffset_FrontArm;
		vector += compositeOffset_FrontArm;
		Vector2 position = vector + drawinfo.frontShoulderOffset;
		if (drawinfo.compFrontArmFrame.X / drawinfo.compFrontArmFrame.Width >= 7)
			vector += new Vector2(((drawinfo.playerEffect & SpriteEffects.FlipHorizontally) == 0) ? 1 : (-1), ((drawinfo.playerEffect & SpriteEffects.FlipVertically) == 0) ? 1 : (-1));

		_ = drawinfo.drawPlayer.invis;
		bool num = drawinfo.drawPlayer.body > 0;
		bool flag = false;// drawinfo.drawPlayer.coat > 0;
		int num2 = (drawinfo.compShoulderOverFrontArm ? 1 : 0);
		int num3 = ((!drawinfo.compShoulderOverFrontArm) ? 1 : 0);
		int num4 = ((!drawinfo.compShoulderOverFrontArm) ? 1 : 0);
		bool flag2 = !drawinfo.hidesTopSkin;
		if (num)
		{
			if (!drawinfo.drawPlayer.invis || Terraria.DataStructures.PlayerDrawLayers.IsArmorDrawnWhenInvisible(drawinfo.drawPlayer.body))
			{
				Texture2D value = TextureAssets.ArmorBodyComposite[drawinfo.drawPlayer.body].Value;
				for (int i = 0; i < 2; i++)
				{
					if (!drawinfo.drawPlayer.invis && i == num4 && flag2)
					{
						if (drawinfo.missingArm)
						{
							drawinfo.DrawDataCache.Add(new DrawData(TextureAssets.Players[drawinfo.skinVar, 7].Value, vector, drawinfo.compFrontArmFrame, drawinfo.colorBodySkin, rotation, bodyVect, 1f, drawinfo.playerEffect)
							{
								shader = drawinfo.skinDyePacked
							});
						}

						if (drawinfo.missingHand)
						{
							drawinfo.DrawDataCache.Add(new DrawData(TextureAssets.Players[drawinfo.skinVar, 9].Value, vector, drawinfo.compFrontArmFrame, drawinfo.colorBodySkin, rotation, bodyVect, 1f, drawinfo.playerEffect)
							{
								shader = drawinfo.skinDyePacked
							});
						}
					}
				}
			}
		}
		else if (!drawinfo.drawPlayer.invis)
		{
			if (flag2)
			{
				drawinfo.DrawDataCache.Add(new DrawData(TextureAssets.Players[drawinfo.skinVar, 7].Value, vector, drawinfo.compFrontArmFrame, drawinfo.colorBodySkin, rotation, bodyVect, 1f, drawinfo.playerEffect)
				{
					shader = drawinfo.skinDyePacked
				});
			}

			drawinfo.DrawDataCache.Add(new DrawData(TextureAssets.Players[drawinfo.skinVar, 8].Value, vector, drawinfo.compFrontArmFrame, drawinfo.colorUnderShirt, rotation, bodyVect, 1f, drawinfo.playerEffect));
			drawinfo.DrawDataCache.Add(new DrawData(TextureAssets.Players[drawinfo.skinVar, 13].Value, vector, drawinfo.compFrontArmFrame, drawinfo.colorShirt, rotation, bodyVect, 1f, drawinfo.playerEffect));
			drawinfo.DrawDataCache.Add(new DrawData(TextureAssets.Players[drawinfo.skinVar, 6].Value, vector, drawinfo.compFrontArmFrame, drawinfo.colorShirt, rotation, bodyVect, 1f, drawinfo.playerEffect));

			//for (int j = 0; j < 2; j++)
			//{
			//	if (j == num2)
			//	{
			//		if (flag2)
			//		{
			//			drawinfo.DrawDataCache.Add(new DrawData(TextureAssets.Players[drawinfo.skinVar, 7].Value, position, drawinfo.compFrontShoulderFrame, drawinfo.colorBodySkin, bodyRotation, bodyVect, 1f, drawinfo.playerEffect)
			//			{
			//				shader = drawinfo.skinDyePacked
			//			});
			//		}
			//	}

			//	if (j == num3)
			//	{
			//		if (flag2)
			//		{
			//			drawinfo.DrawDataCache.Add(new DrawData(TextureAssets.Players[drawinfo.skinVar, 7].Value, vector, drawinfo.compFrontArmFrame, drawinfo.colorBodySkin, rotation, bodyVect, 1f, drawinfo.playerEffect)
			//			{
			//				shader = drawinfo.skinDyePacked
			//			});
			//		}

			//		drawinfo.DrawDataCache.Add(new DrawData(TextureAssets.Players[drawinfo.skinVar, 8].Value, vector, drawinfo.compFrontArmFrame, drawinfo.colorUnderShirt, rotation, bodyVect, 1f, drawinfo.playerEffect));
			//		drawinfo.DrawDataCache.Add(new DrawData(TextureAssets.Players[drawinfo.skinVar, 13].Value, vector, drawinfo.compFrontArmFrame, drawinfo.colorShirt, rotation, bodyVect, 1f, drawinfo.playerEffect));
			//		drawinfo.DrawDataCache.Add(new DrawData(TextureAssets.Players[drawinfo.skinVar, 6].Value, vector, drawinfo.compFrontArmFrame, drawinfo.colorShirt, rotation, bodyVect, 1f, drawinfo.playerEffect));
			//	}
			//}
		}
	}
	private void On_PlayerDrawLayers_DrawCompositeArmorPiece(On_PlayerDrawLayers.orig_DrawCompositeArmorPiece orig, ref PlayerDrawSet drawinfo, CompositePlayerDrawContext context, DrawData data)
	{
		if (drawinfo.drawPlayer.head != -1 && ArmorSets.Head.LayerdAboveShoulder[drawinfo.drawPlayer.head])
		{
			bool drawBeforeArm = drawinfo.hideCompositeShoulders;
			if (context == CompositePlayerDrawContext.FrontArm)
			{
				_ActuallyDrawTheItemThisTime = true;
				_ActuallyDrawTheProjThisTime = true;
				drawinfo.armorHidesArms = _Original_armorHidesArms;
				drawinfo.armorHidesHands = _Original_armorHidesHands;

				DrawTheThing(ref drawinfo);
				Terraria.DataStructures.PlayerDrawLayers.DrawPlayer_27_HeldItem(ref drawinfo);
				if (drawinfo.drawPlayer.heldProj != -1)
					Terraria.DataStructures.PlayerDrawLayers.DrawHeldProj(drawinfo, Main.projectile[drawinfo.drawPlayer.heldProj]);

				DrawSkinHands(ref drawinfo);
			}
			orig(ref drawinfo, context, data);

			if (!drawBeforeArm && context == CompositePlayerDrawContext.FrontShoulder)
			{

				DrawTheThing(ref drawinfo);
				Terraria.DataStructures.PlayerDrawLayers.DrawPlayer_27_HeldItem(ref drawinfo);
				if (drawinfo.drawPlayer.heldProj != -1)
					Terraria.DataStructures.PlayerDrawLayers.DrawHeldProj(drawinfo, Main.projectile[drawinfo.drawPlayer.heldProj]);
			}
		}
		else
			orig(ref drawinfo, context, data);
	}
	public static void DrawTheThing(ref PlayerDrawSet drawInfo)
	{
		Player drawPlayer = drawInfo.drawPlayer;
		Texture2D texture = TextureAssets.ArmorHead[drawPlayer.head].Value;
		Vector2 drawPos = drawInfo.Position - Main.screenPosition + new Vector2(drawPlayer.width / 2 - drawPlayer.bodyFrame.Width / 2, drawPlayer.height - drawPlayer.bodyFrame.Height + 4f) + drawPlayer.headPosition;
		Vector2 headVect = drawInfo.headVect;
		DrawData drawData = new DrawData(texture, drawPos.Floor() + headVect, drawPlayer.bodyFrame, drawInfo.colorArmorHead, drawPlayer.headRotation, headVect, 1f, drawInfo.playerEffect, 0)
		{
			shader = drawInfo.cHead
		};
		var e = EquipLoader.GetEquipTexture(EquipType.Head, drawPlayer.head);
		if (e != null)
			if (e.ModifyDraw(ref drawInfo, ref drawData, METHOD_NAME))
				drawInfo.DrawDataCache.Add(drawData);
	}
	public void Unload()
	{
	}
}
