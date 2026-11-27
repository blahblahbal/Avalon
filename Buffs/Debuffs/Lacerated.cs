using Avalon.Common;
using Terraria;
using Terraria.ModLoader;

namespace Avalon.Buffs.Debuffs;

public class Lacerated : ModBuff
{
	const int BLEED_TIME = 60 * 7;
    public override void SetStaticDefaults()
    {
        Main.debuff[Type] = true;
    }

    public override void Update(NPC npc, ref int buffIndex)
    {
        npc.GetGlobalNPC<AvalonGlobalNPCInstance>().Lacerated = true;
        npc.GetGlobalNPC<AvalonGlobalNPCInstance>().IsLaceratedHM = false;
        if (npc.lifeRegen > 0)
        {
            npc.lifeRegen = 0;
        }

        int mult = 4;
        if (Main.hardMode)
        {
            mult = 6;
        }
        npc.lifeRegen -= mult * npc.GetGlobalNPC<AvalonGlobalNPCInstance>().LacerateStacks;
        if (npc.buffTime[buffIndex] == 0)
        {
            npc.GetGlobalNPC<AvalonGlobalNPCInstance>().LacerateStacks = 1;
        }
    }

    public override bool ReApply(NPC npc, int time, int buffIndex)
	{
		npc.buffTime[buffIndex] += time;
		if (npc.GetGlobalNPC<AvalonGlobalNPCInstance>().LacerateStacks < 3)
        {
            npc.GetGlobalNPC<AvalonGlobalNPCInstance>().LacerateStacks++;
		}
		if (npc.buffTime[buffIndex] > BLEED_TIME)
		{
			npc.buffTime[buffIndex] = BLEED_TIME;
		}
		return false;
    }
}
