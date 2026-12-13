# M08 S14 ShaderGen C++ 输出链（静态整组）

<a id="s14-code-generator-review"></a>

[原队列 Q／CA](../../plans/m08-device/queue-002.md#L24) · [S14a/b](../../inventory/m08-device/files-003.md#L35-L36)。读至 [CPP 383][cpp] 与 [头 80][hdr] 文件末；下表十条是 S14a 全部显式定义，S14b 仅声明/字段。`sc_szTitle` 是共有输出前言数据，不计方法。无配对重键、无本地条件方法或新增 methodId。

| S14a 已审键、行 | 静态合同 |
| --- | --- |
| `CCodeGen::CCodeGen()` 24–30 | 两输出文件和设备为空，字节计数清零。 |
| `CCodeGen::~CCodeGen()` 39–51 | 给已有 CPP 附计数，按存在性关闭两文件，释放设备引用。 |
| `Initialize(const char *, const char *)` 61–93 | 顺序以文本写模式打开 CPP、头文件，再取 fake device；前置失败返回，已打开文件由析构收尾；成功写前言和包含/pragma。 |
| `CompileEffect(const WCHAR *, const char *)` 122–159 | 借用效果名，加载 effect，再发射；无自定义宏、include、pool 或 flags；共同清理释放 effect，打印并释放编译诊断，返回原 HRESULT。 |
| `WriteEffect()` 170–188 | 读效果描述后按索引遍历 technique，句柄检查或子调用失败停止。 |
| `WriteTechnique()` 199–215 | 读 technique 描述后按索引遍历 pass，同样遇错停。 |
| `WritePass()` 226–245 | 取 pass 描述，仅为非空 shader 指针发射，先 PS 再 VS。 |
| `WritePixelShader()` 255–285 | 写 PS 数组定义及配对 extern，以 effect、technique、pass 命名后交给 DWORD 写出器。 |
| `WriteVertexShader()` 296–326 | 同一合同，使用 VS 指针及 VS 名字前缀。 |
| `WriteDwordArray(const DWORD *)` 338–382 | 按 D3DX 报告的字节数转 DWORD 数量、每行至多六项，输出后累计原字节数。 |

文本写入/关闭返回值不进入 HRESULT，失败没有回滚部分输出；不能把成功返回解释为两份文件均完整落盘。直接生产边：[工具项目列入 `codegen.cpp`][project]，但 [main][main] 中 `CCodeGen` 初始化已注释，实际源码选择 `CResourceGen` 并派发四份文字效果；S15 fake device、S16 RC 生成、S17 工具绑定各留原组。十键静态 Reviewed，完整本地差集为空；不认定历史输出当前被消费，不核 SDK、项目生效、产物、运行或 CA 候选。

[cpp]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/ShaderGen/CodeGen.cpp#L1-L383
[hdr]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/ShaderGen/CodeGen.h#L1-L80
[main]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/ShaderGen/main.cpp#L20-L38
[project]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/ShaderGen/shadergen.nativeproj#L23
