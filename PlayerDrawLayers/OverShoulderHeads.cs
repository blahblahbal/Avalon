using Avalon.Data.Sets;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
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
	}

	private void On_PlayerDrawLayers_DrawHeldProj(On_PlayerDrawLayers.orig_DrawHeldProj orig, PlayerDrawSet drawinfo, Projectile proj)
	{
		if (_ActuallyDrawTheProjThisTime || !ArmorSets.Head.LayerdAboveShoulder[drawinfo.drawPlayer.head])
		{
			_ActuallyDrawTheProjThisTime = false;
			orig(drawinfo, proj);
		}
	}

	private static bool _ActuallyDrawTheItemThisTime = false;
	private static bool _ActuallyDrawTheProjThisTime = false;
	private void On_PlayerDrawLayers_DrawPlayer_27_HeldItem(On_PlayerDrawLayers.orig_DrawPlayer_27_HeldItem orig, ref PlayerDrawSet drawinfo)
	{
		if (_ActuallyDrawTheItemThisTime || !(drawinfo.drawPlayer.head != -1 && ArmorSets.Head.LayerdAboveShoulder[drawinfo.drawPlayer.head]))
		{
			_ActuallyDrawTheItemThisTime = false;
			orig(ref drawinfo);
		}
	}
	private void On_PlayerDrawLayers_DrawCompositeArmorPiece(On_PlayerDrawLayers.orig_DrawCompositeArmorPiece orig, ref PlayerDrawSet drawinfo, CompositePlayerDrawContext context, DrawData data)
	{
		if (drawinfo.drawPlayer.head != -1 && ArmorSets.Head.LayerdAboveShoulder[drawinfo.drawPlayer.head])
		{
			_ActuallyDrawTheItemThisTime = true;
			_ActuallyDrawTheProjThisTime = true;
			if (!drawinfo.compShoulderOverFrontArm && context == CompositePlayerDrawContext.FrontArm)
				DrawTheThing(ref drawinfo);
			orig(ref drawinfo, context, data);
			if (drawinfo.compShoulderOverFrontArm && context == CompositePlayerDrawContext.FrontShoulder)
				DrawTheThing(ref drawinfo);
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
			e.ModifyDraw(ref drawInfo, ref drawData, METHOD_NAME);

		if (_ActuallyDrawTheItemThisTime)
			Terraria.DataStructures.PlayerDrawLayers.DrawPlayer_27_HeldItem(ref drawInfo);
		if (_ActuallyDrawTheProjThisTime && drawInfo.drawPlayer.heldProj != -1)
			Terraria.DataStructures.PlayerDrawLayers.DrawHeldProj(drawInfo, Main.projectile[drawInfo.drawPlayer.heldProj]);
	}
	public void Unload()
	{
	}
}
