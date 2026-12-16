using Avalon.Common;
using Avalon.Common.Extensions;
using Avalon.Core;
using Avalon.Data.Sets;
using Avalon.PlayerDrawLayers;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Items.Vanity;
[AutoloadEquip(EquipType.Face)]
public class ReadingGlasses : ModItem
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
	public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
	{
		var p = drawInfo.drawPlayer;
		var r = new Rectangle(0, 2 - (int)Main.OffsetsPlayerHeadgear[(p.bodyFrame.Y / p.bodyFrame.Height)].Y, p.bodyFrame.Width, p.bodyFrame.Height);
		drawData.sourceRect = r;
		drawInfo.DrawDataCache.Add(drawData);
		drawInfo.DrawDataCache.Add(drawData with { sourceRect = r with { Y = r.Y + r.Height }, shader = 0 });
		return false;
	}
}
