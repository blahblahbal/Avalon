using Avalon.Particles;
using Avalon.Tiles.Furniture.Functional;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Avalon.Common.EnemyGauntletSystem;
public abstract class EnemyGauntlet : ModType
{
	public static bool DebugMode = false;
	public virtual int TotalRounds => 5;
	public virtual void GetMonsters(ref List<GauntletMonster> monsters, int round)
	{
		monsters.Add(new(-round,2,4));
	}
	public bool ShouldBeDisabled = false;
	public Rectangle Area;
	public int Round;
	public int BetweenRoundCountdown;
	public bool RoundIsInProgress;
	public Point PointOfInterest;
	public int WhoAmI;
	protected sealed override void Register()
	{
		ModTypeLookup<EnemyGauntlet>.Register(this);
	}
	private void MakeDebugBox(Vector2 topLeft, Vector2 size, Color color)
	{
		var tex = TextureAssets.MagicPixel;
		var p = VanillaParticles.RequestFadingParticle();
		p.SetBasicInfo(tex, new Rectangle(0, 0, 1, 1), Vector2.Zero, topLeft);
		p.SetTypeInfo(60);
		p.FadeInNormalizedTime = 0.1f;
		p.FadeOutNormalizedTime = 0.1f;
		p.ColorTint = color * 0.25f;
		p.Scale = size;
		p._origin = Vector2.Zero;
		ParticleRenderers.AfterWorld.Add(p);
	}
	public void Begin(Rectangle area, Point POI)
	{
		if (DebugMode)
		{
			MakeDebugBox(area.TopLeft() * 16, area.Size() * 16, Color.Blue);
			MakeDebugBox(POI.ToWorldCoordinates(0,0), Vector2.One * 32, Color.Yellow);
		}

		PointOfInterest = POI;
		Area = area;
		BetweenRoundCountdown = 60;
		Round = 0;
		bool addedSuccessfully = false;
		for (int i = 0; i < EnemyGauntletSystem.Gauntlets.Length; i++)
		{
			if(EnemyGauntletSystem.Gauntlets[i] == null)
			{
				addedSuccessfully = true;
				this.WhoAmI = i;
				EnemyGauntletSystem.Gauntlets[i] = this;
				break;
			}
		}
		if (!addedSuccessfully)
		{
			Main.NewText("Wait for another enemy gauntlet to end before starting this one.", new Color(200,32,255));
		}
	}
	private void Search(Rectangle area, Point start, ref List<Point> validPoints)
	{
		if (start.X < area.Left || start.X > area.Right || start.Y < area.Top || start.Y > area.Bottom) return;
		if (validPoints.Contains(start)) return;
		if ((Main.tileSolid[Main.tile[start].TileType] || TileID.Sets.RoomNeeds.CountsAsDoor.Contains<int>(Main.tile[start].TileType)) && Main.tile[start].HasTile) return;
		validPoints.Add(start);

		Search(area, start + new Point(1, 0), ref validPoints);
		Search(area, start + new Point(-1, 0), ref validPoints);
		Search(area, start + new Point(0, 1), ref validPoints);
		Search(area, start + new Point(0, -1), ref validPoints);
	}
	private List<Point> FloodFillPointsInArea(Rectangle area, Point start)
	{
		List<Point> points = new List<Point>();
		Search(area, start, ref points);

		if (DebugMode)
			foreach( Point p in points)
				MakeDebugBox(p.ToWorldCoordinates(0, 0), Vector2.One * 16, Color.Magenta);

		return points;
	}
	public virtual void Victory()
	{
		//Main.tile[PointOfInterest].TileFrameX -= 36;
		//Main.tile[PointOfInterest + new Point(1,0)].TileFrameX -= 36;
		//Main.tile[PointOfInterest + new Point(0, 1)].TileFrameX -= 36;
		//Main.tile[PointOfInterest + new Point(1, 1)].TileFrameX -= 36;
	}
	private void StartRound()
	{
		int portalType = ModContent.NPCType<EnemyGauntletPortal>();
		Round++;
		if (Round > TotalRounds)
		{
			Victory();
			ShouldBeDisabled = true;
			return;
		}
		BetweenRoundCountdown = 40;
		if (DebugMode)
			Main.NewText("Started Round " + $"{Round}");
		List<Point> ValidPoints = FloodFillPointsInArea(Area, PointOfInterest);

		List<GauntletMonster> Monsters = new();
		GetMonsters(ref Monsters, Round);
		for (int i = 0; i < Monsters.Count; i++)
		{
			if(!Monsters[i].FindSpawnLocations(ValidPoints, out var Points))
				continue;
			for (int x = 0; x < Monsters[i].Amount; x++)
			{
				int r = Main.rand.Next(Points.Count);
				int spawnerType = Monsters[i].SpawnerType;
				Vector2 pos = Points[r].ToWorldCoordinates(0, 0);
				if (spawnerType == -1)
					spawnerType = portalType;

				if (spawnerType == 0)
				{
					NPC n = NPC.NewNPCDirect(NPC.GetSource_None(), pos, Main.rand.Next(Monsters[i].Enemies),0);
					n.GetGlobalNPC<EnemyGauntletNPC>().AssignedGauntlet = WhoAmI;
					if (Monsters[i].Buff > 0)
						n.AddBuff((int)Monsters[i].Buff, 6000);
					if (Main.netMode == NetmodeID.Server && n.whoAmI < 200)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, n.whoAmI);
					}
				}
				else
				{
					var spawner = ModContent.GetModNPC(spawnerType);
					if (spawner is EnemyGauntletEnemySpawner eges)
						eges.SpawnSpawner(pos, Monsters[i], WhoAmI);
				}
				ValidPoints.RemoveAt(r);
				Points.RemoveAt(r);
			}
		}
	}
	public void Update()
	{
		RoundIsInProgress = false;
		foreach (NPC n in Main.ActiveNPCs) // Determine if any enemies are alive
		{
			if(n.GetGlobalNPC<EnemyGauntletNPC>().AssignedGauntlet == WhoAmI)
			{
				RoundIsInProgress = true;
				break;
			}
		}
		if (!RoundIsInProgress) // Coundown to start the next round
		{
			if(DebugMode)
				Main.NewText(BetweenRoundCountdown);
			BetweenRoundCountdown--;
			if (BetweenRoundCountdown <= 0)
			{
				StartRound();
			}
		}
	}
	public bool IsPlayerInside(Player player)
	{
		return player.Hitbox.Intersects(new Rectangle(Area.X * 16, Area.Y * 16, Area.Width * 16, Area.Height * 16));
	}
}
public class EnemyGauntletSystem : ModSystem
{
	public static EnemyGauntlet[] Gauntlets = new EnemyGauntlet[5];
	public override void PreUpdateInvasions()
	{
		for(int i = 0; i < Gauntlets.Length; i++)
		{
			if (Gauntlets[i] == null)
				continue;
			Gauntlets[i].Update();
			if (Gauntlets[i].ShouldBeDisabled)
			{
				foreach(Player p in Main.ActivePlayers)
				{
					EnemyGauntletPlayer egp = p.GetModPlayer<EnemyGauntletPlayer>();
					if (egp.AssignedGauntlet == Gauntlets[i].WhoAmI)
						egp.AssignedGauntlet = -1;
				}
				Gauntlets[i] = null;
				i--;
			}
		}
	}
	public override void ResetNearbyTileEffects()
	{
		GauntletTileImmunity.ArenaRectangles.Clear();
		int tile = ModContent.TileType<EnemyGauntletChest>();
		foreach(var c in Main.chest)
		{
			if (c != null && Main.tile[c.x, c.y].TileType == tile && EnemyGauntletChest.IsADangerousChest(c.x,c.y))
				GauntletTileImmunity.ArenaRectangles.Add(EnemyGauntletChest.GetArenaArea(c.x,c.y));
		}
	}
}
public class GauntletTileImmunity : GlobalTile
{
	public static List<Rectangle> ArenaRectangles = new();

	private bool InArena(int i, int j)
	{
		if (EnemyGauntlet.DebugMode)
			return false;
		foreach (var r in ArenaRectangles)
		{
			if (r.Contains(i, j))
			{
				return true;
			}
		}
		return false;
	}

	public override bool CanPlace(int i, int j, int type)
	{
		if (InArena(i, j))
			return false;
		return base.CanPlace(i, j, type);
	}
	public override bool CanKillTile(int i, int j, int type, ref bool blockDamaged)
	{
		if (InArena(i, j))
			return false;
		return base.CanKillTile(i, j, type, ref blockDamaged);
	}
	public override bool CanExplode(int i, int j, int type)
	{
		if (InArena(i, j))
			return false;
		return base.CanExplode(i,j,type);
	}
	public override void KillTile(int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem)
	{
		if (InArena(i, j))
		{
			Dust d = Dust.NewDustDirect(new Vector2(i * 16, j * 16), 16, 16, DustID.WitherLightning);
			d.noGravity = true;
			d.velocity = Vector2.Zero;
		}
	}
}

public class EnemyGauntletNPC : GlobalNPC
{
	public override bool InstancePerEntity => true;
	public int AssignedGauntlet = -1;
	public override void OnSpawn(NPC npc, IEntitySource source)
	{
		if(source is EntitySource_Parent i && i.Entity is NPC n)
		{
			AssignedGauntlet = n.GetGlobalNPC<EnemyGauntletNPC>().AssignedGauntlet;
		}
	}
	public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
	{
		binaryWriter.Write((short)AssignedGauntlet);
	}
	public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
	{
		AssignedGauntlet = binaryReader.ReadInt16();
	}
}
public class EnemyGauntletPlayer : ModPlayer
{
	public int AssignedGauntlet = -1;
	public override void ResetEffects()
	{
		EnemyGauntlet.DebugMode = false;
		for(int i = 0; i < EnemyGauntletSystem.Gauntlets.Length; i++)
		{
			if (EnemyGauntletSystem.Gauntlets[i] != null && EnemyGauntletSystem.Gauntlets[i].IsPlayerInside(Player))
			{
				AssignedGauntlet = i;
				break;
			}
		}
		if (AssignedGauntlet > -1)
		{
			EnemyGauntlet gauntlet = EnemyGauntletSystem.Gauntlets[AssignedGauntlet];
			if (gauntlet == null)
			{
				AssignedGauntlet = -1;
				return;
			}
			if(!gauntlet.IsPlayerInside(Player))
			{
				Player.AddBuff(BuffID.WitheredWeapon, 2, true);
				Player.lifeRegen -= 50;
			}
		}
	}
}
