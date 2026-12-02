# C14 Partial：M03 组/fileId 双向覆盖核对

[总索引](index.md) · [M01既有证据](coverage-001-m01.md) · [M02既有证据](coverage-002-m02.md)

<a id="m03-stage2-module-reconciliation"></a>

## 阶段二：原队列局部对账完成，模块级差集待核

Q01–Q105 的局部物理账已交付，队列标称 105 组 / 201 个物理 fileId；[阶段二方法账](m03-resources/index.md#m03-stage2-summary) Known 1707 / 静态 Reviewed 1707，[类账](m03-resources/class-progress.md)已单列 95 个类型（94 完成、1 部分）。下方历史逐行集合证据仅证明清单、队列及清册一致，不能替代当前阶段二的逐键核查。以下是模块级核对口径；已交付有限分区见后续记录，不声明模块差集为空：

- [ ] 文档：逐组连通 queue、inventory、任务页及最新 review/支持/待证入口。单列断链、遗漏、重复与历史状态冲突。
- [ ] 所有权：双向核对物理 fileId、定义键和支持片；Q51 生成定义按 F097 唯一归属，Q20 布局独立，Q76/Q77 生成键及 Q99 模板显式实例化不得重计。保留 Q68 `GetResource` 声明归属待证，不造定义键。
- [ ] 覆盖差集：逐键辨认未覆盖、孤立、重复及声明/定义折叠，再按生成、构建、宏/条件和候选证据分列；不能以 Known 等于 Reviewed 推断全量分母。正式支持、映射、运行证据仍须各自验收。

正式门未勾；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。下方保留原 C14 文档核对历史，不作当前调度。

### R01 · Q68 声明归属差项

F130 `PixelShader.cpp`／F131 `PixelShader.h` 经 [inventory](../inventory/m03-resources/files-002.md#L67) ↔ [Q68](../plans/m03-resources/queue-002.md#L39) ↔ [任务](m03-resources/checklist-004.md#q68-expansion) ↔ [本地签名/支持账](../reviews/m03-resources/q68-pixel-shader.md) ↔ [类账](m03-resources/class-progress.md) 对应：本地 5＋17 定义、2 支持片；引用的 [F097:M079–M081](../reviews/m03-resources/q51-effect-members.md) 三键仅属 Q51。**D01 待证：`CMilPixelShaderDuce::GetResource()` 仅有 F131 声明，现有文档未给出定义 owner。** 不补键、不判缺实现、不转交 Q51；Q68 物理账与类部分并存。待证入口仍是组任务及 review；`issues/` 现有目录未列 M03，不补造 issue 或升级。R01 方法、支持与类计数净变均 0。

### R02 · Q76/Q77 声明与生成定义分界

[inventory F146–F148](../inventory/m03-resources/files-003.md#L14) ↔ [queue Q76/Q77](../plans/m03-resources/queue-003.md#L11) ↔ [任务 Q76/Q77](m03-resources/checklist-004.md#q76-expansion) ↔ [本地签名](../reviews/m03-resources/q76-render-data.md) ↔ [生成键](../reviews/m03-resources/q77-render-data-generated.md) ↔ [类账](m03-resources/class-progress.md)：Q76/F146–F147 为 33 个本地键（RenderData 17、帧类 16）、2 支持片；F147 `GetHandles` 仅声明，唯一 F148:M001 计 Q77，另有 1 生成支持片、0 新类型。分派分支与共享 helper 不增加 F148 键，M02/M12 只作依赖。**D02 文档状态冲突已消除**：Q76 尾部“类仍部分／下一 Q77”改为交付历史并指向已回挂键；类账不回退。生成器身份有文档定位，配置/产物/ABI、候选及消费仍待证（留组任务与 review）。本批 3 文件、2 组；计数净变 0。

### R03 · Q70/Q78–Q80 支持链

[Q70/F134–F135](m03-resources/checklist-004.md#q70-expansion)／[原队列](../plans/m03-resources/queue-002.md#L41)／[物理清册](../inventory/m03-resources/files-002.md#L71)和 [Q78–Q80/F149–F151](m03-resources/checklist-004.md#q78-expansion)／[原队列](../plans/m03-resources/queue-003.md#L13)／[物理清册](../inventory/m03-resources/files-003.md#L17)对应。[PCH](../reviews/m03-resources/q70-resource-pch.md) 2 片，[聚合](../reviews/m03-resources/q78-resources-aggregate.md)、[项目](../reviews/m03-resources/q79-resources-project.md)、[生成前置](../reviews/m03-resources/q80-resources-forward-declarations.md)各 1 片，均无本地方法键或执行类。静态链：F150 项配置指向 F134/F135，F135 包含 F149，F149 先 F151 后 F038；F150 还声明编译 F097/F148，不接管定义。**D03 仍待证**：生效的导入/toolset、架构与包含条件、实际生成和产物绑定。不是已证运行覆盖，也不把 18 个前置声明当执行类。待证留各组；本批 4 组、5 文件、5 既有支持片，净增 0。

### R04 · Q20/Q51 共享生成主账（总账与边界）

[Q20/F038](../reviews/m03-resources/q20-generated-data.md) 已串联清册、原队列和任务，55 个纯数据布局仅支持片 S01，不增方法或手写类。以 DashStyle 为边界例，F038 布局、Q19 手写消费者、F097 更新的物理所有权分开。[Q51/F097](../reviews/m03-resources/q51-generated-member-map.md) 串联清册、队列、[任务](m03-resources/checklist-003.md#q51-expansion) 与[末片](../reviews/m03-resources/q51-tail-reconciliation.md)；18 片计数按组页合计 190，范围 M001–M190（2 非成员＋188 成员），另 1 支持片。核的是主账总数、首末边界和归属规则，**不是重新逐个核验 190 键或全部回挂**。M02 路由、Q20 布局、其他手写消费者不迁入 F097。**D04 历史冲突已限定**：归属表的完成/部分为交付快照，现状看类账；两份主账中的旧 Q52 续接改为历史。实际生成、ABI、正式映射仍留任务/review 待证，本批 2 组 2 文件，净增 0。

### R05 · Q99 值模板与实例去重

[清册 F188/F189](../inventory/m03-resources/files-003.md#L56) ↔ [Q99](../plans/m03-resources/queue-003.md#L34) ↔ [任务](m03-resources/checklist-005.md#q99-expansion) ↔ [签名/支持账](../reviews/m03-resources/q99-value-resource.md) ↔ [类账](m03-resources/class-progress.md)：F189:M001–M014 为 8 模板本体方法＋6 个 ALLOC 物理展开键，F188 的 8 条显式实例化及 F189 的 9 条别名不重复计方法或类型；两文件各一支持片，只计一个执行模板。F189 的 Quaternion 别名没有 F188 显式实例化配对，**D05 保留产物归属及实际消费待证**，不据此宣告缺实现。Q51 动画消费者不接管 Q99 模板。净增 0。

### R06 · Q100–Q105 队尾组与跨组引用

[清册 F190–F201](../inventory/m03-resources/files-003.md#L58) ↔ [原队列 Q100–Q105](../plans/m03-resources/queue-003.md#L35) ↔ [任务页及各签名/支持账](m03-resources/checklist-005.md#q100-expansion) ↔ [类账](m03-resources/class-progress.md)：六对文件和六个执行类型可回连，既有本地键分别 10／16／17／9／29／20（合计 101）、支持片各 2。Q103 的 6＋3 是同一组 9 键，不另加先前中间计数；Q100 的 F097:M178–M180 和 Q105 的 F097:M155–M158 均只回挂 Q51。Q101 的 M01 provider、Q102/Q104 的视口/子树、Q103 的 M09 中间面及 Q105 的 M02 视觉消费者按依赖处理，不迁移所有权。**D06 仍待证**：视频登记/帧消费、父链与渲染桥、缓存/裁剪及失效等价，留各组 review 与验收项。这里核文件集合、现行组/类/复用计数和选定边界，不声称已重列 101 键的逐键差集；净增 0。

<a id="m03-stage2-r07-next"></a>

### R07 · Q01–Q08 早期签名、类型与 review 回链

从[任务页](m03-resources/checklist-001.md)及下方历史物理双向表进入签名框，反查 review 批锚与归组；表中同一 F 下省略 `M`，范围含端点。各行支持为本地 S01/S02；待证均在对应签名页 `#qNN-open-evidence`。

| 组 · 类型 | 本地定义键（签名 ↔ review） | 类账 / 跨组回挂 |
|---|---|---|
| Q01 `CMilAffineTransform3DDuce` | [签名](m03-resources/methods-q01.md) ↔ [组账](../reviews/m03-resources/q01-affine-transform3d.md#q01-reconciliation)：F001 无；F002:001–008（B01=007/008，B02–B05=001–006） | 未单列；Q94 只作引用 |
| Q02 `CMilAmbientLightDuce` | [签名](m03-resources/methods-q02.md) ↔ [组账](../reviews/m03-resources/q02-ambient-light.md#q02-reconciliation)：F003:001–005、F004:001–008（B01–B09） | 显式本体完成；F097:025–028 |
| Q03 `CMilAxisAngleRotation3DDuce` | [签名](m03-resources/methods-q03.md) ↔ [组账](../reviews/m03-resources/q03-axis-angle.md#q03-reconciliation)：F005:001–002、F006:001–008（B01–B07） | 显式本体完成；F097:003–006 |
| Q04 `CMilBitmapCacheBrushDuce` | [签名](m03-resources/methods-q04.md) ↔ [组账](../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-reconciliation)：F007:001–005、F008:001–009（B01–B11） | 显式本体完成；本地 `ProcessUpdate`（F007:M002）不与 F097:159–162 的生成成员折叠 |
| Q05 `CMilBitmapCacheDuce` | [签名](m03-resources/methods-q05.md) ↔ [组账](../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-reconciliation)：F009:001–003、F010:001–012（B01–B09） | 显式本体完成；F097:188–190；两构造重载不折叠 |
| Q06 `CMilSlaveBitmap` | [签名](m03-resources/methods-q06.md) ↔ [组账](../reviews/m03-resources/q06-bitmap-resource.md#q06-reconciliation)：F011:001–006、F012:001–011（B01–B13，F012:001–006 为 ALLOC 实例） | 未单列；不据组账推断整类状态 |
| Q07 `CMilBlurEffectDuce` | [签名](m03-resources/methods-q07.md) ↔ [主账](../reviews/m03-resources/q07-blur-effect.md)／[末页](../reviews/m03-resources/q07-blur-coverage.md#q07-reconciliation)：F013:001–029、F014:001–009（B01–B33，B06=F013:006、B07=F013:005） | 显式本体完成；F097:085–087；S02 在末页 |
| Q08 `CMilBrushDuce` | [签名](m03-resources/methods-q08.md) ↔ [组账](../reviews/m03-resources/q08-brush.md#q08-reconciliation)：F015:001–003、F016:001–019（B01–B11） | 未单列；纯虚与派生本体不计 |

**D07 类账差项保留**：[类账](m03-resources/class-progress.md)兜底行的“含 Q01–Q17”不能覆盖已明确单列的 Q02/Q03/Q04/Q05/Q07；Q01/Q06/Q08 本次只确认缺独立类行，不从组键推升类状态。历史组末“转下一组”不作调度；生成引用反查[Q51 主账](../reviews/m03-resources/q51-generated-member-map.md)，18 个既有 F097 键仍归 Q51。本批 8 组、16 文件、137 个既有本地定义键、16 支持片；在所列文档键与批锚内未发现本地键重计或孤立，未核模块差集与实际生成、配置、ABI、候选映射。状态、计数和正式门净变 0；Q68 待证不变。

<a id="m03-stage2-r08-next"></a>

### R08 · Q09–Q11 支持、缓存与中间 realizer 回链

沿[任务 Q09–Q11](m03-resources/checklist-001.md#q09-expansion)和历史物理表到签名/支持，再由各组末对账反查任务、队列和清册。复用既有物理覆盖结论；本批核组末、签名键范围、支持归属和待证入口，不重读源码或逐段重核 review 正文。

| 组 · 类型 | 本地键与支持 | 双向文档入口 |
|---|---|---|
| Q09 `BrushContext` | F017 仅 S01，0 定义；数据聚合不计执行类，外部生产者、消费者不迁入 | [支持及待证](../reviews/m03-resources/q09-brush-context.md#q09-s01) ↔ [组末](../reviews/m03-resources/q09-brush-context.md#q09-reconciliation) |
| Q10 `CBrushIntermediateCache` | F018:M001–M007、F019:M001–M009；每文件一支持片。F019 三内联、六宏，七条配对声明不计；DBG 分支不另立键 | [签名与待证](m03-resources/methods-q10.md) ↔ [组末](../reviews/m03-resources/q10-brush-cache.md#q10-reconciliation) |
| Q11 `CBrushIntermediateRealizer` | F020:M001/B01、M002/B02；F021 无定义，仅声明配对及布局。S01/S02 各归一文件，派生引用不迁入 | [签名与待证](m03-resources/methods-q11.md) ↔ [组末](../reviews/m03-resources/q11-intermediate-realizer.md#q11-reconciliation) |

**D08 类账边界保留**：Q10/Q11 不在独立类行，Q09 仅支持；不从组账推升类状态。3 组、5 文件、18 个既有本地键、5 支持片；本表未见组键或回链差项。布局/初始化、缓存消费、设备及双输出失败引用待证留原入口；计数和正式门净变 0。

<a id="m03-stage2-r09-next"></a>

### R09 · Q12–Q15 画刷实现、工具及基类回链

[任务 Q12–Q15](m03-resources/checklist-001.md#q12-expansion)及历史物理表 ↔ 下表签名/待证 ↔ review 组末反查。核组末、支持边界和选定签名键；Q12 复用组末 49 键对账，不宣称逐条重核 49 段正文。

| 组 · 类型 | 本地归属 | 双向文档入口 |
|---|---|---|
| Q12 `CBrushRealizer`、`CBrushResourceRealizer`、`CImmediateBrushRealizer` | F022 35 键（13＋8＋12 成员、2 自由；B13/M001 互斥分支一键；B19 为 M036，不按总数推键号）；F023 14 键（两内联、两处各六 ALLOC）；S01/S02 各一文件 | [签名及待证](m03-resources/methods-q12.md) ↔ [组末](../reviews/m03-resources/q12-coverage.md#q12-reconciliation) |
| Q13 `CBrushTypeUtils`、两自由函数 | F024:M001/M002 静态成员、M003/M004 自由；F025 无定义，四条声明配对；S01/S02 各一文件 | [签名及待证](m03-resources/methods-q13.md) ↔ [组末](../reviews/m03-resources/q13-brush-type-utils.md#q13-reconciliation) |
| Q14 `CMilCacheModeDuce` | F026 仅 S01；F027:M001–M006 CLEAR、M007–M009 内联及 S02；两构造不折叠，不迁入 Q05 | [签名及待证](m03-resources/methods-q14.md) ↔ [组末](../reviews/m03-resources/q14-cache-mode.md#q14-reconciliation) |
| Q15 `CMilCameraDuce` | F028:M001/B02 及 S01；F029:M001–M008 及 S02；四纯虚、配对声明及派生本体不重计 | [签名及待证](m03-resources/methods-q15.md) ↔ [组末](../reviews/m03-resources/q15-camera.md#q15-reconciliation) |

**D09 文档行范围差项保留**：Q12 F022:M030/B25 的签名及 review 为 978–1012，但 S01 分片列 977–1010，且把 1011–1023 列为支持分隔。此处只确认 1011–1012 的文档归类冲突，不重审源码、不改键归属或任择边界。Q12–Q15 未见独立类行，不升状态。4 组、8 文件、71 个既有本地键、8 支持片；正式证据留各组，状态净变 0。

<a id="m03-stage2-r10-next"></a>

### R10 · Q16–Q19 组合几何、当前值、D3DImage 与虚线样式回链

[任务 Q16–Q19](m03-resources/checklist-001.md#q16-expansion)及历史物理表 ↔ 签名/组账 ↔ 类账与 Q51 主账。复用组末键集、核支持入口及跨组归属；不重核所有方法正文。

| 组 · 类型 | 本地归属与类边界 | 双向文档入口 |
|---|---|---|
| Q16 `CMilCombinedGeometryDuce` | F030 2 外置、F031 2 内联＋6 宏；类账显式本体完成，F097:M133–M136 只回挂 Q51 | [签名及待证](m03-resources/methods-q16.md) ↔ [组末](../reviews/m03-resources/q16-combined-geometry.md#q16-reconciliation) |
| Q17 当前值自由函数和模板 | F032 6 外置、F033 2 模板＋5 包装；声明、模板实例及 typedef 不重计，不立执行类 | [签名及待证](m03-resources/methods-q17.md) ↔ [组末](../reviews/m03-resources/q17-current-value.md#q17-reconciliation) |
| Q18 `CMilD3DImageDuce` | F034 10 外置、F035:M001–M008（2 内联＋6 ALLOC）；类账完成，无生成回挂；支持与类键分账 | [类签名及待证](m03-resources/methods-q18.md#q18-class) ↔ [组末](../reviews/m03-resources/q18-d3dimage.md#q18-reconciliation) |
| Q19 `CMilDashStyleDuce` | F036:M001–M002、F037:M001–M008；类账显式本体完成，F097:M163–M165 只回挂 Q51，布局另归 Q20 | [组内签名、支持及待证](../reviews/m03-resources/q19-dash-style.md) ↔ [Q51 生成回链](../reviews/m03-resources/q51-visual-cache-dash.md) |

**D10 文档差项保留**：Q18 签名页 S02 重复链接同一锚，review 在已读 100–126 行内已有多个 `q18-s02` 锚；导航不唯一，不据此新增支持片，也不宣称已核重复段全文。Q19 组账“整类仍部分”是 Q51 前的交付快照，现状以类账和 F097 回挂为准。4 组、8 文件、51 个既有本地键、8 支持片；7 个 F097 引用不计入本地。正式证据、计数及门不变。

<a id="m03-stage2-r11-next"></a>

### R11 · Q21–Q25 设备对齐、光材质、双缓冲及 Drawing 基类回链

[Q21 任务](m03-resources/checklist-001.md#q21-expansion)及[Q22–Q25 任务](m03-resources/checklist-002.md#q22-expansion) ↔ [类账](m03-resources/class-progress.md) ↔ 下列组账。复用历史清册/队列集合和局部对账；本批直接核任务、类行、组账勾证键及 Q51 主账的对应行，不重读方法正文。表中范围为 `M` 后缀。

| 组 · 类型 | 本地键（支持片数） | 反向边界 |
|---|---|---|
| [Q21 `CDeviceAlignedIntermediateRealizer`](../reviews/m03-resources/q21-device-aligned.md) | F039:001–005；F040 仅配对声明（2） | Q11 基类及调用方不计，无生成回挂 |
| [Q22 `CMilDiffuseMaterialDuce`](../reviews/m03-resources/q22-diffuse-material.md) | F041:001–004；F042:001–008（2） | F097:051–053 只回 Q51 |
| [Q23 `CMilDirectionalLightDuce`](../reviews/m03-resources/q23-directional-light.md) | F043:001–005；F044:001–008（2） | F097:029–032 只回 Q51；跨帧方向消费待证 |
| [Q24 `CMilSlaveDoubleBufferedBitmap`](../reviews/m03-resources/q24-double-buffered-bitmap.md) | F045:001–010；F046:001–008（2） | 通知空实现仍为 F045:009/010；不分配生成键 |
| [Q25 `CMilDrawingDuce`](../reviews/m03-resources/q25-drawing.md) | F047:001–002（1） | `Draw` 为纯虚声明，派生本体另计 |

**D11 历史状态差项**：Q22/Q23 组账标题“整类部分”以本地批交付时点为限；现行类账已回挂各自生成成员。Q20 布局仍归 R04/Q20。5 组、9 文件、50 个既有本地键、9 支持片；7 个生成引用不重计。未完成配置、消费及映射正式验收，计数净变 0。

<a id="m03-stage2-r12-next"></a>

### R12 · Q26–Q30 Drawing 及效果回链

[任务 Q26–Q30](m03-resources/checklist-002.md#q26-expansion) ↔ 类行 ↔ 下列原组账，反查 Q51 主账行。直接核组账收口、文件归属、支持/待证和生成边界，复用组账本地键计数；未逐条复核签名框。

| 组 · 类型 | 本地键簇（外置＋内联＋宏） | 生成或声明边界 |
|---|---|---|
| [Q26 `CMilDrawingBrushDuce`](../reviews/m03-resources/q26-drawing-brush.md) | F048/F049：5＋7＋6 | F097:M152–M154；裁剪/缓存仍待证 |
| [Q27 `CMilDrawingGroupDuce`](../reviews/m03-resources/q27-drawing-group.md) | F050/F051：2＋3＋6 | F097:M181–M184；M02/B63 为依赖，失败清理/遍历待证 |
| [Q28 `CMilDrawingImageDuce`](../reviews/m03-resources/q28-drawing-image.md) | F052/F053：2＋5＋6 | F097:M094–M096；边界、分辨率和持有合同待证 |
| [Q29 `CMilDropShadowEffectDuce`](../reviews/m03-resources/q29-drop-shadow-effect.md) | F054/F055：16＋6＋6 | F097:M088–M090；静态 shader/SIMD 指针不计方法 |
| [Q30 `CMilEffectDuce`](../reviews/m03-resources/q30-effect.md) | F056/F057：6＋6＋6 | 无生成回挂；四纯虚及 F057 三条 cache 声明不计定义 |

**D12 保留边界**：Q27“生成本体未入账”只适用于本地物理计数，现行类行已回挂；Q30 三条非纯虚 cache 声明目标可见性仍待证，不移给 Q68，不判缺实现。5 组、10 文件、88 个既有本地键、10 支持片；13 个生成引用留 Q51，数据布局留 Q20。计数及正式门净变 0。

<a id="m03-stage2-r13-next"></a>

### R13 · Q31–Q37 椭圆、材质、ETW 与几何回链

[任务 Q31–Q37](m03-resources/checklist-002.md#q31-expansion) ↔ 类行 ↔ 组账的勾证键/键簇，并反查 Q51 主账。复用支持片计数与声明配对；直接核类型、所列本地键及 Q34 的声明边界，不逐条重读正文。每组既有 S01/S02 各一。

| 组 · 类型 | 本地键范围（`M` 后缀） | 生成回挂或反向边界 |
|---|---|---|
| [Q31 `CMilEllipseGeometryDuce`](../reviews/m03-resources/q31-ellipse-geometry.md) | F058:001–002；F059:001–008 | F097:126–128，现值工具仍归 Q17 |
| [Q32 `CMilEmissiveMaterialDuce`](../reviews/m03-resources/q32-emissive-material.md) | F060:001–004；F061:001–008 | F097:057–059，Material 基类不计 |
| [Q33 `CSlaveEtwEventResource`](../reviews/m03-resources/q33-etw-resource.md) | F062:001–004；F063:001–008 | 无生成回挂；provider/flush 仍待证 |
| [Q34 `CMilGeometryDuce`](../reviews/m03-resources/q34-geometry.md) | F064:001–004；F065:001–010 | 无生成回挂；纯虚核、派生和 M04 不计，两个构造不折叠 |
| [Q35 `CMilGeometry3DDuce`](../reviews/m03-resources/q35-geometry3d.md) | F066 仅支持；F067:001–008 | 无生成回挂；纯虚声明/派生不计 |
| [Q36 `CMilGeometryDrawingDuce`](../reviews/m03-resources/q36-geometry-drawing.md) | F068:001；F069:001–009 | F097:169–171，绘制下游不计 |
| [Q37 `CMilGeometryGroupDuce`](../reviews/m03-resources/q37-geometry-group.md) | F070:001–002；F071:001–008 | F097:129–132，循环保护及 dirty/cache 消费待证 |

**D13 有限差集**：复用本地键可回归任务与类行，未见互相重计；Q33 有本地 `OutputEvent` 不等于 provider 被实际绑定或有事件输出；Q37 不迁入 Q27 循环依赖的定义。7 组、14 文件、76 个既有本地键、14 支持片；13 个 F097 回挂只归 Q51。计数和正式门净变 0。

<a id="m03-stage2-r14-next"></a>

### R14 · Q38–Q42 模型、字形及渐变回链

[任务 Q38–Q42](m03-resources/checklist-002.md#q38-expansion)从 queue-002 开始，任务不换页。核任务键、类行、Q51 主账行、Q40/Q41 组账收口及 Q42 键表；Q38/Q39 的本地数量复用任务/组账交付，未重列逐签名差集。各组 2 既有支持片。

| 组 · 类型 | 本地键簇 | 生成/支持边界 |
|---|---|---|
| [Q38 `CMilGeometryModel3DDuce`](../reviews/m03-resources/q38-geometry-model3d.md) | F072/F073：12 | F097:M041–M043 回 Q51，布局归 Q20 |
| [Q39 `CMilGlyphRunDrawingDuce`](../reviews/m03-resources/q39-glyph-run-drawing.md) | F074/F075：10 | F097:M172–M174 回 Q51；绘制入口与字形资源不折叠 |
| [Q40 `CGlyphRunGeometrySink`](../reviews/m03-resources/q40-glyph-run-geometry-sink.md) | F076 7＋11；F077 9，共 27 | CLEAR 六键与 COM 三键不同；共享基类不计，COM ABI/Close/分配失败待证 |
| Q41 [`CGlyphRunResource` 与嵌套缓存](../reviews/m03-resources/q41-glyph-run-resource.md)／[`CGlyphRunRealization`](../reviews/m03-resources/q41-glyph-run-realization.md) | F078/F079：31＋3＋35＝69 | 3 个执行类、2 个组支持片；`FontFaceCacheEntry` 仅数据，三类无生成回挂 |
| [Q42 `CMilGradientBrushDuce`](../reviews/m03-resources/q42-gradient-brush.md) | F080:M001、F081:M001–M011 | F081:M009 仅 DBG，M010/M011 为模板本体；不另计派生调用或实例，无生成回挂 |

**D14 计数边界**：Q41 组任务前三片 5＋7＋22＝34，已含嵌套缓存 3，不在 69 之外另加；Q40 历史新增 20 不与组累计 27 相加。5 组、10 文件、130 个既有本地键、10 支持片；6 个 F097 回挂留 Q51。目标配置、消费、设备与 ABI 仍待证，计数和正式门净变 0。

<a id="m03-stage2-r15-next"></a>

### R15 · Q43–Q50 引导线、图像、画刷及光几何回链

[任务 Q43–Q50](m03-resources/checklist-003.md#q43-expansion) ↔ [类账](m03-resources/class-progress.md)及对应组账 ↔ Q51 主账。按任务与类行复用本地计数，直接核 Q43 独立类型键、Q46 单文件与生成主账对应行；未逐条重读其他组内定义。

| 组 · 类型 | 本地键簇 | 生成或声明边界 |
|---|---|---|
| [Q43 `CMilGuidelineSetDuce`／`DoublePair`](../reviews/m03-resources/q43-guideline-collection.md) | F082/F083：12＋1，F082:M004 独属 `DoublePair` | F097:M185–M187 只回资源类，不回 struct |
| [Q44 `CMilImageBrushDuce`](../reviews/m03-resources/q44-image-brush.md) | F084/F085：25 | F097:M149–M151；Q46 中间面能力入口不迁入 |
| [Q45 `CMilImageDrawingDuce`](../reviews/m03-resources/q45-image-drawing.md) | F086/F087：10 | F097:M175–M177 |
| [Q46 `CMilImageSource`](../reviews/m03-resources/q46-image-source.md) | F088:M001–M006 | 四纯虚仅声明，无生成回挂，S01 唯一 |
| [Q47 `CMilImplicitInputBrushDuce`](../reviews/m03-resources/q47-implicit-input-brush.md) | F089/F090：11 | F097:M082–M084 |
| [Q48 `CMilLightDuce`](../reviews/m03-resources/q48-light.md) | F091/F092：8 | 派生键不计，无生成回挂 |
| [Q49 `CMilLinearGradientBrushDuce`](../reviews/m03-resources/q49-linear-gradient-brush.md) | F093/F094：15 | F097:M143–M145；Q42 模板共享本体不重计 |
| [Q50 `CMilLineGeometryDuce`](../reviews/m03-resources/q50-line-geometry.md) | F095/F096：10 | F097:M120–M122 |

**D15 历史状态差项**：Q43 本地组末“资源类部分”是生成回挂前状态；类账以 Q51 末片为准，`DoublePair` 不随生成成员重计。8 组、15 文件、98 个既有本地键、15 支持片；18 个 F097 引用只归 Q51。正式配置、映射和消费仍待证，计数净变 0。

<a id="m03-stage2-r16-next"></a>

### R16 · Q52–Q61 材质、相机、矩阵与模型回链

[任务 Q52–Q61](m03-resources/checklist-003.md#q52-expansion)与类账的类型/组键匹配，生成主账按 `原类/F097 键 → 手写组` 反查。复用本地数量与支持片，直接抽核 Q61 分类收口；未重列本地逐键差集。每组各 2 既有支持片。

| 组 · 类型 | 物理文件与本地键数 | Q51 F097 回挂 |
|---|---|---|
| [Q52 `CMilMaterialDuce`](../reviews/m03-resources/q52-material.md) | F098/F099：8 | 无；纯虚与派生不计 |
| [Q53 `CMilMaterialGroupDuce`](../reviews/m03-resources/q53-material-group.md) | F100/F101：12 | M047–M050 |
| [Q54 `CMilMatrixTransformDuce`](../reviews/m03-resources/q54-matrix-transform.md) | F102/F103：10 | M117–M119 |
| [Q55 `CMilMatrixCameraDuce`](../reviews/m03-resources/q55-matrix-camera.md) | F104/F105：13 | M019–M021 |
| [Q56 `CMilMatrixTransform3DDuce`](../reviews/m03-resources/q56-matrix-transform3d.md) | F106/F107：12 | M076–M078 |
| [Q57 `CMilMeshGeometry3DDuce`](../reviews/m03-resources/q57-mesh-geometry3d.md) | F108/F109：16 | M044–M046 |
| [Q58 `CMilModel3DDuce`](../reviews/m03-resources/q58-model3d.md) | F110/F111：12 | 无 |
| [Q59 `CMilModel3DGroupDuce`](../reviews/m03-resources/q59-model3d-group.md) | F112/F113：12 | M022–M024 |
| [Q60 `CModelRenderWalker`](../reviews/m03-resources/q60-model-render-walker.md) | F114/F115：3＋12＝15 | 无；遍历失败恢复待证 |
| [Q61 `CModelWalker`／`CModelIterator`](../reviews/m03-resources/q61-model-walker.md) | F116/F117：14＋8＝22 | 无；两独立执行类，不重复计类 |

**D16 历史状态差项**：Q51 主账本段所列“部分”为交付快照，以现行类行状态为准；不能把 Q60 的阶段净增 12 再加到组总 15。10 组、20 文件、132 个既有本地键、20 支持片；19 个 F097 引用留 Q51。Q51 已由 R04 登记边界，生成逐键差集仍开放。正式门与计数净变 0。

<a id="m03-stage2-r17-next"></a>

### R17 · Q62–Q67 视觉节点、相机、路径与笔回链

[任务 Q62–Q63](m03-resources/checklist-003.md#q62-expansion)／[Q64–Q67](m03-resources/checklist-004.md#q64-expansion) ↔ 类账及局部组账 ↔ [Q51 主账](../reviews/m03-resources/q51-generated-member-map.md)。复用本地键簇与支持数量，直接核 Q64 非成员、Q66 双类型及生成范围；不重列全部签名。

| 组 · 归属 | 本地键簇 | F097 引用 |
|---|---|---|
| Q62 `CMilVisual` | F118/F119：44＋14＝58 | 无 |
| Q63 `CMilOrthographicCameraDuce` | F120/F121：14 | M015–M018 |
| Q64 `CMilPathGeometryDuce`、非成员 | F122/F123：16；F122:M005 `IncrementPolySegment` 不计类 | M137–M139 |
| Q65 `PathFigureData`／`PathGeometryData` | F124/F125：41＋22＝63 | 无 |
| Q66 `CMilPenDuce`／`CMilPenRealization` | F126/F127：11＋6＝17 | M166–M168 只回 Pen |
| Q67 `CMilPerspectiveCameraDuce` | F128/F129：15 | M011–M014 |

**D17 边界**：Q62 前五职责片 6＋10＋10＋7＋11＝44 仅归 F118，F119 的 14 另加一次；Q65 前四片 4＋12＋9＋16 已含在 41，游标与缓存消费仍待证。6 组、12 文件、183 个既有本地键、12 支持片；14 个生成引用仍归 Q51。计数及正式门净变 0。

<a id="m03-stage2-r18-next"></a>

### R18 · Q69/Q71–Q75/Q81–Q84 光源、相机、几何与变换回链

[任务及原组账](m03-resources/checklist-004.md#q69-expansion) ↔ 下表物理组/类型 ↔ Q51 主账。直接核任务数量、队列换页和生成主账区间；本地支持及签名沿用组账，不重列明细。

| 组 · 类型 | 物理文件：本地键数 | F097 引用 |
|---|---|---|
| Q69 `CMilPointLightDuce` | F132/F133：13 | M033–M036 |
| Q71 `CPrerenderWalker` | F136/F137：16 | 无 |
| Q72 `CMilProjectionCameraDuce` | F138/F139：12（11 成员＋F138:M001 `IntersectPlaneInterval`） | 无 |
| Q73 `CMilQuaternionRotation3DDuce` | F140/F141：10 | M007–M010 |
| Q74 `CMilRadialGradientBrushDuce` | F142/F143：18 | M146–M148 |
| Q75 `CMilRectangleGeometryDuce` | F144/F145：10 | M123–M125 |
| Q81 `CMilRotateTransformDuce` | F152/F153：10 | M113–M116 |
| Q82 `CMilRotateTransform3DDuce` | F154/F155：12 | M072–M075 |
| Q83 `CMilRotation3DDuce` | F156/F157：9 | 无 |
| Q84 `CMilScaleTransformDuce` | F158/F159：10 | M105–M108 |

**D18 边界**：Q73/Q74 是 queue-002/003 接缝，仍同一任务页；Q72 自由函数不算类成员，Q83 不接管 Q03/Q73 本体。10 组、20 文件、120 既有本地键、20 支持片；26 生成引用留 Q51。Q68/Q70/Q76–Q80 已在 R01–R03 登记；Q68 仍部分，不迁入 Q51。正式门及计数净变 0。

<a id="m03-stage2-r19-next"></a>

### R19 · Q85–Q98 变换、效果、材质与画刷回链

[任务及原组账](m03-resources/checklist-005.md#q85-expansion) ↔ 本地类型/键簇 ↔ Q51 生成主账。直接核任务数量、类账的 Q86 双类型及 Q51 区间；不重列本地签名。各组既有 2 支持片。

| 组 · 类型 | 物理文件：本地键数 | F097 引用 |
|---|---|---|
| Q85 `CMilScaleTransform3DDuce` | F160/F161：12 | M068–M071 |
| Q86 `CMilShaderEffectDuce`／`SamplerData` | F162/F163：33＋10＝43 | M091–M093 只回外层类 |
| Q87 `CMilSkewTransformDuce` | F164/F165：10 | M109–M112 |
| Q88 `CMilSolidColorBrushDuce` | F166/F167：14 | M140–M142 |
| Q89 `CMilSpecularMaterialDuce` | F168/F169：12 | M054–M056 |
| Q90 `CMilSpotLightDuce` | F170/F171：13 | M037–M040 |
| Q91 `CMilTileBrushDuce` | F172/F173：18 | 无 |
| Q92 `CTileBrushUtils` | F174/F175：5 | 无 |
| Q93 `CMilTransformDuce` | F176/F177：11 | 无 |
| Q94 `CMilTransform3DDuce` | F178/F179：8 | 无 |
| Q95 `CMilTransform3DGroupDuce` | F180/F181：12 | M060–M063 |
| Q96 `CMilTransformGroupDuce` | F182/F183：10 | M097–M100 |
| Q97 `CMilTranslateTransformDuce` | F184/F185：12 | M101–M104 |
| Q98 `CMilTranslateTransform3DDuce` | F186/F187：12 | M064–M067 |

**D19 边界**：Q86 职责片 5＋5＋6＋27 与两类 33＋10 是同一 43 键的两种切分，不能相加；标为生成的更新归 F097，私有构造声明不立键。Q94 不重计 Q01 仿射派生键。14 组、28 文件、192 既有本地键、28 支持片；37 生成引用留 Q51。Q99–Q105 沿 R05/R06，不另开同组批。正式门及计数净变 0。

<a id="m03-stage2-r20-next"></a>

### R20 · 模块组/文件反向差集与剩余证据

复用下方历史逐行集合表，不重读 201 个物理行。按已登记分区反向合并：R07–R19 是 Q01–Q19、Q21–Q50、Q52–Q67、Q69、Q71–Q75、Q81–Q98，共 89 组／175 文件；其在 Q01–Q105 中的补集恰为 Q20、Q51、Q68、Q70、Q76–Q80、Q99–Q105（R01–R06，16 组／26 文件）。两侧无重叠，原组及物理 fileId 在**有限文档分区层**未见残余。这个反查只闭合现有文档集合，不证明源码库存、逐键或正式覆盖。

- **定义与支持数量反查**：R01–R06 按所有者为 22＋34＋0＋190＋14＋101＝361 键；R07–R10 为 277，R11–R16 为 574，R17–R19 为 495；总计 1707，与[权威汇总](m03-resources/index.md#m03-stage2-summary)的 Known/Reviewed 对齐。各分区支持片小计 26＋37＋78＋60＝201；数量相同不代替支持身份、生产者与消费者的逐项反查。
- **生成范围反查**：直接读取 Q51 主账表行 8–64，M003–M190 的成员范围按表连续、无交叠，55 个原类型回挂；另有 M001/M002 两非成员，均保留 F097 唯一物理归属。各分区生成引用合计 188（含 R01 的 Q68 三键与 R06 的 Q100/Q105 七键），不再加到 1707。Q77/F148:M001 独立；Q20/F038 布局只计支持。未逐条核对生成签名、页内锚与声明配对。
- **真实剩余优先**：D09 的 Q12 行范围冲突及非连续键号不能从数量解决；D10 的 Q18 S02 重复锚／链接须区分重复导航和独立证据；历史类状态与 D07/D08 未单列类不据方法合计回填。Q68 `GetResource` 仍无已证定义 owner，Q30 cache 声明及 Q99 Quaternion 产物/消费仍待证。未核的签名孤立/折叠、条件/宏、生成与构建绑定、正式支持和候选消费继续开放；分母 Unknown / MethodInventoryIncomplete。

R20 是有限反向汇总，不勾模块或全局门；四格 NotRun，Stage3GlobalLocked。

<a id="m03-stage2-r21-next"></a>

### R21 · Q12/Q18 定向差项与签名、支持反查

- **Q12（D09）**：[签名](m03-resources/methods-q12.md)与 [B25 review](../reviews/m03-resources/q12-brush-realizer.md#q12-b25)均记 F022:M030 正文 978–1012，[入口索引](m03-resources/q12-expansion-index.md)保留 978。按既有分行返回类型口径，[S01 表](../reviews/m03-resources/q12-coverage.md#q12-s01)改为定义 977–1012、后续分隔 1013–1023。同样按 B15 已登记的 308–355，表中定义簇改 307–355、分隔 356–367。只协调既有文档边界，未重核源码。B19 的 497–511 与声明及索引回连，保留 M036；M035 无登记，不补号、不推断缺定义。F023:M001 无参 const getter 与 F022:M011 带 bool getter 不折叠；DBG/非 DBG 的 B13 同键。F022 35、F023 14、S01/S02 不变。
- **Q18（D10）**：[签名 S02](m03-resources/methods-q18.md#q18-s02)去掉重复链接，唯一回连 [F035 主证据](../reviews/m03-resources/q18-d3dimage.md#q18-f035-support)。正反核对：十外置配对回 F034；F035 两内联＋六宏，支持片不重计。旧 `q18-s02` 锚的重复段保留原文供追溯，不作现行导航；没有逐段删减或假定内容完全相同。布局、双槽消费及实际 ABI 仍待证。

### M03 正式阻碍与恢复顺序

静态交付截至既有范围：105 组／201 文件有有限文档回链，Known/Reviewed 1707，类账 94 个显式本体完成、1 部分（Q68），未单列类不推升状态。当前不再轮转重审已登记局部账；以下为留存的实际取证与处置，不是仅剩运行，也不是模块验收。

1. **定义、声明与条件范围**：先补能改变归属或分母的证据：Q68 `GetResource`、Q30 cache 声明、Q99 Quaternion 条件下的产物/消费；未穷尽的折叠、宏、条件与类归属在出现独立证据时定向反查。不得补造定义或用已登记数量推分母。
2. **生成、项目与支持绑定**：按 Q70/Q78–Q80 的 PCH、聚合、前置声明和项目入口反查 Q20/Q51/Q77 生产及消费者；再查实际架构/配置、生成物、ABI/布局。Q12/Q18 的文档修复不替代配置、所有权和设备证据。
3. **候选映射与正式处置**：从有证消费者反查原组，优先几何/画刷/效果、更新失败与引用余额；对执行路径、数值、设备与端到端行为分别取证。CandidateOnly 不入原键；不因未见同名判缺实现，不勾支持处置或父门。

沿用[既有串行交接先例](coverage-002-m02.md#m02-shared-evidence-order)及[规则](rules.md#唯一串行与阶段锁)：M03 局部待证留原归属，不阻止独立 M04 的静态准备，不继承执行结果。唯一续接为 [M04/Q01 类优先展开](coverage-004-m04.md#m04-stage2-q01-next)，M03 暂不重复领取。所有正式门不变，四格 NotRun，Stage3GlobalLocked。

<!-- M03-stage2-batch-boundary -->

## 范围与实际读取证据

本轮唯一串行，仅核M03清单文档；未子委派，未使用终端/脚本，未运行、构建、测试，未读取或修改源码，未扩M04。只写本记录与总索引，写后全文分段回读两文件。
实际完整读取[模块索引](m03-resources/index.md)1–39行、五组页[001](m03-resources/checklist-001.md)/[002](m03-resources/checklist-002.md)/[003](m03-resources/checklist-003.md)/[004](m03-resources/checklist-004.md)/[005](m03-resources/checklist-005.md)各1–91行；原queue [001](../plans/m03-resources/queue-001.md)1–51行、[002](../plans/m03-resources/queue-002.md)1–47行、[003](../plans/m03-resources/queue-003.md)1–43行；inventory [files-001](../inventory/m03-resources/files-001.md)1–85行、[files-002](../inventory/m03-resources/files-002.md)1–80行、[files-003](../inventory/m03-resources/files-003.md)1–73行。另读取总索引及rules；未将工具截断内容当成已读，均补读缺段。

结论：清单与queue的105个原组键、子域、确切fileId集合逐行相等；inventory的201个ID逐行反查均唯一归回原组及稳定任务。任务ID为 `M03-S2-<原组键>`；无重复任务、孤立/遗漏/多余组，无错组、多余/遗漏/重复fileId。五页105父框及315子框保持未勾，不改变审查状态。

## 逐组双向集合证据

下表fileId省略 `M03-`；任务列加 `M03-S2-` 即完整稳定ID。C为清单页，Q/I为原queue及inventory页（两者同页号）。每行“一致/唯一”表示清单→queue→inventory集合一致，且集合内每个inventory ID→原组→稳定任务反向唯一；不是仅比较计数。

| 原组/任务后缀 | 子域 | 确切fileId集合 | C | Q/I | 正向/反向 |
|---|---|---|---|---|---|
| Q01 | T | F001,F002 | 001 | 001 | 一致/唯一 |
| Q02 | D | F003,F004 | 001 | 001 | 一致/唯一 |
| Q03 | T | F005,F006 | 001 | 001 | 一致/唯一 |
| Q04 | B | F007,F008 | 001 | 001 | 一致/唯一 |
| Q05 | B | F009,F010 | 001 | 001 | 一致/唯一 |
| Q06 | I | F011,F012 | 001 | 001 | 一致/唯一 |
| Q07 | E | F013,F014 | 001 | 001 | 一致/唯一 |
| Q08 | B | F015,F016 | 001 | 001 | 一致/唯一 |
| Q09 | B | F017 | 001 | 001 | 一致/唯一 |
| Q10 | B | F018,F019 | 001 | 001 | 一致/唯一 |
| Q11 | B | F020,F021 | 001 | 001 | 一致/唯一 |
| Q12 | B | F022,F023 | 001 | 001 | 一致/唯一 |
| Q13 | B | F024,F025 | 001 | 001 | 一致/唯一 |
| Q14 | B | F026,F027 | 001 | 001 | 一致/唯一 |
| Q15 | D | F028,F029 | 001 | 001 | 一致/唯一 |
| Q16 | G | F030,F031 | 001 | 001 | 一致/唯一 |
| Q17 | S | F032,F033 | 001 | 001 | 一致/唯一 |
| Q18 | I | F034,F035 | 001 | 001 | 一致/唯一 |
| Q19 | G | F036,F037 | 001 | 001 | 一致/唯一 |
| Q20 | S | F038 | 001 | 001 | 一致/唯一 |
| Q21 | B | F039,F040 | 001 | 001 | 一致/唯一 |
| Q22 | D | F041,F042 | 002 | 001 | 一致/唯一 |
| Q23 | D | F043,F044 | 002 | 001 | 一致/唯一 |
| Q24 | I | F045,F046 | 002 | 001 | 一致/唯一 |
| Q25 | V | F047 | 002 | 001 | 一致/唯一 |
| Q26 | B | F048,F049 | 002 | 001 | 一致/唯一 |
| Q27 | V | F050,F051 | 002 | 001 | 一致/唯一 |
| Q28 | I | F052,F053 | 002 | 001 | 一致/唯一 |
| Q29 | E | F054,F055 | 002 | 001 | 一致/唯一 |
| Q30 | E | F056,F057 | 002 | 001 | 一致/唯一 |
| Q31 | G | F058,F059 | 002 | 001 | 一致/唯一 |
| Q32 | D | F060,F061 | 002 | 001 | 一致/唯一 |
| Q33 | S | F062,F063 | 002 | 001 | 一致/唯一 |
| Q34 | G | F064,F065 | 002 | 001 | 一致/唯一 |
| Q35 | D | F066,F067 | 002 | 001 | 一致/唯一 |
| Q36 | V | F068,F069 | 002 | 001 | 一致/唯一 |
| Q37 | G | F070,F071 | 002 | 001 | 一致/唯一 |
| Q38 | D | F072,F073 | 002 | 002 | 一致/唯一 |
| Q39 | V | F074,F075 | 002 | 002 | 一致/唯一 |
| Q40 | G | F076,F077 | 002 | 002 | 一致/唯一 |
| Q41 | I | F078,F079 | 002 | 002 | 一致/唯一 |
| Q42 | B | F080,F081 | 002 | 002 | 一致/唯一 |
| Q43 | G | F082,F083 | 003 | 002 | 一致/唯一 |
| Q44 | B | F084,F085 | 003 | 002 | 一致/唯一 |
| Q45 | V | F086,F087 | 003 | 002 | 一致/唯一 |
| Q46 | I | F088 | 003 | 002 | 一致/唯一 |
| Q47 | E | F089,F090 | 003 | 002 | 一致/唯一 |
| Q48 | D | F091,F092 | 003 | 002 | 一致/唯一 |
| Q49 | B | F093,F094 | 003 | 002 | 一致/唯一 |
| Q50 | G | F095,F096 | 003 | 002 | 一致/唯一 |
| Q51 | S | F097 | 003 | 002 | 一致/唯一 |
| Q52 | D | F098,F099 | 003 | 002 | 一致/唯一 |
| Q53 | D | F100,F101 | 003 | 002 | 一致/唯一 |
| Q54 | T | F102,F103 | 003 | 002 | 一致/唯一 |
| Q55 | D | F104,F105 | 003 | 002 | 一致/唯一 |
| Q56 | D | F106,F107 | 003 | 002 | 一致/唯一 |
| Q57 | D | F108,F109 | 003 | 002 | 一致/唯一 |
| Q58 | D | F110,F111 | 003 | 002 | 一致/唯一 |
| Q59 | D | F112,F113 | 003 | 002 | 一致/唯一 |
| Q60 | D | F114,F115 | 003 | 002 | 一致/唯一 |
| Q61 | D | F116,F117 | 003 | 002 | 一致/唯一 |
| Q62 | V | F118,F119 | 003 | 002 | 一致/唯一 |
| Q63 | D | F120,F121 | 003 | 002 | 一致/唯一 |
| Q64 | G | F122,F123 | 004 | 002 | 一致/唯一 |
| Q65 | G | F124,F125 | 004 | 002 | 一致/唯一 |
| Q66 | G | F126,F127 | 004 | 002 | 一致/唯一 |
| Q67 | D | F128,F129 | 004 | 002 | 一致/唯一 |
| Q68 | E | F130,F131 | 004 | 002 | 一致/唯一 |
| Q69 | D | F132,F133 | 004 | 002 | 一致/唯一 |
| Q70 | S | F134,F135 | 004 | 002 | 一致/唯一 |
| Q71 | D | F136,F137 | 004 | 002 | 一致/唯一 |
| Q72 | D | F138,F139 | 004 | 002 | 一致/唯一 |
| Q73 | T | F140,F141 | 004 | 002 | 一致/唯一 |
| Q74 | B | F142,F143 | 004 | 003 | 一致/唯一 |
| Q75 | G | F144,F145 | 004 | 003 | 一致/唯一 |
| Q76 | V | F146,F147 | 004 | 003 | 一致/唯一 |
| Q77 | S | F148 | 004 | 003 | 一致/唯一 |
| Q78 | S | F149 | 004 | 003 | 一致/唯一 |
| Q79 | S | F150 | 004 | 003 | 一致/唯一 |
| Q80 | S | F151 | 004 | 003 | 一致/唯一 |
| Q81 | T | F152,F153 | 004 | 003 | 一致/唯一 |
| Q82 | T | F154,F155 | 004 | 003 | 一致/唯一 |
| Q83 | T | F156,F157 | 004 | 003 | 一致/唯一 |
| Q84 | T | F158,F159 | 004 | 003 | 一致/唯一 |
| Q85 | T | F160,F161 | 005 | 003 | 一致/唯一 |
| Q86 | E | F162,F163 | 005 | 003 | 一致/唯一 |
| Q87 | T | F164,F165 | 005 | 003 | 一致/唯一 |
| Q88 | B | F166,F167 | 005 | 003 | 一致/唯一 |
| Q89 | D | F168,F169 | 005 | 003 | 一致/唯一 |
| Q90 | D | F170,F171 | 005 | 003 | 一致/唯一 |
| Q91 | B | F172,F173 | 005 | 003 | 一致/唯一 |
| Q92 | B | F174,F175 | 005 | 003 | 一致/唯一 |
| Q93 | T | F176,F177 | 005 | 003 | 一致/唯一 |
| Q94 | T | F178,F179 | 005 | 003 | 一致/唯一 |
| Q95 | T | F180,F181 | 005 | 003 | 一致/唯一 |
| Q96 | T | F182,F183 | 005 | 003 | 一致/唯一 |
| Q97 | T | F184,F185 | 005 | 003 | 一致/唯一 |
| Q98 | T | F186,F187 | 005 | 003 | 一致/唯一 |
| Q99 | S | F188,F189 | 005 | 003 | 一致/唯一 |
| Q100 | V | F190,F191 | 005 | 003 | 一致/唯一 |
| Q101 | I | F192,F193 | 005 | 003 | 一致/唯一 |
| Q102 | V | F194,F195 | 005 | 003 | 一致/唯一 |
| Q103 | B | F196,F197 | 005 | 003 | 一致/唯一 |
| Q104 | V | F198,F199 | 005 | 003 | 一致/唯一 |
| Q105 | B | F200,F201 | 005 | 003 | 一致/唯一 |

反向按三页inventory的每个文件行核读：F001–F071、F072–F141、F142–F201各ID在上表恰一次；三份集合互不相交，并集与清单及queue的并集相等。原queue分别37组/71文件、36组/70文件、32组/60文件；清单五页各21组，文件数40/41/40/38/42。跨queue边界Q37/Q38与Q73/Q74链接正确，没有把清单页号误作原queue页号。
单文件组确切为Q09={F017}、Q20={F038}、Q25={F047}、Q46={F088}、Q51={F097}、Q77={F148}、Q78={F149}、Q79={F150}、Q80={F151}；其余96组各两文件。子域互斥合计S=10/14、T=16/32、G=12/24、B=20/39、I=7/13、V=10/19、D=24/48、E=6/12（组/文件），与模块索引逐组归属一致。

## 异常与未展开边界

- 组/fileId覆盖异常：未发现。未修改原queue、inventory或组页；本结论只证明文档集合一致，不证明当前物理目录现状或源码语义，未重做源码目录枚举。
- 调度文字异常：模块索引末尾“唯一清单后继见总入口C05”为历史创建续接，不能视为当前授权；以总索引唯一串行与阶段锁为准。本记录明确此边界，不启动C05、M04或M01-B004。
- Q09/F017、Q25/F047、Q46/F088的上下文/基类声明与本地内联未展开；Q13/F024,F025及Q92/F174,F175的工具自由函数、宏/模板/内联也未展开，不因单头文件或配对而虚计零方法或双计定义。
- Generated四文件F038(Q20)、F097(Q51)、F148(Q77)、F151(Q80)与Build文件F150(Q79)均保留分母；生成布局/解包/指令/声明、producer/consumer、配置编译项和架构导入合同未取证。Q76与Q77声明/定义及生成指令去重未展开。
- Q33/F062,F063追踪支持、Q70/F134,F135 PCH/include/宏与Q78/F149聚合支持尚未分类取证；不机械置零。inventory为NE196/Generated4/Build1，Data0、ThirdParty0只是既有分类行计数，不证明NE无数据或第三方合同；F038仍保留Data合同。
- 跨模块前置仅合同提示，不是已证调用边；Q100/Q101对M01、几何对M04、效果对M06及生成对M12等引用均不扩审、不改owner、不重复计数。未核候选映射、调用链、方法/支持→review/issues全链。
- 全部105组仍PendingExpansion / NotReviewed，mapping=NeedsEvidence；方法分母Unknown / MethodInventoryIncomplete，新增方法审查0。模块父项与验收门不勾，I001 NeedsEvidence、Confirmed0及既有方法审查累计3不变；x86/x64/托管NotRun，Stage3=GlobalLocked。
- C14保持Partial：沿用M01既有51组/85文件与M02既有51组/91文件证据，加本轮M03的105组/201文件，累计M01–M03已核207组/377文件。其余10模块769组/979文件及root全局双向核对未执行；976组/1356文件仍仅为清单创建累计。
