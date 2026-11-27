using Mono.Cecil.Cil;
using MonoMod.Cil;
using Terraria;
using Terraria.ModLoader;

namespace Avalon.Hooks;

public class IncreaseFlailDespawnRange : ILoadable
{
	public void Load(Mod mod)
	{
		IL_Projectile.AI_015_Flails += IL_Projectile_AI_015_Flails;
	}
	private void IL_Projectile_AI_015_Flails(ILContext il)
	{
		var c = new ILCursor(il);

		ILLabel l = il.DefineLabel();
		c.GotoNext(i => i.MatchLdcR4(900));
		c.Remove();
		c.Emit(OpCodes.Ldc_R4, 1800f);
	}
	public void Unload()
	{
	}
}
