# M10 A03：原文件定义反查与直接静态处置

[原组](checklist-001.md#a03-task) · [原簇](a03-solid-inventory.md#a03-solid-support) · [生产与失败](a03-ne01-brush-production-delta.md) · [存储期、pass 与 K3](a03-ne01-shader-pass-and-candidate.md)。本页独立说明反查范围，复用逐键证据，不重读或复制已核源码定义。

| 反查起点 | 回账范围 | 处置 |
|---|---|---|
| `core/api/api_brush.cpp:1–1081`、`core/api/api_brush.h:1–559` | [首片＋十窗至两文件 EOF](a03-remainder-tenth-window.md#a03-located-reconciliation) → [P40 明细矩阵](a03-p40-shader-placement-reconciliation.md#a03-finite-key-reconciliation) → [P01–P40 独立签名框](checklist-001.md#a03-task) | 43 个 CPP＋27 个头内显式体；各含一条独立 `DBG` 键（CPP:458、头:231），跨窗闭合体只计一次。 |
| A03b 的五对宏调用点 | [P40 矩阵的调用点与分包](a03-p40-shader-placement-reconciliation.md#a03-finite-key-reconciliation) → P03–P05、P20/P26/P28/P33、P34–P40 内各签名框 | 五类各 6 个分配＋3 个 COM，计 30＋15；同一位置的标量／数组／placement 及三条 COM 逐签名区分。宏体所含声明、共享宏源/被调体、计量数据和重复包含均不另计。 |

**双向结果：** 原文件原始定义（物理路径＋完整限定签名＋局部条件）减签名框 **0**；反向从每个签名框经 P40 回原窗及宏体，签名框减原定义 **0**，重复 **0**。115／115 仅指两文件及其可确定的类内宏文本；新增定位／Reviewed **0／0**。M10 有限账 652／652 不变，不推全模块有效方法分母。支持路径与候选不进入原定义集合。

**闭合边界：** 五类原画刷的有界生产、失败、首末持有及存储期直边均已处置（含数组／placement 的限定负证、Shader span 失败不等同正常释放）；没有未处置的已列直边，不把负证写成不存在调用。K3 有界回查不增本地 `CandidateOnly` 或已确认问题；候选全集及跨侧等价的差集不报零。有效 PCH/宏/SDK、生成与链接绑定、x86/x64 布局和槽位是产物待证；实际执行、异常路径、清理时序及运行期可达性是另行授权待证。原 A03-NE01 不销项，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一动态](../../reviews/m01-av/index.md#m10-module-static-verification-next)。