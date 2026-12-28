using Terraria;
using Terraria.ModLoader;

namespace Avalon.Common.Interfaces;

public interface IPickaxeMiningConditions
{
	/// <summary>
	/// Used for dynamic mining resistance behaviour.<br></br>
	/// If the value will never change during runtime, then use <see cref="ModTile.MineResist"/> instead.
	/// </summary>
	/// <param name="self"></param>
	/// <param name="x"></param>
	/// <param name="y"></param>
	/// <param name="pickPower"></param>
	/// <param name="damage"></param>
	void ModifyPickaxeDamage(Player self, int x, int y, int pickPower, ref int damage);
}
public class PickaxeMiningConditionsHook : ModHook
{
	public override void Load()
	{
		On_Player.GetPickaxeDamage += On_Player_GetPickaxeDamage;
	}

	private int On_Player_GetPickaxeDamage(On_Player.orig_GetPickaxeDamage orig, Player self, int x, int y, int pickPower, int hitBufferIndex, Tile tileTarget)
	{
		int damage = orig.Invoke(self, x, y, pickPower, hitBufferIndex, tileTarget);
		if (ModContent.GetModTile(tileTarget.TileType) is IPickaxeMiningConditions tile)
		{
			tile.ModifyPickaxeDamage(self, x, y, pickPower, ref damage);
		}
		return damage;
	}
}