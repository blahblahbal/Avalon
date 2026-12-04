using Avalon.Buffs.EnemyGauntlet;
using Avalon.NPCs.EnemyGauntlets;
using Avalon.NPCs.Hell;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Common.EnemyGauntletSystem.Gauntlets;

public class CavernShrineGauntlet : EnemyGauntlet
{
	public override int TotalRounds => 10;
	public override void GetMonsters(ref List<GauntletMonster> monsters, int round)
	{
		if (Main.rand.NextBool(7))
			monsters.Add(new(NPCID.CochinealBeetle, 1));

		int[] skeleton = {NPCID.BoneThrowingSkeleton,NPCID.BoneThrowingSkeleton2,NPCID.BoneThrowingSkeleton3,NPCID.BoneThrowingSkeleton4,NPCID.UndeadMiner};
		int[] zombie = { 
			NPCID.Zombie,NPCID.SmallZombie,NPCID.BigZombie,
			NPCID.BaldZombie,NPCID.SmallBaldZombie,NPCID.BigBaldZombie,
			NPCID.PincushionZombie,NPCID.SmallPincushionZombie,NPCID.BigPincushionZombie,
			NPCID.SlimedZombie,NPCID.SmallSlimedZombie,NPCID.BigSlimedZombie,
			NPCID.SwampZombie,NPCID.SmallSwampZombie,NPCID.BigSwampZombie,
			NPCID.FemaleZombie,NPCID.SmallFemaleZombie,NPCID.BigFemaleZombie,
			NPCID.TorchZombie,
		};
		int[] slime = { NPCID.BlackSlime, NPCID.RedSlime, NPCID.YellowSlime };
		int[] salamander = { NPCID.Salamander,NPCID.Salamander2,NPCID.Salamander3, NPCID.Salamander4, NPCID.Salamander5, NPCID.Salamander6, NPCID.Salamander7, NPCID.Salamander8, NPCID.Salamander9 };
		switch (round)
		{
			case 1:
				monsters.Add(new(zombie, Main.rand.Next(2, 4)));
				monsters.Add(new(slime, Main.rand.Next(1, 3)));
				break;
			case 2:
				monsters.Add(new(zombie, Main.rand.Next(2, 4)));
				monsters.Add(new(slime, Main.rand.Next(1, 3)));
				monsters.Add(new(skeleton, Main.rand.Next(1, 3)));
				break;
			case 3:
				monsters.Add(new(skeleton, Main.rand.Next(4, 6)));
				break;
			case 4:
				monsters.Add(new(zombie, Main.rand.Next(2, 4)));
				monsters.Add(new(NPCID.WallCreeperWall,2, spawnRule: GaunletSpawnRule.EmptySpace));
				break;
			case 5:
				monsters.Add(new(salamander, 2));
				monsters.Add(new(zombie, Main.rand.Next(1, 5)));
				monsters.Add(new(slime, Main.rand.Next(1, 3)));
				break;
			case 6:
				monsters.Add(new(salamander, 1));
				monsters.Add(new(zombie, Main.rand.Next(2, 4)));
				monsters.Add(new(NPCID.WallCreeperWall, 2, spawnRule: GaunletSpawnRule.EmptySpace));
				break;

			default:
				monsters.Add(new(zombie, Main.rand.Next((round / 2) + 1, round)));
				if(!Main.rand.NextBool(round))
					monsters.Add(new(skeleton, Main.rand.Next((round / 3), round / 2 + 1)));
				break;
		}
	}
}
