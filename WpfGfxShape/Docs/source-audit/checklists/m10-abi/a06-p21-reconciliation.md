# A06-P21 有限显式键双向对账

Owner `M10-S2-A06` · [领取](a06-p20-shared-support.md#next-scope) · [物理清单 A06](../../inventory/m10-abi/files-001.md#L23-L24) · [queue A06](../../plans/m10-abi/queue-001.md#L17) · [签名账](checklist-001.md#a06-task) · [权威账](index.md#a06-local) · [动态](../../reviews/m01-av/index.md#m10-a06-p21-next)。

<a id="evidence"></a>

物理两文件均有显式定义。按定位窗正查原键及独立勾选，再按 P13–P19 的审查键反查同一定位窗；下表行内按 review 分列，行号继承列中的 fileId，不把跨窗签名、声明配对或复用证据重计。

| 定位窗 | A06a 行号 → review | A06b 行号 → review |
|---|---|---|
| [P01](a06-p01-first-location.md#evidence) | 29→P17 | 30/31→P17，42/47→P18 |
| [P02](a06-p02-second-location.md#evidence) | 87/107/130→P18，145→P16 | 111→P18，116→P13，121/126/131→P16 |
| [P03](a06-p03-third-location.md#evidence) | 164/187→P16 | 无新增 |
| [P04](a06-p04-fourth-location.md#evidence) | 220/254→P16，282→P15，302→P19 | — |
| [P05](a06-p05-fifth-location.md#evidence) | 326/359→P15 | — |
| [P06](a06-p06-sixth-location.md#evidence) | 391/422/440→P15 | — |
| [P07](a06-p07-seventh-location.md#evidence) | 479→P18，512/538→P19 | — |
| [P08](a06-p08-eighth-location.md#evidence)／[P09](a06-p09-ninth-location.md#evidence) | 仅延续同体，均无新增 | — |
| [P10](a06-p10-tenth-location.md#evidence) | 557→P14 | — |
| [P11](a06-p11-shader-location.md#evidence) | 761→P13 | — |
| [P12](a06-p12-source-tail.md#evidence) | 889/995→P13，917→P14，943→P16，1010→P17 | 仅回核 |

正向 26+9=35，反向 P13–P19 分别 4+2+6+9+4+7+3=35。有限集合两向差集、重复键、缺签名审查路径均为 0；+0／+0。共享包含、计量和六个潜在宏展开体只回挂 [P20](a06-p20-shared-support.md#evidence)，不计显式键；本对账没有验收有效配置或候选映射。P13–P20 各自保有 `A06-NE01`–`A06-NE08`，既有外组待证不转移。A06 有限显式账闭合，仍 `PendingExpansion`，正式方法分母 `Unknown / MethodInventoryIncomplete`；组、模块、全局正式门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next-scope"></a>

唯一后继 A07-P01：按 [queue A07](../../plans/m10-abi/queue-001.md#L18) 和[物理清单](../../inventory/m10-abi/files-001.md#L25-L26)，仅盘点 `api_lights.cpp`（A07a）、`api_lights.h`（A07b）各 :1–80（不足至 EOF）。显式定义、声明、宏和截断体分开；不迁移 A06 待证或调用边计数。
