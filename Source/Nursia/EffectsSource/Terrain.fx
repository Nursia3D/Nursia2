float4x4 World;
float4x4 WorldViewProjection;
float3 LightDirection;
float3 LightColor;
float3 AmbientLightColor;
float4 FogVector;
float3 FogColor;
float4 DebugTint;
float2 Repeat0;
float2 Repeat1;
float2 Repeat2;
float2 Repeat3;
float4 BlendMask0;
float4 BlendMask1;
float4 BlendMask2;
float4 BlendMask3;
float4 Tint0;
float4 Tint1;
float4 Tint2;
float4 Tint3;

Texture2D PaintTexture0;
Texture2D PaintTexture1;
Texture2D PaintTexture2;
Texture2D PaintTexture3;
Texture2D SplatTexture;

sampler2D PaintSampler0 = sampler_state
{
	Texture = <PaintTexture0>;
	MinFilter = Linear;
	MagFilter = Linear;
	MipFilter = Linear;
	AddressU = Wrap;
	AddressV = Wrap;
};

sampler2D PaintSampler1 = sampler_state
{
	Texture = <PaintTexture1>;
	MinFilter = Linear;
	MagFilter = Linear;
	MipFilter = Linear;
	AddressU = Wrap;
	AddressV = Wrap;
};

sampler2D PaintSampler2 = sampler_state
{
	Texture = <PaintTexture2>;
	MinFilter = Linear;
	MagFilter = Linear;
	MipFilter = Linear;
	AddressU = Wrap;
	AddressV = Wrap;
};

sampler2D PaintSampler3 = sampler_state
{
	Texture = <PaintTexture3>;
	MinFilter = Linear;
	MagFilter = Linear;
	MipFilter = Linear;
	AddressU = Wrap;
	AddressV = Wrap;
};

sampler2D SplatSampler = sampler_state
{
	Texture = <SplatTexture>;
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
	float4 splat = tex2D(SplatSampler, input.TextureCoordinate);
	float3 rgb =
		tex2D(PaintSampler0, input.TextureCoordinate * Repeat0).rgb * Tint0.rgb * dot(splat, BlendMask0)
		+ tex2D(PaintSampler1, input.TextureCoordinate * Repeat1).rgb * Tint1.rgb * dot(splat, BlendMask1)
		+ tex2D(PaintSampler2, input.TextureCoordinate * Repeat2).rgb * Tint2.rgb * dot(splat, BlendMask2)
		+ tex2D(PaintSampler3, input.TextureCoordinate * Repeat3).rgb * Tint3.rgb * dot(splat, BlendMask3);

	float3 normal = normalize(input.WorldNormal);
	float3 lightDir = normalize(-LightDirection);
	float diffuse = saturate(dot(normal, lightDir));
	rgb = AmbientLightColor * rgb + LightColor * rgb * diffuse;
	rgb = lerp(rgb, FogColor, input.FogFactor);
	rgb = lerp(rgb, DebugTint.rgb, DebugTint.a);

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
