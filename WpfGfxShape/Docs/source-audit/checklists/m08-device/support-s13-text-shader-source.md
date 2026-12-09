# M08 S13 · Q／C3：文字着色器源声明与静态支撑

<a id="s13-text-shader-source-review"></a>

[原组](checklist-005.md#s13-task) · [原队列](../../plans/m08-device/queue-002.md#L23) · [四个物理键](../../inventory/m08-device/files-003.md#L31-L34) · [权威结转](index.md#s13-text-shader-source-local)

## 四变体、16 条 technique 声明

按原组内的文件键分别核对；列次为 CTSB（ClearType／纯色画刷）、GSSB（灰度／纯色画刷）、CTTB（ClearType／纹理画刷）、GSTB（灰度／纹理画刷）。每格是一个 `technique` 声明的源行；其 `P0` 内的 `PixelShader = asm` 是源内着色器块，不是独立函数或方法定义。

| 原文件键 | 源 | CTSB | GSSB | CTTB | GSTB | 源写法／输出 |
| --- | --- | ---: | ---: | ---: | ---: | --- |
| S13a | [hlslTextShaders11A.fx][11a] | 27 | 70 | 103 | 149 | `ps.1.1`，`tex`，结果留在 `r0` |
| S13b | [hlslTextShaders11L.fx][11l] | 27 | 70 | 106 | 153 | `ps.1.1`，`tex`，结果留在 `r0` |
| S13c | [hlslTextShaders20A.fx][20a] | 27 | 85 | 127 | 185 | `ps_2_0`，`texld`，显式写 `oC0` |
| S13d | [hlslTextShaders20L.fx][20l] | 27 | 85 | 127 | 185 | `ps_2_0`，`texld`，显式写 `oC0` |

纯色 CTSB 取三个覆盖样本，GSSB 取单个覆盖样本。纹理 CTTB／GSTB 同时取预乘画刷颜色与字形覆盖；11 使用纹理寄存器，20 使用显式采样器（纹理画刷 `s0`、覆盖 `s1`）。A 从 alpha 分量取覆盖；L 从亮度反映在颜色分量中的值取覆盖。上述为源内取样与输出写法，不证明实际采样器设置、混合状态或输出等价。

## 支撑回链与停止点

- [H80／H81 原声明证据](support-h80-h81-text-shader-resource.md#h80-h81-text-shader-resource-review)已有 `g_PixelShader_Text{11A|11L|20A|20L}_{CTSB|GSSB|CTTB|GSTB}_P0` 的 16 个 ID（100–115）与同名 `RCDATA`；本批只核对名称维度对应，不重复结转资源声明，也不把名称对应当成生成或载荷一致性的证明。
- 同一 H80／H81 记录中的 H57 消费边按 profile 选 11／20，按 `D3DFMT_L8` 选 L／A，分四槽交给 H02 资源入口；仅回链到已记录的文本消费，不扩审 H57／H02。有效生成与编译、发射、二进制／RC 载荷、资源嵌入与生产绑定未审；工具及资源链证据留各原组，S13 自身保留有效源到产物链、C6 候选映射和验收待证。
- 一包归 S13，分别保留四个原物理键。16 条声明不计方法，局部方法 known／原生静态 Reviewed 各 **0 → 0**；不据此裁定正式零方法分母。`PendingExpansion`、`Unknown / MethodInventoryIncomplete`、四格 `NotRun` 与 `Stage3=GlobalLocked` 不变。

[11a]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/hlslTextShaders11A.fx#L27
[11l]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/hlslTextShaders11L.fx#L27
[20a]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/hlslTextShaders20A.fx#L27
[20l]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/hlslTextShaders20L.fx#L27
