Texture2D SourceMap;

sampler2D SourceSampler = sampler_state
{
	Texture = <SourceMap>;
	MinFilter = Point;
	MagFilter = Point;
	MipFilter = None;
	AddressU = Clamp;
	AddressV = Clamp;
};

struct VSInput
{
	float4 Position : POSITION;
	float2 ScreenNdc : TEXCOORD0;
};

struct VSOutput
{
	float4 Position : SV_Position;
	float2 ScreenUv : TEXCOORD0;
};

VSOutput MainVS(VSInput input)
{
	VSOutput output;

	output.Position = float4(input.Position.xy, 1.0, 1.0);
	output.ScreenUv = input.ScreenNdc * float2(0.5, -0.5) + 0.5;

	return output;
}

float4 MainPS(VSOutput input) : SV_Target
{
	return float4(tex2D(SourceSampler, input.ScreenUv).rgb, 1.0);
}

technique Blit
{
	pass Pass0
	{
		VertexShader = compile vs_3_0 MainVS();
		PixelShader = compile ps_3_0 MainPS();
	}
}
