using Avalon.Common;
using Avalon.Common.Extensions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Items.Vanity.Dungeon;

[AutoloadEquip(EquipType.Body)]
[LegacyName("RustedChestplate")]
public class RustedCompanyChestplate : ModItem
{
	public override void SetDefaults()
	{
		Item.DefaultToVanity();
		Item.rare = ItemRarityID.Yellow;
		Item.value = Item.sellPrice(0, 0, 90);
	}
	public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
	{
		if (drawData.sourceRect.Value == drawInfo.compFrontArmFrame && drawInfo.drawPlayer.compositeFrontArm.enabled)
		{
			drawData.sourceRect = drawData.texture.Frame(9, 4, 2, 0);
			drawData.origin += new Vector2(drawInfo.playerEffect.HasFlag(SpriteEffects.FlipHorizontally) ? -1 : 1, 1);
			drawData.rotation = 0;
		}
		return true;
	}
}
[AutoloadEquip(EquipType.Body)]
public class RustedCompanyHauberk : RustedCompanyChestplate { }
