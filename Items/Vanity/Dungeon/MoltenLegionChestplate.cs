using Avalon.Common;
using Avalon.Common.Extensions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Items.Vanity.Dungeon;

[AutoloadEquip(EquipType.Body)]
[LegacyName("HellBlazingChestplate")]
public class MoltenLegionChestplate : ModItem
{
	public override void SetDefaults()
	{
		Item.DefaultToVanity();
		Item.rare = ItemRarityID.Yellow;
		Item.value = Item.sellPrice(0, 0, 90);
	}
	public override Color? GetAlpha(Color lightColor) => new Color(255, Math.Max(lightColor.G, (byte)175), lightColor.B);
	public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
	{
		if (drawData.sourceRect.Value == drawInfo.compFrontArmFrame && drawInfo.drawPlayer.compositeFrontArm.enabled)
		{
			drawData.sourceRect = drawData.texture.Frame(9, 4, 2, 0);
			drawData.origin += new Vector2(drawInfo.playerEffect.HasFlag(SpriteEffects.FlipHorizontally) ? -1 : 1, 1);
			drawData.rotation = 0;
		}
		drawData.color = drawData.color = AvalonUtils.PlayerGlowColor(ref drawInfo, drawInfo.drawPlayer.isFullbright? Color.White : GetAlpha(drawInfo.colorArmorHead).Value);
		return true;
	}
}
[AutoloadEquip(EquipType.Body)]
public class MoltenLegionChainmail : MoltenLegionChestplate
{
	public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
	{
		drawInfo.compShoulderOverFrontArm = (MathF.Abs(drawInfo.compositeFrontArmRotation) < 2.3f && drawInfo.drawPlayer.compositeFrontArm.enabled) || ((drawInfo.drawPlayer.bodyFrame.Y / drawInfo.drawPlayer.bodyFrame.Height) is 0 or 3 or 4 or > 5);
		drawData.color = drawData.color = AvalonUtils.PlayerGlowColor(ref drawInfo, drawInfo.drawPlayer.isFullbright ? Color.White : GetAlpha(drawInfo.colorArmorHead).Value);
		return true;
	}
}
[AutoloadEquip(EquipType.Body)]
public class MoltenLegionPlatemail : MoltenLegionChestplate
{
	public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
	{
		if (drawData.sourceRect.Value == drawInfo.compFrontArmFrame && drawInfo.drawPlayer.compositeFrontArm.enabled)
		{
			drawData.sourceRect = drawData.texture.Frame(9, 4, (int)Utils.Remap(Math.Abs(drawInfo.compositeFrontArmRotation), 0, MathHelper.Pi, 7, 4), 0);
			drawData.origin += new Vector2(drawInfo.playerEffect.HasFlag(SpriteEffects.FlipHorizontally) ? -1 : 1, 1);
			drawData.rotation = 0;
		}

		drawData.color = drawData.color = AvalonUtils.PlayerGlowColor(ref drawInfo, drawInfo.drawPlayer.isFullbright ? Color.White : GetAlpha(drawInfo.colorArmorHead).Value);
		return base.ModifyEquipTextureDraw(ref drawInfo, ref drawData, equipTexture, methodName);
	}
}