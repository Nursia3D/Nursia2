#include "Include/Constants.fxh"

float4x4 World;
float4x4 ViewProjection;

#ifdef SKINNED
float4x3 Bones[MAX_BONES];
#endif

struct VSInput
{
	float4 Position : POSITION;
	float3 Normal : NORMAL;
	float2 TextureCoordinate : TEXCOORD0;
#ifdef SKINNED
	float4 BlendWeights : BLENDWEIGHT;
	int4 BlendIndices : BLENDINDICES;
#endif
#ifdef INSTANCED
	float4x3 ModelInstance : BLENDWEIGHT;
#endif
};

struct VSOutput
{
	float4 Position : SV_Position;
	float4 PosCopy : TEXCOORD0;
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

#ifdef INSTANCED
	position = float4(mul(position, input.ModelInstance).xyz, 1.0);
#endif

	float4 worldPosition = mul(position, World);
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
