using Avalon.Core;
using Daybreak.Common.Rendering;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Avalon.Items.Accessories.Hardmode;

public class ForsakenRelic : ModItem
{
	public override void SetDefaults()
	{
		Item.DefaultToAccessory();
		Item.rare = ItemRarityID.Yellow;
		Item.value = Item.sellPrice(0, 2);
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		var p = player.GetModPlayer<ForsakenRelicVisuals>();
		if (!p.Active)
		{
			float effectiveness = 1f;
			bool immune = player.immune;
			if(!immune)
			{
				for (int i = 0; i < player.hurtCooldowns.Length; i++)
				{
					if (player.hurtCooldowns[i] > 0)
					{
						if (i == ImmunityCooldownID.TileContactDamage)
						{
							p.Weakened = true;
							effectiveness = 0.33f;
						}
						immune = true;
						break;
					}
				}
			}

			if (immune)
			{
				Dust d = Dust.NewDustDirect(player.position, player.width, player.height, DustID.GoldCoin);
				d.noGravity = true;
				player.GetCritChance(DamageClass.Generic) += 7 * effectiveness;
				player.GetDamage(DamageClass.Generic) += 0.25f * effectiveness;
				p.Active = true;
			}
		}
	}
}
public class ForsakenRelicVisuals : ModPlayer
{
	public bool Active = false;
	public bool Weakened = false;
	public override void ResetEffects()
	{
		Active = false;
		Weakened = false;
	}
	public override void Load()
	{
		On_PlayerDrawLayers.DrawPlayer_RenderAllLayers += On_PlayerDrawLayers_DrawPlayer_RenderAllLayers;
	}

	private void On_PlayerDrawLayers_DrawPlayer_RenderAllLayers(On_PlayerDrawLayers.orig_DrawPlayer_RenderAllLayers orig, ref PlayerDrawSet drawinfo)
	{
		orig(ref drawinfo);
		var p = drawinfo.drawPlayer.GetModPlayer<ForsakenRelicVisuals>();
		if (drawinfo.shadow == 0 && p.Active)
		{
			var target = ScreenspaceTargetPool.Shared.Rent(Main.instance.GraphicsDevice);
			Main.spriteBatch.End(out var ss);

			Vector2 og_itemLocation = drawinfo.drawPlayer.itemLocation;
			drawinfo.drawPlayer.itemLocation = Vector2.Zero;
			int og_immuneAlpha = drawinfo.drawPlayer.immuneAlpha;
			drawinfo.drawPlayer.immuneAlpha = 0;
			int og_heldProj = drawinfo.drawPlayer.heldProj;
			drawinfo.drawPlayer.heldProj = -1;
			using (target.Scope(true, Color.Transparent))
			{
				Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.Transform);

				PlayerDrawSet drawInfo = default(PlayerDrawSet);
				List<DrawData> _drawData = new();
				List<int> _dust = new();
				List<int> _gore = new();
				drawinfo.drawPlayer.itemLocation = Vector2.Zero;
				drawInfo.BoringSetup(drawinfo.drawPlayer, _drawData, _dust, _gore, drawinfo.Position, 0, drawinfo.rotation, drawinfo.rotationOrigin);
				PlayerLoader.ModifyDrawInfo(ref drawInfo);

				foreach (var layer in PlayerDrawLayerLoader.GetDrawLayers(drawInfo))
				{
					layer.DrawWithTransformationAndChildren(ref drawInfo);
				}

				Terraria.DataStructures.PlayerDrawLayers.DrawPlayer_TransformDrawData(ref drawInfo);
				PlayerLoader.TransformDrawData(ref drawInfo);
				orig(ref drawInfo);
				Main.spriteBatch.End();
			}
			drawinfo.drawPlayer.immuneAlpha = og_immuneAlpha;
			drawinfo.drawPlayer.itemLocation = og_itemLocation;
			drawinfo.drawPlayer.heldProj = og_heldProj;
			var shader = AssetReferences.Effects.ForsakenRelic.CreatePass0();
			shader.Parameters.uTime = (float)Main.timeForVisualEffects;
			shader.Apply();
			Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, shader.Shader, Matrix.Identity);
			Main.spriteBatch.Draw(target.Target, Vector2.Zero, p.Weakened ? Color.Wheat * 0.5f : Color.White);
			Main.spriteBatch.End();
			Main.spriteBatch.Begin(ss);
			ScreenspaceTargetPool.Shared.Return(target);
		}
	}

	private static bool _skipThisTransform = false;
	public override void TransformDrawData(ref PlayerDrawSet drawInfo)
	{
		//if (!Active || _skipThisTransform || drawInfo.headOnlyRender || drawInfo.drawPlayer.isDisplayDollOrInanimate)
		//	return;
		//if (Player.immune && drawInfo.shadow == 0)
		//{
		//	var target = ScreenspaceTargetPool.Shared.Rent(Main.instance.GraphicsDevice);
		//	Main.spriteBatch.End(out var ss);
		//	_skipThisTransform = true;
		//	using (target.Scope(true, Color.Transparent))
		//	{
		//		Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null, Main.Transform);
		//		Main.PlayerRenderer.DrawPlayer(Main.Camera, drawInfo.drawPlayer, drawInfo.Position, drawInfo.rotation, drawInfo.rotationOrigin, 0.01f, 1);
		//		Main.spriteBatch.End();
		//	}
		//	Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, Main.Rasterizer, null, Matrix.Identity);
		//	Main.spriteBatch.Draw(target.Target, Vector2.One * 16, Color.Red);
		//	Main.spriteBatch.End();
		//	ScreenspaceTargetPool.Shared.Return(target);

		//	_skipThisTransform = false;
		//	Main.spriteBatch.Begin(ss);
		//}
	}
}
