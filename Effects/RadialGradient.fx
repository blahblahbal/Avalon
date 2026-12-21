sampler TextureSampler : register(s0);
float Offset;
float4 Color1;
float4 Color2;
float2 Center;
float2 TextureSize;
float MaxDistance;
float MinDistance;
float Power;

float4 ChangePixel(float4 color : COLOR0, float2 texCoord : TEXCOORD0) : COLOR0
{
    float4 tex = tex2D(TextureSampler, texCoord);
    float2 adjustedCoords = texCoord * TextureSize;
	
    float distance = sqrt(pow(Center.x - adjustedCoords.x, 2) + pow(Center.y - adjustedCoords.y, 2));
	//(clamp(distance, MaxDistance, MinDistance) - MinDistance) / (MaxDistance - MinDistance)
    float distanceDiff = MaxDistance - MinDistance;

    float lerpVal = clamp(distance - MinDistance, 0, distanceDiff) / distanceDiff;
    
    if (Power <= 0)
    {
        return tex * color * lerp(Color1, Color2, lerpVal);
    }
    else
    {
        return tex * color * lerp(Color1, Color2, pow(lerpVal, Power));
    }
}

technique PixelChange
{
	pass Pass0
	{
		PixelShader = compile ps_3_0 ChangePixel();
	}
}