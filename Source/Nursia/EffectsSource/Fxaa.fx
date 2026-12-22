Texture2D SourceTexture;
float2 InverseResolution;

sampler2D SourceSampler = sampler_state
{
	Texture = <SourceTexture>;
	MinFilter = Linear;
	MagFilter = Linear;
	MipFilter = Linear;
	AddressU = Clamp;
	AddressV = Clamp;
};

static const float3 Luma = float3(0.299, 0.587, 0.114);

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
	float2 uv = input.ScreenUv;
	float2 rcp = InverseResolution;

	float3 rgbM = tex2D(SourceSampler, uv).rgb;
	float3 rgbNW = tex2D(SourceSampler, uv + float2(-1.0, -1.0) * rcp).rgb;
	float3 rgbNE = tex2D(SourceSampler, uv + float2(1.0, -1.0) * rcp).rgb;
	float3 rgbSW = tex2D(SourceSampler, uv + float2(-1.0, 1.0) * rcp).rgb;
	float3 rgbSE = tex2D(SourceSampler, uv + float2(1.0, 1.0) * rcp).rgb;

	float lumaM = dot(rgbM, Luma);
	float lumaNW = dot(rgbNW, Luma);
	float lumaNE = dot(rgbNE, Luma);
	float lumaSW = dot(rgbSW, Luma);
	float lumaSE = dot(rgbSE, Luma);

	float lumaMin = min(lumaM, min(min(lumaNW, lumaNE), min(lumaSW, lumaSE)));
	float lumaMax = max(lumaM, max(max(lumaNW, lumaNE), max(lumaSW, lumaSE)));

	float2 dir;
	dir.x = -((lumaNW + lumaNE) - (lumaSW + lumaSE));
	dir.y = (lumaNW + lumaSW) - (lumaNE + lumaSE);

	float dirReduce = max((lumaNW + lumaNE + lumaSW + lumaSE) * 0.25 * 0.125, 1.0 / 128.0);
	float rcpDirMin = 1.0 / (min(abs(dir.x), abs(dir.y)) + dirReduce);
	dir = min(float2(8.0, 8.0), max(float2(-8.0, -8.0), dir * rcpDirMin)) * rcp;

	float3 rgbA = 0.5 * (
		tex2D(SourceSampler, uv + dir * (1.0 / 3.0 - 0.5)).rgb +
		tex2D(SourceSampler, uv + dir * (2.0 / 3.0 - 0.5)).rgb);
	float3 rgbB = rgbA * 0.5 + 0.25 * (
		tex2D(SourceSampler, uv + dir * -0.5).rgb +
		tex2D(SourceSampler, uv + dir * 0.5).rgb);

	float lumaB = dot(rgbB, Luma);
	if (lumaB < lumaMin || lumaB > lumaMax)
	{
		return float4(rgbA, 1.0);
	}

	return float4(rgbB, 1.0);
}

technique Fxaa
{
	pass Pass0
	{
		VertexShader = compile vs_3_0 MainVS();
		PixelShader = compile ps_3_0 MainPS();
	}
}
