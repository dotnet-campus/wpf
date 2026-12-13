# A07-P14 有限显式键双向对账

Owner `M10-S2-A07` · [领取](a07-p13-shared-support.md#next-scope) · [物理清单](../../inventory/m10-abi/files-001.md#L25-L26) · [原队列](../../plans/m10-abi/queue-001.md#L18) · [签名账](checklist-001.md#a07-task) · [权威账](index.md#a07-local) · [动态](../../reviews/m01-av/index.md#m10-a07-p14-next)。

<a id="evidence"></a>

按盘点窗正查签名及审查证据，按审查包反查原键；表内数字继承列首的文件 ID。跨窗定义只在闭合时结转一次，声明和调用边不重计。

| 盘点窗 | A07a 行号→审查包 | A07b 行号→审查包 |
|---|---|---|
| [P01](a07-p01-first-location.md#evidence) | 35→P09 | 60→P08 |
| [P02](a07-p02-second-location.md#evidence) | 56/123→P11，101→P09 | 83/124→P08，97→P10 |
| [P03](a07-p03-third-location.md#evidence) | 156→P10，203→P09 | 164/221→P08 |
| [P04](a07-p04-fourth-location.md#evidence) | 235→P11 | 无新增 |
| [P05](a07-p05-fifth-location.md#evidence) | 285→P10，355/372→P12 | — |
| [P06](a07-p06-sixth-location.md#evidence) | 385→P09，428→P11 | — |
| [P07](a07-p07-source-tail.md#evidence) | 479→P10，518/548→P12 | — |

正向源 15、头 6；反向 [P08](a07-p08-constructors.md#evidence) 到 [P12](a07-p12-light-queries.md#evidence) 各为 5、4、4、4、4，合计 21，两向差集、重复键及缺独立签名审查路径均为 0。[P13](a07-p13-shared-support.md#evidence) 单列，A07-NE01–NE06 分属 P08–P13 保留待证；不迁移 A06 待证。+0／+0，A07 **21／21**、M10 **224／224**。有限显式账对齐不替代正式分母 `Unknown / MethodInventoryIncomplete`；A07 保持 `PendingExpansion`，正式门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next-scope"></a>

唯一后继 A08-P01（仅登记）：按 [A08 原队列](../../plans/m10-abi/queue-001.md#L19) 与[物理清单](../../inventory/m10-abi/files-001.md#L27-L28)，仅盘点 `api_mesh3d.cpp`（A08a）、`api_mesh3d.h`（A08b）各 :1–80（不足至 EOF）；显式定义、声明、宏及截断体分开，不迁移 A07 待证。