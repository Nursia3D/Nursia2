#include "Include/Constants.fxh"

float4x4 World;
float4x4 ViewProjection;
float3 CameraPosition;
float3 SunDirection;
float3 SunColor;
float3 WaterTint;
float3 WaterColor;
float3 SkyHorizonColor;
float3 SkyZenithColor;
float ElapsedTime;
float WaveStrength;
float SpecularPower;
float NearPlane;
float FarPlane;
float EdgeFactor;
float MurkinessStart;
float MurkinessFactor;
float NormalTiling;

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

Texture2D ScreenMap;
sampler2D ScreenSampler = sampler_state
{
	Texture = <ScreenMap>;
	MinFilter = Linear;
	MagFilter = Linear;
	MipFilter = None;
	AddressU = Clamp;
	AddressV = Clamp;
};

Texture2D NormalMap;
sampler2D NormalSampler = sampler_state
{
	Texture = <NormalMap>;
	MinFilter = Linear;
	MagFilter = Linear;
	MipFilter = None;
	AddressU = Wrap;
	AddressV = Wrap;
};

struct VSInput
{
	float4 Position : POSITION;
	float3 Normal : NORMAL;
	float2 TextureCoordinate : TEXCOORD0;
};

struct VSOutput
{
	float4 Position : SV_Position;
	float3 WorldPosition : TEXCOORD0;
	float3 Normal : TEXCOORD1;
	float4 ScreenPos : TEXCOORD2;
	float4 PosCopy : TEXCOORD3;
};

VSOutput MainVS(VSInput input)
{
	VSOutput output;

	float4 worldPosition = mul(float4(input.Position.xyz, 1.0), World);
	float4 clip = mul(worldPosition, ViewProjection);
	output.Position = clip;
	output.PosCopy = clip;
	output.WorldPosition = worldPosition.xyz;
	output.Normal = input.Normal;
	output.ScreenPos = float4(
		clip.x * 0.5 + clip.w * 0.5,
		-clip.y * 0.5 + clip.w * 0.5,
		0.0,
		clip.w);

	return output;
}

float3 ComputeWaterNormal(float2 p, float t)
{
	float2 uv1 = p * NormalTiling + float2(t * 0.055, t * 0.035);
	float2 uv2 = float2(p.y, -p.x) * (NormalTiling * 1.37) + float2(-t * 0.041, t * 0.061);
	float3 n1 = tex2D(NormalSampler, uv1).xyz * 2.0 - 1.0;
	float3 n2 = tex2D(NormalSampler, uv2).xyz * 2.0 - 1.0;
	float3 n = n1 + n2;

	return normalize(float3(n.x * WaveStrength, n.z, n.y * WaveStrength));
}

float Edge(float depth)
{
	return 2.0 * NearPlane * FarPlane / (FarPlane + NearPlane - (2.0 * depth - 1.0) * (FarPlane - NearPlane));
}

float4 MainPS(VSOutput input) : SV_Target
{
	float3 normal = ComputeWaterNormal(input.WorldPosition.xz, ElapsedTime);
	float3 viewDir = normalize(CameraPosition - input.WorldPosition);
	float ndotv = saturate(dot(normal, viewDir));

	float fresnel = 0.02 + 0.98 * pow(1.0 - ndotv, 5.0);
	float3 sunDir = normalize(SunDirection);
	float3 reflectedDir = reflect(-viewDir, normal);

	float3 skyReflection = lerp(
		SkyHorizonColor,
		SkyZenithColor,
		pow(saturate(reflectedDir.y), SKY_GRADIENT_EXPONENT));
	float sunSpecular = pow(saturate(dot(reflectedDir, sunDir)), SpecularPower);
	float3 reflected = skyReflection + SunColor * sunSpecular;

	float2 screenUV = input.ScreenPos.xy / input.ScreenPos.w;
	float sceneDepth = tex2D(SceneDepthSampler, screenUV).r;
	float floorDistance = Edge(sceneDepth);
	float waterDistance = Edge(input.PosCopy.z / input.PosCopy.w);
	float waterDepth = floorDistance - waterDistance;
	float alpha = clamp(waterDepth / EdgeFactor, 0.0, 1.0);

	float3 refractColor = tex2D(ScreenSampler, screenUV).rgb * WaterTint;

	float murkiness = exp((waterDepth - MurkinessStart) * -(MurkinessFactor / 10.0));
	murkiness = 1.0 - saturate(murkiness);
	refractColor = lerp(refractColor, WaterColor, murkiness);

	float3 color = lerp(refractColor, reflected, fresnel);

	return float4(saturate(color), alpha);
}

technique Water
{
	pass Pass0
	{
		VertexShader = compile vs_3_0 MainVS();
		PixelShader = compile ps_3_0 MainPS();
	}
}
