float4x4 WorldViewProjection;
float4 DiffuseColor;
float4 FogVector;
float3 FogColor;

struct VSInput
{
	float4 Position : POSITION;
};

struct VSOutput
{
	float4 Position : SV_Position;
	float FogFactor : TEXCOORD0;
};

VSOutput MainVS(VSInput input)
{
	VSOutput output;

	output.Position = mul(input.Position, WorldViewProjection);
	output.FogFactor = saturate(dot(input.Position, FogVector));

	return output;
}

float4 MainPS(VSOutput input) : SV_Target
{
	float3 rgb = lerp(DiffuseColor.rgb, FogColor, input.FogFactor);
	return float4(rgb, DiffuseColor.a);
}

technique Unlit
{
	pass Pass0
	{
		VertexShader = compile vs_3_0 MainVS();
		PixelShader = compile ps_3_0 MainPS();
	}
}
