using Avalon;
using Avalon.Common;
using Avalon.Common.Extensions;
using Avalon.Projectiles.Magic.Tomes;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Avalon.Items.Weapons.Magic.Tomes;

public class BloodBarrage : ModItem
{
	public override void SetDefaults()
	{
		Item.DefaultToSpellBook(ModContent.ProjectileType<BloodBlob>(), 16, 4f, 8, 12f, 12, 24);
		Item.reuseDelay = 20;
		Item.rare = ItemRarityID.Orange;
		Item.value = Item.sellPrice(0, 1);
	}
	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		if (player.HasBuff(ModContent.BuffType<Buffs.Debuffs.SanguineSacrifice>()))
		{
			Projectile.NewProjectile(source, position, velocity, type, (int)(damage * 1.25f), knockback, player.whoAmI);
		}
		else
		{
			Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
		}
		return false;
	}
	public SoundStyle note = new SoundStyle("Terraria/Sounds/NPC_Hit_18")
	{
		Volume = 0.5f,
		Pitch = -0.5f,
		PitchVariance = 0.5f,
		MaxInstances = 10,
	};
	public override float UseTimeMultiplier(Player player)
	{
		if (player.HasBuff(ModContent.BuffType<Buffs.Debuffs.SanguineSacrifice>()))
		{
			return 0.5f;
		}
		return base.UseTimeMultiplier(player);
	}
	public override bool? UseItem(Player player)
	{
		SoundEngine.PlaySound(note, player.Center);
		return true;
	}
	public override bool AltFunctionUse(Player player)
	{
		player.BloodSacrifice(2);
		return false;
	}
	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		if (!player.HasBuff(ModContent.BuffType<Buffs.Debuffs.SanguineSacrifice>()))
		{
			velocity = AvalonUtils.GetShootSpread(velocity, position, Type, 0.11, random: true);
		}
		else
		{
			velocity = AvalonUtils.GetShootSpread(velocity, position, Type, 0.17, random: true);
		}
	}
	public override Vector2? HoldoutOffset()
	{
		return new Vector2(10, 0);
	}
}