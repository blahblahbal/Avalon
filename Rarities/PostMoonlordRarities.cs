using Avalon.Core;
using Daybreak.Common.Features.Rarities;
using Daybreak.Common.Rendering;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace Avalon.Rarities;

public class PostMoonlordRarities
{
	public class GradientGreen : ModRarity, IRarityTextRenderer
	{
		public override Color RarityColor => Main.MouseTextColorReal;

		public override int GetPrefixedRarity(int offset, float valueMult)
		{
			if (offset == 1)
			{
				return ModContent.RarityType<MagentaRarity>();
			}

			else if (offset > 1)
			{
				return ModContent.RarityType<TealRarity>();
			}

			else if (offset == -1)
			{
				return ItemRarityID.Purple;
			}

			else if (offset < -1)
			{
				return ItemRarityID.Red;
			}

			return Type;
		}

		public void RenderText(SpriteBatch sb, DynamicSpriteFont font, string text, Vector2 position, Color color, float rotation, Vector2 origin, Vector2 scale, SpriteEffects effects, RarityDrawContext drawContext, float maxWidth = -1, float spread = 2)
		{
			Vector2 size = font.MeasureString(text);
			var target = RenderTargetPool.Shared.Rent(Main.instance.GraphicsDevice,(int)size.X,(int)size.Y);
			sb.End(out var ss);
			using (target.Scope(true,Color.Transparent))
			{
				sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, ss.SamplerState, ss.DepthStencilState, ss.RasterizerState, null, Matrix.Identity);
				ChatManager.DrawColorCodedString(sb, font, text, Vector2.Zero, color, 0, Vector2.Zero, Vector2.One, maxWidth);
				sb.End();
			}
			var shader = AssetReferences.Effects.VerticalGradient.CreatePass0();
			shader.Parameters.Color1 = new Vector4(1f, 1f, 0f, 1);
			shader.Parameters.Color2 = new Vector4(0, 0.8f, 0f, 1);
			shader.Parameters.Offset = 1f;
			shader.Apply();
			sb.Begin(ss with { CustomEffect = shader.Shader});
			for(int i = 0; i < 4; i++)
			{
				sb.Draw(target.Target, position + new Vector2(spread, 0).RotatedBy(i * MathHelper.PiOver2) * scale, null, Color.Black * color.A, rotation, origin, scale, effects, 0);
			}
			sb.Draw(target.Target,position,null,Color.White,rotation,origin,scale,effects,0);
			RenderTargetPool.Shared.Return(target);
			sb.End();
			sb.Begin(ss);
		}
	}
}
