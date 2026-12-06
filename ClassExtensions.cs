using Avalon.Common;
using Avalon.Common.Players;
using Avalon.Data.Sets;
using Avalon.Items.Accessories.Hardmode;
using Avalon.Items.Material.Ores;
using Avalon.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Utilities;

namespace Avalon;

public static class ClassExtensions
{
	public static bool IsTrueMeleeProjectile(this Projectile projectile)
	{
		if (ProjectileSets.ExplicitlyNOTTrueMeleeProjectiles[projectile.type] || !projectile.DamageType.CountsAsClass(DamageClass.Melee))
			return false;
		if (projectile.aiStyle == ProjAIStyleID.Flail && projectile.ai[0] == 0)
			return true;
		if (ProjectileSets.TrueMeleeProjectiles[projectile.type])
			return true;
		return projectile.aiStyle is ProjAIStyleID.NightsEdge or ProjAIStyleID.ShortSword or ProjAIStyleID.Drill or ProjAIStyleID.Spear or ProjAIStyleID.NightsEdge;
	}
	public static void TargetClosest(this NPC npc, Func<Player, bool> invalidTargets, bool faceTarget = true)
	{
		float distance = 0f;
		float realDist = 0f;
		bool t = false;
		int tankTarget = -1;
		for (int i = 0; i < 255; i++)
		{
			if (Main.player[i].active && !Main.player[i].dead && !Main.player[i].ghost && !invalidTargets.Invoke(Main.player[i]))
			{
				var tryTracking = npc.GetType().GetMethod("TryTrackingTarget", BindingFlags.NonPublic | BindingFlags.Instance);
				tryTracking.Invoke(npc, [distance, realDist, t, tankTarget, i]);
			}
			//NPC.TryTrackingTarget(ref distance, ref realDist, ref t, ref tankTarget, i);
		}
		var setTarget = npc.GetType().GetMethod("SetTargetTrackingValues", BindingFlags.NonPublic | BindingFlags.Instance);
		setTarget.Invoke(npc, [faceTarget, realDist, tankTarget]);
		//npc.SetTargetTrackingValues(faceTarget, realDist, tankTarget);
	}
	/// <summary>
	/// Helper method to efficiently remove tiles.
	/// </summary>
	/// <param name="x"></param>
	/// <param name="y"></param>
	/// <param name="frame"></param>
	public static void KillTileFast(int x, int y, bool frame = false)
	{
		Tile t = Main.tile[x, y];
		if (!t.HasTile) return;

		t.HasTile = false;
		t.BlockType = BlockType.Solid;
		t.TileFrameX = -1;
		t.TileFrameY = -1;
		t.ClearBlockPaintAndCoating();
		t.TileFrameNumber = 0;
		t.TileType = 0;
		t.IsActuated = false;
		if (frame) WorldGen.SquareTileFrame(x, y);
	}
	public static Rectangle Expand(this Rectangle r, int xDist, int yDist)
	{
		r.X -= xDist;
		r.Y -= yDist;
		r.Width += xDist * 2;
		r.Height += yDist * 2;
		return r;
	}

	public static bool DownedAnyPHMBoss()
	{
		return NPC.downedBoss1 || NPC.downedSlimeKing || NPC.downedBoss2 || NPC.downedBoss3 || NPC.downedQueenBee ||
			NPC.downedDeerclops || ModContent.GetInstance<DownedBossSystem>().DownedDesertBeak ||
			ModContent.GetInstance<DownedBossSystem>().DownedKingSting;
	}

	public static Dictionary<TKey, TValue> TorchLauncherAdding<TKey, TValue>(this Dictionary<TKey, TValue> dict, TKey key, TValue value)
		where TKey : notnull where TValue : notnull
	{
		dict.Add(key, value);
		return dict;
	}
	public static List<List<int>> AddToListAndReturnIt(this List<List<int>> list, List<int> list2)
	{
		list.Add(list2);
		for (int i = 0; i < list2.Count; i++)
		{
			if (list2[0] == ItemID.HallowedKey)
			{
				Data.Sets.ItemSets.HallowedChest.Add(list2[1]);
			}
			if (list2[0] == ItemID.CorruptionKey)
			{
				Data.Sets.ItemSets.CorruptionChest.Add(list2[1]);
			}
			if (list2[0] == ItemID.CrimsonKey)
			{
				Data.Sets.ItemSets.CrimsonChest.Add(list2[1]);
			}
			if (list2[0] == ItemID.DungeonDesertKey)
			{
				Data.Sets.ItemSets.DesertChest.Add(list2[1]);
			}
			if (list2[0] == ItemID.JungleKey)
			{
				Data.Sets.ItemSets.JungleChest.Add(list2[1]);
			}
			if (list2[0] == ItemID.FrozenKey)
			{
				Data.Sets.ItemSets.FrozenChest.Add(list2[1]);
			}
		}
		return list;
	}
	public static int FindVector2InVector4List(this List<Vector4> v4, Vector2 v2)
	{
		for (int i = 0; i < v4.Count; i++)
		{
			if (v4[i].X == v2.X && v4[i].Y == v2.Y)
			{
				return i;
			}
		}
		return -1;
	}

	public static int FindVector2InVector3List(this List<Vector3> v3, Vector2 v2)
	{
		for (int i = 0; i < v3.Count; i++)
		{
			if (v3[i].X == v2.X && v3[i].Y == v2.Y)
			{
				return i;
			}
		}
		return -1;
	}
	public static int BannerPlaceStyleToItemID(int placeStyle)
	{
		placeStyle += 21;
		for (int i = 0; i < ItemLoader.ItemCount; i++)
		{
			Item item = new Item();
			item.SetDefaults(i);
			if (item.createTile == TileID.Banners && item.placeStyle == placeStyle)
			{
				return i;
			}
		}
		return -1;
	}

	public static int GetPickaxePower(int tileType, int yPos)
	{
		if (!TileID.Sets.Ore[tileType]) return -1;

		int power = 0;
		if (TileLoader.GetTile(tileType) is ModTile modTile)
		{
			power = modTile.MinPick;
		}
		else
		{
			if (tileType == TileID.Chlorophyte) power = 200;
			if (tileType == TileID.Meteorite) power = 50;
			if ((tileType == TileID.Demonite || tileType == TileID.Crimtane) && yPos > Main.worldSurface) power = 55;
			if (tileType == TileID.Hellstone) power = 70;
			if (tileType == TileID.Cobalt || tileType == TileID.Palladium) power = 100;
			if (tileType == TileID.Mythril || tileType == TileID.Orichalcum) power = 110;
			if (tileType == TileID.Adamantite || tileType == TileID.Titanium) power = 150;
		}

		return power;
	}

	/// <summary>
	/// Returns the <see cref="Player"/> instance of this NPC's target.
	/// </summary>
	/// <param name="npc"></param>
	/// <returns></returns>
	public static Player PlayerTarget(this NPC npc) => Main.player[npc.target];

	/// <summary>
	/// Returns the <see cref="Player"/> instance of this Projectile's owner.
	/// </summary>
	/// <param name="proj"></param>
	/// <returns></returns>
	public static Player Owner(this Projectile proj) => Main.player[proj.owner];

	public static int OwnerProjCounts(this Projectile proj, int type)
	{
		return Main.player[proj.owner].ownedProjectileCounts[type];
	}

	public static bool DoesTileExistInBoxAroundPlayer(this Player p, int boxRadius, int tileType, bool silenceCandle = false)
	{
		Point pos = p.Center.ToTileCoordinates();
		for (int x = pos.X - boxRadius; x <= pos.X + boxRadius; x++)
		{
			for (int y = pos.Y - boxRadius; y <= pos.Y + boxRadius; y++)
			{
				if (!WorldGen.InWorld(x, y)) continue;
				if (silenceCandle)
				{
					if (Main.tile[x, y].TileType == tileType && Main.tile[x, y].TileFrameX == 0)
					{
						return true;
					}
				}
				else
				{
					if (Main.tile[x, y].TileType == tileType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}
	public static bool HasHeadThatShouldntBeReplaced(this Player p)
	{
		return (p.merman && !p.hideMerman) ||
			(p.wereWolf && !p.hideWolf) ||
			(p.GetModPlayer<AvalonPlayer>().lavaMerman && !p.GetModPlayer<AvalonPlayer>().HideVarefolk) || p.face == 19;
	}
	public static bool IsPotion(this Item i)
	{
		return i.healLife > 0 || i.healMana > 0 || i.GetGlobalItem<AvalonGlobalItemInstance>().HealStamina > 0;
	}
	public static void SkipWireMulti(int xpos, int ypos, int xLength, int yLength)
	{
		for (int i = xpos; i < xpos + xLength - 1; i++)
		{
			for (int j = ypos; j < ypos + yLength - 1; j++)
			{
				Wiring.SkipWire(i, j);
			}
		}
	}

	/// <summary>
	///     Finds a type of NPC.
	/// </summary>
	/// <param name="type">The type of NPC to find.</param>
	/// <returns>The index of the found NPC in the Main.npc[] array. If not found, returns -1.</returns>
	public static int FindATypeOfNPC(int type)
	{
		foreach (var npc in Main.ActiveNPCs)
		{
			if (type == npc.type && npc.active)
			{
				return npc.whoAmI;
			}
		}

		return -1;
	}

	public static void DropCoinsProperly(float num7, int i, int j)
	{
		while ((int)num7 > 0)
		{
			if (num7 > 1000000f)
			{
				int num8 = (int)(num7 / 1000000f);
				if (num8 > 50 && Main.rand.NextBool(2))
				{
					num8 /= Main.rand.Next(3) + 1;
				}
				if (Main.rand.NextBool(2))
				{
					num8 /= Main.rand.Next(3) + 1;
				}
				num7 -= 1000000 * num8;
				int platinum = Item.NewItem(WorldGen.GetItemSource_FromTileBreak(i, j), i, j, 16, 16, ItemID.PlatinumCoin, num8);
				if (Main.netMode == NetmodeID.MultiplayerClient && platinum >= 0)
				{
					NetMessage.SendData(MessageID.SyncItem, -1, -1, null, platinum, 1f);
				}
				continue;
			}
			if (num7 > 10000f)
			{
				int num9 = (int)(num7 / 10000f);
				if (num9 > 50 && Main.rand.NextBool(2))
				{
					num9 /= Main.rand.Next(3) + 1;
				}
				if (Main.rand.NextBool(2))
				{
					num9 /= Main.rand.Next(3) + 1;
				}
				num7 -= 10000 * num9;
				int gold = Item.NewItem(WorldGen.GetItemSource_FromTileBreak(i, j), i, j, 16, 16, ItemID.GoldCoin, num9);
				if (Main.netMode == NetmodeID.MultiplayerClient && gold >= 0)
				{
					NetMessage.SendData(MessageID.SyncItem, -1, -1, null, gold, 1f);
				}
				continue;
			}
			if (num7 > 100f)
			{
				int num10 = (int)(num7 / 100f);
				if (num10 > 50 && Main.rand.NextBool(2))
				{
					num10 /= Main.rand.Next(3) + 1;
				}
				if (Main.rand.NextBool(2))
				{
					num10 /= Main.rand.Next(3) + 1;
				}
				num7 -= 100 * num10;
				int silver = Item.NewItem(WorldGen.GetItemSource_FromTileBreak(i, j), i, j, 16, 16, ItemID.SilverCoin, num10);
				if (Main.netMode == NetmodeID.MultiplayerClient && silver >= 0)
				{
					NetMessage.SendData(MessageID.SyncItem, -1, -1, null, silver, 1f);
				}
				continue;
			}
			int num11 = (int)num7;
			if (num11 > 50 && Main.rand.NextBool(2))
			{
				num11 /= Main.rand.Next(3) + 1;
			}
			if (Main.rand.NextBool(2))
			{
				num11 /= Main.rand.Next(4) + 1;
			}
			if (num11 < 1)
			{
				num11 = 1;
			}
			num7 -= num11;
			int money = Item.NewItem(WorldGen.GetItemSource_FromTileBreak(i, j), i, j, 16, 16, ItemID.CopperCoin, num11);
			if (Main.netMode == NetmodeID.MultiplayerClient && money >= 0)
			{
				NetMessage.SendData(MessageID.SyncItem, -1, -1, null, money, 1f);
			}
		}
	}
	public static Player GetPlayerForTile(int x, int y)
	{
		return Main.player[Player.FindClosest(new Vector2(x, y) * 16f, 16, 16)];
	}
	public static bool DownedAllButOneMechBoss()
	{
		return NPC.downedMechBoss1 && NPC.downedMechBoss2 && !NPC.downedMechBoss3 ||
			NPC.downedMechBoss1 && !NPC.downedMechBoss2 && NPC.downedMechBoss3 ||
			!NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3;
	}
	public static Vector2 LengthClamp(this Vector2 vector, float max, float min = 0)
	{
		if (vector.Length() > max) return Vector2.Normalize(vector) * max;
		else if (vector.Length() < min) return Vector2.Normalize(vector) * min;
		else return vector;
	}
	/// <summary>
	/// <para/> Uses <see cref="Utils.SafeNormalize"/> instead of <see cref="Vector2.Normalize()"/> to ensure it doesn't return a value which is not a number.
	/// <para/> If the two provided Vector2 positions are the same, <see cref="Vector2.Zero"/> will be returned instead as a fallback.
	/// <para/> Using SafeDirectionTo instead of DirectionTo avoids many difficult to anticipate issues that would cause bugs.
	/// </summary>
	public static Vector2 SafeDirectionTo(this Vector2 Origin, Vector2 Target) => Utils.SafeNormalize(Target - Origin, Vector2.Zero);
	/// <summary>
	/// <inheritdoc cref="SafeDirectionTo(Vector2, Vector2)"/><para></para>
	/// Uses the Center of the provided Entity.
	/// </summary>
	public static Vector2 SafeDirectionTo(this Entity Entity, Vector2 Target) => Utils.SafeNormalize(Target - Entity.Center, Vector2.Zero);
	/// <summary>
	/// <para/> Uses <see cref="Utils.SafeNormalize"/> instead of <see cref="Vector2.Normalize()"/> to ensure it doesn't return a value which is not a number.
	/// <para/> If the two provided Vector2 positions are the same, <see cref="Vector2.Zero"/> will be returned instead as a fallback.
	/// <para/> Using SafeDirectionFrom instead of DirectionFrom avoids many difficult to anticipate issues that would cause bugs.
	/// </summary>
	public static Vector2 SafeDirectionFrom(this Vector2 Origin, Vector2 Target) => Utils.SafeNormalize(Origin - Target, Vector2.Zero);
	/// <summary>
	/// <inheritdoc cref="SafeDirectionFrom(Vector2, Vector2)"/><para></para>
	/// Uses the Center of the provided Entity.
	/// </summary>
	public static Vector2 SafeDirectionFrom(this Entity Entity, Vector2 Target) => Utils.SafeNormalize(Entity.Center - Target, Vector2.Zero);
	//public static bool AnyOreRiftsInRange(int x, int y, Item )
	//{
	//    for (int i = 0; i < 400; i++)
	//    {
	//        if (Main.item[i].type == ModContent.ItemType<Items.OreRift>() && Vector2.Distance(Main.item[i].position, 
	//    }
	//}
	public static List<List<Point>> AddValidNeighbors(List<List<Point>> p, Point start)
	{
		p.Add(new List<Point>()
		{
			start + new Point(0, -1), start + new Point(0, 1), start + new Point(-1, 0), start + new Point(1, 0)
		});

		return p;
	}

	/// <summary>
	/// Harvests an area using a veinminer algorithm.
	/// </summary>
	/// <param name="p">The tile coordinates as a Point.</param>
	/// <param name="type">The tile type to veinmine.</param>
	public static void VeinMine(Point p, int type, int maxTiles = 500)
	{
		int tiles = 0;

		Tile tile = Framing.GetTileSafely(p);
		if (!tile.HasTile || tile.TileType != type)
		{
			return;
		}

		List<List<Point>> points = new List<List<Point>>();
		points = AddValidNeighbors(points, p);

		int index = 0;
		while (points.Count > 0 && tiles < maxTiles && index < points.Count)
		{
			List<Point> tilePos = points[index];
			foreach (Point a in tilePos)
			{
				Tile t = Framing.GetTileSafely(a.X, a.Y);
				if (t.HasTile && t.TileType == type)
				{
					WorldGen.KillTile(a.X, a.Y);
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 20, a.X, a.Y);
					}
					tiles++;
					AddValidNeighbors(points, a);
				}
			}
			index++;
		}
	}

	public static void ReplaceVein(Point p, int type, int replace, int maxTiles = 500)
	{
		int tiles = 0;

		Tile tile = Framing.GetTileSafely(p);
		if (!tile.HasTile || tile.TileType != type)
		{
			return;
		}

		List<List<Point>> points = new List<List<Point>>();
		points = AddValidNeighbors(points, p);

		int index = 0;
		while (points.Count > 0 && tiles < maxTiles && index < points.Count)
		{
			List<Point> tilePos = points[index];
			foreach (Point a in tilePos)
			{
				Tile t = Framing.GetTileSafely(a.X, a.Y);
				if (t.HasTile && t.TileType == type)
				{
					Tile q = Framing.GetTileSafely(a.X, a.Y);
					if (replace == ushort.MaxValue)
					{
						q.HasTile = false;
					}
					else
					{
						q.TileType = (ushort)replace;
						WorldGen.SquareTileFrame(a.X, a.Y);
						if (Main.netMode != NetmodeID.SinglePlayer)
						{
							NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 21, a.X, a.Y, replace);
						}
					}
					tiles++;
					AddValidNeighbors(points, a);
				}
			}
			index++;
		}
	}

	public static int ReturnEquippedDyeInSlot(this Player p, int type)
	{
		int slot = -1;
		for (int i = 3; i < p.armor.Length; i++)
		{
			if (i >= 10 && i <= 12) continue;
			int slot2 = i;
			if (p.armor[i].type == type)
			{
				if (i > 10)
					slot2 -= 10;
				slot = slot2;

			}
		}
		return slot;
	}
	public static int GetTileMinPick(Tile tile)
	{
		int type = tile.TileType;
		if (type > 692)
		{
			ModTile modTile = TileLoader.GetTile(type);
			if (modTile != null)
			{
				return modTile.MinPick;
			}
		}
		else
		{
			if (type == TileID.Traps)
			{
				if (tile.TileFrameY / 18 - 1 <= 3)
				{
					return 210;
				}
			}
			switch (type)
			{
				case TileID.LihzahrdBrick:
				case TileID.LihzahrdAltar:
					return 210;
				case TileID.Chlorophyte:
					return 200;
				case TileID.Adamantite:
				case TileID.Titanium:
					return 150;
				case TileID.Mythril:
				case TileID.Orichalcum:
					return 110;
				case TileID.Cobalt:
				case TileID.Palladium:
					return 100;
				case TileID.Hellstone:
					return 70;
				case TileID.Ebonstone:
				case TileID.Crimstone:
				case TileID.Pearlstone:
				case TileID.Hellforge:
					return 65;
				case TileID.Demonite:
				case TileID.Crimtane:
				case TileID.Obsidian:
					return 55;
				case TileID.Meteorite:
					return 50;
			}
		}
		return 0;
	}
	/// <summary>
	///     Helper method for checking if the current item is an armor piece - used for armor prefixes.
	/// </summary>
	/// <param name="item">The item.</param>
	/// <returns>Whether or not the item is an armor piece.</returns>
	public static bool IsArmor(this Item item) =>
		(item.headSlot != -1 || item.bodySlot != -1 || item.legSlot != -1) && !item.vanity;

	public static Rectangle NewRectVector2(Vector2 v, Vector2 wH) => new((int)v.X, (int)v.Y, (int)wH.X, (int)wH.Y);

	/// <summary>
	/// Helper method to check if the current item is a tool - used for tool prefixes.
	/// </summary>
	/// <param name="item">The item.</param>
	/// <returns>Whether or not the item is a tool.</returns>
	public static bool IsTool(this Item item)
	{
		return item.pick > 0 || item.axe > 0 || item.hammer > 0;
	}
	public static bool IsTargetTileInItemRange_AndPlayerBlockRange(this Player player, Item item)
	{
		if (player.position.X / 16f - Player.tileRangeX - item.tileBoost - player.blockRange <= Player.tileTargetX &&
		(player.position.X + player.width) / 16f + Player.tileRangeX + item.tileBoost - 1f + player.blockRange >= Player.tileTargetX &&
		player.position.Y / 16f - Player.tileRangeY - item.tileBoost - player.blockRange <= Player.tileTargetY &&
		(player.position.Y + player.height) / 16f + Player.tileRangeY + item.tileBoost - 2f + player.blockRange >= Player.tileTargetY)
		{
			return true;
		}
		return false;
	}

	public static void Active(this Tile t, bool a) => t.HasTile = a;

	public static void Liquid(this Tile t, int type) => t.LiquidType = type;

	public static Vector2 ClampToCircle(Vector2 center, float radius, Vector2 pos)
	{
		// Calculate the offset vector from the center of the circle to our position
		Vector2 offset = pos - center;
		// Calculate the linear distance of this offset vector
		float distance = offset.Length();
		if (radius < distance)
		{
			// If the distance is more than our radius we need to clamp
			// Calculate the direction to our position
			Vector2 direction = offset / distance;
			// Calculate our new position using the direction to our old position and our radius
			pos = center + direction * radius;
			return pos;
		}
		return pos;
	}
	public static void ConsumeStamina(this Player p, int amt)
	{
		if (p.GetModPlayer<AvalonStaminaPlayer>().StaminaDrain)
		{
			amt *= (int)(p.GetModPlayer<AvalonStaminaPlayer>().StaminaDrainStacks * p.GetModPlayer<AvalonStaminaPlayer>().StaminaDrainMult);
		}

		if (p.GetModPlayer<AvalonStaminaPlayer>().StatStam >= amt)
		{
			p.GetModPlayer<AvalonStaminaPlayer>().StatStam -= amt;
		}
		else if (p.GetModPlayer<AvalonStaminaPlayer>().StamFlower)
		{
			p.GetModPlayer<AvalonStaminaPlayer>().QuickStamina();
			if (p.GetModPlayer<AvalonStaminaPlayer>().StatStam >= amt)
			{
				p.GetModPlayer<AvalonStaminaPlayer>().StatStam -= amt;
			}
		}
	}
	public static void AttemptToConvertNPCToContagion(this NPC n)
	{
		if (n.type == NPCID.Bunny)
		{
			n.Transform(ModContent.NPCType<NPCs.Critters.ContaminatedBunny>());
		}
		if (n.type == NPCID.Goldfish)
		{
			n.Transform(ModContent.NPCType<NPCs.Critters.ContaminatedGoldfish>());
		}
		if (n.type == NPCID.Penguin)
		{
			n.Transform(ModContent.NPCType<NPCs.Critters.ContaminatedPenguin>());
		}
	}
	/// <summary>
	/// Has not been tested on all npc types yet. Just update this method if it doesn't work in your case ig.
	/// </summary>
	/// <param name="npc"></param>
	/// <param name="screenPos"></param>
	/// <returns></returns>
	public static Vector2 GetNPCDrawPos(this NPC npc, Vector2 screenPos)
	{
		return new Vector2(npc.Center.X, npc.BottomLeft.Y - npc.frame.Height / 2 * npc.scale + Main.NPCAddHeight(npc) + npc.gfxOffY + 4 /* this 4 is VERY important. maybe. lol. */) - screenPos;
	}

	public static Item? HasItemInArmorFindIt(this Player p, int type)
	{
		for (int i = 0; i < p.armor.Length; i++)
		{
			if (p.armor[i].type == type) return p.armor[i];
		}
		return null;
	}
	public static int HasItemInArmorReturnIndex(this Player p, int type)
	{
		for (int i = 0; i < p.armor.Length; i++)
		{
			if (p.armor[i].type == type) return i;
		}
		return -1;
	}
	public static bool HasItemInFunctionalAccessories(this Player p, int type)
	{
		int max = 7;
		if (Main.expertMode) max = 8;
		if (Main.masterMode) max = 9;
		for (int i = 3; i <= max; i++)
		{
			if (p.armor[i].type == type) return true;
		}
		return false;
	}

	public static void SendPacket(this Player p, ModPacket packet, bool server)
	{
		if (!server)
		{
			packet.Send();
		}
		else
		{
			packet.Send(-1, p.whoAmI);
		}
	}

	/// <summary>
	///     Checks if the current player has an item in their armor/accessory slots.
	/// </summary>
	/// <param name="p">The player.</param>
	/// <param name="type">The item ID to check.</param>
	/// <returns>Whether or not the item is found.</returns>
	public static bool HasItemInArmor(this Player p, int type) => p.armor.Any(t => type == t.type);
	public static bool InPillarZone(this Player p)
	{
		if (!p.ZoneTowerStardust && !p.ZoneTowerVortex && !p.ZoneTowerSolar)
		{
			return p.ZoneTowerNebula;
		}

		return true;
	}

	/// <summary>
	///     Used to draw float coordinates to rounded coordinates to avoid blurry rendering of textures.
	/// </summary>
	/// <param name="vector">The vector to convert.</param>
	/// <returns>The rounded vector.</returns>
	public static Vector2 ToNearestPixel(this Vector2 vector) => new((int)(vector.X + 0.5f), (int)(vector.Y + 0.5f));

	/// <summary>
	///     Helper method for Vampire Teeth and Blah's Knives life steal.
	/// </summary>
	/// <param name="p">The player.</param>
	/// <param name="dmg">The damage to use in the life steal calculation.</param>
	/// <param name="position">The position to spawn the life steal projectile at.</param>
	public static void VampireHeal(this Player p, int dmg, Vector2 position)
	{
		float num = dmg * 0.075f;
		if ((int)num == 0)
		{
			return;
		}

		if (p.lifeSteal <= 0f)
		{
			return;
		}

		p.lifeSteal -= num;
		int num2 = p.whoAmI;
		Projectile.NewProjectile(
			p.GetSource_Accessory(new Item(ModContent.ItemType<VampireTeeth>())),
			position.X, position.Y, 0f, 0f, ProjectileID.VampireHeal, 0, 0f, p.whoAmI, num2, num);
	}
	public static Asset<T> VanillaLoad<T>(this Asset<T> asset) where T : class
	{
		try
		{
			if (asset.State == AssetState.NotLoaded)
			{
				Main.Assets.Request<Texture2D>(asset.Name, AssetRequestMode.ImmediateLoad);
			}
		}
		catch (AssetLoadException)
		{
		}

		return asset;
	}
	public static int GetRhodiumVariantItemOre(this AvalonWorld.RhodiumVariant? rhodiumVariant)
	{
		return rhodiumVariant switch
		{
			AvalonWorld.RhodiumVariant.Osmium => ModContent.ItemType<OsmiumOre>(),
			AvalonWorld.RhodiumVariant.Rhodium => ModContent.ItemType<RhodiumOre>(),
			AvalonWorld.RhodiumVariant.Iridium => ModContent.ItemType<IridiumOre>(),
			_ => -1,
		};
	}
	/// <summary>
	/// Extension to hide something from displaying in the Bestiary.
	/// </summary>
	/// <param name="itemDropRule"></param>
	/// <returns></returns>
	public static LeadingConditionRule HideFromBestiary(this IItemDropRule itemDropRule)
	{
		var conditionRule = new LeadingConditionRule(new Conditions.NeverTrue());
		conditionRule.OnFailedConditions(itemDropRule, true);
		return conditionRule;
	}
	/// <summary>
	///     A helper method to check if the given Player is touching the ground.<br></br><br></br>
	///     
	///     Low precision, can return true if the player is hovering slightly above the ground.<br></br>
	///     If precision is necessary, use IsOnGroundPrecise().
	/// </summary>
	/// <param name="player">The player.</param>
	/// <returns>True if the player is touching the ground, false otherwise.</returns>
	public static bool IsOnGround(this Player player)
	{
		for (int i = 0; i < 3; i++)
		{
			var tileX = Main.tile[(int)((player.position.X + (player.width * i / 2f)) / 16f), (int)(player.position.Y / 16f) + 1 + (int)(2 * player.gravDir)];

			if (tileX.HasTile && (Main.tileSolid[tileX.TileType] || Main.tileSolidTop[tileX.TileType]) && player.velocity.Y == 0f)
			{
				return true;
			}
		}
		return false;
	}

	/// <summary>
	///     A helper method to check if the given Player is touching the ground.<br></br><br></br>
	///     
	///     High precision, if precision is unnecessary or undesired, use IsOnGround().
	/// </summary>
	/// <param name="player">The player.</param>
	/// <returns>True if the player is touching the ground, false otherwise.</returns>
	public static bool IsOnGroundPrecise(this Player player)
	{
		for (int i = 0; i < 3; i++)
		{
			var tileX = Main.tile[(int)((player.position.X + (player.width * i / 2f)) / 16f), (int)((player.position.Y + (player.gravDir == 1 ? player.height + 1 : -1)) / 16f)];

			if (tileX.HasTile && (Main.tileSolid[tileX.TileType] || Main.tileSolidTop[tileX.TileType]) && player.velocity.Y == 0f)
			{
				return true;
			}
		}
		return false;
	}

	public static bool PlayerDoublePressedSetBonusActivateKey(this Player player)
	{
		return (player.doubleTapCardinalTimer[Main.ReversedUpDownArmorSetBonuses ? 1 : 0] < 15 && ((player.releaseUp && Main.ReversedUpDownArmorSetBonuses && player.controlUp) || (player.releaseDown && !Main.ReversedUpDownArmorSetBonuses && player.controlDown)));
	}

	public static void GetPointOnSwungItemPath(float spriteWidth, float spriteHeight, float normalizedPointOnPath, float itemScale, out Vector2 location, out Vector2 outwardDirection, Player player)
	{
		float num = (float)Math.Sqrt(spriteWidth * spriteWidth + spriteHeight * spriteHeight);
		float num2 = (float)(player.direction == 1).ToInt() * ((float)Math.PI / 2f);
		if (player.gravDir == -1f)
		{
			num2 += (float)Math.PI / 2f * (float)player.direction;
		}
		outwardDirection = player.itemRotation.ToRotationVector2().RotatedBy(3.926991f + num2);
		location = player.RotatedRelativePoint(player.itemLocation + outwardDirection * num * normalizedPointOnPath * itemScale);
	}
	public static int FindClosestNPC(this Entity entity, float maxDistance, Func<NPC, bool> invalidNPCPredicate)
	{
		int closest = -1;
		float lastDistance = maxDistance;
		foreach(NPC e in Main.ActiveNPCs)
		{
			if (invalidNPCPredicate.Invoke(e) || e == entity)
			{
				continue;
			}

			if (Vector2.Distance(entity.Center, e.Center) < lastDistance)
			{
				lastDistance = Vector2.Distance(entity.Center, e.Center);
				closest = e.whoAmI;
			}
		}
		return closest;
	}
	public static int FindClosestPlayer(this Entity entity, float maxDistance, Func<Player, bool> invalidPlayerPredicate)
	{
		int closest = -1;
		float lastDistance = maxDistance;
		foreach (Player e in Main.ActivePlayers)
		{
			if (invalidPlayerPredicate.Invoke(e) || e == entity)
			{
				continue;
			}

			if (Vector2.Distance(entity.Center, e.Center) < lastDistance)
			{
				lastDistance = Vector2.Distance(entity.Center, e.Center);
				closest = e.whoAmI;
			}
		}
		return closest;
	}
	public static int FindClosestProjectile(this Entity entity, float maxDistance, Func<Projectile, bool> invalidProjectilePredicate)
	{
		int closest = -1;
		float lastDistance = maxDistance;
		foreach (Projectile e in Main.ActiveProjectiles)
		{
			if (invalidProjectilePredicate.Invoke(e) || e == entity)
			{
				continue;
			}

			if (Vector2.Distance(entity.Center, e.Center) < lastDistance)
			{
				lastDistance = Vector2.Distance(entity.Center, e.Center);
				closest = e.whoAmI;
			}
		}
		return closest;
	}
	public static void DrawGas(Texture2D texture, Color color, Projectile projectile, float spread, int iterations)
	{
		Rectangle frame = texture.Frame(1, Main.projFrames[projectile.type],0,projectile.frame);
		Vector2 drawPos = projectile.Center - Main.screenPosition;
		Main.EntitySpriteDraw(texture, drawPos, frame, color * projectile.Opacity, projectile.rotation, frame.Size() / 2, projectile.scale, SpriteEffects.None, 0);

		for (int i = 0; i < iterations; i++)
		{
			Main.EntitySpriteDraw(texture, drawPos + new Vector2(0, projectile.width / spread * ((float)projectile.alpha) / 128).RotatedBy(i * (MathHelper.TwoPi) / iterations), frame, color * projectile.Opacity * 0.4f, projectile.rotation + ((float)projectile.alpha / 128) * (i / 128), frame.Size() / 2, projectile.scale, SpriteEffects.FlipVertically, 0);
		}
	}
	public static void Load<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TagCompound tag)
		where TKey : notnull
	{
		if (tag.ContainsKey("keys") && tag.ContainsKey("values"))
		{
			TKey[] keys = tag.Get<TKey[]>("keys");
			TValue[] values = tag.Get<TValue[]>("values");

			for (int i = 0; i < keys.Length; i++)
			{
				dictionary[keys[i]] = values[i];
			}
		}
	}

	public static Color MultiplyRGBByFloat(this Color color, float multiplier)
	{
		color.R = (byte)(color.R * multiplier);
		color.G = (byte)(color.G * multiplier);
		color.B = (byte)(color.B * multiplier);
		return color;
	}
	public static Color CycleThroughColors(Color[] Colors, int Rate, float Offset = 0)
	{
		float fade = ((Main.GameUpdateCount + Offset) % Rate) / (float)Rate;
		int index = (int)(((Main.GameUpdateCount + Offset) / (float)Rate) % Colors.Length);
		int nextIndex = (index + 1) % Colors.Length;

		return Color.Lerp(Colors[index], Colors[nextIndex], fade);
	}
	public static TagCompound Save<TKey, TValue>(this Dictionary<TKey, TValue> dictionary)
	   where TKey : notnull
	{
		TKey[] keys = dictionary.Keys.ToArray();
		TValue[] values = dictionary.Values.ToArray();
		var tag = new TagCompound();
		tag.Set("keys", keys);
		tag.Set("values", values);
		return tag;
	}

	/// <summary>
	/// <inheritdoc cref="Recipe.SortAfterFirstRecipesOf(int)"/><br></br>
	/// Adjusts the <see cref="Main.recipe"/> array index this recipe gets sorted after by the value provided in <paramref name="indexShift"/>.
	/// </summary>
	public static Recipe SortAfterFirstRecipesOfIndexShift(this Recipe recipe, int itemId, int indexShift)
	{
		Recipe target = Main.recipe[RecipeLoader.FirstRecipeForItem[itemId].RecipeIndex + indexShift];
		if (target != null)
		{
			return recipe.SortAfter(target);
		}

		return recipe;
	}

	/// <inheritdoc cref="Utils.NextFloat(UnifiedRandom, float)"/>
	public static float NextFloat(this ref FastRandom r, float maxValue)
		=> r.NextFloat() * maxValue;
	/// <inheritdoc cref="Utils.NextFloat(UnifiedRandom, float, float)"/>
	public static float NextFloat(this ref FastRandom r, float minValue, float maxValue)
		=> r.NextFloat() * (maxValue - minValue) + minValue;
	/// <inheritdoc cref="Utils.NextBool(UnifiedRandom)"/>
	public static bool NextBool(this ref FastRandom r)
		=> r.NextDouble() < .5;

	/// <inheritdoc cref="Utils.NextBool(UnifiedRandom, int)"/>
	public static bool NextBool(this ref FastRandom r, int consequent)
	{
		if (consequent < 1)
			throw new ArgumentOutOfRangeException(nameof(consequent), "consequent must be greater than or equal to 1.");

		return r.Next(consequent) == 0;
	}

	/// <inheritdoc cref="Utils.NextBool(UnifiedRandom, int, int)"/>
	public static bool NextBool(this ref FastRandom r, int antecedent, int consequent)
	{
		if (antecedent > consequent)
			throw new ArgumentOutOfRangeException(nameof(antecedent), "antecedent must be less than or equal to consequent.");

		return r.Next(consequent) < antecedent;
	}

	public static Rectangle GetDims(this ModTexturedType texturedType) =>
		Main.netMode == NetmodeID.Server ? Rectangle.Empty : texturedType.GetTexture().Frame();

	public static Rectangle GetDims(this ModItem modItem) =>
		Main.netMode == NetmodeID.Server ? Rectangle.Empty : modItem.GetTexture().Frame();

	public static Rectangle GetDims(this ModProjectile modProjectile) =>
		Main.netMode == NetmodeID.Server ? Rectangle.Empty : modProjectile.GetTexture().Frame();

	public static Asset<Texture2D> GetTexture(this ModTexturedType texturedType) =>
		ModContent.Request<Texture2D>(texturedType.Texture);

	public static Asset<Texture2D> GetTexture(this ModItem modItem) =>
		ModContent.Request<Texture2D>(modItem.Texture);

	public static Asset<Texture2D> GetTexture(this ModProjectile modProjectile) =>
		ModContent.Request<Texture2D>(modProjectile.Texture);
}
