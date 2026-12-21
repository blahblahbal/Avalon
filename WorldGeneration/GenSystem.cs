using Avalon.Common;
using Avalon.Items.Weapons.Ranged.Bows;
using Avalon.ModSupport.AltLib;
using Avalon.World.Passes;
using Avalon.WorldGeneration.Enums;
using Avalon.WorldGeneration.Passes;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace Avalon.WorldGeneration;

public class GenSystem : ModSystem
{
	public static int HellfireItemCount;
	public static int HellfireItemResult;
	public static int SavannaItemCount;

	public static int CaesiumSide;

	public override void PostWorldGen()
	{
		AvalonWorld.JungleLocationX = GenVars.JungleX;
	}
	public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
	{
		if (!AvalonWorld.retroWorld || (WorldGen.drunkWorldGen && WorldGen.getGoodWorldGen && WorldGen.noTrapsWorldGen))
		{
			GenPass currentPass;

			int index = tasks.FindIndex(genpass => genpass.Name.Equals("Reset"));
			if (index != -1)
			{
				tasks.Insert(index + 1, new AvalonReset("Reset", 1000f));
			}


			//index = tasks.FindIndex(genpass => genpass.Name.Equals("Generate Ice Biome"));
			//if (index != -1)
			//{
			//    tasks.Insert(index + 1, new SkyClouds());
			//}

			int evil = WorldGen.WorldGenParam_Evil;

			AltLibrarySupport.UpdateBiomeFields();
			evil = (int)ModContent.GetInstance<AvalonWorld>().WorldEvil;

			index = tasks.FindIndex(genpass => genpass.Name.Equals("Shinies"));

			if (index != -1)
			{
				tasks.Insert(index + 1, new OreGenPreHardmode("Adding Avalon Ores", 237.4298f));
			}

			index = tasks.FindIndex(genpass => genpass.Name.Equals("Weeds"));
			if (index != -1)
			{
				tasks.Insert(index + 1, new ShortGrass("Contagion Weeds", 50f));
				tasks.Insert(index + 2, new ReplaceChestItems());
			}

			//int iceWalls = tasks.FindIndex(genPass => genPass.Name == "Cave Walls");
			//if (iceWalls != -1)
			//{
			//    //currentPass = new Shrines();
			//    //tasks.Insert(iceWalls + 1, currentPass);
			//    //totalWeight += currentPass.Weight;
			//}

			int stalac = tasks.FindIndex(genPass => genPass.Name == "Remove Broken Traps");
			if (stalac != -1)
			{
				currentPass = new GemTreePass();
				tasks.Insert(stalac + 2, currentPass);
				totalWeight += currentPass.Weight;

				currentPass = new GemStashes();
				tasks.Insert(stalac + 2, currentPass);
				totalWeight += currentPass.Weight;

				currentPass = new AvalonStalac();
				tasks.Insert(stalac + 1, currentPass);
				totalWeight += currentPass.Weight;

				currentPass = new Shrines();
				tasks.Insert(stalac + 1, currentPass);
				totalWeight += currentPass.Weight;
			}
			int dungeon = tasks.FindIndex(genPass => genPass.Name == "Dungeon");
			if (dungeon != -1)
			{
				currentPass = new MoreDungeonChests();
				tasks.Insert(dungeon + 1, currentPass);
				totalWeight += currentPass.Weight;

				currentPass = new ManaCrystals("Mana Crystals in the Dungeon", 5f);
				tasks.Insert(dungeon + 2, currentPass);
				totalWeight += currentPass.Weight;
			}
			// uncomment when hm update releases
			int underworld = tasks.FindIndex(genPass => genPass.Name == "Micro Biomes");
			if (underworld != -1)
			{
				if (ModContent.GetInstance<AvalonClientConfig>().UnimplementedStructureGen)
				{
					// uncomment when sky fortress becomes a thing
					tasks.Insert(underworld + 4, new SkyFortress());
				}

				currentPass = new Underworld();
				tasks.Insert(underworld + 1, currentPass);
				totalWeight += currentPass.Weight;

				currentPass = new Ectovines();
				tasks.Insert(underworld + 2, currentPass);
				totalWeight += currentPass.Weight;

				currentPass = new ReplacePass("Replacing any improper ores", 25f);
				tasks.Insert(underworld + 1, currentPass);
				totalWeight += currentPass.Weight;
			}

			index = tasks.FindIndex(genPass => genPass.Name == "Slush");
			if (index != -1)
			{
				currentPass = new Hooks.DungeonRemoveCrackedBricks();
				tasks.Insert(index + 1, currentPass);
				totalWeight += currentPass.Weight;
			}

			index = tasks.FindIndex(genPass => genPass.Name == "Vines");
			if (index != -1)
			{
				if (evil == (int)WorldEvil.Contagion && !Main.zenithWorld)
				{
					tasks.Insert(index + 2, new ContagionVines("Contagion Vines", 25f));
				}
				if (ModContent.GetInstance<AvalonWorld>().WorldJungle == WorldJungle.Savanna)
				{
					currentPass = new SavannaVines();
					tasks.Insert(index + 3, currentPass);
					totalWeight += currentPass.Weight;

					currentPass = new PassLegacy("Savanna Traps", new WorldGenLegacyMethod(Savanna.PlatformLeafTrapTask));
					tasks.Insert(index + 4, currentPass);
					totalWeight += currentPass.Weight;
				}
				if (ModContent.GetInstance<AvalonClientConfig>().SuperhardmodeStuff)
				{
					currentPass = new CrystalMinesPass();
					tasks.Insert(index + 4, currentPass);
					totalWeight += currentPass.Weight;
				}
			}
		}
	}

	public static int GetNextHellfireChestItem()
	{
		//int result = ModContent.ItemType<Items.Accessories.PreHardmode.OilBottle>();
		//switch (HellfireItemCount % 2)
		//{
		//	case 0:
		//		result = ModContent.ItemType<Items.Accessories.PreHardmode.OilBottle>();
		//		break;
		//	case 1:
		//		result = ModContent.ItemType<Items.Tools.PreHardmode.EruptionHook>();
		//		break;
		//}

		//HellfireItemCount++;
		//return result;
		List<int> items = new()
		{
			ModContent.ItemType<Items.Accessories.PreHardmode.OilBottle>(),
			ModContent.ItemType<Items.Tools.PreHardmode.EruptionHook>(),
			ModContent.ItemType<Items.Placeable.Furniture.BasaltObelisk>(),
		};
		if (HellfireItemCount % 2 == 0)
		{
			HellfireItemResult = WorldGen.genRand.Next(items.Count);
			HellfireItemCount++;
			return items[HellfireItemResult];
		}
		else
		{
			List<int> excludeFirstItem = items;
			excludeFirstItem.Remove(excludeFirstItem[HellfireItemResult]);
			int result2 = WorldGen.genRand.Next(excludeFirstItem.Count);
			HellfireItemCount++;
			return excludeFirstItem[result2];
		}
	}

	public static int GetNextSavannaChestItem()
	{
		int result = ModContent.ItemType<Items.Accessories.PreHardmode.RubberGloves>();
		switch (SavannaItemCount % 4)
		{
			case 0:
				result = ModContent.ItemType<Items.Accessories.PreHardmode.RubberGloves>();
				break;
			case 1:
				result = ModContent.ItemType<Thompson>();
				break;
			case 2:
				result = ModContent.ItemType<Items.Accessories.PreHardmode.AnkletofAcceleration>();
				break;
			case 3:
				result = ItemID.StaffofRegrowth;
				break;
		}

		if (WorldGen.genRand.NextBool(50))
			result = ItemID.Seaweed;
		else if (WorldGen.genRand.NextBool(15))
			result = ItemID.FiberglassFishingPole;
		else if (WorldGen.genRand.NextBool(20))
			result = ItemID.FlowerBoots;

		SavannaItemCount++;
		return result;
	}
}
