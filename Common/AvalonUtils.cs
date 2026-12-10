using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Avalon.Common;
public static class AvalonUtils
{
	public static Color PlayerBuffAndEffectColor(ref PlayerDrawSet drawInfo, Color color)
	{
		float num13 = color.R / 255f;
		float num14 = color.G / 255f;
		float num15 = color.B / 255f;
		float num16 = color.A / 255f;
		var drawPlayer = drawInfo.drawPlayer;

		if (drawPlayer.poisoned)
		{

			num13 *= 0.65f;
			num15 *= 0.75f;
		}
		if (drawPlayer.venom)
		{
			num14 *= 0.45f;
			num13 *= 0.75f;
		}
		if (drawPlayer.onFire)
		{
			num15 *= 0.6f;
			num14 *= 0.7f;
		}
		if (drawPlayer.onFire3)
		{
			num15 *= 0.6f;
			num14 *= 0.7f;
		}
		if (drawPlayer.drippingSlime)
		{
			num13 *= 0.8f;
			num14 *= 0.8f;
		}
		if (drawPlayer.drippingSparkleSlime)
		{
			num13 *= 0.94f;
			num14 *= 0.82f;
		}
		if (drawPlayer.ichor)
			num15 = 0f;
		if (drawPlayer.burned)
		{
			num13 = 1f;
			num15 *= 0.6f;
			num14 *= 0.7f;
		}
		if (drawPlayer.onFrostBurn)
		{
			num13 *= 0.5f;
			num14 *= 0.7f;
		}
		if (drawPlayer.onFrostBurn2)
		{
			num13 *= 0.5f;
			num14 *= 0.7f;
		}
		if (drawPlayer.onFire2)
		{
			num15 *= 0.6f;
			num14 *= 0.7f;
		}
		if (drawPlayer.noItems)
		{
			num14 *= 0.8f;
			num13 *= 0.65f;
		}

		if (drawPlayer.blind)
		{
			num14 *= 0.65f;
			num13 *= 0.7f;
		}

		if (drawPlayer.bleed)
		{
			num14 *= 0.9f;
			num15 *= 0.9f;
		}
		if (drawPlayer.stinky) //&& FocusHelper.AllowPlayerToEmitEffects)
		{
			num13 *= 0.7f;
			num15 *= 0.55f;
		}
		if (drawPlayer.slowOgreSpit) //&& FocusHelper.AllowPlayerToEmitEffects)
		{
			num13 *= 0.6f;
			num15 *= 0.45f;
		}
		if (drawPlayer.witheredArmor) //&& FocusHelper.AllowPlayerToEmitEffects)
		{
			num14 *= 0.5f;
			num13 *= 0.75f;
		}
		bool fullBright = false;
		PlayerLoader.DrawEffects(drawInfo, ref num13, ref num14, ref num15, ref num16, ref fullBright);
		return new Color(num13, num14, num15, num16);
	}
	public static Color PlayerGlowColor(ref PlayerDrawSet drawInfo, Color color)
	{
		return PlayerBuffAndEffectColor(ref drawInfo, drawInfo.drawPlayer.GetImmuneAlpha(color, drawInfo.shadow));
	}
	public static Rectangle SingleFrameHelmetSourceRect(Player p)
	{
		return new Rectangle(0, 2 - (int)Main.OffsetsPlayerHeadgear[(p.bodyFrame.Y / p.bodyFrame.Height)].Y, p.bodyFrame.Width, p.bodyFrame.Height);
	}
	public static bool SolidCollisionWithFunctionalTopSurfaceDetection(Vector2 Position, int Width, int Height, bool acceptTopSurfaces)
	{
		int value = (int)(Position.X / 16f) - 1;
		int value2 = (int)((Position.X + (float)Width) / 16f) + 2;
		int value3 = (int)(Position.Y / 16f) - 1;
		int value4 = (int)((Position.Y + (float)Height) / 16f) + 2;
		int num = Utils.Clamp(value, 0, Main.maxTilesX - 1);
		value2 = Utils.Clamp(value2, 0, Main.maxTilesX - 1);
		value3 = Utils.Clamp(value3, 0, Main.maxTilesY - 1);
		value4 = Utils.Clamp(value4, 0, Main.maxTilesY - 1);
		Vector2 vector = default(Vector2);
		for (int i = num; i < value2; i++)
		{
			for (int j = value3; j < value4; j++)
			{
				Tile tile = Main.tile[i, j];
				if (tile == null || !tile.active() || tile.inActive())
				{
					continue;
				}

				bool flag = Main.tileSolid[tile.type] && !Main.tileSolidTop[tile.type];
				if (acceptTopSurfaces && Main.tileSolidTop[tile.type])
				{
					TileObjectData tileObjectData = TileObjectData.GetTileData(tile);
					if (tileObjectData != null && tileObjectData.Height != 1)
					{
						flag |= tile.TileFrameY == 0;
					}
					else
					{
						flag = true;
					}
				}

				if (flag)
				{
					vector.X = i * 16;
					vector.Y = j * 16;
					int num2 = 16;
					if (tile.halfBrick())
					{
						vector.Y += 8f;
						num2 -= 8;
					}

					if (Position.X + (float)Width > vector.X && Position.X < vector.X + 16f && Position.Y + (float)Height > vector.Y && Position.Y < vector.Y + (float)num2)
					{
						return true;
					}
				}
			}
		}

		return false;
	}
	public static Vector2 FindVelocityForGravityAffectedThing(Vector2 StartPosition, Vector2 TargetPosition, float gravity, int TimeUntilHit)
	{
		return new Vector2(
			(TargetPosition.X - StartPosition.X) / TimeUntilHit,
			((TargetPosition.Y - StartPosition.Y) / TimeUntilHit) - (gravity / 2f * TimeUntilHit)
			);
	}
	/// <summary>
	/// Finds the closest floor below a point in the world. If it can't find anything it'll return the lowest spot it could check.
	/// </summary>
	public static Vector2 FindFloorBelowIgnoringSolidTops(Vector2 pointPoisition, int maxCheckTileDistance)
	{
		int num = (int)pointPoisition.X / 16;
		int num2 = (int)pointPoisition.Y / 16;
		for (int i = 0; i < maxCheckTileDistance; i++)
		{
			if ((Main.tileSolid[Main.tile[num, num2 + i].TileType] && !Main.tileSolidTop[Main.tile[num, num2 + i].TileType] && Main.tile[num, num2 + i].HasTile && !Main.tile[num, num2 + i].IsActuated) || !WorldGen.InWorld(num, num2 + i, 5))
			{
				return new Vector2(num * 16 + 8, (num2 + i) * 16);
			}
		}
		return new Vector2(num * 16 + 8, (num2 + maxCheckTileDistance) * 16);
	}
	public static Vector2 FindFloorBelow(Vector2 pointPoisition, int maxCheckTileDistance)
	{
		int num = (int)pointPoisition.X / 16;
		int num2 = (int)pointPoisition.Y / 16;
		for (int i = 0; i < maxCheckTileDistance; i++)
		{
			if ((Main.tileSolid[Main.tile[num, num2 + i].TileType] && Main.tile[num, num2 + i].HasTile && !Main.tile[num, num2 + i].IsActuated) || !WorldGen.InWorld(num, num2 + i, 5))
			{
				return new Vector2(num * 16 + 8, (num2 + i) * 16);
			}
		}
		return new Vector2(num * 16 + 8, (num2 + maxCheckTileDistance) * 16);
	}

	/// <param name="velocity"></param>
	/// <param name="position"></param>
	/// <param name="baseSpeed"></param>
	/// <param name="rotation"></param>
	/// <param name="maxRotUnsigned"></param>
	/// <param name="ammoExtraShootSpeed"></param>
	/// <param name="random"></param>
	/// <returns>
	/// <paramref name="velocity"/> rotated by the specified <paramref name="rotation"/>, adjusted based on the magnitude of <paramref name="velocity"/> in comparison to the provided <paramref name="baseSpeed"/> + <paramref name="ammoExtraShootSpeed"/>.
	/// </returns>
	public static Vector2 GetShootSpread(Vector2 velocity, Vector2 position, float baseSpeed, double rotation, float addMagnitude = 0, float ammoExtraShootSpeed = 0, bool random = false, double maxRotUnsigned = Math.PI / 4)
	{
		if (velocity == Vector2.Zero || velocity.Length() + addMagnitude <= 0) return Vector2.Zero;

		Vector2 rotatedBy(Vector2 input, double angle) => random ? input.RotatedByRandom(angle) : input.RotatedBy(angle);

		baseSpeed += ammoExtraShootSpeed;

		Vector2 m = Main.MouseWorld - position;
		float radius = velocity.Length();
		float baseRadius = baseSpeed;
		float distModBase = baseRadius / m.Length();
		Vector2 velBase = m * distModBase;
		Vector2 velBaseRotated = velBase.RotatedBy(rotation);

		// intersect stuff
		float velBaseRotatedDistSquared = Vector2.DistanceSquared(velBase, velBaseRotated);
		float a = (velBaseRotatedDistSquared - MathF.Pow(radius, 2f) + MathF.Pow(-radius, 2f)) / (2f * -radius); // dunno what to name this
		float h = MathF.Sqrt(velBaseRotatedDistSquared - MathF.Pow(a, 2f)); // dunno what to name this either
		float x = radius + a;
		float y = -h;

		if (float.IsNaN(x) || float.IsNaN(y)) // the intersection can be NaN if baseSpeed is sufficiently larger than the velocity
		{
			return rotatedBy(velocity + (Vector2.Normalize(velocity) * addMagnitude), maxRotUnsigned * -Math.Sign(rotation));
		}

		double newAngle = Math.Atan2(y, x) * -Math.Sign(rotation);
		Vector2 velFinal = rotatedBy(velocity + (Vector2.Normalize(velocity) * addMagnitude), (newAngle > 0 ? Math.Min(newAngle, maxRotUnsigned) : Math.Max(newAngle, -maxRotUnsigned)));
		return velFinal;
	}
	/// <summary>
	/// <see cref="float"/> <paramref name="baseSpeed"/> = <see cref="ContentSamples.ItemsByType"/>[<paramref name="baseSpeedItemID"/>].shootSpeed<br></br>
	/// <see cref="float"/> <paramref name="ammoExtraShootSpeed"/> = <paramref name="ammoExtraShootSpeedItemID"/> > 0 ? <see cref="ContentSamples.ItemsByType"/>[<paramref name="ammoExtraShootSpeedItemID"/>].shootSpeed : 0
	/// </summary>
	/// <returns>
	/// <inheritdoc cref="GetShootSpread(Vector2, Vector2, float, double, float, float, bool, double)"/><para></para>
	/// </returns>
	public static Vector2 GetShootSpread(Vector2 velocity, Vector2 position, int baseSpeedItemID, double rotation, float addMagnitude = 0, int ammoExtraShootSpeedItemID = 0, bool random = false, double maxRotUnsigned = Math.PI / 4)
	{
		return GetShootSpread(velocity, position, ContentSamples.ItemsByType[baseSpeedItemID].shootSpeed, rotation, addMagnitude, ammoExtraShootSpeedItemID > 0 ? ContentSamples.ItemsByType[ammoExtraShootSpeedItemID].shootSpeed : 0, random, maxRotUnsigned);
	}
	public static void NewTextRainbow(object o)
	{
		Main.NewText(o, Main.DiscoColor);
	}
}
