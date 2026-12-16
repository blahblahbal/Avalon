sampler TextureSampler : register(s0);
float uTime;

float4 ChangePixel(float4 color : COLOR0, float2 texCoord : TEXCOORD0) : COLOR0
{
    float4 tex = tex2D(TextureSampler, texCoord);
    float gray = (tex.r * 0.2126) + (tex.g * 0.7152) + (tex.b * 0.0722);
    float light = sin((uTime * 0.3f) + (gray * 6.28)) * 0.5 + 0.5;
    return float4(light * 2, pow(light, 2) * 1.5, pow(light, 3) * 1.25, light) * tex.a * color;
}

technique PixelChange
{
	pass Pass0
	{
		PixelShader = compile ps_3_0 ChangePixel();
	}
}