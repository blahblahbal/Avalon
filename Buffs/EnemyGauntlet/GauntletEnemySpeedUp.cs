using Avalon.Common.Extensions;
using Avalon.Dusts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Buffs.EnemyGauntlet;

public class GauntletEnemySpeedUp : ModBuff
{
	public override void SetStaticDefaults()
	{
		BuffID.Sets.TimeLeftDoesNotDecrease[Type] = true;
	}
	public override void Update(NPC npc, ref int buffIndex)
	{
		npc.ChangeSpeed(1.5f);
		Dust d = Dust.NewDustDirect(npc.position, npc.width, npc.height, ModContent.DustType<SimpleColorableGlowyDust>());
		d.noGravity = true;
		d.color = new Color(0.75f, 1f, 0.25f,0.25f) * Main.rand.NextFloat(0.5f);
		d.velocity *= 0.1f;
		d.velocity += npc.velocity;
	}
}
