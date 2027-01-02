using Avalon.Common.DebuffPotency;
using Avalon.Common.ModTypes;
using Avalon.Common.Players;
using Avalon.Particles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Avalon.Common.Extensions;

public static class PlayerExtensions
{
	extension(Player player)
	{
		public float DebuffPotency { get => player.GetModPlayer<DebuffPotencyPlayer>().DebuffPotency; set => player.GetModPlayer<DebuffPotencyPlayer>().DebuffPotency = value; }
		public AvalonPlayer AvalonPlayer => player.GetModPlayer<AvalonPlayer>();
		public void AddDOT(int dps, NetworkText deathText)
		{
			var instance = player.AvalonPlayer;
			if (player.lifeRegen > 0)
				player.lifeRegen = 0;
			player.lifeRegen -= dps * 2;
			instance.DebuffDeathTextOverride = deathText;
		}
	}
	public static bool BloodSacrifice(this Player player, int deathReasonVariants, int cost = 80) => player.BloodSacrifice(NetworkText.FromKey($"Mods.Avalon.DeathText.{player.HeldItem.ModItem.Name}_{Main.rand.Next(deathReasonVariants)}", $"{player.name}"), cost);
	public static bool BloodSacrifice(this Player player, NetworkText DeathReason,  int cost = 80)
	{
		int bufftype = ModContent.BuffType<Buffs.Debuffs.SanguineSacrifice>();
		if (!player.HasBuff(bufftype))
		{
			player.AddBuff(bufftype, 60 * 8);
			player.statLife -= cost;
			if (player.statLife <= 0)
			{
				player.KillMe(PlayerDeathReason.ByCustomReason(DeathReason), cost, 0);
			}
			SyncableParticleSpawner.Spawn<BloodSacrificeParticleSpawner>(player.Center, uniqueInfoPiece: cost);
			return true;
		}
		return false;
	}
}
