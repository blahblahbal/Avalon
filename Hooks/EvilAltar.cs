using Avalon.Common;
using MonoMod.Cil;
using Terraria;
using Terraria.ID;

namespace Avalon.Hooks;

public class EvilAltar : ModHook
{
	public override void Load()
	{
		IL_Player.ItemCheck_UseMiningTools_ActuallyUseMiningTool += IL_Player_ItemCheck_UseMiningTools_ActuallyUseMiningTool;
	}
	private void IL_Player_ItemCheck_UseMiningTools_ActuallyUseMiningTool(ILContext il)
	{
		Utilities.AddAlternativeIdChecks(il, TileID.DemonAltar, id => Data.Sets.TileSets.IckyAltar.Contains(id));
	}
}
