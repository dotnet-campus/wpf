# M08 H80／H81 · A／CA：文字着色器 ID 与 RC 声明

<a id="h80-h81-text-shader-resource-review"></a>

[队列](../../plans/m08-device/queue-001.md#L80-L81) · [H80 组](checklist-004.md#h80-task) · [H81 组](checklist-004.md#h81-task) · [权威结转](index.md#h80-h81-text-shader-resource-local)

M08 保留两个原物理键：[H80／NE](../../inventory/m08-device/files-002.md#L83) 是 `core/hw/Shaders.h`，[H81／D](../../inventory/m08-device/files-003.md#L13) 是 `core/hw/Shaders.rc`。两文件 L10–19 的注释自述为自动生成，指向 `Shaders` 下的 `.fx`、`ShaderGen.exe` 与 `ShaderGen/main.cpp`；这是来源线索，不是版本、生成可重现性或豁免证明。H80 全文 L1–39 只有注释和 16 个数值宏，无函数定义；H81 只核 L1–24 的前言和首条声明／起始括号，以及全文件中匹配的声明行，不读取 `RCDATA` 载荷。已核声明层不含 C++ 方法定义，不对未读内容或正式分母作零方法裁定。

## 16 个符号逐项对照

每格按同一列的后缀对应一个 H80 ID 和一条 H81 同名 `RCDATA`；名称统一为 `g_PixelShader_Text{变体}_{后缀}_P0`。

| 变体 | [H80 宏行][id] | ID（CTSB／GSSB／CTTB／GSTB） | [H81 声明行][rc]（同序） |
| --- | --- | --- | --- |
| 11A | 23–26 | 100／101／102／103 | 23／33／41／55 |
| 11L | 27–30 | 104／105／106／107 | 69／79／87／102 |
| 20A | 31–34 | 108／109／110／111 | 117／134／146／166 |
| 20L | 35–38 | 112／113／114／115 | 186／203／215／235 |

匹配到的 16 条声明与 16 个宏按符号一一对应，未见重名、重号或缺对；结论仅限文字着色器声明表，不是最终资源集合的唯一性证明。

## 文本引用链与停止点

- **RC 侧：** [H24 `hw.rc`:8–11][hwrc] 先包含 H80，再包含 H81；H81 声明以 H80 的宏名为资源名。后两条 include 是 `ShaderAssemblies` 子目录的效果 ID 和 RC，属另一条链，不和文字 ID 合账。H24 仅回链，不重计。
- **C++ 侧：** [H57 `d3drenderstate.cpp`:45][consumer-include] 包含本地 PCH；[H78 `precomp.hpp`:77][pch] 拼写为 `"shaders.h"`，与 H80 库存名仅大小写不同，实际头解析待证。[`CD3DRenderState::InitPixelShaders`:1623–1678][consumer] 用 `m_fDrawTextUsingPS20` 选 20／11，再按 `m_alphaTextureFormat == D3DFMT_L8` 选 L，否则选 A。四个分支各按 `PXS_CTSB`、`PXS_GSSB`、`PXS_CTTB`、`PXS_GSTB` 为对应槽赋值；L1666 断言数组大小匹配；L1668–1673 逐槽将选中 ID 和输出地址传给 [H02 `CreatePixelShaderFromResource`][api]。到调用为止，不展开实现，也不重计 H57／H02。
- **构建待证留原组：** [H25 项目声明][project]列出 PCH、`ResourceCompile` 项 `hw.rc` 及包含目录，[链接输入][link]列出 `$(IntermediateOutputPath)hw.res`。有效 PCH/RC 头解析（含大小写）、生成来源、各配置资源编译与链接嵌入、最终模块中 ID/type 与运行时绑定、CA 候选映射及验收均 `NeedsEvidence`；H80/H81 各保留对应证据缺口，跨组配置留 H25/H78/H79，S03/S04 另属效果链。后续在另获授权时核对有效项目／包含解析和链接资源清单，再按 ID 对照生产消费，不据文本声明推定产物或执行结果。

本批只交付声明支持，不读载荷、发射、漏洞或利用；不新增方法定义键。正式门与验收状态不动。

[id]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/Shaders.h#L23-L38
[rc]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/Shaders.rc#L23
[hwrc]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.rc#L8-L11
[consumer-include]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3drenderstate.cpp#L45
[pch]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/precomp.hpp#L77
[consumer]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3drenderstate.cpp#L1623-L1678
[api]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.h#L340-L343
[project]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.vcxproj#L42-L59
[link]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.vcxproj#L131-L135