using Avalon.Common;
using Avalon.Common.Extensions;
using Avalon.Core;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Items.Vanity;
[AutoloadEquip(EquipType.Head)]
public class BondrewdHelmet : ModItem
{
	public override void SetDefaults()
	{
		Item.DefaultToVanity();
		Item.rare = ItemRarityID.Pink;
		Item.value = Item.sellPrice(0, 1, 20);
	}
	public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
	{
		drawInfo.DrawDataCache.Add(drawData);
		DrawData d = drawData with { texture = AssetReferences.Items.Vanity.BondrewdHelmet_Glow.Asset.Value, color = AvalonUtils.PlayerGlowColor(ref drawInfo, new Color(1f, 1f, 1f, 0f) * 0.8f) };
		Color otherGlow = AvalonUtils.PlayerGlowColor(ref drawInfo, new Color(0.45f, 0.2f, 1, 0f));
		float interval = 90;
		float amount = (float)(Main.timeForVisualEffects % interval) / interval;
		for (int i = -2; i <= 2; i += 4)
		{
			drawInfo.DrawDataCache.Add(d with { origin = d.origin + Vector2.UnitX * i * amount, color = otherGlow * (amount * (1f - amount) * 3)});
		}
		drawInfo.DrawDataCache.Add(d);
		return false;
	}
}
