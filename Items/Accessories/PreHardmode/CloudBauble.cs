using Avalon.Common.Extensions;
using Avalon.Common.FlailAccessoryEffects;
using Avalon.Common.Templates;
using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Items.Accessories.PreHardmode;

public class CloudBauble : ModItem
{
	public override void SetDefaults()
	{
		Item.DefaultToAccessory();
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(0, 0, 15);
	}
	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetModPlayer<FlailAccessoryEffectsPlayer>().CloudBauble = true;
	}
	public override void AddRecipes()
	{
		CreateRecipe().AddTile(TileID.TinkerersWorkbench).AddIngredient(ModContent.ItemType<HeavyChain>()).AddIngredient(ItemID.Cloud, 25).AddIngredient(ItemID.Glass, 25).Register();
	}
}