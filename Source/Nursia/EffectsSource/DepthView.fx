float MaxDepth;
float NearPlane;
float FarPlane;

Texture2D SceneDepthMap;

sampler2D SceneDepthSampler = sampler_state
{
	Texture = <SceneDepthMap>;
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
	float depth = tex2D(SceneDepthSampler, input.ScreenUv).r;
	float viewDistance = NearPlane * FarPlane / (FarPlane - depth * (FarPlane - NearPlane));
	float value = depth > 0.0001 ? saturate(1.0 - viewDistance / max(MaxDepth, 0.001)) : 0.0;
	return float4(value, value, value, 1.0);
}

technique DepthView
{
	pass Pass0
	{
		VertexShader = compile vs_3_0 MainVS();
		PixelShader = compile ps_3_0 MainPS();
	}
}
