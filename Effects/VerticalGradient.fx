sampler TextureSampler : register(s0);
float Offset;
float4 Color1;
float4 Color2;
float GlyphHeight;
float TextureHeight;

float4 ChangePixel(float4 color : COLOR0, float2 texCoord : TEXCOORD0) : COLOR0
{
    float4 tex = tex2D(TextureSampler, texCoord);
    return tex * lerp(Color1, Color2, pow(clamp((texCoord.y - 0.15) * 3, 0, 1),2)) * color;
}

technique PixelChange
{
	pass Pass0
	{
		PixelShader = compile ps_3_0 ChangePixel();
	}
}