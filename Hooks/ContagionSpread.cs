using Avalon.Common;
using Avalon.Tiles.Contagion;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Hooks
{
	internal class ContagionSpread : ModHook
	{
		public override void Load()
		{
			IL_WorldGen.GrowCactus += IL_WorldGen_GrowCactus;
			IL_WorldGen.StonePatch += IL_WorldGen_StonePatch;
		}

		//Make sure that once the jungle grass is added that it is given to all the checks for tiles

		private void IL_WorldGen_GrowCactus(MonoMod.Cil.ILContext il)
		{
			Utilities.AddAlternativeIdChecks(il, TileID.Crimsand, id => TileID.Sets.Factory.CreateBoolSet(ModContent.TileType<Snotsand>())[id]);
		}
		private void IL_WorldGen_StonePatch(MonoMod.Cil.ILContext il)
		{
			Utilities.AddAlternativeIdChecks(il, TileID.CrimsonGrass, id => TileID.Sets.Factory.CreateBoolSet(ModContent.TileType<ContagionGrass>())[id]);
		}
	}
}
