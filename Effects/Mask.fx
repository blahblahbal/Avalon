sampler TextureSampler : register(s0);
sampler Mask : register(s1);

float4 ChangePixel(float4 color : COLOR0, float2 texCoord : TEXCOORD0) : COLOR0
{
    return color * tex2D(TextureSampler, texCoord) * tex2D(Mask, texCoord).a;
}

technique PixelChange
{
    pass Pass0
    {
        PixelShader = compile ps_3_0 ChangePixel();
    }
}