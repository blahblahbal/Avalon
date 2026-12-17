using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static Avalon.Rarities.PostMoonlordRarities;

namespace Avalon.Hooks;

public class IntegratePostMLRarities : ILoadable
{
	public void Load(Mod mod)
	{
		On_Item.Prefix += On_Item_Prefix;
	}

	private bool On_Item_Prefix(On_Item.orig_Prefix orig, Item self, int prefixWeWant)
	{
		if (self.rare == ItemRarityID.Purple) self.rare = ModContent.RarityType<DummyPurple>();
		else if (self.rare == ItemRarityID.Red) self.rare = ModContent.RarityType<DummyRed>();
		return orig(self, prefixWeWant);
	}
	public class DummyPurple : ModRarity
	{
		public override int GetPrefixedRarity(int offset, float valueMult)
		{
			switch (offset)
			{
				case < -1: return ItemRarityID.Cyan;
				case -1: return ItemRarityID.Red;
				case 0: return ItemRarityID.Purple;
				case 1: return ModContent.RarityType<Azure_12>();
				case > 1: return ModContent.RarityType<Magenta_13>();
			}
		}
	}
	public class DummyRed : ModRarity
	{
		public override int GetPrefixedRarity(int offset, float valueMult)
		{
			switch (offset)
			{
				case < -1: return ItemRarityID.Yellow;
				case -1: return ItemRarityID.Cyan;
				case 0: return ItemRarityID.Red;
				case 1: return ItemRarityID.Purple;
				case > 1: return ModContent.RarityType<Azure_12>();
			}
		}
	}
	public void Unload(){}
}
