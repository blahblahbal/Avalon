using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Common.EnemyGauntletSystem;

public abstract class EnemyGauntletEnemySpawner : ModNPC
{
	public int BuffType { get => (int)NPC.ai[1]; set => NPC.ai[1] = value; }
	public int EnemyType { get => (int)NPC.ai[0]; set => NPC.ai[0] = value; }
	public override void SetDefaults()
	{
		NPC.width = NPC.height = 1;
		NPC.noTileCollide = true;
		NPC.hide = true;
		NPC.dontTakeDamage = true;
		NPC.noGravity = true;
		NPC.lifeMax = 99;
		NPC.HideStrikeDamage = true;
		NPC.aiStyle = -1;
	}
	public override void OnKill()
	{
		NPC n = NPC.NewNPCDirect(NPC.GetSource_FromThis(), NPC.Bottom, EnemyType);
		n.GetGlobalNPC<EnemyGauntletNPC>().AssignedGauntlet = NPC.GetGlobalNPC<EnemyGauntletNPC>().AssignedGauntlet;
		if (BuffType > 0)
			n.AddBuff((int)BuffType, 6000);
		if (Main.netMode == NetmodeID.Server && n.whoAmI < 200)
		{
			NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, n.whoAmI);
		}
	}
	public virtual NPC SpawnSpawner(Vector2 pos, GauntletMonster monster, int gauntletWhoAmI)
	{
		NPC n = NPC.NewNPCDirect(NPC.GetSource_None(), pos, Type, 0, Main.rand.Next(monster.Enemies), monster.Buff, monster.SpawnerAI2);
		n.GetGlobalNPC<EnemyGauntletNPC>().AssignedGauntlet = gauntletWhoAmI;
		if (monster.Buff > 0)
			n.AddBuff(monster.Buff, 6000);
		if (Main.netMode == NetmodeID.Server && n.whoAmI < 200)
			NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, n.whoAmI);
		return n;
	}
}