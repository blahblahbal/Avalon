using Avalon.Common.Extensions;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Items.Vanity;
[AutoloadEquip(EquipType.Face)]
public class CyclopsEyeball : ModItem
{
	public override void SetStaticDefaults()
	{
		ArmorIDs.Face.Sets.DrawInFaceUnderHairLayer[Item.faceSlot] = true;
	}
	public override void SetDefaults()
	{
		Item.DefaultToVanity();
		Item.accessory = true;
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.buyPrice(0, 5, 0);
	}
	public override void AddRecipes()
	{
		CreateRecipe().AddTile(TileID.DemonAltar).AddIngredient(ItemID.Lens,3).AddIngredient(ItemID.Gel, 15).Register();
	}
	public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
	{
		var p = drawInfo.drawPlayer;
		var r = new Rectangle(0, 2 - (int)Main.OffsetsPlayerHeadgear[(p.bodyFrame.Y / p.bodyFrame.Height)].Y, p.bodyFrame.Width, p.bodyFrame.Height);
		int eye = (int)p.eyeHelper.CurrentEyeFrame;
		r.X = r.Width * eye;
		drawData.sourceRect = r;
		drawInfo.DrawDataCache.Add(drawData with { shader = 0, color = drawInfo.colorHead, sourceRect = r with { Y = r.Y + r.Height * 2, X = r.Width * 2 } });
		if (eye != 2)
		{
			drawInfo.DrawDataCache.Add(drawData with { shader = 0, color = drawInfo.colorEyeWhites, sourceRect = r with { Y = r.Y + r.Height * 2 } });
			drawInfo.DrawDataCache.Add(drawData with { shader = 0, color = drawInfo.colorEyes});
		}
		drawInfo.DrawDataCache.Add(drawData with { shader = drawInfo.hairDyePacked, color = drawInfo.colorHair, sourceRect = r with { Y = r.Y + r.Height } });
		return false;
	}
}
