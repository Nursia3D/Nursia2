float4x4 World;
float4x4 WorldViewProjection;
float3 LightDirection;
float3 LightColor;
float3 AmbientLightColor;
float4 FogVector;
float3 FogColor;
float2 Layer0Repeat;
float2 Layer1Repeat;
float2 Layer2Repeat;
float4 Layer1BlendMask;
float4 Layer2BlendMask;

Texture2D Layer0Texture;
Texture2D Layer1Texture;
Texture2D Layer2Texture;
Texture2D Layer1BlendTexture;
Texture2D Layer2BlendTexture;

sampler2D Layer0Sampler = sampler_state
{
	Texture = <Layer0Texture>;
	MinFilter = Linear;
	MagFilter = Linear;
	MipFilter = Linear;
	AddressU = Wrap;
	AddressV = Wrap;
};

sampler2D Layer1Sampler = sampler_state
{
	Texture = <Layer1Texture>;
	MinFilter = Linear;
	MagFilter = Linear;
	MipFilter = Linear;
	AddressU = Wrap;
	AddressV = Wrap;
};

sampler2D Layer2Sampler = sampler_state
{
	Texture = <Layer2Texture>;
	MinFilter = Linear;
	MagFilter = Linear;
	MipFilter = Linear;
	AddressU = Wrap;
	AddressV = Wrap;
};

sampler2D Layer1BlendSampler = sampler_state
{
	Texture = <Layer1BlendTexture>;
	MinFilter = Linear;
	MagFilter = Linear;
	MipFilter = Linear;
	AddressU = Clamp;
	AddressV = Clamp;
};

sampler2D Layer2BlendSampler = sampler_state
{
	Texture = <Layer2BlendTexture>;
	MinFilter = Linear;
	MagFilter = Linear;
	MipFilter = Linear;
	AddressU = Clamp;
	AddressV = Clamp;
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
	float3 WorldNormal : TEXCOORD1;
	float2 TextureCoordinate : TEXCOORD2;
	float FogFactor : TEXCOORD3;
};

VSOutput MainVS(VSInput input)
{
	VSOutput output;

	output.Position = mul(input.Position, WorldViewProjection);
	output.WorldPosition = mul(input.Position, World).xyz;
	output.WorldNormal = mul(input.Normal, (float3x3)World);
	output.TextureCoordinate = input.TextureCoordinate;
	output.FogFactor = saturate(dot(input.Position, FogVector));

	return output;
}

float4 MainPS(VSOutput input) : SV_Target
{
	float3 rgb = tex2D(Layer0Sampler, input.TextureCoordinate * Layer0Repeat).rgb;

	float blend = saturate(dot(
		tex2D(Layer1BlendSampler, input.TextureCoordinate),
		Layer1BlendMask));
	rgb = lerp(rgb, tex2D(Layer1Sampler, input.TextureCoordinate * Layer1Repeat).rgb, blend);

	blend = saturate(dot(
		tex2D(Layer2BlendSampler, input.TextureCoordinate),
		Layer2BlendMask));
	rgb = lerp(rgb, tex2D(Layer2Sampler, input.TextureCoordinate * Layer2Repeat).rgb, blend);

	float3 normal = normalize(input.WorldNormal);
	float3 lightDir = normalize(-LightDirection);
	float diffuse = saturate(dot(normal, lightDir));
	rgb = AmbientLightColor * rgb + LightColor * rgb * diffuse;
	rgb = lerp(rgb, FogColor, input.FogFactor);

	return float4(rgb, 1.0);
}

technique Terrain
{
	pass Pass0
	{
		VertexShader = compile vs_3_0 MainVS();
		PixelShader = compile ps_3_0 MainPS();
	}
}
