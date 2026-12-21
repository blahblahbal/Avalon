using Avalon.Core;
using Daybreak.Common.Features.Rarities;
using Daybreak.Common.Rendering;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace Avalon.Rarities;

public class PostMoonlordRarities
{
	public abstract class GradientRarity : ModRarity, IRarityTextRenderer
	{
		public virtual Color Color1 => Color.White;
		public virtual Color Color2 => Color.Black;
		public virtual int OutlineBrightness => 0;
		public override Color RarityColor => Color.White;
		public void RenderText(SpriteBatch sb, DynamicSpriteFont font, string text, Vector2 position, Color color, float rotation, Vector2 origin, Vector2 scale, SpriteEffects effects, RarityDrawContext drawContext, float maxWidth = -1, float spread = 2)
		{
			Vector2 size = font.MeasureString(text);
			var target = RenderTargetPool.Shared.Rent(Main.instance.GraphicsDevice, (int)size.X + 2, (int)size.Y);
			sb.End(out var ss);
			using (target.Scope(true, Color.Transparent))
			{
				sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, ss.SamplerState, ss.DepthStencilState, ss.RasterizerState, null, Matrix.Identity);
				ChatManager.DrawColorCodedString(sb, font, text, Vector2.Zero, color, 0, Vector2.Zero, Vector2.One, maxWidth);
				sb.End();
			}
			var shader = AssetReferences.Effects.VerticalGradient.CreatePass0();
			shader.Parameters.Color1 = Color1.ToVector4();
			shader.Parameters.Color2 = Color2.ToVector4();
			shader.Parameters.TexCoordOffset = -0.15f;
			shader.Parameters.TexCoordMultiplier = 3;
			shader.Parameters.Power = 2;
			shader.Apply();
			sb.Begin(ss with { CustomEffect = shader.Shader });
			for (int i = 0; i < 4; i++)
			{
				sb.Draw(target.Target, position + new Vector2(spread, 0).RotatedBy(i * MathHelper.PiOver2) * scale, null, new Color(OutlineBrightness, OutlineBrightness, OutlineBrightness), rotation, origin, scale, effects, 0);
			}
			sb.Draw(target.Target, position, null, Color.White, rotation, origin, scale, effects, 0);
			RenderTargetPool.Shared.Return(target);
			sb.End();
			sb.Begin(ss);
		}
	}
	public class Azure_12 : ModRarity
	{
		public override Color RarityColor => new Color(0, 100, 255);

		public override int GetPrefixedRarity(int offset, float valueMult)
		{
			switch (offset)
			{
				case < -1: return ItemRarityID.Red;
				case -1: return ItemRarityID.Purple;
				case 0: return Type;
				case 1: return ModContent.RarityType<Magenta_13>();
				case > 1: return ModContent.RarityType<Teal_14>();
			}
		}
	}
	public class Magenta_13 : ModRarity 
	{
		public override Color RarityColor => new Color(255, 0, 255);

		public override int GetPrefixedRarity(int offset, float valueMult)
		{
			switch (offset)
			{
				case < -1: return ItemRarityID.Purple;
				case -1: return ModContent.RarityType<Azure_12>();
				case 0: return Type;
				case 1: return ModContent.RarityType<Teal_14>();
				case > 1: return ModContent.RarityType<Flame_15>();
			}
		}
	}
	public class Teal_14 : ModRarity
	{
		public override Color RarityColor => new Color(0, 255, 140);

		public override int GetPrefixedRarity(int offset, float valueMult)
		{
			switch (offset)
			{
				case < -1: return ModContent.RarityType<Azure_12>();
				case -1: return ModContent.RarityType<Magenta_13>();
				case 0: return Type;
				case 1: return ModContent.RarityType<Flame_15>();
				case > 1: return ModContent.RarityType<Curse_16>();
			}
		}
	}
	public class Flame_15 : GradientRarity
	{
		public override Color Color1 => new Color(255, 220, 64);
		public override Color Color2 => new Color(255, 64, 0);
		public override int GetPrefixedRarity(int offset, float valueMult)
		{
			switch (offset)
			{
				case < -1: return ModContent.RarityType<Azure_12>();
				case -1: return ModContent.RarityType<Magenta_13>();
				case 0: return Type;
				case 1: return ModContent.RarityType<Flame_15>();
				case > 1: return ModContent.RarityType<Curse_16>();
			}
		}
	}
	public class Curse_16 : GradientRarity
	{
		public override Color Color1 => new Color(255, 255, 0);
		public override Color Color2 => new Color(0, 120, 32);
		public override int GetPrefixedRarity(int offset, float valueMult)
		{
			switch (offset)
			{
				case < -1: return ModContent.RarityType<Teal_14>();
				case -1: return ModContent.RarityType<Flame_15>();
				case 0: return Type;
				case 1: return ModContent.RarityType<Ocean_17>();
				case > 1: return ModContent.RarityType<Oblivion_18>();
			}
		}
	}
	public class Ocean_17 : GradientRarity
	{
		public override Color Color1 => new Color(128, 255, 255);
		public override Color Color2 => new Color(0, 80, 255);
		public override int GetPrefixedRarity(int offset, float valueMult)
		{
			switch (offset)
			{
				case < -1: return ModContent.RarityType<Flame_15>();
				case -1: return ModContent.RarityType<Curse_16>();
				case 0: return Type;
				case 1: return ModContent.RarityType<Oblivion_18>();
				case > 1: return ModContent.RarityType<Oblivion_18>();
			}
		}
	}
	public class Oblivion_18 : GradientRarity
	{
		public override int OutlineBrightness => 48;
		public override Color Color1 => new Color(255, 32, 64);
		public override Color Color2 => new Color(128, 64, 255);
		public override int GetPrefixedRarity(int offset, float valueMult)
		{
			switch (offset)
			{
				case < -1: return ModContent.RarityType<Curse_16>();
				case -1: return ModContent.RarityType<Ocean_17>();
				case 0: return Type;
				case 1: return ModContent.RarityType<Silver_19>();
				case > 1: return ModContent.RarityType<Gold_20>();
			}
		}
	}
	public class Silver_19 : GradientRarity
	{
		public override int OutlineBrightness => 90;
		public override Color Color1 => Color.White;
		public override Color Color2 => new Color(90,110,128);
		public override int GetPrefixedRarity(int offset, float valueMult)
		{
			switch (offset)
			{
				case < -1: return ModContent.RarityType<Ocean_17>();
				case -1: return ModContent.RarityType<Oblivion_18>();
				case 0: return Type;
				case 1: return ModContent.RarityType<Gold_20>();
				case > 1: return ModContent.RarityType<Gold_20>();
			}
		}
	}
	public class Gold_20 : GradientRarity
	{
		public override int OutlineBrightness => 90;
		public override Color Color1 => new Color(255,230,64);
		public override Color Color2 => new Color(148, 100, 32);
		public override int GetPrefixedRarity(int offset, float valueMult)
		{
			switch (offset)
			{
				case < -1: return ModContent.RarityType<Oblivion_18>();
				case -1: return ModContent.RarityType<Silver_19>();
				case 0: return Type;
				case 1: return Type; //ModContent.RarityType<BlueGradient_17>();
				case > 1: return Type; //ModContent.RarityType<BlueGradient_17>();
			}
		}
	}
	public class Ultrablivion_Final : ModRarity, IRarityTextRenderer
	{
		public override Color RarityColor => Color.White;
		public void RenderText(SpriteBatch sb, DynamicSpriteFont font, string text, Vector2 position, Color color, float rotation, Vector2 origin, Vector2 scale, SpriteEffects effects, RarityDrawContext drawContext, float maxWidth = -1, float spread = 2)
		{
			Vector2 size = font.MeasureString(text);
			var target = RenderTargetPool.Shared.Rent(Main.instance.GraphicsDevice, (int)size.X + 2, (int)size.Y);
			sb.End(out var ss);
			using (target.Scope(true, Color.Transparent))
			{
				sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, ss.SamplerState, ss.DepthStencilState, ss.RasterizerState, null, Matrix.Identity);
				ChatManager.DrawColorCodedString(sb, font, text, Vector2.Zero, color, 0, Vector2.Zero, Vector2.One, maxWidth);
				sb.End();
			}


			var shader = AssetReferences.Effects.VerticalGradient.CreatePass0();
			shader.Parameters.Color1 = Vector4.UnitW;
			shader.Parameters.Color2 = new Vector4(0.5f,0,0,1);
			shader.Parameters.TexCoordOffset = 0;
			shader.Parameters.TexCoordMultiplier = 2;
			shader.Parameters.Power = 2;
			shader.Apply();
			sb.Begin(ss with { CustomEffect = shader.Shader });
			for (int i = 0; i < 4; i++)
			{
				sb.Draw(target.Target, position + (Main.rand.NextVector2CircularEdge(4,2) + Vector2.UnitX * target.Target.Width / 2) * scale, null, Color.Black * 0.5f, rotation + Main.rand.NextFloat(-0.1f,0.1f), origin + Vector2.UnitX * target.Target.Width / 2, scale, effects, 0);
				sb.Draw(target.Target, position + new Vector2(spread, 0).RotatedBy(i * MathHelper.PiOver2) * scale, null, Color.White, rotation, origin, scale, effects, 0);
			}
			sb.End();
			sb.Begin(ss);
			sb.Draw(target.Target, position, null, new Color(0.7f, 0.3f, 1f).MultiplyRGB(color), rotation, origin, scale, effects, 0);
			RenderTargetPool.Shared.Return(target);
		}
	}
}
