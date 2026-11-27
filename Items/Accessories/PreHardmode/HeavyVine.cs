using Avalon.Common.Extensions;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Items.Accessories.PreHardmode;
public class HeavyVine : ModItem
{
	public override void SetDefaults()
	{
		Item.DefaultToAccessory();
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(0, 2);
	}
	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		var p = player.AvalonPlayer;
		p.FlailLaunchTime += 0.2f;
		p.FlailSpeed += 0.12f;
		p.FlailSpinRange += 0.3f;
	}
	public override void AddRecipes()
	{
		CreateRecipe().AddTile(TileID.TinkerersWorkbench).AddIngredient(ModContent.ItemType<HeavyChain>()).AddIngredient(ItemID.FeralClaws).Register();
	}
}
