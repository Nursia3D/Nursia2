#include "Include/Constants.fxh"

float4x4 WorldViewProjection;
float4 DiffuseColor;
float4 FogVector;
float3 FogColor;
Texture2D DiffuseTexture;
sampler2D DiffuseTextureSampler = sampler_state
{
	Texture = <DiffuseTexture>;
	MinFilter = Linear;
	MagFilter = Linear;
	MipFilter = Linear;
	AddressU = Wrap;
	AddressV = Wrap;
};

#ifdef SKINNED
float4x3 Bones[MAX_BONES];
#endif

struct VSInput
{
	float4 Position : POSITION;
	float2 TextureCoordinate : TEXCOORD0;
#ifdef SKINNED
	float4 BlendWeights : BLENDWEIGHT;
	int4 BlendIndices : BLENDINDICES;
#endif
};

struct VSOutput
{
	float4 Position : SV_Position;
	float2 TextureCoordinate : TEXCOORD0;
	float FogFactor : TEXCOORD1;
};

VSOutput MainVS(VSInput input)
{
	VSOutput output;
	float4 position = input.Position;

#ifdef SKINNED
	float4x3 skinning = 0;
	skinning += Bones[input.BlendIndices.x] * input.BlendWeights.x;
	skinning += Bones[input.BlendIndices.y] * input.BlendWeights.y;
	skinning += Bones[input.BlendIndices.z] * input.BlendWeights.z;
	skinning += Bones[input.BlendIndices.w] * input.BlendWeights.w;

	position = float4(mul(input.Position, skinning), 1.0);
#endif

	output.Position = mul(position, WorldViewProjection);
	output.TextureCoordinate = input.TextureCoordinate;
	output.FogFactor = saturate(dot(position, FogVector));

	return output;
}

float4 MainPS(VSOutput input) : SV_Target
{
	float4 diffuseColor = DiffuseColor * tex2D(DiffuseTextureSampler, input.TextureCoordinate);
	float3 rgb = lerp(diffuseColor.rgb, FogColor, input.FogFactor);
	return float4(rgb, diffuseColor.a);
}

technique Unlit
{
	pass Pass0
	{
		VertexShader = compile vs_3_0 MainVS();
		PixelShader = compile ps_3_0 MainPS();
	}
}
