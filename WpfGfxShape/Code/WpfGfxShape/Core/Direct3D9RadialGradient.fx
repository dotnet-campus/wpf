sampler2D gradientRamp : register(s0);
float4 spanInfo : register(c0); // normalized radius, half texel, focus X/Y
float2 firstTexelCenter : register(c1);

float4 SampleRamp(float u, float4 coverage)
{
    return tex2D(gradientRamp, float2(u, 0.5)) * coverage;
}

float4 Centered(float2 radialPosition : TEXCOORD0, float4 coverage : COLOR0) : COLOR0
{
    return SampleRamp(max(length(radialPosition), spanInfo.y), coverage);
}

float4 Focal(float2 radialPosition : TEXCOORD0, float4 coverage : COLOR0) : COLOR0
{
    float halfTexel = spanInfo.y;
    float2 fromFirstTexel = radialPosition - firstTexelCenter;
    float2 focus = spanInfo.zw;
    float2 ray = radialPosition - focus;
    float a = dot(ray, ray);
    float b = 2.0 * dot(focus, ray);
    float cross = dot(ray, float2(focus.y, -focus.x));
    float discriminant = 4.0 * (spanInfo.x * spanInfo.x * a - cross * cross);
    float denominator = sqrt(max(discriminant, 0.0)) - b;
    float u = (2.0 * a * spanInfo.x) / denominator;
    u = u < halfTexel ? (u < 0.0 ? 1.0 - halfTexel : halfTexel) : (u > 32768.0 ? 1.0 : u);
    u = discriminant < 0.0 ? 1.0 - halfTexel : u;
    u = dot(fromFirstTexel, fromFirstTexel) < halfTexel * halfTexel ? halfTexel : u;
    return SampleRamp(u, coverage);
}
