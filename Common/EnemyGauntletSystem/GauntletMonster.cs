using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;

namespace Avalon.Common.EnemyGauntletSystem;

public enum GaunletSpawnRule
{
	EmptySpace,
	Grounded,
	InFloor
}
public struct GauntletMonster
{
	public GauntletMonster(int[] enemies, int amount = 1, int buff = -1, GaunletSpawnRule spawnRule = GaunletSpawnRule.Grounded, int spawnerType = -1, float ai2 = 0)
	{
		Enemies = enemies;
		SpawnRule = spawnRule;
		Amount = amount;
		SpawnerAI2 = ai2;
		SpawnerType = spawnerType;
		Buff = buff;
	}
	public GauntletMonster(int enemy, int amount = 1, int buff = -1, GaunletSpawnRule spawnRule = GaunletSpawnRule.Grounded, int spawnerType = -1, float ai2 = 0)
	{
		Enemies = [enemy];
		SpawnRule = spawnRule;
		Amount = amount;
		SpawnerAI2 = ai2;
		SpawnerType = spawnerType;
		Buff = buff;
	}
	/// <summary>
	/// The NPC.ai[2] of the spawner
	/// </summary>
	public float SpawnerAI2 { get; }
	/// <summary>
	/// What the type of spawner the enemy comes from is. Set to 0 to skip the spawner entirely and -1 to use the default portal.
	/// </summary>
	public int SpawnerType { get; }
	/// <summary>
	/// Buff the enemy spawns with
	/// </summary>
	public int Buff { get; }
	/// <summary>
	/// the ID of the enemy this spawns
	/// </summary>
	public int[] Enemies { get; }
	/// <summary>
	/// How rare the enemy is. Use lower numbers for stronger enemies
	/// </summary>
	public float Weight { get; }
	/// <summary>
	/// The spawning rule for this enemy
	/// </summary>
	public GaunletSpawnRule SpawnRule { get; }
	/// <summary>
	/// Max amount of this enemy
	/// </summary>
	public int Amount { get; }

	public bool FindSpawnLocations(List<Point> PointsToCheck, out List<Point> Points)
	{
		List<Point> validPoints = new();

		int widest = 0;
		int tallest = 0;
		for (int i = 0; i < Enemies.Length; i++)
		{
			NPC n = ContentSamples.NpcsByNetId[Enemies[i]];
			if (widest < n.width)
				widest = n.width;
			if (tallest < n.height)
				tallest = n.height;
		}
		for (int i = 0; i < PointsToCheck.Count; i++)
		{
			int x = PointsToCheck[i].X;
			int y = PointsToCheck[i].Y;
			switch (SpawnRule)
			{
				case GaunletSpawnRule.EmptySpace:
					if (!Main.tileSolid[Main.tile[x, y].TileType] || !Main.tile[x, y].HasTile)
					{
						validPoints.Add(new Point(x, y));
					}
					break;
				case GaunletSpawnRule.Grounded:
					y = PointsToCheck[i].Y + 1;
					if (Main.tileSolid[Main.tile[x, y].TileType] && Main.tile[x, y].HasTile && (!Main.tileSolid[Main.tile[x, y - 1].TileType] || !Main.tile[x, y - 1].HasTile))
					{
						if (!Collision.SolidCollision(new Point(x, y).ToWorldCoordinates(-widest / 2, -tallest), widest, tallest))
							validPoints.Add(new Point(x, y));
					}
					break;
				case GaunletSpawnRule.InFloor:
					if (Main.tileSolid[Main.tile[x, y].TileType] && Main.tile[x, y].HasTile)
					{
						validPoints.Add(new Point(x, y));
					}
					break;
			}
		}

		Points = validPoints;

		if (validPoints.Count > 0)
		{
			return true;
		}
		return false;
	}
}
