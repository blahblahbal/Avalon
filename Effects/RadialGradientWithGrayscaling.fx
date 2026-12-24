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
    float gray = (tex.r * 0.2126) + (tex.g * 0.7152) + (tex.b * 0.0722);
    float2 adjustedCoords = texCoord * TextureSize;
	
    float distance = sqrt(pow(Center.x - adjustedCoords.x, 2) + pow(Center.y - adjustedCoords.y, 2));
	//(clamp(distance, MaxDistance, MinDistance) - MinDistance) / (MaxDistance - MinDistance)
    float distanceDiff = MaxDistance - MinDistance;

    float lerpVal = clamp(distance - MinDistance, 0, distanceDiff) / distanceDiff;
    
    if (Power <= 0)
    {
        return float4(gray,gray,gray,tex.a) * color * lerp(Color1, Color2, lerpVal);
    }
    else
    {
        return float4(gray, gray, gray, tex.a) * color * lerp(Color1, Color2, pow(lerpVal, Power));
    }
}

technique PixelChange
{
	pass Pass0
	{
		PixelShader = compile ps_3_0 ChangePixel();
	}
}