using Avalon.Common.FlailAccessoryEffects;
using Avalon.Items.Material.Shards;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Items.Accessories.Hardmode;

public class Supercharger : ModItem
{
	public override void SetDefaults()
	{
		Item.DefaultToAccessory();
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(0, 1);
	}
	public override void AddRecipes()
	{
		CreateRecipe().AddTile(TileID.MythrilAnvil).AddIngredient(ItemID.MartianConduitPlating, 50).AddIngredient(ItemID.Wire, 25).AddIngredient(ModContent.ItemType<TornadoShard>(),5).Register();
	}
	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetModPlayer<FlailAccessoryEffectsPlayer>().Supercharger = true;
	}
}