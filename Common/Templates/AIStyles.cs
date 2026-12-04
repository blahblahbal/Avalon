using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;

namespace Avalon.Common.Templates;

public static class AIStyles
{
	public static void Slime(NPC npc, bool forceAggro = false, float jumpFrequency = 1, int jumpTimer = -1000)
	{
		//bool flag2 = false;
		if (npc.ai[0] == -999f)
		{
			npc.frame.Y = 0;
			npc.frameCounter = 0.0;
			npc.rotation = 0f;
			return;
		}
		bool aggroed = forceAggro;
		if (!aggroed && (!Main.dayTime || npc.life != npc.lifeMax || (double)npc.position.Y > Main.worldSurface * 16.0 || Main.slimeRain))
		{
			aggroed = true;
		}
		if (npc.ai[2] > 1f)
		{
			npc.ai[2] -= 1f;
		}
		if (npc.wet)
		{
			if (npc.collideY)
			{
				npc.velocity.Y = -2f;
			}
			if (npc.velocity.Y < 0f && npc.ai[3] == npc.position.X)
			{
				npc.direction *= -1;
				npc.ai[2] = 200f;
			}
			if (npc.velocity.Y > 0f)
			{
				npc.ai[3] = npc.position.X;
			}
			if (npc.velocity.Y > 2f)
			{
				npc.velocity.Y *= 0.9f;
			}
			npc.velocity.Y -= 0.5f;
			if (npc.velocity.Y < -4f)
			{
				npc.velocity.Y = -4f;
			}
			if (npc.ai[2] == 1f && aggroed)
			{
				npc.TargetClosest();
			}
		}
		npc.aiAction = 0;
		if (npc.ai[2] == 0f)
		{
			npc.ai[0] = -100f;
			npc.ai[2] = 1f;
			npc.TargetClosest();
		}
		if (npc.velocity.Y == 0f)
		{
			if (npc.collideY && npc.oldVelocity.Y != 0f && Collision.SolidCollision(npc.position, npc.width, npc.height))
			{
				npc.position.X -= npc.velocity.X + (float)npc.direction;
			}
			if (npc.ai[3] == npc.position.X)
			{
				npc.direction *= -1;
				npc.ai[2] = 200f;
			}
			npc.ai[3] = 0f;
			if (npc.ai[1] == 3609f)
			{
				if (npc.direction < 0)
				{
					npc.velocity.X -= 0.1f;
				}
				else
				{
					npc.velocity.X += 0.1f;
				}
				npc.velocity.X = Utils.Clamp(npc.velocity.X, -2.5f, 2.5f);
			}
			else
			{
				npc.velocity.X *= 0.8f;
				if ((double)npc.velocity.X > -0.1 && (double)npc.velocity.X < 0.1)
				{
					npc.velocity.X = 0f;
				}
			}
			if (aggroed)
			{
				npc.ai[0] += 1f;
			}
			npc.ai[0] += jumpFrequency;
			float num54 = jumpTimer;
			int num55 = 0;
			if (npc.ai[0] >= 0f)
			{
				num55 = 1;
			}
			if (npc.ai[0] >= num54 && npc.ai[0] <= num54 * 0.5f)
			{
				num55 = 2;
			}
			if (npc.ai[0] >= num54 * 2f && npc.ai[0] <= num54 * 1.5f)
			{
				num55 = 3;
			}
			if (num55 > 0)
			{
				npc.netUpdate = true;
				if (aggroed && npc.ai[2] == 1f)
				{
					npc.TargetClosest();
				}
				if (num55 == 3)
				{
					npc.velocity.Y = -8f;
					
					npc.velocity.X += 3 * npc.direction;

					npc.ai[0] = -200f;
					npc.ai[3] = npc.position.X;
				}
				else
				{
					npc.velocity.Y = -6f;
					npc.velocity.X += 2 * npc.direction;
					npc.ai[0] = -120f;
					if (num55 == 1)
					{
						npc.ai[0] += num54;
					}
					else
					{
						npc.ai[0] += num54 * 2f;
					}
				}
			}
			else if (npc.ai[0] >= -30f)
			{
				npc.aiAction = 1;
			}
		}
		else if (npc.target < 255 && ((npc.direction == 1 && npc.velocity.X < 3f) || (npc.direction == -1 && npc.velocity.X > -3f)))
		{
			if (npc.collideX && Math.Abs(npc.velocity.X) == 0.2f)
			{
				npc.position.X -= 1.4f * (float)npc.direction;
			}
			if (npc.collideY && npc.oldVelocity.Y != 0f && Collision.SolidCollision(npc.position, npc.width, npc.height))
			{
				npc.position.X -= npc.velocity.X + (float)npc.direction;
			}
			if ((npc.direction == -1 && (double)npc.velocity.X < 0.01) || (npc.direction == 1 && (double)npc.velocity.X > -0.01))
			{
				npc.velocity.X += 0.2f * (float)npc.direction;
			}
			else
			{
				npc.velocity.X *= 0.93f;
			}
		}
	}
}
