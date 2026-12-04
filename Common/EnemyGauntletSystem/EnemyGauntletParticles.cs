using Avalon.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.Renderers;
using Terraria.ModLoader;

namespace Avalon.Common.EnemyGauntletSystem;

public struct EnemyGauntletFlameParticle
{
	private Vector2 _position;
	private Vector2 _velocity;
	public int TimeInWorld;
	public bool Active;
	private EnemySpawnPortalType _portalType;
	private int _xFrame = 0;
	private int _maxTime = 15;
	public EnemyGauntletFlameParticle()
	{
		_position = default;
		_velocity = default;
		_portalType = default;
		TimeInWorld = 0;
		Active = false;
	}
	public EnemyGauntletFlameParticle(Vector2 position, Vector2 velocity, EnemySpawnPortalType portalType, float scale = 1)
	{
		_position = position;
		_velocity = velocity;
		_portalType = portalType;
		Active = true;
		_maxTime = Main.rand.Next(10, 20);
		if (scale > 1)
			scale = 1;
		TimeInWorld = (int)(_maxTime * (1f - scale));
		switch (portalType)
		{
			default:
				_xFrame = Main.rand.Next(3);
				break;
			case EnemySpawnPortalType.Boss:
				_xFrame = Main.rand.Next(3,6);
				break;
		}
	}
	public void Draw()
	{
		var tex = AssetReferences.Assets.Textures.EnemyGauntletFlames.Asset;
		tex.Wait();
		Rectangle frame = tex.Frame(6, 6, _xFrame, (TimeInWorld * 6) / _maxTime);
		Vector2 position = new Vector2((int)_position.X / 2, (int)_position.Y / 2) * 2 - Main.screenPosition;
		Main.spriteBatch.Draw(tex.Value, position, frame,Color.White,0,frame.Size() / 2,2,SpriteEffects.None,0);
	}
	public void Update() 
	{
		TimeInWorld++;
		if (TimeInWorld > _maxTime)
			Active = false;
		_position += _velocity;
		_velocity = Utils.AngleTowards(_velocity.ToRotation(), -MathHelper.PiOver2, 0.1f).ToRotationVector2() * _velocity.Length();
		_velocity.Y -= Main.rand.NextFloat(0.05f, 0.3f);
	}
}
public class EnemyGauntletParticles : ModSystem
{
	public static EnemyGauntletFlameParticle[] particles = new EnemyGauntletFlameParticle[500];
	
	public static void Add(Vector2 position, Vector2 velocity, EnemySpawnPortalType portalType, float scale = 1f)
	{
		int oldest = 0;
		for(int i = 0; i < particles.Length; i++)
		{
			var p = particles[i];
			if (!p.Active)
			{
				particles[i] = new EnemyGauntletFlameParticle(position, velocity, portalType, scale);
				return;
			}
			else if (p.TimeInWorld > particles[oldest].TimeInWorld)
				oldest = i;
		}
		particles[oldest] = new EnemyGauntletFlameParticle(position, velocity, portalType, scale);
	}
	public override void PostUpdateDusts()
	{
		if(Main.timeForVisualEffects % 2 == 0)
		for(int i = 0; i < particles.Length; i++)
		{
			if (particles[i].Active)
				particles[i].Update();
		}
	}
	public override void PostDrawTiles()
	{
		Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, AssetReferences.Effects.Black.Asset.Value, Main.Transform);
		for (int i = 0; i < particles.Length; i++)
		{
			if (particles[i].Active)
				particles[i].Draw();
		}
		Main.spriteBatch.End();

		BlendState bs = new()
		{
			AlphaBlendFunction = BlendFunction.Max,
			ColorBlendFunction = BlendFunction.Max,
			ColorSourceBlend = Blend.SourceAlpha,
			AlphaSourceBlend = Blend.SourceAlpha,
			ColorDestinationBlend = Blend.One,
			AlphaDestinationBlend = Blend.One,
		};
		Main.spriteBatch.Begin(SpriteSortMode.Deferred, bs, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.Transform);
		for (int i = 0; i < particles.Length; i++)
		{
			if (particles[i].Active)
				particles[i].Draw();
		}
		Main.spriteBatch.End();
	}
}
