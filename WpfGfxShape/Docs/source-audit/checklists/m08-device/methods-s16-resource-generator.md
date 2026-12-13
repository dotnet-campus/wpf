# M08 S16 ShaderGen 资源输出与 ID（静态整组）

<a id="s16-resource-generator-review"></a>

[原队列 Q／CA](../../plans/m08-device/queue-002.md#L26) · [S16a/b](../../inventory/m08-device/files-003.md#L39-L40)。源读至 [CPP 363][cpp]、[头 82][hdr]；头仅声明和字段，私有 `sc_szTitle` 声明不计定义，写出实际借用 S14 的前言。以下十键按 S16a 落账，无条件或同组重键。

| S16a 已审定义 | 静态合同 |
| --- | --- |
| `CResourceGen::CResourceGen()` 24–30 | 两文件与设备置空，字节计数清零。 |
| `CResourceGen::~CResourceGen()` 39–51 | 已打开的 RC 附计数并关闭，再按存在性关头文件，释放 fake device。 |
| `Initialize(const char *, const char *, UINT)` 61–93 | 先后打开 RC 和头，失败诊断并返回；取得设备后给两个流写前言，用调用者给定的 ID 起点。部分打开的文件由析构关闭。 |
| `CompileEffect(const WCHAR *, const char *)` 102–139 | 保存借用的效果名，交 D3DX 读源，以默认 flags 和空宏、include、pool 载入；成功才发射，清理时释放 effect 和诊断缓冲，返回原 HRESULT。 |
| `WriteEffect()` 150–168 | 取描述，按 technique 索引取句柄和派发，首错停止。 |
| `WriteTechnique()` 179–195 | 取描述，按 pass 索引取句柄和派发，首错停止。 |
| `WritePass()` 206–225 | 取 pass 描述，仅为非空指针写出，PS 先于 VS。 |
| `WritePixelShader()` 235–265 | RC `RCDATA` 名由 PS 前缀、效果、technique、pass 拼接；头宏同名并消耗一个连续 ID，随后写数据。 |
| `WriteVertexShader()` 276–306 | VS 前缀走同一计数器，同一个 pass 两种输出消耗两个 ID。 |
| `WriteDwordArray(const DWORD *)` 318–362 | 以 SDK 报告字节数取 DWORD 数，每行至多六条，附 `L` 写为 RC DWORD 字面量，累计 SDK 原字节数。 |

[工具入口][main]给出起点 100、两输出名及四份文字效果的派发顺序。ID 取决于实际枚举和非空 shader；没有去重、回滚、文本写入结果检查或关闭错误传播，不以成功 HRESULT 证明输出完整。与 [H80/H81 声明层](support-h80-h81-text-shader-resource.md)仅回链，不读资源载荷，不认定产物相同或有效项目会再生成。S14/S15/S17 均不重计；局部十键静态 Reviewed，S16 整组差集移出，正式门与映射留证。

[cpp]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/ShaderGen/ResourceGen.cpp#L1-L363
[hdr]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/ShaderGen/ResourceGen.h#L1-L82
[main]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/ShaderGen/main.cpp#L28-L35
