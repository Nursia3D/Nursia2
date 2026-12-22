float4x4 World;
float4x4 WorldViewProjection;
float4 DiffuseColor;
float4 SpecularColor;
float SpecularPower;
float3 CameraPosition;
float3 LightDirection;
float3 LightColor;
float3 AmbientLightColor;
float4 FogVector;
float3 FogColor;

struct VSInput
{
	float4 Position : POSITION;
	float3 Normal : NORMAL;
};

struct VSOutput
{
	float4 Position : SV_Position;
	float3 WorldPosition : TEXCOORD0;
	float3 WorldNormal : TEXCOORD1;
	float FogFactor : TEXCOORD2;
};

VSOutput MainVS(VSInput input)
{
	VSOutput output;

	output.Position = mul(input.Position, WorldViewProjection);
	output.WorldPosition = mul(input.Position, World).xyz;
	output.WorldNormal = mul(input.Normal, (float3x3)World);
	output.FogFactor = saturate(dot(input.Position, FogVector));

	return output;
}

float4 MainPS(VSOutput input) : SV_Target
{
	float3 normal = normalize(input.WorldNormal);
	float3 lightDir = normalize(-LightDirection);
	float3 viewDir = normalize(CameraPosition - input.WorldPosition);
	float3 halfDir = normalize(lightDir + viewDir);

	float diffuse = saturate(dot(normal, lightDir));
	float specular = pow(saturate(dot(normal, halfDir)), max(SpecularPower, 1.0));

	float3 rgb = AmbientLightColor * DiffuseColor.rgb
		+ LightColor * (DiffuseColor.rgb * diffuse + SpecularColor.rgb * specular);
	rgb = lerp(rgb, FogColor, input.FogFactor);

	return float4(rgb, DiffuseColor.a);
}

technique BlinnPhong
{
	pass Pass0
	{
		VertexShader = compile vs_3_0 MainVS();
		PixelShader = compile ps_3_0 MainPS();
	}
}
