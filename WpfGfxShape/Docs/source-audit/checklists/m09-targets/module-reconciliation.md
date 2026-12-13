# M09 模块有限文档对账

[模块权威账](index.md#module-reconciliation) · [原清单](checklist-001.md) · [原队列](../../plans/m09-targets/queue-001.md#L12-L32) · [物理库存](../../inventory/m09-targets/files-001.md#L14-L46) · [既有 C14 双向核对](../coverage-009-m09.md#逐组双向核对) · [唯一串行索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)

## 第一层：物理归属与有限交付回链

只对既有审计文档。下表用 `M09-S2-`＋组键定位原任务，按原队列顺序与物理库存、C14 逐组集合比对，并把每组连回原组及类／签名或支持入口。反查 33 个 fileId 均回原 owner 的单一组，无额外物理键。同名 PCH 分属两个目录；内部 M10 组仍属于 M09，不是 M10 ABI 模块。

| 原组 | 域 | 原 fileId | 既有类／逐签名或支持入口 | 有限已定位／Reviewed |
|---|---|---|---|---:|
| [T01](checklist-001.md#t01-task) | B | T01a, T01b | `CBaseRenderTarget`：[基础、失效、呈现及诊断](index.md#t01-local) | 14／14 |
| [T02](checklist-001.md#t02-task) | B | T02a, T02b | `CBaseSurfaceRenderTarget`：[5 基础＋6 层状态及局部捕获](index.md#t02-local)；条件支持不另计方法 | 11／11 |
| [T03](checklist-001.md#t03-task) | A | T03a, T03b | [targets PCH 文本支持](t03-pch-text-support.md#t03-pch-support) | 支持 |
| [T04](checklist-001.md#t04-task) | L | T04a, T04b | [`CRenderTargetLayer` 与 `CRenderTargetLayerStack`](index.md#t04-local)：2＋5 | 7／7 |
| [T05](checklist-001.md#t05-task) | G | T05a, T05b | [`CShapeClipperForFEB` 与 `CSnappingTask`](checklist-001.md#t05-shape-clipper-reviewed)：9＋4 | 13／13 |
| [T06](checklist-001.md#t06-t07-text-support) | A | T06 | [targets 聚合头](t06-t07-targets-text-support.md) | 支持 |
| [T07](checklist-001.md#t06-t07-text-support) | A | T07 | [targets 项目文本](t06-t07-targets-text-support.md)，与 T06 共一包，归属不合并 | 支持 |
| [M01](checklist-001.md#L105) | D | M01a, M01b | `CDesktopHWNDRenderTarget`：[初态、创建、位置尺寸、失效、呈现、属性](index.md#m01-local)：5＋4＋1＋1＋2 | 13／13 |
| [M02](checklist-001.md#m02-hwnd-present-properties-reviewed) | D | M02a, M02b | `CDesktopRenderTarget`：[属性、节奏、滚动、中间位图、普通呈现、DBG 转发](index.md#m02-local)：3＋3＋3＋7＋4＋5 | 25／25 |
| [M03](checklist-001.md#m03-task) | I | M03a, M03b | `CDummyRenderTarget`：[身份 4＋普通 39](index.md#m03-local)；另有 1 个仅定位诊断 | 44／43 |
| [M04](checklist-001.md#m04-task) | A | M04 | [meta 聚合头、可见性及直接消费者](m04-meta-aggregation.md#m04-meta-aggregation-evidence) | 支持 |
| [M05](checklist-001.md#m05-task) | A | M05 | [meta 项目文本简表](m05-meta-project.md#m05-meta-project-evidence) | 支持 |
| [M06](checklist-001.md#m06-task) | G | M06 | [`CAdjustAliasedClip` 签名和证据](checklist-001.md#m06-aliased-clip-reviewed) | 7／7 |
| [M07](checklist-001.md#m07-task) | G | M07 | [`CAdjustBitmapSource` 签名和证据](checklist-001.md#m07-bitmap-source-reviewed) | 7／7 |
| [M08](checklist-001.md#m08-task) | G | M08 | [`CAdjustBounds` 签名和证据](checklist-001.md#m08-bounds-reviewed) | 4／4 |
| [M09](checklist-001.md#m09-task) | G | M09 | [`CAdjustObject` 八个签名](checklist-001.md#m09-adjust-object-reviewed)；见下方账差 | 8／8 |
| [M10](checklist-001.md#m10-task) | G | M10 | [`CAdjustTransform` 7＋`PVariantInMultiOutSpaceMatrix` 2](checklist-001.md#m10-adjust-transforms-reviewed) | 9／9 |
| [M11](checklist-001.md#m11-task) | I | M11a, M11b | `CMetaBitmapRenderTarget`：[创建／释放 7](checklist-001.md#m11-creation-reviewed)＋[位图接口／转发／查询 16](checklist-001.md#m11-remaining-reviewed) | 23／23 |
| [M12](checklist-001.md#m12-task) | I | M12a, M12b | [`CMetaIterator` 七签名](m12-meta-iterator.md#m12-iterator-evidence) | 7／7 |
| [M13](checklist-001.md#m13-task) | I | M13a, M13b | `CMetaRenderTarget`：[原组七批签名回链](checklist-001.md#m13-task)：4＋6＋3＋2＋6＋4＋4 | 29／29 |
| [M14](checklist-001.md#m14-task) | A | M14a, M14b | [meta PCH 文本及消费者配置接缝](m14-meta-pch.md#m14-pch-evidence)，补记不重计 | 支持 |

15 个方法交付组（25 文件）与 6 个支持交付组（8 文件）不交叠，共 21 组／33 文件；此处是组／fileId 归属和有限交付入口的对账，不是每一文件的正式覆盖证明。支持行不计方法，也不推导有效配置下零方法。类名仅用于回链；[类型粗估与已核下界](../../inventory/module-class-scale.md#m09-targets)不是完整类型分母，不在此重算。方法组计数承接原组有限账，针对下节差异逐键核对；没有重新逐签审查其余方法。

## 第二层：历史计数差异与当前有限账

- **M09／M09 `CAdjustObject`：7→8 是文档错计。** [原清单八个真实勾选](checklist-001.md#m09-adjust-object-reviewed)与[既有证据八段](m09-adjust-object.md#m09-adjust-object-evidence)逐键双向一致：`M09:{56,76,91,107,141,172,196,215}`。`:56` 为类内，另七个类外；`:196`、`:215` 是两个独立定义，各只计一次，`DBG` 只控制函数体内调用。两边无独有键，不能从历史 +7 判定当年漏入的是哪一个键，也不补造 methodId 或 Reviewed 框。
- **历史滚存保留。** 旧账从 `63／63 → 70／70` 开始少计一键，内部 M10 的 `70／70 → 79／79` 仍承旧值；后续 `138／138`、`176／176` 至 `220／219` 都是该历史口径。当前只作一次 **+1 已定位／+1 Reviewed 的账面校正**，并非新增审查。按上表独立复算：B `25／25`＋L `7／7`＋G `48／48`＋D `38／38`＋I `103／102`＝**221 已定位／220 有限静态 Reviewed**；A 只计支持，不入方法和式。声明、实例化使用、宏、候选边和跨组回链不重计。`Confirmed`／`NotImplemented` 净增 0。
- **M09／I／M03 `M03a:387`：只定位，不 Reviewed。** `UINT CDummyRenderTarget::GetRealizationCacheIndex()`（a:386–392 ↔ b:171）在[原组逐键框](checklist-001.md#m03-dummy-contract-reviewed)未勾，与[既有诊断记录](m03-dummy.md#m03-dummy-remainder)一致。此键已计入 M03a 的 42／41；M03b 为 2／2，M03 合计 44／43。它是有限账中已定位与 Reviewed 的唯一差额，不另加计数，不补 Reviewed；`NotReviewed`／`NeedsEvidence` 及有效 PCH／`RIP` 绑定、诊断控制流和支持边仍留原 owner 的 M03-NE02，M03-NE01 亦保留，不拆派。

## 闭环边界

只结清本次文档对账，不重审源码，不以有限交付替代完整覆盖。物理分母仍 21 组／33 文件，完整方法分母仍 `Unknown / MethodInventoryIncomplete`；`PendingExpansion`、原组及三个子门、六子域、M09 模块验收与全局正式门保持原状，未审仍 `NotReviewed`，待证不关闭。x86 Managed／x64 Managed／x86 Native／x64 Native 四格 `NotRun`，`Stage3=GlobalLocked`。后继仅由[唯一串行索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)登记，不在本轮启动。
