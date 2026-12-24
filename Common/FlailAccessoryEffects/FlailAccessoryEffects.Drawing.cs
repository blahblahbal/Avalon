using Avalon.Core;
using Avalon.Data.Sets;
using Daybreak.Common.Rendering;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Avalon.Common.FlailAccessoryEffects;

public partial class FlailAccessoryEffectProjectile : GlobalProjectile
{
	public float MeteorGlowOpacity = 0;
	private static RenderTargetScope _scope;
	private static RenderTargetLease? _target = null;

	public override bool PreDrawExtras(Projectile projectile)
	{
		if (MeteorGlowOpacity > 0 || SuperchargerTimer > 0)
		{
			_target = ScreenspaceTargetPool.Shared.Rent(Main.instance.GraphicsDevice);
			Main.spriteBatch.End(out var ss);
			_scope = _target.Scope(clearColor: Color.Transparent);
			Main.spriteBatch.Begin(ss);
		}
		return base.PreDrawExtras(projectile);
	}
	private void DrawMeteorGlow(Projectile projectile, Color lightColor, Vector2 adjustedCenter, ref RenderTargetLease whiteTarget, ref SpriteBatchSnapshot ss)
	{
		bool MeteorAltColor = ProjectileSets.MeteorCrystalAlternateColor[projectile.type];

		var radial = AssetReferences.Effects.RadialGradientWithGrayscaling.CreatePass0();
		radial.Parameters.Color1 = Vector4.One;
		radial.Parameters.Color2 = Vector4.Zero;
		radial.Parameters.MaxDistance = (32 + 128 * MeteorGlowOpacity * MeteorGlowOpacity) * Main.GameZoomTarget;
		radial.Parameters.MinDistance = 32 * Main.GameZoomTarget;
		radial.Parameters.Center = adjustedCenter;
		radial.Parameters.TextureSize = _target.Target.Size();
		radial.Parameters.Power = MeteorGlowOpacity + 0.5f;
		radial.Apply();


		Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, radial.Shader, Matrix.Identity);
		Main.spriteBatch.Draw(_target.Target, Vector2.Zero, (MeteorAltColor ? Color.Gray : Color.IndianRed) * MeteorGlowOpacity);
		Main.spriteBatch.Draw(whiteTarget.Target, Vector2.Zero, (MeteorAltColor? Color.RoyalBlue : Color.OrangeRed) with { A = 0 } * MeteorGlowOpacity);
		Main.spriteBatch.Draw(_target.Target, Vector2.Zero, (MeteorAltColor ? Color.Cyan : Color.Yellow) with { A = 0 } * MeteorGlowOpacity * MeteorGlowOpacity);
		Main.spriteBatch.End();

		radial.Parameters.MaxDistance = 0.3f;
		radial.Parameters.MinDistance = 0;
		radial.Parameters.Center = Vector2.One * 0.5f;
		radial.Parameters.TextureSize = TextureAssets.MagicPixel.Size();
		radial.Parameters.Power = 0.15f;
		radial.Apply();

		Main.spriteBatch.Begin(ss with { CustomEffect = radial.Shader });
		Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, projectile.Center - Main.screenPosition, new Rectangle(0, 0, 1, 1), (MeteorAltColor ? Color.DodgerBlue : Color.OrangeRed) with { A = 0 } * MeteorGlowOpacity * 0.5f, 0, Vector2.One / 2, 128, SpriteEffects.None, 0);
		Main.spriteBatch.End();
	}
	private void DrawSupercharge(Projectile projectile, Color lightColor, Vector2 adjustedCenter, ref RenderTargetLease whiteTarget, ref SpriteBatchSnapshot ss)
	{
		float percent = SuperchargerTimer / (float)SuperchargerMaxTime;

		// the darkening
		var radial = AssetReferences.Effects.RadialGradient.CreatePass0();
		radial.Parameters.Color1 = Vector4.One;
		radial.Parameters.Color2 = Vector4.Zero;
		radial.Parameters.MaxDistance = 256 * Main.GameZoomTarget;
		radial.Parameters.MinDistance = 64 * Main.GameZoomTarget;
		radial.Parameters.Center = adjustedCenter;
		radial.Parameters.TextureSize = _target.Target.Size();
		radial.Parameters.Power = 1f;
		radial.Apply();
		Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, radial.Shader, Matrix.Identity);
		Main.spriteBatch.Draw(_target.Target, radial.Parameters.Center, null, Color.Black * percent, 0, radial.Parameters.Center, 1, SpriteEffects.None, 0);
		Main.spriteBatch.End();

		// the glowy
		radial.Parameters.MaxDistance = 128 * Main.GameZoomTarget;
		radial.Parameters.MinDistance = 48 * Main.GameZoomTarget;
		radial.Parameters.Power = 1;
		radial.Apply();
		Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, radial.Shader, Matrix.Identity);

		Main.spriteBatch.Draw(whiteTarget.Target, radial.Parameters.Center, null, Color.LightBlue with { A = 0 } * percent * percent, 0, radial.Parameters.Center, 1, SpriteEffects.None, 0);
		Main.spriteBatch.Draw(_target.Target, radial.Parameters.Center, null, Color.DodgerBlue with { A = 0 } * percent, 0, radial.Parameters.Center, 1, SpriteEffects.None, 0);
		for (int i = 0; i < 3; i++)
		{
			float amount = (float)((Main.timeForVisualEffects + i * 10f) % 30) / 30f;
			Main.spriteBatch.Draw(whiteTarget.Target, radial.Parameters.Center, null, Color.Lerp(Color.SkyBlue, Color.Blue, MathF.Pow(amount, 5)) with { A = 0 } * percent * amount * (1f - amount), 0, radial.Parameters.Center, amount * 2, SpriteEffects.None, 0);
		}
		Main.spriteBatch.End();
	}
	public override void PostDraw(Projectile projectile, Color lightColor)
	{
		if (_target != null)
		{
			_scope.Dispose();
			Main.spriteBatch.End(out var ss);
			var whiteTarget = ScreenspaceTargetPool.Shared.Rent(Main.instance.GraphicsDevice);
			using(whiteTarget.Scope(clearColor: Color.Transparent))
			{
				Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, AssetReferences.Effects.PixelChange.Asset.Value, Matrix.Identity);
				Main.spriteBatch.Draw(_target.Target, Vector2.Zero, Color.White);
				Main.spriteBatch.End();
			}

			//draw the base
			Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, null, Matrix.Identity);
			Main.spriteBatch.Draw(_target.Target, Vector2.Zero, Color.White);
			Main.spriteBatch.End();
			Vector2 adjustedCenter = (projectile.Center - Main.screenPosition).Transform(Main.Transform);

			if (MeteorGlowOpacity > 0)
			{
				DrawMeteorGlow(projectile, lightColor, adjustedCenter, ref whiteTarget, ref ss);
			}
			if (SuperchargerTimer > 0)
			{
				DrawSupercharge(projectile, lightColor, adjustedCenter, ref whiteTarget, ref ss);
			}
			Main.spriteBatch.Begin(ss);
			ScreenspaceTargetPool.Shared.Return(_target);
			ScreenspaceTargetPool.Shared.Return(whiteTarget);
		}
		_target = null;
	}
}
