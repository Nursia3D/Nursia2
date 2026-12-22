float4x4 WorldViewProjection;
float4 DiffuseColor;

struct VSInput
{
	float4 Position : POSITION;
};

struct VSOutput
{
	float4 Position : SV_Position;
};

VSOutput MainVS(VSInput input)
{
	VSOutput output;

	output.Position = mul(input.Position, WorldViewProjection);

	return output;
}

float4 MainPS(VSOutput input) : SV_Target
{
	return DiffuseColor;
}

technique Unlit
{
	pass Pass0
	{
		VertexShader = compile vs_3_0 MainVS();
		PixelShader = compile ps_3_0 MainPS();
	}
}
