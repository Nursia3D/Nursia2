#include "Include/Constants.fxh"

float4x4 InverseViewProjection;
float3 CameraPosition;
float3 SunDirection;
float3 SunColor;
float3 ZenithColor;
float3 HorizonColor;
float3 GroundColor;
float SunSize;
float AtmosphereStrength;

struct VSInput
{
	float4 Position : POSITION;
	float2 ScreenNdc : TEXCOORD0;
};

struct VSOutput
{
	float4 Position : SV_Position;
	float2 ScreenNdc : TEXCOORD0;
};

VSOutput MainVS(VSInput input)
{
	VSOutput output;

	output.Position = float4(input.Position.xy, 1.0, 1.0);
	output.ScreenNdc = input.ScreenNdc;

	return output;
}

float4 MainPS(VSOutput input) : SV_Target
{
	float4 farWorld = mul(float4(input.ScreenNdc, 1.0, 1.0), InverseViewProjection);
	float3 ray = normalize(farWorld.xyz / farWorld.w - CameraPosition);
	float height = ray.y;

	float up = saturate(height);
	float3 sky = lerp(HorizonColor, ZenithColor, pow(up, SKY_GRADIENT_EXPONENT));
	sky = lerp(sky, GroundColor, saturate(-height * 4.0));

	float horizonBand = pow(1.0 - saturate(abs(height)), 3.0);
	sky = lerp(sky, HorizonColor, horizonBand * 0.35 * AtmosphereStrength);

	float sunDot = saturate(dot(ray, normalize(SunDirection)));
	float sunHaze = pow(sunDot, 8.0) * pow(1.0 - saturate(abs(height)), 2.0);
	sky += SunColor * sunHaze * 0.25 * AtmosphereStrength;

	float halo = pow(sunDot, 256.0) * 0.6 + pow(sunDot, 32.0) * 0.15;
	sky += SunColor * halo * AtmosphereStrength;

	float disc = smoothstep(cos(SunSize * 1.6), cos(SunSize), sunDot);
	sky = lerp(sky, SunColor * 1.4, disc);

	return float4(saturate(sky), 1.0);
}

technique Sky
{
	pass Pass0
	{
		VertexShader = compile vs_3_0 MainVS();
		PixelShader = compile ps_3_0 MainPS();
	}
}
