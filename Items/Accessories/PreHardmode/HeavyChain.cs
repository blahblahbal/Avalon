using Avalon.Common.Extensions;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Items.Accessories.PreHardmode;
public class HeavyChain : ModItem
{
	public override void SetDefaults()
	{
		Item.DefaultToAccessory();
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(0, 1);
	}
	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		var p = player.AvalonPlayer;
		p.FlailLaunchTime += 0.2f;
		p.FlailSpinRange += 0.2f;
	}
}
