float4x4 World;
float4x4 ViewProjection;

struct VSInput
{
	float4 Position : POSITION;
	float3 Normal : NORMAL;
	float2 TextureCoordinate : TEXCOORD0;
};

struct VSOutput
{
	float4 Position : SV_Position;
	float4 PosCopy : TEXCOORD0;
};

VSOutput MainVS(VSInput input)
{
	VSOutput output;

	float4 worldPosition = mul(float4(input.Position.xyz, 1.0), World);
	output.Position = mul(worldPosition, ViewProjection);
	output.PosCopy = output.Position;

	return output;
}

float4 MainPS(VSOutput input) : SV_Target
{
	float depth = input.PosCopy.z / input.PosCopy.w;
	return float4(depth, 0.0, 0.0, 1.0);
}

technique Depth
{
	pass Pass0
	{
		VertexShader = compile vs_3_0 MainVS();
		PixelShader = compile ps_3_0 MainPS();
	}
}
