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

struct VSInput
{
	float4 Position : POSITION;
	float2 TextureCoordinate : TEXCOORD0;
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

	output.Position = mul(input.Position, WorldViewProjection);
	output.TextureCoordinate = input.TextureCoordinate;
	output.FogFactor = saturate(dot(input.Position, FogVector));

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
