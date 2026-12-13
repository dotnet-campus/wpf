# M08 device 第二阶段清单

[总入口](../index.md) · [规则](../rules.md) · [原计划](../../plans/m08-device/index.md) · [queue001](../../plans/m08-device/queue-001.md) · [queue002](../../plans/m08-device/queue-002.md) · [Part 02对账](../../inventory/reconciliation/part-02-m05-m08.md)

清单创建覆盖126组/197物理文件，不是旧137组/218文件，不代表方法审查完成。创建基线全部组 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；mapping=NeedsEvidence、review=NotReviewed、finding=NoneRecorded（非无缺陷）。当前局部状态见权威账：[H01](#h01-local)／[H02](#h02-local)／[H42/H15/H16 共用试点](#m08-shared-context-pilot)／[H16 整类](#h16-swdc-lifecycle-local)。x86/x64/托管 NotRun；Stage3=GlobalLocked。
物理路径回连：[inventory001](../../inventory/m08-device/files-001.md) 55文件/31组、[002](../../inventory/m08-device/files-002.md) 72/38、[003](../../inventory/m08-device/files-003.md) 70/57。fileId保留H/S/X前缀及a/b/c/d/e/f后缀；删除H07–H14、H33–H35共11空组不复活，其余ID不重编号。

<a id="h62-converter-contract-local"></a>
### H62：转换入口的普通资源与错误合同（局部结转）

[逐签名证据](methods-h62-converter-contract.md#h62-converter-contract-review) · [组任务](checklist-003.md#h62-task)。一次结转仅登记 H62a 的一条已定位签名（known **+1**），H62b 声明不重计；普通入口合同已核，完整定义的正式 `Reviewed` **+0**。内部发射未审，候选映射仍 `NeedsEvidence`；不新增问题结论。物理账不变，H62 仍 `PendingExpansion`，方法总分母 `Unknown / MethodInventoryIncomplete`，父项及三个子门不变，运行格保持 `NotRun`、`Stage3=GlobalLocked`。相邻后继只在[唯一串行入口](../../reviews/m01-av/index.md#h63-float-constants-next)登记。

<a id="h63-float-constants-local"></a>
### H63 普通浮点与矩阵常量设置（局部结转）

[六条逐键证据与共用写回判据](methods-h63-float-constants.md#h63-float-constants-review)已落盘并全文回读。一次结转：[H63（S／C6）](checklist-003.md#h63-task) 局部 known／原生静态 Reviewed 各 **3 → 9**（H63a **+6**，H63b **+0**）。仅计 H63a `{123,172,246,279,320,360}`；[先前包装交接三键](#pipeline-shader-ownership-local)、声明、私有共享直边、条件验证及跨组写回边均不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

[候选映射、配置、生产绑定与实机写回待证](methods-h63-float-constants.md#h63-float-constants-pending)仍归 H63。H63 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；组与三个子门、S、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。后继仅见[唯一串行入口](../../reviews/m01-av/index.md#h69-shared-resources-next)。

<a id="h69-shared-resources-local"></a>
### H69 普通设备共享资源生命周期（局部结转）

[八条逐键证据](methods-h69-shared-resources.md#h69-shared-resources-review)已落盘并全文回读。一次结转：[H69（R／C7）](checklist-003.md#h69-task) 局部 known／原生静态 Reviewed 各 **1 → 9**：H69a **1 → 7**（新增 `{42,62,89,131,177,555}`），H69b **0 → 2**（新增 `{57,70}`）。[既有 H69a:193](#pipeline-shader-ownership-local)、声明、池与基类支持、调用边均不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

候选映射、生产绑定、有效配置及设备失效／重建时序仍待证。H69 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；组、三个子门、R、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下一职责仅见[唯一串行登记](../../reviews/m01-av/index.md#h69-destination-texture-next)。

<a id="h69-ordinary-remainder-local"></a>
### H69 普通共享资源取用与显式差集（累计局部结转）

[十五条逐签证据及差集](methods-h69-ordinary-remainder.md#h69-ordinary-remainder-review)已落盘并回读。[H69（R／C7）](checklist-003.md#h69-task) 局部 known／原生静态 Reviewed 各 **9 → 24**：H69a **7 → 16**，新增 `{259,291,388,446,579,712,772,815,848}`；H69b **2 → 8**，新增 `{98,145,152,159,169,175}`。已定位普通显式差集为空；[生命周期](#h69-shared-resources-local)、[包装交接](#pipeline-shader-ownership-local)及 [H40](#h40-destination-texture-pool-local) 等跨组边不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

正式分母仍 `Unknown / MethodInventoryIncomplete`，H69 保持 `PendingExpansion`。候选映射、生产绑定、有效配置及实际设备时序留原组待证；组及三个子门、R、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

## 现行归属与结转说明

- `H`／`S`／`X` 是清单组与文件的归属键，不是方法批次或子域标签；`a`／`b` 是同组物理文件键（H02a 为 `d3ddevice.cpp`，H02b 为 `d3ddevice.h`）。每个定义按实际所在文件归账；配对声明、重复调用和跨组直接边不重复计入。
- 历史文件队列的「一类或 1–5 方法」是旧拆分指引，不是当前规则或数量上限。现行批界由同一合同决定：从入口、参数和空绑定分流，经采样器／阶段状态与缓存，到设备提交、失败传播及缓存更新，完整状态链在一批内一次结转；必要的跨组定义仅作边证。已逐签名核实的本组定义才勾选；候选映射、生产配置和运行未核实则保留待证，不扩大到整个类。

## 模块与互斥子域父项

- [ ] M08 模块审查/验收完成：九子域及全部模块验收门完成才可勾。
  - [ ] D 设备/资源/状态：13组26文件；H01/H02/H03/H17/H18/H20/H39/H40/H47/H57/H67/H76/H77。
  - [ ] T 硬件文字：2组4文件；H05/H06。
  - [ ] B 画刷/色源/缓存：21组39文件；H27/H28/H29/H30/H31/H32/H36/H37/H38/H41/H48/H49/H50/H53/H54/H55/H64/H65/H66/H71/H72。
  - [ ] P 几何/管线/顶点：10组18文件；H04/H19/H21/H26/H51/H52/H56/H74/H75/H83。
  - [ ] S 根shader实现：8组16文件；H43/H45/H58/H59/H60/H61/H62/H63。
  - [ ] R 硬件目标/回退：9组18文件；H15/H16/H42/H46/H68/H69/H70/H73/H82。
  - [ ] A 配置/诊断/数据：10组12文件；H22/H23/H24/H25/H44/H78/H79/H80/H81/H84。
  - [ ] Q shader源/工具/模板：17组28文件；S01–S17。
  - [ ] X DirectXLayer：36组36文件；X01–X36。

## 分页与创建覆盖对账

| 页 | 真实组集合 | 组/文件 | 原队列 |
|---|---|---:|---|
| [001](checklist-001.md) | H01–H06、H15–H29 | 21/37 | queue001 |
| [002](checklist-002.md) | H30–H32、H36–H53 | 21/38 | queue001 |
| [003](checklist-003.md) | H54–H74 | 21/42 | queue001 |
| [004](checklist-004.md) | H75–H84、S01–S11 | 21/27 | queue001/002 |
| [005](checklist-005.md) | S12–S17、X01–X15 | 21/32 | queue002 |
| [006](checklist-006.md) | X16–X36 | 21/21 | queue002 |

六页各21组、各90行；21×6=126组，37+38+42+27+32+21=197文件。queue001为73组133文件，queue002为53组64文件；H73/133+S17/28+X36/36=126/197。逐组原fileId集合各出现一次，每组稳定任务ID、queue链接及三个缩进未勾子门齐全。上述仅创建层对账，方法/support/review链尚未展开，不勾模块验收门。
不从物理分母推导方法数；S13四变体和S17六文件分别保留。模板、实例化、显式特化、共享定义及包含者交叉去重待实际展开；零方法须证据，无法解析保持NeedsEvidence；Unmapped不得跳审或凭无同名命中判缺实现。不预造空review。

<a id="m08-light-reconciliation"></a>

## 轻量余量对账（仅文档）

- **归属可复核：** 六页分区见上表；[C14 逐组回连](../coverage-008-m08.md)列出 126 个原组键及 197 个物理 fileId，可核归属，不是局部证据状态表。
- **前次 92／26／8 分类未确认：** 本次所核主账、逐组归属表及串行索引未提供三类各自的完整组键或可重算分区，无法核对互斥性与全量覆盖。三数相加等于 126 只验算总和，不确认分类；不据此更新进度或余量。局部证据仍按原组记载，例如 [H38 本类差集](#h38-constant-alpha-scalable-color-source-local)只说明该批普通显式余键为空，不代表组已验收。
- **正式状态不变：** 本次未读源码、未新增静态证据或 Reviewed。完整方法分母仍 `Unknown / MethodInventoryIncomplete`；配置、ABI、生产绑定、候选等价及运行验收仍待证。组子门、子域、M08 和全局正式门不勾；x86/x64 × 原生/托管四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-hardware-text-package"></a>

### T 硬件文字共享工作包

[H05／H06 队列](../../plans/m08-device/queue-001.md#L16-L17)同属 T／C3，共用字形缓存到绘制的交接背景，但不合并审查或计数。[原物理账](../../inventory/m08-device/files-001.md#L22-L25)保持 H05a/H05b、H06a/H06b 各归原组，两个父项仍 `PendingExpansion`。

H05 已落盘分配、上传、帧末回收及[绘制暂存内存借用](#h05-glyph-bank-painter-memory-local)，`CD3DGlyphBank` 普通显式差集清空。同文件其他类仍留原账，不另开入口；H06 [构造／析构](#h06-painter-lifetime-local)、[入口](#h06-painter-entry-local)、[画刷](#h06-painter-brush-local)、[循环与收尾](#h06-painter-loop-local)、[矩形派发与绘制策略](#h06-painter-draw-local)及[顶点填充／纹理准备](#h06-painter-vertex-local)分批结转；[尾部支持与有限对账](#h05-h06-reconciliation-local)已按文档证据结转，跨组调用不重复计；串行已交接至 [H15 创建／初始化与部分失败回滚](#h15-swapchain-create-local)，不计入 T 包。

<a id="h05-glyph-bank-allocation-local"></a>

#### H05／T／C3：字形库分配生命周期（有限静态）

- [组内逐签名证据](checklist-001.md#h05-glyph-bank-allocation-review)先写并回读；局部 known／原生静态 Reviewed 各 **0 → 10**。唯一新增定义键：H05a `{52, 87, 160, 490, 562}`；H05b `{250, 251, 252, 253, 285}`。配对声明、直接边、宏及 tank 内部定义不计；`ReleaseStubs` 供后续回链，不重计。
- **待证仍归 M08/H05：** 候选 realization 委托的生产绑定、实际设备串行化／失效行为、有效诊断配置、x86/x64 ABI 及托管 HRESULT／资源所有权等价未确认；具体验收场景见组内证据。该次分配结转不含上传、帧末回收或同组其他类；不推候选缺实现，不扩充正式分母。
- H05/H06、T、M08 及全局正式门保持未勾，正式完整方法分母仍 `Unknown / MethodInventoryIncomplete`；x86/x64 × 原生/托管四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="h05-glyph-bank-upload-local"></a>

#### H05／T／C3：暂存表面复用与字形数据上传（有限静态）

- [组内逐签名证据](checklist-001.md#h05-glyph-bank-upload-review)已先落盘并回读；H05 局部 known／原生静态 Reviewed 各 **10 → 12**。唯一新增定义键为 H05a `{418, 315}`，与分配批无交集；H05b 无新增。包装、配对声明、已审析构、设备包装及 H06 消费边不重计。
- **待证仍归 M08/H05：** 字形生产绑定、设备串行化与失效时的借用寿命、有效诊断配置、x86/x64 ABI、托管 HRESULT／所有权等价；具体验收场景见组内记录。帧末缓存回收与失效只登记，不计入本批。
- H05/H06 仍 `PendingExpansion`，组子门、T、M08 及全局正式门不勾。正式完整方法分母仍 `Unknown / MethodInventoryIncomplete`；x86/x64 × 原生/托管四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="h05-glyph-bank-frame-cleanup-local"></a>

#### H05／T／C3：帧末缓存回收与失效（有限静态）

- [逐签名证据](checklist-001.md#h05-glyph-bank-frame-cleanup-review)先落盘并回读；局部 known／原生静态 Reviewed 各 **12 → 14**（H05a **7 → 9**，H05b 仍 **5**）。净增 H05a `{128,609}`，与分配／上传键不交；既审 `ReleaseStubs`／`CountTanks`、配对声明、包装、管理器、诊断宏和直接边不重计。
- **同类差集：** `CD3DGlyphBank` 普通显式余键由 H05a `{128,609}`、H05b `{255}` 收至仅 H05b `{255}`（`GetGlyphPainterMemory`）；其后结转见[绘制暂存内存借用](#h05-glyph-bank-painter-memory-local)。
- **同文件其他类余键（不计、不另开入口）：** `CD3DGlyphTank`：H05a `{643,687,713,787,836,869}`、H05b `{104,124–134,152–154,157–158}`；`CD3DGlyphBankTemporarySurface`：H05a `{893,918,932}`、H05b `{52,53,54,56}`。两类 `PERFMETER` 条件定义另留 H05b `{66,146}`；宏展开、继承与隐式成员不属于普通显式差集。这里是局部定义定位，不是对其他类的逐签名审查或正式盘点结论。
- **待证仍归 M08/H05：** 生产绑定、有效诊断配置、设备串行化与失效时的借用寿命、x86/x64 ABI、托管 HRESULT／所有权及帧末语义等价与验收。H05/H06 仍 `PendingExpansion`，组子门、T、M08 及全局正式门不勾；正式完整方法分母仍 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="h05-glyph-bank-painter-memory-local"></a>

#### H05／T／C3：绘制暂存内存借用与同类差集收尾（有限静态）

- [逐签名证据](checklist-001.md#h05-glyph-bank-painter-memory-review)先落盘并回读；局部 known／原生静态 Reviewed 各 **14 → 15**（H05a 仍 **9**；H05b **5 → 6**），唯一新增定义键 H05b `{255}`。`CD3DGlyphBank` 普通显式余键 H05a `∅`、H05b `{255} → ∅`；消费、内存块和帧末清理只回链。
- 同文件其他类普通及 `PERFMETER` 条件余键沿用[帧末批定位](#h05-glyph-bank-frame-cleanup-local)，未逐签、不计数、不另启。owner M08/H05 的生产绑定、设备串行化／失效时序、有效诊断配置、ABI、托管映射及验收仍待证。
- H05/H06、T、M08 及全局正式门不勾，H05/H06 仍 `PendingExpansion`；正式完整方法分母 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="h05-glyph-tank-local"></a>

#### H05／T／C3：`CD3DGlyphTank` 普通生命周期（有限静态）

- [逐签实证](h05-h06-local-reconciliation.md#h05-glyph-tank-review)先落盘并回读，再按[原差集表](h05-h06-local-reconciliation.md#h05-h06-difference)一次结转普通定义 **22** 键（H05a **6**、H05b **16**）；tank 已定位普通余键为空。局部 known／原生静态 Reviewed 各 H05 **15 → 37**、H06 **20 → 20**、T 两组 **35 → 57**。`CD3DGlyphBank` 原 **15** 键不重计，前次对账历史保留。
- 未并入 `CD3DGlyphBankTemporarySurface`、两类 `PERFMETER` 条件定义或 H06。待证仍归 M08/H05；H05/H06 保持 `PendingExpansion`，候选映射 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`，组子门、T、M08 和全局正式门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。[后续：暂存表面普通包已交付](#h05-temporary-surface-local)。

<a id="h05-temporary-surface-local"></a>

#### H05／T／C3：`CD3DGlyphBankTemporarySurface` 普通表面生命周期（有限静态）

- [逐签证据](methods-h05-temporary-surface.md#h05-temporary-surface-review)先落盘并回读，再在[同一差集](h05-h06-local-reconciliation.md#h05-h06-difference)一次结转 H05a `{893,918,932}`、H05b `{52,53,54,56}`。局部 known／原生静态 Reviewed 各：H05 **37 → 44**（a **15 → 18**、b **22 → 26**），H06 **20 → 20**，T 两组 **57 → 64**。已审 bank／tank 不复读、不重计。
- H05 已定位普通显式余键为空。b `{66,146}` 为原账中两条 `PERFMETER` 条件定义，不计；其余已定位边界属声明、计量／分配宏、继承／隐式成员及配置等支持待证。不是正式完整盘点或有效配置闭包。生产绑定、设备失效与借用寿命、ABI、托管 HRESULT／所有权和验收仍待证。
- H05/H06 仍 `PendingExpansion`，映射 `NeedsEvidence`，组子门、T、M08 及全局正式门不勾，分母 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`。[后续 H70](../../reviews/m01-av/index.md#m08-h70-3d-software-fallback-next)已另批结转。

<a id="h06-painter-lifetime-local"></a>

#### H06／T／C3：硬件字形绘制器构造与析构（有限静态）

- [逐签名证据](checklist-001.md#h06-painter-lifetime-review)先落盘并回读；H06 局部 known／原生静态 Reviewed 各 **0 → 2**，仅 H06a `{24,29}`，H06b 无新增。颜色源出参边、调用作用域、配对声明、释放宏与 H05 借用不计。
- owner M08/H06 待证：托管 `ReleasePainter` 生产绑定、空槽／失败释放及回退顺序、有效配置、ABI、HRESULT／所有权映射与验收。未完成 H06 盘点，不推算其总数；H05/H06 仍 `PendingExpansion`，正式门不勾，分母 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="h06-painter-entry-local"></a>

#### H06／T／C3：Paint 入口、普通字形资源及变换／失败接口（有限静态）

- [证据](h06-painter-entry.md)已落盘回读；[签名框](checklist-001.md#h06-painter-entry-review)结转 H06a `{238,275,396}`、H06b `{92,93,94}`，局部 known／原生静态 Reviewed 各 **2 → 8**，含原构造／析构。本批不结转 `Paint` a:44；[后续分片](h06-painter-entry.md#结转边界与待证)独列，外部合同与配对声明不重计。
- H05/H06 保持 `PendingExpansion`；T、M08 与全局正式门不勾，正式分母 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`。绑定、配置、ABI、HRESULT／所有权与运行验收仍待证。后续证据见 [H06 画刷分片](#h06-painter-brush-local)。

<a id="h06-painter-brush-local"></a>

#### H06／T／C3：Paint 混合／画刷／绘制状态与 InspectBrush（有限静态）

- [证据](h06-painter-brush.md)已先落盘并回读；[签名框](checklist-001.md#h06-painter-brush-review)只结转 H06a `{313}`，H06b 无新增。H06 局部 known／原生静态 Reviewed 各 **8 → 9**，累计 a `{24,29,238,275,313,396}`、b `{92,93,94}`。a:99–145 只作 `Paint` 分片证据，a:44 仍不结转；设备状态、模板实例、条件支持和声明不重计。
- H05/H06 仍 `PendingExpansion`；正式门不动，分母 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`。托管绑定、配置、ABI、HRESULT／所有权映射与运行验收仍待证。后续见[循环与收尾](#h06-painter-loop-local)。

<a id="h06-painter-loop-local"></a>

#### H06／T／C3：Paint 子字形资源循环与同链收尾（有限静态）

- [分片证据](h06-painter-loop.md)已落盘回读；[签名框](checklist-001.md#h06-painter-entry-review)合并 a:43–221 后仅结转 H06a `{44}`，H06b 无新增。H06 局部 known／原生静态 Reviewed 各 **9 → 10**；累计 a `{24,29,44,238,275,313,396}`（7）、b `{92,93,94}`（3），与历史批键互斥。H05 局部仍 **15**；T 的 H05/H06 两组局部小计 **24 → 25**，不是模块正式分母。直接边、模板、实例、条件绑定与声明不计。
- H05/H06 仍 `PendingExpansion`；T、M08 和全局正式门不勾，正式分母 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`。托管绑定、配置、ABI、HRESULT／所有权映射及运行验收仍待证。后续见[矩形派发与绘制策略](#h06-painter-draw-local)。

<a id="h06-painter-draw-local"></a>

#### H06／T／C3：矩形派发与单／三遍扇形策略（有限静态）

- [证据](h06-painter-draw.md)先落盘并回读；[签名框](checklist-001.md#h06-painter-draw-review)只结转 H06a 三个模板定义 `{423,453,511}`；H06b 无新增。H06 局部 known／原生静态 Reviewed 各 **10 → 13**，累计 a `{24,29,44,238,275,313,396,423,453,511}`（10）、b `{92,93,94}`（3）。H05 局部仍 **15**，T 两组局部小计 **25 → 28**，不是正式分母。五个条件绑定、实例、声明、外部直接边及 `Paint` 不重计。
- H05/H06 仍 `PendingExpansion`；T、M08 和全局正式门不勾，正式分母 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`。有效配置、生产绑定、ABI、HRESULT／所有权等价与运行验收待证。后续见[顶点填充／纹理准备](#h06-painter-vertex-local)。

<a id="h06-painter-vertex-local"></a>

#### H06／T／C3：四种顶点填充与纹理准备（有限静态）

- [证据](h06-painter-vertex.md)先落盘并全文回读；[签名框](checklist-001.md#h06-painter-vertex-review)一次结转 H06a `{553,566,580,598,617,641,664}`，H06b 无新增。H06 局部 known／原生静态 Reviewed 各 **13 → 20**，累计 a `{24,29,44,238,275,313,396,423,453,511,553,566,580,598,617,641,664}`（17）、b `{92,93,94}`（3）。H05 局部仍 **15**，T 两组局部小计 **28 → 35**，不是正式分母。
- 四类定义无局部条件编译；`CVertM1_CT` 继承填充，`CVertBM` 两条绑定共享定义。a:681–687 的五个条件指针初始化、实例、声明、外部直接边和既审方法不计。a:676 后至文件末无新增显式方法，不等于支持闭包或组完成。
- H05/H06 仍 `PendingExpansion`，候选映射 `NeedsEvidence`；T、M08 和全局正式门不勾，正式分母 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`。有效配置、生产绑定、ABI、HRESULT／所有权等价与运行验收待证。[尾部支持结转](#h05-h06-reconciliation-local)不改变该批计数。

<a id="h05-h06-reconciliation-local"></a>

#### H05/H06／T／C3：尾部支持与有限对账

- [五条条件绑定及编译／诊断边](h05-h06-local-reconciliation.md#h06-tail-support)和[显式差集、待证](h05-h06-local-reconciliation.md#h05-h06-difference)已落盘回读，[组清单](checklist-001.md#h06-painter-vertex-review)回链；这是文档对账，不是有效配置或生产绑定闭包。净增 0；局部 known／原生静态 Reviewed 各维持 H05 **15**、H06 **20**、T 两组 **35**。
- H05 bank 与 H06 已登记窗口普通显式余键为空；H05 同文件其他类普通与 `PERFMETER` 余项保留，未逐签。有效配置、生产绑定、候选映射、ABI、HRESULT／所有权及验收仍待证。
- H05/H06 `PendingExpansion`，组子门、T、M08 和全局正式门均不勾；分母 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`。后续交接见 [H15 局部结转](#h15-swapchain-create-local)。

<a id="h15-swapchain-create-local"></a>

#### H15／R／C7：普通链创建、初始化与部分失败回滚

- [独立证据](methods-h15-swapchain-create.md)先写并全文回读；[组内签名框](checklist-001.md#h15-swapchain-create-review)对应唯一新增定义键 H15a `{42,132,172,204,223}`，H15b 新增 0。局部 known／原生静态 Reviewed 各 **3 → 8**（H15a 8、H15b 0）；基线是[既审普通 DC 三键](checklist-001.md#h15-dc-pilot) `{268,333,364}`，只回链。H16/H42、声明、宏和跨组边不增账。
- 待证仍归 H15：C7 的生产选路与 ABI／托管绑定、原生失败出参责任、引用身份、HRESULT 与延迟回收顺序、候选等价；工厂出参清空不等于同步销毁。H15 `PendingExpansion`，映射 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`；组子门、子域、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
- 串行交接至下方 [H15 释放包](#h15-swapchain-release-local)，已有限结转。

<a id="h15-swapchain-release-local"></a>

#### H15／R／C7：资源管理器释放与配对释放器

- [独立证据](methods-h15-swapchain-release.md)先写并全文回读；[组内签名框](checklist-001.md#h15-swapchain-release-review)一次结转 H15a `{304}`、H15b `{45,48}`。局部 known／原生静态 Reviewed 各 **8 → 11**（H15a 9、H15b 2）；管理器、析构、创建及普通 DC 不重计，H16/H42 不增账。
- H15 已定位普通显式差集为空；`DBG`／`PERFMETER` 配置绑定、仅声明及跨组呈现／重置合同留待证，不拆新普通方法包。H15 仍 `PendingExpansion`，映射 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`；组子门、子域、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
- 串行交接至下方 [H16 软件 DC 链整类有限批](#h16-swdc-lifecycle-local)，已有限结转。

<a id="h16-swdc-lifecycle-local"></a>

#### H16／R／C7：软件 DC 链整类有限静态

- [独立证据](methods-h16-swdc-lifecycle.md)先写并全文回读；[组内签名框](checklist-001.md#h16-swdc-lifecycle-review)只结转 H16a `{32,58,82}`，H16b 新增 0。以[既审 DC 两键](checklist-001.md#h16-dc-pilot) `{155,201}` 为基线，局部 known／原生静态 Reviewed 各 **2 → 5**（H16a 5、H16b 0）。整类普通显式余键为空；H15、H42、继承定义、配对声明、宏及底层读回不另计，试点历史账不改。
- C7 生产选路与绑定、GDI 删除结果、失败 HRESULT／回收时机和候选等价留 H16 待证。H16 仍 `PendingExpansion`，映射 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`；组子门、子域、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
- 串行交接至下方 [H42 窗口目标生命周期](#h42-display-target-create-local)，已有限结转。

<a id="h42-display-target-create-local"></a>

#### H42／R／C7：窗口目标创建、初始化与失败清理

- [独立证据](methods-h42-display-target-create.md)先写并全文回读；[组内签名框](checklist-002.md#h42-display-target-create-review)一次结转 H42a `{41,153,184,228}`、H42b 新增 0。以[既审 Present 两键](checklist-002.md#h42-present-caller) `{360,537}` 为底账，局部 known／原生静态 Reviewed 各 **2 → 6**（H42a 6、H42b 0）。H46 窗口子类、H02/H03、基类、宏和头文件配对声明不增账；试点历史账不改。
- 已证工厂成功交付的是完成零尺寸初始化的目标，不是已可呈现的链；失败释放目标引用并清空出参，随后归还临时设备引用和管理器租期。C7 生产选路与绑定、实际失败与回收时机、候选等价仍留待证。H42 `PendingExpansion`，映射 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`；组子门、子域、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
- 串行交接至下方 [H42 窗口目标失效状态](#h42-invalidation-local)，已有限结转。

<a id="h42-invalidation-local"></a>

#### H42／R／C7：窗口目标失效登记、清空与可用性判定

- [独立证据](methods-h42-invalidation.md)先写并全文回读；[组内签名框](checklist-002.md#h42-invalidation-review)一次结转 H42a `{513,589}`、H42b `{156}`，局部 known／原生静态 Reviewed 各 **6 → 9**（H42a 8、H42b 1）。[生命周期](#h42-display-target-create-local)和[呈现调用方](checklist-002.md#h42-present-caller)共六键只回链；基类、外组、宏和配对声明不重计。
- 静态区分了禁用时不登记、空矩形信号、区域并集、顺序清空及链可用性；清空失败可部分完成，既审 Present 忽略清空结果，窗口重设调用点则返回该失败。C7 生产选路与绑定、有效配置、实际 HRESULT／资源回收时机及候选等价仍待证。H42 `PendingExpansion`，映射 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`；组子门、子域、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
- 串行交接至下方[普通绘制派发](#h42-draw-dispatch-local)，已有限结转。

<a id="h42-draw-dispatch-local"></a>

#### H42／R／C7：六个普通绘制入口派发

- [同次目标状态与调用边](methods-h42-draw-dispatch.md)先落证并全文回读；[逐键签名框](checklist-002.md#h42-draw-dispatch-review)一次结转 H42a `{1079,1112,1149,1188,1222,1250}`、H42b 新增 0。局部 known／原生静态 Reviewed 各 **9 → 15**（H42a 14、H42b 1）。九个历史键只回链；配对声明、诊断支持、宏、候选和外组接缝不增账。
- 已证禁用跳过基类和标记、启用限定名转交、基类非失败后才走 DBG 内容标记；不把标记当作绘制、链可用或呈现成功。C7 生产选路、x86/x64 原生与托管绑定、有效配置、实际返回及状态消费与候选等价仍待证。H42 `PendingExpansion`、映射 `NeedsEvidence`、正式分母 `Unknown / MethodInventoryIncomplete`；组及三个子门、子域、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
- 本批结转时的普通显式余键为 H42a `{258,277,306,334,1284,1314}`、H42b 无；串行交接至下方[清屏与 3D 会话](#h42-clear-3d-local)，已有限结转。

<a id="h42-clear-3d-local"></a>

#### H42／R／C7：窗口目标清屏与 3D 会话交接

- [同次实证](methods-h42-clear-3d.md)先落证并回读；[逐键签名框](checklist-002.md#h42-clear-3d-review)一次结转 H42a `{277,306,334}`、H42b 新增 0。局部 known／原生静态 Reviewed 各 **15 → 18**（H42a 17、H42b 1）；既审十五键、配对声明、基类及已有 H02 设备边不重计。
- 清颜色与 3D 清深度分别取证；非失败 Clear 的 DBG 标记不证明写入；Begin 可空边界进入；已转交的活动 End 即使反向复制失败也恢复边界，不把禁用返回当作已退出。C7 生产选路、绑定、有效配置、实际结果及候选等价仍待证。H42 `PendingExpansion`、映射 `NeedsEvidence`、正式分母 `Unknown / MethodInventoryIncomplete`；组及三个子门、子域、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
- 本批结转时的普通显式余键为 H42a `{258,1284,1314}`、H42b 无；串行交接至下方[普通帧时序与推进](#h42-frame-timing-local)，已有限结转。

<a id="h42-frame-timing-local"></a>

#### H42／R／C7：窗口目标帧时序与推进

- [同批证据](methods-h42-frame-timing.md)先落证并全文回读；[逐键签名框](checklist-002.md#h42-frame-timing-review)一次结转 H42a `{1284,1314}`、H42b 0。局部 known／原生静态 Reviewed 各 **18 → 20**（H42a 19、H42b 1）；既审十八键、H02、外组调度边及配对声明不重计。
- 等待返回无硬件是回退信号，不是自动软切换；推进是有条件的无返回转交，管理器即使呈现失败也走推进清理，不等于设备必定处理该帧。C7 生产选路、双架构绑定、有效配置和实际结果消费仍待证。H42 `PendingExpansion`、映射 `NeedsEvidence`、正式分母 `Unknown / MethodInventoryIncomplete`；组及三个子门、子域、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
- 普通显式余键 H42a `{258}` 与条件步进支持保留原组，不并排调度。串行交接至下方 [H46 窗口调整尺寸与交换链重设](#h46-resize-local)，已有限结转。

<a id="h46-resize-local"></a>

#### H46／R／C7：窗口调整尺寸、交换链换代与失败清理

- [同批独立证据](methods-h46-resize.md#h46-resize-review)先落盘并全文回读；[逐键签名框](checklist-002.md#h46-resize-review)一次结转 H46a `{211,247}`，H46b 0。H46 局部 known／原生静态 Reviewed 各 **0 → 2**；H42、H15、H02、外组边、声明、宏与候选均不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。
- 零尺寸先归还旧面与旧链再禁用；建链、取面失败禁用并按显示失效码缓存，但清脏区失败绕过禁用分支、保留新引用及原开关，不是事务回滚。生产选路、有效配置、双架构原生／托管绑定和失败状态消费待证。组仍 `PendingExpansion`，映射 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`；三个子门、R、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
- 历史批只结转两键；余键及头文件支持在下方[整类有限收尾](#h46-hwnd-handoff-local)对账。

<a id="h46-hwnd-handoff-local"></a>

#### H46／R／C7：窗口派生构造、初始化与整类有限收尾

- [独立证据](methods-h46-hwnd-handoff.md)已写回并全文回读；[逐键签名框](checklist-002.md#h46-hwnd-handoff-review)一次结转 H46a `{45,69,142,159,179,192}`。局部 known／原生静态 Reviewed 各 **2 → 8**（H46a 8、H46b 0），普通显式差集为空。Resize／换代 `{211,247}` 只回链；H42 工厂／析构、基类、声明、隐式析构及分配宏不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。
- 工厂先持有目标引用再虚调 Init；零尺寸不建链，首次使用前须 Resize；格式失败归还由工厂负责。C7 生产选路、配置、双架构绑定、实际失败消费及候选等价仍待证。组仍 `PendingExpansion`、映射 `NeedsEvidence`、正式分母 `Unknown / MethodInventoryIncomplete`；三子门、R、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
- H46 批只登记后继；后续交付见[动态索引](../../reviews/m01-av/index.md#m08-h47-startup-next)。

<a id="h47-startup-local"></a>

#### H47／D／C0：硬件启动与设备管理器创建交接

- [独立证据](methods-h47-startup.md)先落盘并全文回读；[原组签名框](checklist-002.md#h47-startup-review)一次结转 H47a `{35}`，局部 known／原生静态 Reviewed 各 **1 → 2**（H47a 2、H47b 0）。[既审关停](#m08-shutdown-handoff-next)与 [H03 Create／Init](#h03-manager-initialization-next)仅回链，净增 0；物理账及映射结果不增。H47 两文件普通显式差集为空，不另拆。
- 启动成功仅建立管理锁；`Create` 的失败 HRESULT 经 `HwStartup` 原样返回，由 attach 消费为 `FALSE`，不在该出口回滚。E1/E2 待证；H47/H03 仍 `PendingExpansion`，映射 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

## 模块验收门

- [ ] 所有组完整展开；每个文件回连到方法或支持处置，PendingExpansion为零。
- [ ] 全部纳入原方法独立签名框静态Reviewed；条件分支、共享定义和CandidateOnly去重并说明边界。
- [ ] 非方法支持/生成/构建/数据/调试文件均有读取证据、producer/consumer、适用分支和处置；不可核实内容逐项验收。
- [ ] 映射缺口/疑似缺实现逐项有搜索范围、原/候选边、反证边界、唯一owner、影响和下一取证动作。
- [ ] NeedsEvidence逐项验收；未闭环保持待证，只有明确静态交付处置决定才可勾对应处置项，不伪造已证或运行通过。
- [ ] inventory↔queue↔checklist↔method/support↔review/issues双向核对无遗漏/重复，父项按子项重算并实际回读。

<a id="h01-local"></a>
## H01 局部交付（权威账）

- [M08-S2-H01](checklist-001.md#h01-task) 唯一归属 H01a/H01b；[B01 色源关联与资源释放](methods-h01.md#h01-source-lifetime) 9 项，[B02 有效区域与更新跟踪](methods-h01.md#h01-valid-area) 10 项，[B03 Lock／系统内存准备与同步及同类虚入口](methods-h01.md#h01-lock) 5 项，累计静态 Reviewed **24 个显式签名**（H01a 22、H01b 2）。[类余项](methods-h01.md#h01-class-remainder)：`CDeviceBitmap` 16 项、`DeviceBitmapInfo` 8 项，两类无已知未审本体。仅普通图形兼容和资源寿命。
- L1–L4 待证留原组；映射 NeedsEvidence，H01 仍 PendingExpansion、全组方法分母 Unknown / MethodInventoryIncomplete。不以局部对账替代整组同步门。H01 三子门、D、模块及全局正式门保持未勾；四格（x86/x64 × 原生/托管）均 NotRun，Stage3=GlobalLocked。
- 仅由[动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)调度；本批未领取后继。M07 局部未审、待证和正式门保持原状。

<a id="h02-local"></a>
## H02 局部交付（权威账）

- [M08-S2-H02](checklist-001.md#L13) 唯一归属 H02a/H02b；[B01 创建首片](checklist-001.md#h02-b01) 3 项＋[B02 纹理格式能力](checklist-001.md#h02-b02) 5 项＋[B03 多重采样能力与回退](checklist-001.md#h02-b03) 5 项＋[B04 渲染目标格式检查](checklist-001.md#h02-b04) 5 项＋[B05 基本能力与渲染状态自检](checklist-001.md#h02-b05) 2 项＋[B06 创建期驱动兼容政策](checklist-001.md#h02-b06) 1 项＋[B07 场景生命周期](checklist-001.md#h02-b07) 2 项＋[B08 渲染目标绑定](checklist-001.md#h02-b08) 2 项＋[B09 深度模板绑定与解绑](checklist-001.md#h02-b09) 2 项＋[B10 当前视口／矩形裁剪](checklist-001.md#h02-b10) 3 项＋[B11 3D 变换提交](checklist-001.md#h02-b11) 1 项＋[B12 清屏状态提交](checklist-001.md#h02-b12) 2 项＋[B13 纹理绑定、采样器与阶段状态提交](checklist-001.md#h02-b13) 3 项＋[B14 效果管线着色器对象取得、绑定与回收](checklist-001.md#h02-b14) 7 项＋[B15 浮点格式能力与 Blur 选型](checklist-001.md#h02-b15) 1 项，[B16 着色器常量与相邻采样提交](checklist-001.md#h02-b16) 完成继承包装及直接边的静态勾证，新增原定义 **0**；旧 H11 的物理归属冲突仅作边证，未恢复旧组。[B17 已绑定流的三角图元提交](checklist-001.md#h02-b17) 新增 **5** 个原定义（H02a 3、H02b 2）；[B18 普通 UP 三角图元提交](checklist-001.md#h02-b18) 新增 **2** 个原定义（H02a 2、H02b 0）；[B19 大图元切分与分批提交](checklist-001.md#h02-b19) 新增 **1** 个原定义（H02a 1、H02b 0）；[B20 整面纹理复制](checklist-001.md#h02-b20) 新增 **1** 个原定义（H02a 1、H02b 0）；[B21 表面矩形复制与缩放](checklist-001.md#h02-b21) 新增 **2** 个原定义（H02a 1、H02b 1），[B22 系统内存表面与纹理上传](checklist-001.md#h02-b22) 新增 **4** 个原定义（H02a 4、H02b 0）；[B23 通用纹理创建与兼容路径](checklist-001.md#h02-b23) 新增 **1** 个原定义（H02a 1、H02b 0），[B24 系统内存像素引用创建](checklist-001.md#h02-b24) 新增 **1** 个原定义（H02a 1、H02b 0）；[B25 渲染目标表面创建与资源登记](checklist-001.md#h02-b25) 新增 **2** 个原定义（H02a 2、H02b 0）；[B26 渲染目标读回提交](checklist-001.md#h02-b26) 新增 **1** 个原定义（H02a 1、H02b 0）；[B27 附加交换链创建](checklist-001.md#h02-b27) 新增 **1** 个原定义（H02a 1、H02b 0）；[B28 取得已有交换链](checklist-001.md#h02-b28) 新增 **1** 个原定义（H02a 1、H02b 0）；[B29 一次呈现与失败传播](checklist-001.md#h02-b29) 新增 **4** 个原定义（H02a 4、H02b 0）；[B30 呈现节拍与栅线](checklist-001.md#h02-b30) 经回读确认新增 **3** 个原定义（H02a 1、H02b 2）；以 B29 后 70 项为底账，B30 结转至 **73**（H02a 63、H02b 10）；[B31 GPU marker 插入与同次失败清理](checklist-001.md#h02-b31) 经回读确认新增 **7**（H02a 2、H02b 5），B31 结转至 **80**（H02a 65、H02b 15）；[B32 呈现排队计量](checklist-001.md#h02-b32) 新增 **7** 个原定义（H02a 4、H02b 3），结转至 **87**（H02a 69、H02b 18）；[B33 普通帧推进](checklist-001.md#h02-b33) 经小表回读新增 **1** 个原定义（H02a 1、H02b 0），结转至 **88**（H02a 70、H02b 18）；[B34 设备不可用](checklist-001.md#h02-b34) 新增 **2** 个原定义（H02a 2、H02b 0），结转至 **90**（H02a 72、H02b 18）；[B35 普通图形入口保护](checklist-001.md#h02-b35) 实证表回读后一次结转新增 **5**（H02a 4、H02b 1），结转至 **95**（H02a 76、H02b 19）。
- [B36 顶点／索引缓冲创建](checklist-001.md#h02-b36) 实证表回读后一次结转新增静态 Reviewed **2**（H02a 2、H02b 0），B36 结转至 **97 个显式签名**（H02a 78、H02b 19）。B36 的配对声明、分配／错误共享边、既有定义、H26 所有权交接及托管候选不计；生产路由、失败出参与归还观察留 E1，诊断配置和两架构实际绑定留 E2。B22 的引用表面分支、B25 的包装／登记／调用边、B26 的跨组助手及调用边、配对声明及候选均不重计；与 H01 分账。
- E1 映射、E2 支持/配置及 B02–B05 的委托与配置可达性／实际绑定均留 H02 待证；B04 的 GetDC 重试/输出、场景失败与释放及断言合同，以及 B05 的能力/状态、返回与清理合同各见该批待证。B06 的显示快照、跳过配置、诊断及失败合同，与 B07 的场景重试、断言／空设备、失败状态及实际绑定均留 E1/E2 待证。B08 的身份判定、提前失败清理、效果专用候选边及生产绑定同留 E1/E2。B09 的准备／绘制状态、尺寸缓存、解绑身份及实际调用绑定留原组 E1/E2。B10 的裁剪分流、视口及变换缓存、失败状态和实际设备绑定也留原组 E1/E2。B11 的实际绘制入口、矩阵来源、缓存与返回合同及生产绑定继续留 E1/E2。B12 的尺寸来源、解绑和清屏失败状态、候选清屏范围与生产绑定同留 E1/E2。B13 的字形／色源实际可达性、原生绑定错误映射、边界与资源记账留 E1，生产委托／原生槽与平台配置留 E2。B14 的默认资源实际入口、对象归属、失败出参／重试、绑定和回收仍留 E1；资源封装及生产委托／原生槽配置留 E2。B15 的实际 Blur 入口、格式分流与创建失败清理／返回留 E1；探测委托、原生槽及架构绑定留 E2。B16 的值比较、索引版本约束、采样顺序、顶点路径与提交失败后的缓存／解绑观察留 E1；生产委托、槽位、向量布局、架构及实际数学配置留 E2。B17 的实际绘制入口、计量启用与失败返回／异常合同留 E1，列表委托及原生槽的两架构实际绑定留 E2。B18 的生产调用方、候选映射、回退绑定与计量合同留 E1，实际配置及 x86/x64 绑定留 E2。B19 的跨批条带绕序／剔除、返回、失败后绑定与计量留 E1；生产能力配置及两架构实际委托／原生绑定留 E2。B20 的生产调用、表面与场景约束、失败后目标内容和失效记录／归还时序留 E1；生产配置及两架构实际调用绑定留 E2。B21 的表面、过滤与场景限制、计量及失败返回／异常差异留 E1；生产配置及两架构实际委托／原生绑定留 E2。B22 的实际暂存选路、池／格式／脏区、分配回收、失败后目标及解锁／引用归还时序、候选生产路由留 E1；生产配置、矩形／点布局与两架构实际槽位／委托绑定留 E2。B23 的普通／共享／暂存生产路径、实际创建参数、句柄写回、已处理丢失的出参、回收重试与包装失败清理留 E1；诊断配置、描述与句柄布局及两架构实际槽／委托绑定留 E2。B24 的生产可达性、像素存储寿命与失败出参留 E1；平台能力、描述布局及两架构实际槽绑定留 E2。B25 的生产路由与委托参数、回收重试、包装失败／异常及登记释放时序留 E1；格式断言／能力配置、ABI 与两架构实际槽位／委托绑定留 E2。B26 的实际读回选路、格式／采样约束、裁剪像素及失败清理留 E1；设备配置、锁定描述布局及两架构实际槽绑定留 E2。B27 的生产创建／回退、包装失败及归还留 E1；能力配置、呈现参数布局及两架构槽／委托绑定留 E2。B28 的生产调用与索引语义、失败出参与归还时序留 E1；生产配置及两架构实际槽绑定留 E2。B29 的真实选路、矩形、DC 与返回观测留 E1，生产分流配置和两架构实际绑定留 E2，判据及下一取证见[组账](checklist-001.md#h02-b29)。B32 的生产路由、计数与消费观察及 active/free 归属留 E1，能力分类、生产委托和两架构查询绑定留 E2，见[B32 组账](checklist-001.md#h02-b32)。[B33](checklist-001.md#h02-b33) 的生产帧号转发、共享设备和资源生命周期观察留 E1，实际绑定、两架构路由及诊断配置留 E2；直接边不重计。[B34](checklist-001.md#h02-b34) 的生产查询、延后处理、通知及资源归属观察留 E1，实际入口保护、步进／跟踪配置和两架构绑定留 E2；未判候选等价。H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete。H02 三子门、D、模块及全局正式门未勾；四格（x86/x64 × 原生/托管）均 NotRun，Stage3=GlobalLocked。后继仅由[动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)登记，本批未领取后继。

- [B37 状态块创建、同次交接与资源管理器借用](checklist-001.md#h02-b37) 实证表回读后一次结转，新增静态 Reviewed **2**（H02a 1、H02b 1），结转至 **99 个显式签名**（H02a 79、H02b 20）。配对声明、已结转共享边、外组登记边与托管候选不计。生产路由、重试、引用交接／归还、借用与登记留 E1；配置、ABI 和两架构实际绑定留 E2。H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete。
- [B38 深度缓冲创建与同次表面交接](checklist-001.md#h02-b38) 实证表落盘回读后新增静态 Reviewed **1**（H02a 1、H02b 0），B38 结转至 **100 个显式签名**（H02a 80、H02b 20）。相邻创建已记或非同合同；声明、绑定回链、外组边及托管候选不计。回退路径、返回、出参与归还留 E1；能力配置、ABI 与两架构绑定留 E2。正式门不变；四格 NotRun，Stage3=GlobalLocked。

- [B39 纹理矩形与同次扇形提交](checklist-001.md#h02-b39) 实证表落盘回读后一次结转，新增静态 Reviewed **4**（H02a 2、H02b 2），B39 结转至 **104 个显式签名**（H02a 82、H02b 22）。配对声明、其它重载、已审状态与 UP、外组边和托管候选不计。E1/E2 待证；H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；正式门不变，四格 NotRun，Stage3=GlobalLocked。

- [B40 资源使用、借用与释放](checklist-001.md#h02-b40) 实证表落盘回读后一次结转，净增静态 Reviewed **11**（H02a 2、H02b 9），B40 结转至 **115 个显式签名**（H02a 84、H02b 31）。四个使用期入口、五个共享借用入口、当前目标解除与队列交接分别取证；既有 104 项、宏、配对声明、跨组直接助手、托管候选均不重计。E1/E2 待证，H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；正式门不变，四格 NotRun，Stage3=GlobalLocked。

- [B41 媒体设备与帧交接](checklist-001.md#h02-b41) 实证表落盘回读后一次结转，净增静态 Reviewed **2**（H02a 2、H02b 0），当前累计 **117 个显式签名**（H02a 86、H02b 31）。只新增 `DrawVideoToSurface`、`InitializeIMediaDeviceConsumer`；既有状态／资源证据、配对声明、跨组直接边和托管候选均不重计。E1/E2 待证，H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；正式门不变，四格 NotRun，Stage3=GlobalLocked。

- [B42 9Ex 字形矩形提交](checklist-001.md#h02-b42) 实证表落盘回读后一次结转，新增静态 Reviewed **2**（H02a 1、H02b 1），当前累计 **119 个显式签名**（H02a 87、H02b 32）。只新增 `ComposeRects` 与同一 Ex 接口的薄读口 `IsExtendedDevice`；声明、既有状态／资源定义、外组边和托管候选不计。E1/E2 待证，H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；正式门不变，四格 NotRun，Stage3=GlobalLocked。

- [B43 线性调色板建立与选中](checklist-001.md#h02-b43) 实证表落盘回读后一次结转，新增静态 Reviewed **1**（H02a 1、H02b 0），B43 结转至 **120 个显式签名**（H02a 88、H02b 32）。只计 `SetLinearPalette`；B02 格式能力、B17 错误处理、配对声明、跨组调用边和托管候选不重计。E1/E2 待证，H02 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；正式门不变，四格 NotRun，Stage3=GlobalLocked。

- [B44 设备标识、分级与类型快照读口](checklist-001.md#h02-b44) 逐签名证据落盘回读后一次结转，净增静态 Reviewed **4**（H02a 0、H02b 4），当前累计 **124 个显式签名**（H02a 88、H02b 36）。既有定义、共享助手及跨组调用不重计；E1/E2 待证，H02 仍 PendingExpansion、分母 Unknown / MethodInventoryIncomplete；正式门不变，四格 NotRun，Stage3=GlobalLocked。

- [B45 绘制计量到呈现发布](checklist-001.md#h02-b45) 两条原定义已落盘回读，净增静态 Reviewed **2**（H02a 2、H02b 0），由 124 结转至 **126 个显式签名**（H02a 90、H02b 36）。只计 `FillCurrentCumulativeMax` 与 `DrawBox`；三个 `Present` 消费点、既审定义、声明及托管候选不重计。E1/E2 待证，H02 仍 PendingExpansion、分母 Unknown / MethodInventoryIncomplete；正式门不变，四格 NotRun，Stage3=GlobalLocked。

- [B46 三个条件诊断](checklist-001.md#h02-b46) 逐签名证据落盘回读后一次结转，净增静态 Reviewed **3**（H02a 3、H02b 0），由 126 结转至 **129 个显式签名**（H02a 93、H02b 36）。配对声明、宏路由、字段及调用边不重计；当时留出的两个 Shader 入口已由 [B47](#device-shader-profile-resource-local) 接续，头文件余项、E1/E2（含宏和实际配置绑定）仍待证。H02 仍 PendingExpansion，H02／M08 完整分母 Unknown / MethodInventoryIncomplete；正式父子门不变，四格 NotRun，Stage3=GlobalLocked。

<a id="h25-support-local"></a>
### H25 共享配置支持（局部结转）

原组证据落盘回读后一次结转：[H25 项目声明](checklist-001.md#h25-shared-config)、[H78a/H78b PCH](checklist-004.md#h78-pch-support)、[H79 生成/RC 接线](checklist-004.md#h79-shader-target-support)，共 **3 个原组、4 个原物理文件键**的有限支持静态证据；外部导入、H24 直接消费边及其他组不计交付。H25/H78/H79 均仍 `PendingExpansion`，实际配置/PCH/目标与消费绑定 `NeedsEvidence`，不能据此推零方法或任何产物。物理账、方法键及 known/Reviewed/Confirmed/NotImplemented 净增均为 0；[H02 局部账](#h02-local)不变，方法分母仍 `Unknown / MethodInventoryIncomplete`。各正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="x10-factory-support-local"></a>
### X10/X11/X12 后端选择与工厂接线（局部结转）

[X10 选择条件](checklist-005.md#x10-factory-selector)、[X11 D3DX9 工厂](checklist-005.md#x11-factory-d3d9)、[X12 DirectXMath 工厂](checklist-005.md#x12-factory-xm)：**一个有界静态支持包，3 个原组、3 个既有物理文件键**。首层条件→头→类型入口证据交付；本人组之外的直接包含目标只回链，不重计；实际配置、SDK、消费者、间接包含及模板绑定仍 `NeedsEvidence`。三组仍 `PendingExpansion`；物理账、方法键及 known/Reviewed/Confirmed/NotImplemented 净增均为 0，H02/H25 原账不动，方法分母仍 `Unknown / MethodInventoryIncomplete`，不推零方法。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[后继共同支持](#x14-x36-common-support-local)。

<a id="x14-x36-common-support-local"></a>
### X14/X36 DirectXLayer 公共表示（局部结转）

[共同支持证据](support-x14-x36.md)落盘回读后一次结转：**一个有限静态支持包，2 个原组、2 个既有物理文件键**，各自保留原归属。类型声明、布局线索、条件和直接依赖已记录；有效配置、SDK、ABI、间接包含、消费者、特化／实例化绑定仍 `NeedsEvidence`，X14 方法体留原组未审。两组仍 `PendingExpansion`；物理账、方法键及 known/Reviewed/Confirmed/NotImplemented 净增均为 0，方法分母仍 `Unknown / MethodInventoryIncomplete`；各正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[下一唯一续接](../../reviews/m01-av/index.md#m08-vector2-index-array-next)。

<a id="vector2-index-array-local"></a>
### X19/X07/X33 二维向量索引与数组转换（局部结转）

[签名与静态对照](methods-x19-x07-x33.md#vector2-index-array-review)一次结转：三个既有物理文件、三个原组保留；known／静态 Reviewed 各新增 **9 个定义键**（X07 5、X33 4、X19 0）。X19 声明仅配对，X25 基类转换与 X14 公共分流仅作边证；物理账、Confirmed／NotImplemented 净增均为 0。X33 的 [const 整数表达式](methods-x19-x07-x33.md#x33-const-integer-evidence)留本组待证，生产后端／ABI、候选映射及消费者绑定均未闭。三组仍 `PendingExpansion`，全组和模块方法分母仍 `Unknown / MethodInventoryIncomplete`；组子门、X 子域、M08 与全局门保持未勾，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一续接](../../reviews/m01-av/index.md#m08-vector34-index-array-next)。

<a id="vector34-index-array-local"></a>
### X20/X21/X08/X09/X34/X35 三维／四维分量访问与定长快照（局部结转）

[紧凑签名账](methods-vector34-index-array.md#vector34-index-array-review)回读后一次结转：六个既有物理文件、六个原组保留；known／静态 Reviewed 各新增 **20 个定义键**（X08、X09、X34、X35 各 5，X20/X21 各 0，只配声明）。X02/X14/X26/X27 只作边证，不重计或变更组状态。物理账、Confirmed／NotImplemented 净增均为 0。有效后端／SDK ABI、候选映射和消费者绑定待证；六组仍 `PendingExpansion`，分母仍 `Unknown / MethodInventoryIncomplete`。各正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一续接](../../reviews/m01-av/index.md#m08-vector3-bounding-box-next)。

<a id="vector3-bounding-box-local"></a>
### X20/X08/X34 三维网格轴对齐包围盒（局部结转）

[签名与兼容性证据](methods-vector3-bounding-box.md#vector3-bounding-box-review)回读后一次结转：known／静态 Reviewed 各净增 **6**（X08 3、X34 3、X20 0）；连同既有分量访问及快照，X08、X34 各 8 个已审定义。保留三个原组及文件键；X14 和网格调用仅作边证，物理账、Confirmed／NotImplemented 净增 0。零计数的 SDK 行为、生产配置、SDK/ABI 及候选映射待证；三组仍 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`。组子门、X 子域、M08 和全局正式门不动；x86/x64 × 原生/托管四格 `NotRun`，`Stage3=GlobalLocked`。[动态索引](../../reviews/m01-av/index.md#m08-vector3-bounding-box-next)。

<a id="vector3-normalize-local"></a>
### X20/X08/X34 三维向量归一化（局部结转）

[签名、共享边与静态判据](methods-vector3-normalize.md#vector3-normalize-review)全文回读后一次结转：known／静态 Reviewed 各净增 **2**（X08、X34 各 1，X20 仅声明、计 0）；连同分量访问、定长快照及轴对齐包围盒，X08、X34 各有 9 个局部已审定义，不是组分母。保留三个原组／物理键，共享转换、基类和消费者边不重计；物理账、Confirmed／NotImplemented 净增 0。零输入的 D3DX 行为、跨后端特例、有效 SDK／ABI、候选映射仍待证。三组仍 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`；各正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[动态索引](../../reviews/m01-av/index.md#m08-vector3-normalize-next)。

<a id="vector3-length-products-local"></a>
### X20/X08/X34 三维向量长度与积（局部结转）

从 `length_sq()` 续接，把平方长度、点积和叉积作为一个包：同一三维类型、同一对后端，共用 SDK 输入适配，平方长度和点积还共用标量返回路径。距离只核平方长度的直接组合用法，不另立方法项。

| 完整签名（表头的 `V` 代入各列中的完整类型；方法归属同列 `V`） | [X08](checklist-005.md#x08-vector3-length-products) `dxlayer::vector3_t<dxapi::d3dx9>` | [X34](checklist-006.md#x34-vector3-length-products) `dxlayer::vector3_t<dxapi::xmath>` | [X20](checklist-006.md#x20-vector3-length-products) `dxlayer::vector3_t<apiset>` |
| --- | --- | --- | --- |
| `float V::length_sq() const` | [L108–111](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector3_dx9.hpp#L108) `D3DXVec3LengthSq(this)` 转 `float` | [L150–155](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L150) `XMVector3LengthSq(*this)` 后取 `XMVectorGetX` | [L54](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/vector3_t.hpp#L54) 声明 |
| `static float V::dot_product(const V&, const V&)` | [L152–155](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector3_dx9.hpp#L152) `D3DXVec3Dot(&v1, &v2)` 直接返标量 | [L192–197](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L192) `XMVector3Dot(v1, v2)` 后取 `XMVectorGetX` | [L74](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/vector3_t.hpp#L74) 声明 |
| `static V V::cross_product(const V&, const V&)` | [L158–164](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector3_dx9.hpp#L158) `D3DXVec3Cross` 写局部 `product`，包装按值返回 | [L200–203](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L200) `XMVector3Cross(v1, v2)` 转三维值返回 | [L77](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/vector3_t.hpp#L77) 声明 |

**输入输出及共享边。** 六个定义体无本地条件编译分支；特化不是实际后端绑定。X08 将 const 输入地址交给 SDK，底层 `D3DXVECTOR3` 别名见 [X02 L15–20](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/dx9layercommon.hpp#L15)；叉积不把 SDK 返回指针传出。X34 沿[归一化已记的适配路径](methods-vector3-normalize.md#vector3-normalize-review)将 `x/y/z` 装入 `XMVECTOR`；两标量运算的结果按源码说明复制到各 lane，包装只取 X；叉积经 `XMStoreFloat3` 只取三分量。包装不写回输入、无调用者出参；没有集合、计数或可空输入参数，零向量是数值退化而不是空输入。

**静态判据。** 对中间量可正常表示的普通有限分量，平方长度参照 `x²+y²+z²`，与向量自点积同一数学量，不要求逐位相同；例如 `(2,-3,6)` 得 `49`，零向量得 `0`。点积按对应分量乘加，例如 `(2,-3,6)·(1,2,0)=-4`，正交基向量或任一输入为零时参照为 `0`。叉积以 `eₓ×eᵧ=e_z` 核方向，交换输入取反；平行、反平行或任一输入为零时，数学值为零，不约定有符号零的位表示。包装不对这些退化值另行分流；上述是判据，不是实测、正式误差界或 NaN/Inf、上溢、下溢的跨后端结论。

**距离界限。** 在这三个头文件及 DirectXLayer 对长度/距离命名和对应 SDK 调用的定点检索中，未找到同形的开方长度、距离或平方距离包装定义，不造键，也不判 `NotImplemented`。[点光源/聚光源直接消费点 L628–637](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/api_lightdata.cpp#L628) 先用位置差求平方长度，仅 `> 0` 时开方、缩放方向并取点积；有限、差值为 `(3,4,0)` 时参照 `25→5`，重合时平方长度参照 `0`、不走该分支。这里只记操作和退化分流，不结转消费者或 SDK 算术定义。

**结转。** 保留三个原组／既有物理文件键；known／静态 Reviewed 各净增 **6**（X08、X34 各 3；X20 三条声明计 0），两后端各由 9 至 **12 个局部已审定义**。共享转换、SDK、归一化和调用边不重计；物理账、Confirmed／NotImplemented 净增 0。有效后端/SDK、ABI、候选映射及特殊浮点一致性仍待证；三组仍 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一续接](../../reviews/m01-av/index.md#m08-vector3-value-transfer-next)。

<a id="vector3-value-transfer-local"></a>
### X20/X08/X34 三维向量值的构造、复制与表示交接（局部结转）

[逐签名证据](methods-vector3-value-transfer.md#vector3-value-transfer-review)已全文回读并一次结转：known／静态 Reviewed 各净增 **17**（[X20](checklist-006.md#x20-vector3-value-transfer) 2、[X08](checklist-005.md#x08-vector3-value-transfer) 3、[X34](checklist-006.md#x34-vector3-value-transfer) 12）；三组局部已审分子分别为 **2／15／24**，不是组分母。X02 别名、X26 直接边、隐式成员均计 0；先前仅作边证的 X34 SDK 适配首次逐签名登记，既有索引、数组快照和数学定义不重计。物理账、Confirmed／NotImplemented 净增 0。D3DX 默认值与 SDK 复制细节、有效 SDK／后端、ABI 和候选映射仍待证；原组 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一续接](../../reviews/m01-av/index.md#m08-vector3-arithmetic-next)。

<a id="vector3-arithmetic-local"></a>
### X34/X26 三维向量逐分量算术与复合回写（局部结转）

[逐签名证据与验收待证](methods-vector3-arithmetic.md#vector3-arithmetic-review)全文回读后一次结转：known／静态 Reviewed 各净增 **17**（[X34](checklist-006.md#x34-vector3-arithmetic) 6、[X26](checklist-006.md#x26-vector3-arithmetic) 11）；本批结转时两组局部已审分子分别为 **30／11**，不是组分母；X26 当前分子见[基类值操作与比较](#vector3-base-local)。原组与物理键保留；构造、赋值、共享及继承边不重计。物理账、Confirmed／NotImplemented 净增 0。有效 SDK／配置、实际重载、候选映射、特殊浮点及 ABI 仍待证；两组仍 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`。组子门、X 子域、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[后续交付](../../reviews/m01-av/index.md#m08-vector3-comparison-next)。

<a id="vector3-base-local"></a>
### X26 三维向量基类值操作与比较（局部结转）

[9 条逐签名证据](methods-vector3-base.md#x26-vector3-base-review)全文回读后一次结转：known／静态 Reviewed 各净增 **9**（4 构造、2 指针转换、1 复制赋值、2 比较），[X26](checklist-006.md#x26-vector3-base) 的局部已知／已审定义各由 **11 → 20**，不是组分母；既审算术、比较辅助、继承及引用边不重计。物理账、Confirmed／NotImplemented 净增 0。原组 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`；组子门、X 子域、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[后续 X25](#vector2-base-local)另行结转。

<a id="vector2-base-local"></a>
### X25 二维向量基类整类正常静态（局部结转）

[整类逐签名证据](methods-vector2-base.md#x25-vector2-base-review)一次结转：known／静态 Reviewed 各净增 **20**（4 构造、2 指针转换、5 回写、2 一元、5 二元含友元、2 比较），[X25](checklist-006.md#x25-vector2-base-next) 本地显式定义分子 **0 → 20**，不是正式组分母。先前边证和 X26 同形合同不重计；物理账、Confirmed／NotImplemented 净增 0。指针构造两分量均取首值已见于源码，实际指针构造调用、有效后端/头版本、ABI、浮点及候选映射仍待证。原组 `PendingExpansion`；完整分母 `Unknown / MethodInventoryIncomplete`，组子门、X 子域、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[后续 X27](#vector4-base-local)另行结转。

<a id="vector4-base-local"></a>
### X27 四维向量基类整类正常静态（局部结转）

[逐键证据](methods-vector4-base.md#x27-vector4-base-review)一次结转：known／静态 Reviewed 各净增 **21**（5 构造、2 指针转换、5 回写、2 一元、5 二元含友元、2 比较），[X27](checklist-006.md#x27-vector4-base-next) 本地显式定义分子 **0 → 21**，不是组分母。[X25–X27 共享普通合同](methods-vector4-base.md#directxlayer-vector-base-common-contract)只复用判据；旧边证和其他组定义不重计。物理账、Confirmed／NotImplemented 净增 0。实际后端、重载、SDK／ABI、特殊浮点和候选映射仍待证；原组 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`。组子门、X 子域、M08 与全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。[后续 X22](#color-base-local)另行结转。

<a id="color-base-local"></a>
### X22 颜色基类整类普通图形合同（局部结转）

[共用简表及逐键证据](methods-color-base.md#x22-color-base-review)全文回读后一次结转：known／静态 Reviewed 各净增 **26**（4 构造、7 转换、5 回写、2 一元、5 二元含友元、2 比较、1 私有模板），[X22](checklist-006.md#x22-color-base-next) 本地显式定义分子 **0 → 26**，不是正式组分母。声明、分支、实例化及 X14/X36/X12/X28 直接边不重计；物理账、Confirmed／NotImplemented 净增 0。[按值乘除差异、生产绑定、ABI 与候选映射](methods-color-base.md#x22-pending-evidence)留 X22 待证。原组 `PendingExpansion`、完整分母 `Unknown / MethodInventoryIncomplete`；组子门、X 子域、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一后继 X23](../../reviews/m01-av/index.md#m08-x23-next)仅登记、未启动。

<a id="matrix-base-local"></a>
### X23 矩阵基类整类普通图形合同（局部结转）

[逐签名证据](methods-matrix-base.md#x23-matrix-base-review)全文回读后一次结转：known／静态 Reviewed 各净增 **26**（6 构造、3 访问、2 转换、5 赋值／复合回写、2 一元、5 二元含友元、2 比较、1 `set`），[X23](checklist-006.md#x23-matrix-base-next) 本地显式定义分子 **0 → 26**，不是正式组分母。物理账、Confirmed／NotImplemented 净增 0；X14/X27/X30/X36 只作边证。[生产绑定、SDK／ABI、特殊浮点及候选映射](methods-matrix-base.md#x23-pending-evidence)仍待证。原组 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`；组子门、X 子域、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[相邻后端矩阵包](#matrix-backends-local)另行结转。

<a id="matrix-backends-local"></a>
### X04/X30 相邻后端矩阵复合与值操作（局部结转）

[紧凑逐签名组账](methods-matrix-backends.md#matrix-backends-review)已落盘并全文回读：known／静态 Reviewed 各净增 **49**，本地分子 [X04](checklist-005.md#x04-matrix-backends) **0 → 22**（2＋4＋2＋2＋2＋7＋3）、[X30](checklist-006.md#x30-matrix-backends) **0 → 27**（10＋0＋3＋2＋2＋7＋3），按证据表行顺序复核。两组各归原物理键；X16、X23、SDK、隐式成员、模板实例及调用边不重计。物理账、Confirmed／NotImplemented 净增 0；原组仍 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`。生产绑定、SDK／ABI、浮点与候选待证，组子门、X 子域、M08 与全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。[相机／投影](#matrix-camera-projection-local)另行结转，不改本包 49 键。

<a id="matrix-camera-projection-local"></a>
### X04/X30 相机与投影（局部结转）

[逐签名证据](methods-matrix-camera-projection.md#matrix-camera-projection-review)全文回读后一次结转：known／静态 Reviewed 各净增 **8**，[X04](checklist-005.md#x04-matrix-backends) **22 → 26**、[X30](checklist-006.md#x30-matrix-backends) **27 → 31**；两组各新增 2 个视图、2 个投影定义，累计 **57** 仅为局部静态分子。X16、SDK、既有转换及调用边不重计；物理账、Confirmed／NotImplemented 净增 0。生产绑定、SDK／ABI、浮点行为与候选等价仍待证；两组仍为 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`，组子门、X 子域、M08 与全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。[求逆／行列式／分解](#matrix-inverse-local)另行结转，不改本包 8 键。

<a id="matrix-inverse-local"></a>
### X04/X30 求逆、行列式与分解（局部结转）

[逐签名证据](methods-matrix-inverse.md#matrix-inverse-review)落盘回读后一次结转：known／静态 Reviewed 各净增 **8**，[X04](checklist-005.md#x04-matrix-backends) **26 → 30**、[X30](checklist-006.md#x30-matrix-backends) **31 → 35**；各 1 分解＋1 行列式＋2 求逆，累计 **65** 仅为局部静态分子。X16 声明、SDK、既有转换与调用边不重计；物理账、Confirmed／NotImplemented 净增 0。奇异判据、标量写回时点与分解失败传播分别记账；有效 SDK 失败输出、生产绑定、ABI、浮点边界及候选等价待证。两组仍为 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`；组子门、X 子域、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[四元数普通值合同](#quaternion-value-local)另行结转，不改本包 8 键。

<a id="quaternion-value-local"></a>
### X05/X17/X31 四元数普通值合同（局部结转）

静态 `SourceLocated / Reviewed`；定义键为物理 fileId＋类（主模板或显式特化）＋签名。下表 `Q` 为所在行的 `quaternion_t`，`V4B` 为同后端 `vector4_base_t`，`A` 为 `axis_4d`；省略 `inline`，不省略 const、引用或访问差异。

| 物理组 | 显式定义与合同 |
|---|---|
| [X17][q17] 主模板 | L21–25 `Q(Args&&...)`：完美转发至依赖基类；L28 `float& operator[](A)`、L31 `float operator[](A) const` 为声明，不计定义。主模板不为两个显式特化提供这些方法体。 |
| [X05][q05] D3DX9 | L24–28 `Q(Args&&...)` 转发至 `D3DXQUATERNION`；L30–34 `Q& operator=(const Q&)` 调基类赋值、返自身；L37–40 `operator V4B() const` 按 XYZW 返回独立值。L43–62 `virtual float& operator[](A)`；L65–68 `virtual float operator[](A) const`，见下方共同分流。 |
| [X31][q31] XM 构造 | L25 `Q()`、L26 `Q(const FLOAT*)`、L27–28 `Q(FLOAT,FLOAT,FLOAT,FLOAT)` 直达 X24 基类：本地默认四项为零（非单位四元数），指针取 `[0..3]`（无本地判空／长度检查），四标量原序入值。L30–31 `Q(const vector4_t<dxapi::xmath>&)`、L33–34 `Q(const DirectX::XMFLOAT4)` 均取 XYZW 委托四标量；L36–37 `Q(const DirectX::XMVECTOR&)` 经私有存储辅助委托 `XMFLOAT4` 构造。 |
| [X31][q31] XM 回写与访问 | L39–43 `Q& operator=(const Q&)` 调基类复制、返自身；L46–49 `operator V4B() const` 按 XYZW 返回独立值。L52–71 `virtual float& operator[](A)`；L74–77 `virtual float operator[](A) const`，见下方共同分流。 |
| [X31][q31] XM 表示交接 | L79–83 公有 `operator DirectX::XMVECTOR() const`：经私有转换构造局部 `XMFLOAT4`，以 `XMLoadFloat4` 按值返回；L86–92 私有 `static DirectX::XMFLOAT4 make_xmfloat4(const DirectX::XMVECTOR&)`：`XMStoreFloat4` 写局部后按值返回；L94–97 私有 `operator const DirectX::XMFLOAT4() const` 按 XYZW 构造值，不是公有转换。 |

- **访问不等价。** X05/X31 可写重载以 X/Y/Z/W 分别返回本体 `x/y/z/w` 引用；其他枚举值走 [X14 `terminate()` → `check(false)` → `std::terminate()`][qassert]，无替代分量。两个 const 重载的 `return (*this)[axis];` 在 const 对象上仍选 const 虚重载，并未转到可写重载；无进一步覆盖时自递归，因此不能把按值签名记作成功读取，也不能把可写分支的非法轴终止归给它。实际调用与运行表现不作推断。
- **职责边界。** 三个类体没有四元数相乘或归一化定义，构造与表示交接也不做归一化；D3DX9 继承行为、XM [X24 基类][q24]、X02/X14/X36、SDK 以及已有矩阵调用只作直接边，不把继承、标量乘法、转换调用或隐式成员算入本批。D3DX9 默认值与复制的有效 SDK 行为、XM SDK 表示、生产绑定、ABI、浮点与 C8 候选等价仍待证。
- **一次结转。** known／静态 Reviewed 各净增 **19**：X05 **0 → 5**，X17 **0 → 1**，X31 **0 → 13**（6 构造＋4 回写／访问＋3 XM 表示交接）；分子不是正式分母。物理账、Confirmed／NotImplemented 净增 0；原组 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`，组子门、X 子域、M08 与全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。[后继 X24](#quaternion-base-local)另行结转，不改本包 19 键。

[q05]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/quaternion_dx9.hpp#L19-L69
[q17]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/quaternion_t.hpp#L16-L32
[q31]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/quaternion_xm.hpp#L18-L98
[q24]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/quaternion_base_t.hpp#L14-L53
[qassert]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/dxlcommon.hpp#L175-L200

<a id="quaternion-base-local"></a>
### X24 XM 四元数基类普通值合同（局部结转）

[整类逐键证据](methods-quaternion-base.md#x24-quaternion-base-review)落盘并全文回读后一次结转：known／静态 Reviewed 各净增 **19**，[X24](checklist-006.md#x24-quaternion-base) **0 → 19**（3 构造＋2 表示＋5 回写＋2 一元＋5 二元含非成员友元＋2 比较）。复用既有向量基类判据和四元数值合同；X05/X17/X31、公共比较器及隐式成员不重计。标量乘法不等于四元数积。物理账、`Confirmed`／`NotImplemented` 净增 0；生产绑定、SDK／ABI、浮点边界和候选映射[留 X24 待证](methods-quaternion-base.md#x24-pending-evidence)。本地分子不是正式分母：组仍 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`；组子门、X 子域、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[颜色后继 X28](../../reviews/m01-av/index.md#m08-x28-next)另行结转，不改本包 19 键。

<a id="color-specializations-local"></a>
### X28／X01／X13 颜色特化与公共模板（局部结转）

[全文证据与支持处置](support-color-specializations.md#color-specializations-review)落盘并回读后一次结转：[X28](checklist-006.md#x28-color-specialization)、[X01](checklist-005.md#x01-color-specialization)、[X13](checklist-005.md#x13-color-template)各 **0 个本地显式方法**，三个物理组及 owner 不变。只交付局部支持证据；X22、SDK、继承／隐式成员、实例化与调用边均不重计。known／静态 Reviewed、物理账、`Confirmed`／`NotImplemented` 净增均为 **0**。生产绑定、SDK／ABI、转换等价及候选映射待证；原组仍 `PendingExpansion`，完整分母仍 `Unknown / MethodInventoryIncomplete`，组子门、X 子域、M08 与全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。[原后继 X29](#math-extensions-local)已另行结转，不改颜色账。

<a id="math-extensions-local"></a>
### X29／X03／X15 扩展数学普通图形合同（局部结转）

[逐签名证据与声明处置](methods-math-extensions.md#math-extensions-review)落盘并全文回读后一次结转：known／静态 Reviewed 各净增 **12**，[X29](checklist-006.md#x29-math-extensions) **0 → 6**、[X03](checklist-005.md#x03-math-extensions) **0 → 6**、[X15](checklist-005.md#x15-math-extensions) **0 → 0**（6 条声明，不计定义）。显式特化、主模板和物理 owner 保持分立；SDK、依赖转换、调用、别名、模板实例不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。生产绑定、SDK／ABI、XM 中转步长和 C8 候选等价待证；三组仍 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`，组子门、X 子域、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="public-math-templates-local"></a>
### X16／X19／X21 公共数学模板归属（局部结转）

[逐签名证据、声明及待证](methods-public-math-templates.md#public-math-templates-review)全文回读后一次结转：known／静态 Reviewed 各净增 **3**，[X16](checklist-006.md#x16-matrix-template)、[X19](checklist-006.md#x19-vector2-index-array)、[X21](checklist-006.md#x21-vector34-index-array)各 **0 → 1**。X04／X30／X23 及 X20 只回链；声明、实例化、隐式成员与外部依赖不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。实际模板绑定、SDK／ABI 和候选映射待证；原组仍 `PendingExpansion`，完整分母仍 `Unknown / MethodInventoryIncomplete`；组子门、X 子域、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="shader-compiler-ownership-local"></a>
### X18／X06／X32 编译器归属与普通缓冲接口（局部结转）

[物理清单 003](../../inventory/m08-device/files-003.md#L48)和 [C14](../coverage-008-m08.md#L138)下，X18／X06／X32 均为 M08 的独立头文件键，不因工厂包含而复制归属。

- **X18 主模板。** [`shader_compiler_t.hpp` L17–71](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/shader_compiler_t.hpp#L17)归 `macro`、`data`、抽象 `buffer` 与 `shader_t<apiset>`。`macro` 仅有字符串字段；`data(void far*, int64_t)` 为本地定义（L31–32），只存指针和长度，不持有存储。`buffer::get_buffer_data()` 是纯虚声明。`shader_t` 有两条普通静态声明和两条设备成员模板声明；两个 `shared_ptr<buffer>&` 是可写的共享句柄槽，不由声明推导置空、成功或失败行为。
- **X06 D3DX9。** [`shader_compiler_dx9.hpp` L23–69](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/shader_compiler_dx9.hpp#L23)归 `buffer_d3dx`：构造 L31、`get_buffer_data` L37、`GetBufferPointer` L46、`GetBufferSize` L51、`QueryInterface` L56、`AddRef` L61、`Release` L66，共七个本地定义。类公开继承 `buffer`／`ID3DXBuffer`，构造以原始接口指针初始化 `ComPtr<ID3DXBuffer>`；`data` 为借用视图，长度来自 `DWORD`。三个 COM 方法转发到底层对象，不能当作包装对象自身的引用计数。
- **X32 XMath。** [`shader_compiler_xm.hpp` L23–63](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/shader_compiler_xm.hpp#L23)归 `buffer_xm`：构造 L30、`get_buffer_data` L33、`GetBufferPointer` L40、`GetBufferSize` L45、`QueryInterface` L50、`AddRef` L55、`Release` L60，共七个本地定义。类公开继承 `buffer`／`ID3DBlob`，构造初始化 `ComPtr<ID3DBlob>`；`data` 仍为借用视图，此分支把 `SIZE_T` 显式转为 `int64_t`。三个 COM 方法同样只转发。实际消费者是否维持句柄寿命、边界长度及目标 ABI 未证，不因形似判等价。
- **后端特化仅定位。** X06 [`shader_t<dxapi::d3dx9>`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/shader_compiler_dx9.hpp#L76)：普通入口 L81／167，设备成员模板声明 L129／147，其 `IDirect3DDevice9` 显式特化定义起于 L134／152。X32 [`shader_t<dxapi::xmath>`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/shader_compiler_xm.hpp#L70)：对应 L75／262、L120／193、L125／198。后端特化不是 X18 主模板的定义；这些位置不计 Reviewed，不展开方法体、编码、发射、实际编译或设备操作。
- **工厂与构建文本。** [X10](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/Factories/factory.hpp#L12)在两个宏同开或同关时报错，单开分别接 [X11](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/Factories/factory9.hpp#L8)／[X12](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/Factories/xmfactory.hpp#L8)，由各自 `dx_apiset` 生成 `shader_t<dx_apiset>` 的 `shader` 别名。[H25 `Graphics.props`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/Graphics.props#L5)文本设 `UseDirectXMath=true`；[真分支](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/Graphics.props#L67)定义 `DIRECTXMATH`，非静态库 `Link` 列出 `d3d9.lib` 和 `$(D3DCompilerDllBaseName).lib`；[非真分支](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/Graphics.props#L85)定义 `D3D9EXTENSIONS`，D3DX 包含／库路径写作 `Unavailable`，条件 `Lib` 条目列 `d3dx9.lib`。这不是有效导入、链接产物、实际实例化或运行证据。
- **X02 轻量归属。** [`dx9layercommon.hpp` L8–24](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/dx9layercommon.hpp#L8)拥有 `basetypes<dxapi::d3dx9>` 特化及六个 D3DX SDK 类型别名，直接包含 `dxlcommon.hpp`、`d3dx9math.h`，由 X11 聚合。本地显式方法定义为 0；只完成归属核对，SDK 版本、有效绑定、ABI 与候选依旧待证。

**一次结转：** known／静态 Reviewed 各净增 **15**（X18 **0 → 1**，X06 **0 → 7**，X32 **0 → 7**，X02 **0 → 0**）。声明、仅定位的方法体、隐式成员、外部 SDK 与工厂边不重计。四组仅作部分排程，仍 `PendingExpansion`；完整分母 `Unknown / MethodInventoryIncomplete`，生产绑定、候选映射及验收待证。物理账、`Confirmed`／`NotImplemented` 净增 0，组子门、X 子域、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="shader-compile-local"></a>
### X06／X32 普通着色器编译与诊断（局部结转）

[X06 D3DX9](methods-x06-x32-compile.md#x06-compile)与 [X32 XMath](methods-x06-x32-compile.md#x32-compile)均已逐键落盘回读。仅登记普通编译及诊断处理；X18 和缓冲定义只回链。设备 profile 查询、常量与后续设备操作不在本批。

**一次结转：** known／静态 Reviewed 各净增 **4**，X06 **7 → 9**、X32 **7 → 9**；X18 不变。两组仍 `PendingExpansion`，完整分母仍 `Unknown / MethodInventoryIncomplete`；有效 SDK／生产绑定与验收待证。物理账、`Confirmed`／`NotImplemented` 净增 0，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="device-shader-profile-resource-local"></a>
### X06／X32／H02 设备着色器 profile 与对象交接（局部结转）

[六个原定义及交还边](methods-device-shader-profile-resource.md#device-shader-review)已落盘回读；同一设备的能力查询与直接消费 profile 的 [H02 B47](methods-device-shader-profile-resource.md#h02-b47) 合为一包。**一次结转：** known／静态 Reviewed 各净增 **6**；X06 **9 → 11**、X32 **9 → 11**、H02 **129 → 131**（H02a **93 → 95**，H02b **36 → 36**）。X18、B14 创建助手、编译／诊断及缓冲定义只回链；H69a 局部归还仅边证，不改变其排程。声明、SDK 及调用边不计；物理账、`Confirmed`／`NotImplemented` 净增 0。

H02／X06／X32 仍 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`；有效 SDK 与生产绑定、失败出参与候选映射留原组。组子门、X 子域、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下个可交付构件只在[唯一串行入口](../../reviews/m01-av/index.md#m08-pipeline-shader-ownership-next)登记。

<a id="pipeline-shader-ownership-local"></a>
### H69a／H63a 管线着色器包装引用交接（局部结转）

[四条逐签名证据](methods-pipeline-shader-ownership.md#pipeline-shader-ownership-review)已落盘并全文回读。**一次结转：** known／静态 Reviewed 各净增 **4**：H69（R）只计 H69a **+1**，H63（S）只计 H63a **+3**；两个配对头、构造局部、共享计数和清理助手仅作支持。既有 profile、创建、编译／诊断、缓冲和局部归还边不重计。物理账、`Confirmed`／`NotImplemented` 净增 0；两组仍 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`。设备外部寿命、有效配置和候选映射留原组待证；组子门、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下一职责只在[唯一串行入口](../../reviews/m01-av/index.md#m08-pipeline-shader-consumer-next)登记。

<a id="pipeline-shader-consumer-local"></a>
### H60a 管线着色器消费者（局部结转）

[逐签名证据及直接消费边](methods-pipeline-shader-consumer.md#pipeline-shader-consumer-review)已落盘并全文回读。**一次结转：** known／静态 Reviewed 各净增 **1**，只计 H60（S）的 H60a `CHwShaderCache::GetHwShader`；H60b、节点支持、绑定与状态跨组边及既有 H69a／H63a 引用交接均不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。H60 保持 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`；生产绑定与候选映射留待证，组子门、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下一构件只在[唯一串行入口](../../reviews/m01-av/index.md#m08-shader-binding-state-next)登记。

<a id="shader-binding-state-local"></a>
### H57a／H57b VS／PS 设备绑定状态（局部结转）

[逐签名和直接边证据](methods-shader-binding-state.md#shader-binding-state-review)已落盘并全文回读。**一次结转：** [H57（D）](checklist-003.md#h57-task) known／静态 Reviewed 各净增 **4**（H57a **+2**、H57b **+2**）。初始化、默认状态、析构、声明、H67 通用状态表、设备路由及 H60a／H69a／H63a 既有证据不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

H57 保持 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`；候选映射、生产绑定、原生引用和设备状态同步留待证。组子门、D、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下一职责只在[唯一串行入口](../../reviews/m01-av/index.md#m08-shader-constant-state-next)登记。

<a id="shader-constant-state-local"></a>
### H57a 着色器常量寄存器状态（局部结转）

[逐签名证据与分列待证](methods-shader-constant-state.md#shader-constant-state-review)。**一次结转：** [H57（D）](checklist-003.md#h57-task) known／静态 Reviewed 各净增 **9**（H57a **+9**、H57b **+0**）；连同此前对象绑定，这两片的局部累计为 **13**，不是完整分母。H02 B16、H67、声明、初始化、支持标记、变换使用端及对象绑定均不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

H57 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`。生产绑定、候选映射及验收待证；组子门、D、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下一构件仅在[唯一串行入口](../../reviews/m01-av/index.md#m08-transform-state-next)登记。

<a id="transform-state-local"></a>
### H57 普通变换状态与 2D／3D 提交（局部结转）

[逐键证据、切换顺序与失败边界](methods-transform-state.md#transform-state-review)已落盘并全文回读。**一次结转：** [H57（D）](checklist-003.md#h57-task) known／静态 Reviewed 各净增 **10**（H57a **+8**、H57b **+2**）；三片局部累计 **13 → 23**（H57a **19**、H57b **4**），不是完整分母。H02 B10／B11／B16、H67、既有绑定／常量、包装转发及外层管线均不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

H57 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；矩阵后端、生产设备绑定、候选映射及运行验收留待证。组子门、D、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下一职责仅在[唯一串行入口](../../reviews/m01-av/index.md#m08-texcoord-index-state-next)登记。

<a id="texcoord-index-state-local"></a>
### H57 默认纹理坐标索引恢复（局部结转）

[四条逐键证据](methods-texcoord-index-state.md#texcoord-index-state-review)已落盘并全文回读。**一次结转：** [H57（D）](checklist-003.md#h57-task) known／静态 Reviewed 各净增 **4**（H57a **+2**、H57b **+2**）；四片局部累计 **23 → 27**（H57a **21**、H57b **6**），不是完整分母。H02 B13、H67、转发和外层管线只回链。物理账、`Confirmed`／`NotImplemented` 净增 0。

H57 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；生产绑定、候选映射及运行验收待证。组子门、D、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="vertex-input-state-local"></a>
### H57 FVF／顶点流／索引流（局部结转）

[七条逐键证据](methods-vertex-input-state.md#vertex-input-state-review)已落盘并全文回读。**一次结转：** [H57（D）](checklist-003.md#h57-task) known／静态 Reviewed 各净增 **7**（H57a **+3**、H57b **+4**）；五片局部累计 **27 → 34**（H57a **24**、H57b **10**），不是完整分母。默认清流、支持标记、设备包装、H67 和绘制调用只回链。物理账、`Confirmed`／`NotImplemented` 净增 0。

H57 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；生产绑定、缓冲寿命、候选映射及运行验收待证。组子门、D、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="scissor-clip-state-local"></a>
### H57 裁剪矩形及已设标记（局部结转）

[八条逐键证据](methods-scissor-clip-state.md#scissor-clip-state-review)已落盘并全文回读。**一次结转：** [H57（D）](checklist-003.md#h57-task) known／静态 Reviewed 各净增 **8**（H57a **+3**、H57b **+5**）；六片局部累计 **34 → 42**（H57a **27**、H57b **15**），不是完整分母。仅计硬件 scissor 和逻辑裁剪原定义；H02 B08／B10、H67、通用开关链、设备包装、默认状态和视口只回链。物理账、`Confirmed`／`NotImplemented` 净增 0。

H57 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；生产绑定、候选映射、设备实际状态及运行验收待证。组子门、D、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下一包仅在[唯一串行入口](../../reviews/m01-av/index.md#m08-viewport-state-next)登记。

<a id="viewport-state-local"></a>
### H57 普通视口提交与请求缓存读回（局部结转）

[两条逐键证据](methods-viewport-state.md#viewport-state-review)已落盘并全文回读。**一次结转：** [H57（D）](checklist-003.md#h57-task) known／静态 Reviewed 各净增 **2**（H57a **+1**、H57b **+1**）；七片局部累计 **42 → 44**（H57a **28**、H57b **16**），不是完整分母。配对声明、H02 B08／B10、设备包装、顶点缓冲读端及既有裁剪／变换只回链。物理账、`Confirmed`／`NotImplemented` 净增 0。

H57 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；生产绑定、候选逐键映射、设备实际状态及运行验收待证。组子门、D、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[后续职责粗分簇](h57-remainder-clusters.md#h57-remainder-clusters)仅用于排程，下一包只在[唯一串行入口](../../reviews/m01-av/index.md#m08-h57-texture-sampler-cluster-next)登记。

<a id="texture-sampler-cluster-local"></a>
### H57 纹理绑定、采样器与阶段禁用（局部结转）

[五条逐键证据](methods-texture-sampler-cluster.md#texture-sampler-cluster-review)已落盘并全文回读。**一次结转：** [H57（D）](checklist-003.md#h57-task) known／静态 Reviewed 各净增 **5**（H57a **+3**、H57b **+2**）；八片局部累计 **44 → 49**（H57a **31**、H57b **18**），不是完整分母。坐标索引与通用阶段写入链、H02 B13、H67、声明、索引助手、默认状态和外层包装只回链。物理账、`Confirmed`／`NotImplemented` 净增 0。

H57 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；候选逐键映射、生产绑定、有效配置、设备实际状态与运行验收仍待证。组子门、D、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。后继仅在[唯一串行入口](../../reviews/m01-av/index.md#m08-h57-render-state-slot-cluster-next)登记。

<a id="render-state-slot-cluster-local"></a>
### H57 通用 render-state 槽的写入、读回与 DBG 分支（局部结转）

[四条逐键证据](methods-render-state-slot-cluster.md#render-state-slot-cluster-review)落盘后一次结转：[H57（D）](checklist-003.md#h57-task) known／静态 Reviewed 各净增 **4**（H57a **+1**、H57b **+3**）；九片局部累计 **49 → 53**（H57a **32**、H57b **21**），不是完整分母。配对声明、DBG 分支、H67、默认状态、读端与既有裁剪开关边不另计。物理账、`Confirmed`／`NotImplemented` 净增 0。

H57 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；候选逐键映射、生产绑定、有效配置、设备实际状态与运行验收仍待证。组子门、D、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。后继仅在[唯一串行入口](../../reviews/m01-av/index.md#m08-h57-depth-stencil-cluster-next)登记。

<a id="depth-stencil-cluster-local"></a>
### H57 深度模板绑定、尺寸与释放通知（局部结转）

[四条逐键证据](methods-depth-stencil-cluster.md#depth-stencil-cluster-review)已落盘并全文回读。**一次结转：** [H57（D）](checklist-003.md#h57-task) known／静态 Reviewed 各净增 **4**（H57a **+2**、H57b **+2**）；十片局部累计 **53 → 57**（H57a **34**、H57b **23**），不是完整分母。H02 B09／B12、H67、配对声明、字段、默认状态及消费边不另计。物理账、`Confirmed`／`NotImplemented` 净增 0。

H57 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；候选逐键映射、生产绑定、有效配置、设备实际状态与运行验收仍待证。组子门、D、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。后继仅在[唯一串行入口](../../reviews/m01-av/index.md#m08-h57-lifecycle-default-state-next)登记。

<a id="lifecycle-default-state-local"></a>
### H57 管理器生命周期与默认状态（局部结转）

[五条逐键证据](methods-lifecycle-default-state.md#lifecycle-default-state-review)已落盘并全文回读。**一次结转：** [H57（D）](checklist-003.md#h57-task) known／静态 Reviewed 各净增 **5**（H57a **+5**、H57b **+0**）；十一片局部累计 **57 → 62**（H57a **39**、H57b **23**），不是完整分母。配对声明、已经结转的入口及外层边不重计；DBG 支持表及宏实例归属不计入本片。物理账、`Confirmed`／`NotImplemented` 净增 0。

[待证](methods-lifecycle-default-state.md#lifecycle-default-state-pending)保留原归属。H57 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；组子门、D、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。唯一续接见[动态索引](../../reviews/m01-av/index.md#m08-h57-dbg-support-next)。

<a id="h57-dbg-support-local"></a>
### H57 DBG 正常诊断支持表与已知宏实例归属（局部结转）

[诊断证据与归属](methods-lifecycle-default-state.md#h57-dbg-support-review)已落盘并回读。**单独结转：** 只计 `SetSupportedTable()`，H57 known／静态 Reviewed 各 **62 → 63**（H57a **40**、H57b **23**）。声明、已知宏实例归属及 H67 支持边不计；物理账、`Confirmed`／`NotImplemented` 净增 0。实际配置、目标展开、候选映射及正式验收仍待证。H57 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="h57-ex-handoff-local"></a>
### H57 D3D9Ex 专用状态交接（局部结转）

[单条定义及直边证据](methods-d3d9ex-handoff.md#h57-ex-handoff-review)落盘并全文回读后一次结转：H57 known／静态 Reviewed 各 **63 → 64**（H57a **40**、H57b **24**；净增 H57b **1**），是十三片局部累计，不是完整分母。Device9Ex 取得及释放、外层包装与支持点只回链；物理账、`Confirmed`／`NotImplemented` 净增 0。

[剩余职责粗核](h57-remainder-clusters.md#h57-residual-scope)不增键、不勾门。实际生产调用和能力守卫、有效配置、候选逐键映射及运行验收仍待证。H57 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；组子门、D、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。独立后继仅见[唯一串行入口](../../reviews/m01-av/index.md#m08-h67-state-table-contract-next)。

<a id="h57-stage-sampler-indices-local"></a>
### H57b 阶段与采样索引助手（局部结转）

[两键与同槽直边](methods-h57-stage-sampler-indices.md#h57-stage-sampler-indices-review)已落盘并全文回读；局部 known／静态 Reviewed 各 **64 → 66**（H57a **40**、H57b **26**）。只计头内两个自由函数，不重计包装、DBG 或 H67；H57 未关组。正式分母、组子门、四格 `NotRun`、`Stage3=GlobalLocked` 不动。

<a id="h67-state-table-contract-local"></a>
### H67 通用状态表的判重、读回与失效（局部结转）

[五个入口的逐签名证据与支持归属](methods-h67-state-table-contract.md#h67-state-table-contract-review)落盘回读后一次结转：[H67（D）](checklist-003.md#h67-task) 局部 known／静态 Reviewed 各 **0 → 5**（H67a **+0**、H67b **+5**），不是完整分母。配对声明、`CEntry` 支持体与六个指针读回特化、H67a 六个类显式实例化和 H02／H57 既有边均不重计；物理账、H57 局部账、`Confirmed`／`NotImplemented` 净增 0。

[候选差异、影响、判据和绑定待证](methods-h67-state-table-contract.md#h67-state-table-contract-pending)归 H67；不判等价、不改任何运行结论。H67 仍 `PendingExpansion`、`Unknown / MethodInventoryIncomplete`；组子门、D、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。后继已交付，见下方生命周期局部结转。

<a id="h67-state-table-lifecycle-support-local"></a>
### H67 表槽存储生命周期与 DBG 支持位初始化／标记（局部结转）

[逐键实证、候选差异与留项](methods-h67-state-table-lifecycle-support.md#h67-lifecycle-support-review)落盘并全文回读后一次结转：H67 局部 known／静态 Reviewed 各 **5 → 11**（H67a **+0**、H67b **+6**；累计 H67a **0**、H67b **11**）。净增为构造、析构、`Init(DWORD)`、DBG 表标记和两个 DBG 条目助手；首包五键、配对声明、普通读写支持、指针特化、宏、显式实例化和 H57 既有边均不重计。物理账、H57 局部账、`Confirmed`／`NotImplemented` 净增 0。

H67 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、目标展开／ABI、生产绑定、候选逐键映射及验收待证。组子门、D、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。不另派薄入口；下一独立图形包见 [H83 线段首片](#h83-line-waffler-local)。

<a id="h83-line-waffler-local"></a>
### H83 线段分格与片段交付（局部结转）

[单条签名及紧凑证据](methods-h83-waffler.md#h83-line-waffler-review)落盘并回读后一次结转：[H83（P）](checklist-004.md#h83-task) 局部 known／静态 Reviewed 各 **0 → 1**（H83a **+1**、H83b **+0**）。只计 `LineWaffler<T>::AddLine(const T &, const T &)` 原定义；配对声明、支持直边、模板实例及候选不重计，不宣称 H83b 零方法。物理账、`Confirmed`／`NotImplemented` 净增 0；候选逐键映射、生产绑定及验收仍待证。

H83 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；组子门、P、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。后续三角形职责独立见下。

<a id="h83-triangle-waffler-local"></a>
### H83 三角形分格与分片交付（局部结转）

[整簇逐签名、验收判据及去重](methods-h83-waffler.md#h83-triangle-waffler-package)落盘回读后一次结转：H83 局部 known／静态 Reviewed 各 **1 → 9**（H83a **+5**、H83b **+3**；累计 H83a **6**、H83b **3**）。已审线段、配对声明、共享支持、宏及实例不重计；物理账、`Confirmed`／`NotImplemented` 净增 0。

线段配置等组内余项、最终 sink 绑定、候选等价和验收仍待证，H83 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；组子门、P、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。线段配置后续见下。

<a id="h83-line-configuration-local"></a>
### H83 线段分格配置与 sink 交接（局部结转）

[去重、三条签名及交接证据](methods-h83-line-configuration.md#h83-line-configuration-review)落盘并全文回读后一次结转：H83 局部 known／静态 Reviewed 各 **9 → 12**，H83a **6 → 6**、H83b **3 → 6**；仅新增线段显式构造、`Set`、`SetSink`。原九键不重审、不重计；H75 接线／消费仅回链，物理账、`Confirmed`／`NotImplemented` 净增 0。

有效生产配置、实际 sink 绑定、C5 映射与验收仍待证。H83 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；组子门、P、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。后继仅见[唯一串行登记](../../reviews/m01-av/index.md#m08-serial-after-h83-line-configuration)；下方 H84 为既有交付，不重走。

<a id="h84-waffling-notes-local"></a>

### H84 分格与打包说明（局部结转）

[全文支持证据](support-h84-waffling-notes.md#h84-waffling-notes-review)已落盘回读并一次结转：[H84（A）](checklist-004.md#h84-task)一份物理文档、**零可执行定义**；局部 known／静态 Reviewed 各 **0 → 0**。H83 既有键及顶点缓冲注释边不重计，物理账、`Confirmed`／`NotImplemented` 净增 0。支持已交付，不等于正式验收；H84 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`，组子门、A、M08 与全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-s05-drop-shadow-ps-next)。

<a id="s05-drop-shadow-ps-local"></a>
### S05 DropShadow 像素着色器（局部结转）

[单条签名及静态合同](methods-s05-drop-shadow-ps.md#s05-drop-shadow-ps-review)已落盘并全文回读。**一次结转：** [S05（Q）](checklist-004.md#s05-task) 局部 known／静态 Reviewed 各 **0 → 1**；只计 `float4 PS(VS_OUTPUT input) : COLOR0`。同文件 `VS` 留组待处置；寄存器、结构、S03/S04 和宿主直边不另计。物理账、`Confirmed`／`NotImplemented` 净增 0。

S05 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`。有效配置、资源与生产绑定、候选逐键映射及正式验收仍待证；组子门、Q、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-s06-horizontal-blur-ps-next)。

<a id="s06-s11-single-input-blur-ps-local"></a>
### S06／S11 单输入 Blur 像素着色器（局部结转）

[逐签名静态对照](methods-s06-s11-single-input-blur-ps.md#single-input-blur-ps-review)已落盘并全文回读。**一次结转：** 局部 known／静态 Reviewed 各净增 **2**；[S06](checklist-004.md#s06-task) 和 [S11](checklist-004.md#s11-task) 各 **0 → 1**，只计各文件的 `float4 PS(VS_OUTPUT input) : COLOR0`。寄存器、输入结构、宿主及目标条目不另计；两份 `VS` 后由[效果源内 VS 批](#effects-vs-support-local)按原组另行结转，S07／S12 不计。物理账、`Confirmed`／`NotImplemented` 净增 0。

两组仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、生产绑定、候选映射与验收待证。组子门、Q、M08 及全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-s07-s12-multi-blur-ps-next)。

<a id="s07-s12-multi-blur-ps-local"></a>
### S07／S12 双输入 Blur 像素着色器（局部结转）

[逐签名证据](methods-s07-s12-multi-blur-ps.md#multi-blur-ps-review)已落盘并全文回读。**一次结转：** [S07](checklist-004.md#s07-task) 与 [S12](checklist-005.md#s12-task) 各计一条 `float4 PS(VS_OUTPUT input) : COLOR0`，各组局部 known／静态 Reviewed 各 **0 → 1**，本包两项指标各净增 **2**。两个 VS、单输入 PS、寄存器、输入结构、宿主及目标条目不重计；物理账、`Confirmed`／`NotImplemented` 净增 0。

两组仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、资源／生产绑定、C6 候选映射及验收待证。组子门、Q、M08 及全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-s08-pass-through-ps-next)。

<a id="s08-s10-pass-through-local"></a>
### S08 PassThrough PS／S10 直接 VS（局部结转）

[逐签名及直接选择证据](methods-s08-s10-pass-through.md#pass-through-review)已落盘并全文回读。**一次结转：** [S08](checklist-004.md#s08-task) 和 [S10](checklist-004.md#s10-task) 各计一个本地定义，各组局部 known／静态 Reviewed 各 **0 → 1**，本包两项指标各净增 **2**。S10 两种目标 profile 不重复计定义；S03 资源、静态目标与宿主直边不另计。物理账、`Confirmed`／`NotImplemented` 净增 0。

两组仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效构建配置、实际产物与运行绑定、C6 候选逐键映射及正式验收待证。组子门、Q、M08 及全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-s09-shader-source-note-next)。

<a id="s09-s02-shader-source-notes-local"></a>
### S09／S02 shader 源目录与生成说明（局部结转）

[全文支持证据](support-s09-s02-shader-source-notes.md#shader-source-notes-review)已落盘并全文回读。**一次结转：** [S09](checklist-004.md#s09-task) 与 [S02](checklist-004.md#s02-task) 分别获得一条文档支持，独立保留原物理键及 D 分类；均为零定义，known／静态 Reviewed／`Confirmed`／`NotImplemented` 与物理账净增均为 0。H79 目标边及 H24 消费边只回链，不计 S01、S03 或生成输出。

原组仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、实际产物、运行绑定、CA 映射与正式验收待证。组子门、Q、M08 及全局正式门均不动，四格 `NotRun`，`Stage3=GlobalLocked`。不接声明尾项，后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h75-vertex-buffer-flush-next)。

<a id="h75-vertex-buffer-flush-local"></a>
### H75 顶点缓冲提交与重用（局部结转）

[逐定义证据](methods-h75-vertex-buffer-flush.md#h75-vertex-buffer-flush-review)已落盘并全文回读。**一次结转：** [H75（P）](checklist-004.md#h75-task) 局部 known／静态 Reviewed 各 **0 → 3**（H75a **1**、H75b **2**）。H02／H57 已有证据、绘制分流、管线、重置助手、声明与模板实例只回链，不重计；物理账、`Confirmed`／`NotImplemented` 净增 0。

H75 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、生产绑定、C5 候选逐键映射及验收待证。H75 组及三个子门、P、M08 与全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。后继由[动态索引](../../reviews/m01-av/index.md#m08-h75-vertex-buffer-flush-next)唯一调度。

<a id="h75-ordinary-draw-local"></a>
### H75 普通缓冲的图元分流与有序提交（局部结转）

[逐定义证据](methods-h75-vertex-buffer-flush.md#h75-ordinary-draw-review)已落盘并全文回读。**一次结转：** [H75（P）](checklist-004.md#h75-task) 局部 known／静态 Reviewed 各 **3 → 4**（H75a 保持 **1**，H75b **2 → 3**）；新增仅普通 `DrawPrimitive` 定义。首包、声明、实例及 H02／H57 只回链；物理账、`Confirmed`／`NotImplemented` 净增 0。

H75 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；C5 条带上游表示、提交状态与返回合同、有效配置及生产验收待证。H75 组及三个子门、P、M08 与全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h75-buffer-reservation-next)。

<a id="h75-buffer-reservation-local"></a>
### H75 普通缓冲的顶点空间预留与容量跨界（局部结转）

[逐定义证据](methods-h75-vertex-buffer-flush.md#h75-buffer-reservation-review)已落盘并全文回读。**一次结转：** [H75（P）](checklist-004.md#h75-task) 局部 known／静态 Reviewed 各 **4 → 8**（H75a **1 → 5**，H75b 保持 **3**）。只新增四个顶点预留定义；数组助手、调用者、声明、模板实例及已交付的提交与重用均不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

H75 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、C5 生产跨界分批与错误交接、逐键映射及验收仍待证。H75 组及三个子门、P、M08 与全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h75-ordinary-vertex-write-next)。

<a id="h75-ordinary-vertex-write-local"></a>
### H75 普通顶点写入与批内索引交接（局部结转）

[六键证据](methods-h75-vertex-buffer-flush.md#h75-ordinary-vertex-write-review)已落盘并全文回读。**一次结转：** [H75（P）](checklist-004.md#h75-task) 局部 known／静态 Reviewed 各 **8 → 14**（H75a **5 → 11**，H75b 保持 **3**）。仅新增六个 H75a 写入与分流定义；声明、模板实例、借用助手、既有预留／提交及 H83 分格实现不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

H75 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；C5 批内索引、颜色、分格与首行替代的生产映射、有效配置及验收待证。H75 组及三个子门、P、M08 与全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h75-format-expansion-next)。

<a id="h75-format-expansion-local"></a>
### H75 顶点格式转换器选择与扩展分流（局部结转）

[六键证据](methods-h75-format-expansion.md#h75-format-expansion-review)已落盘并全文回读。**一次结转：** [H75（P）](checklist-004.md#h75-task) 局部 known／静态 Reviewed 各 **14 → 20**（H75a **11 → 14**，H75b **3 → 6**）。每物理键新增三个定义；静态表、模板实例、声明与既有写入／提交不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

H75 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；C5 生产绑定、逐键等价、有效配置与验收待证。H75 组及三个子门、P、M08 与全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h75-vertex-attribute-transfer-next)。

<a id="h75-vertex-attribute-transfer-local"></a>
### H75 共享顶点属性传输与逐字段扩展（局部结转）

[两键证据](methods-h75-vertex-attribute-transfer.md#h75-vertex-attribute-transfer-review)已落盘并全文回读。**一次结转：** [H75（P）](checklist-004.md#h75-task) 局部 known／静态 Reviewed 各 **20 → 22**（H75a **14 → 15**，H75b **6 → 7**）。只新增共享实现与异址通用转发；已审原地回调、模板实例、支持助手和调用者不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

H75 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；候选字段及数值等价、有效配置、生产绑定与验收仍 `NeedsEvidence`。H75 组及三个子门、P、M08 与全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h75-precomputed-indexed-submit-next)。

<a id="h75-precomputed-indexed-submit-local"></a>
### H75 预计算索引三角形的传输与提交（局部结转）

[三键证据](methods-h75-precomputed-indexed-submit.md#h75-precomputed-indexed-submit-review)已落盘并全文回读。**一次结转：** [H75（P）](checklist-004.md#h75-task) 局部 known／静态 Reviewed 各 **22 → 25**（H75a **15 → 18**，H75b 保持 **7**）。仅新增借用登记、索引转换和已绑定提交三个定义；共享转换、收尾分流、设备入口、声明和实例不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

H75 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`。C5 生产绑定、有效配置、逐键等价及验收仍 `NeedsEvidence`；四格 `NotRun`、`Stage3=GlobalLocked`，组及三个子门、P、M08 和全局正式门不动。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h75-mapping-finalization-next)。

<a id="h75-mapping-finalization-local"></a>
### H75 普通顶点映射设置与终结（局部结转）

[七键证据表](methods-h75-mapping-finalization.md#h75-mapping-finalization-review)已落盘并全文回读。**一次结转：** [H75（P）](checklist-004.md#h75-task) 局部 known／静态 Reviewed 各 **25 → 32**（H75a **18 → 25**，H75b 保持 **7**）。仅新增三组设置入口及落值定义、一个终结定义；自由函数支持边、声明、实例及既有转换不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

H75 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`。C5 生产绑定、配置、逐键等价与验收仍 `NeedsEvidence`；四格 `NotRun`、`Stage3=GlobalLocked`，组及三个子门、P、M08 和全局正式门不动。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h75-build-start-reset-next)。

<a id="h75-build-start-reset-local"></a>
### H75 构建开端与缓冲重置（局部结转）

| 逐定义静态证据 | 状态、返回及归属 |
|---|---|
| `CHwTVertexBuffer<TVertex>::Builder::BeginBuilding()` — [H75a 1358–1375](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1358-L1375) | 清除 `m_fHasFlushed`，以当前构建器重置既有缓冲，再缓存已设置的设备视口 `Y`；返回 `S_OK`。假定该次缓冲使用的视口不变；本入口不提交几何、不重新分配缓冲，也不重置映射或预计算登记。 |
| `CHwTVertexBuffer<TVertex>::Reset(Builder *)` — [H75b 191–205](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L191-L205) | 索引和四类顶点数组只把逻辑计数归零，不释放容量；`DBG` 下清条带诊断标志。直接写回 `m_pBuilder` 关联，不转移所有权；无返回值。 |
| `CHwVertexBuffer::Builder::GetViewportTop() const` — [H75b 758–761](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L758-L761) | 只返回缓存的 `m_iViewportTop`，不再查询设备。 |
| `CHwTVertexBuffer<TVertex>::Builder::IsEmpty()` — [H75a 1952–1955](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1952-L1955) | 原样转发缓冲的判空结果，不读构建器的预计算登记。 |
| `CHwTVertexBuffer<TVertex>::IsEmpty() const` — [H75b 551–558](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L551-L558) | 索引、线列表、三角条带和非索引三角列表四个计数均为零才返回真；不单独检查索引三角列表的顶点数。 |

**一次结转：** [H75（P）](checklist-004.md#h75-task) 局部 known／静态 Reviewed 各 **32 → 37**（H75a **25 → 27**，H75b **7 → 10**）。已审[提交与重用](methods-h75-vertex-buffer-flush.md#h75-vertex-buffer-flush-review)、普通映射及转换只回链；声明、模板实例、设备及容器支持边不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

H75 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`。C5 生产绑定、有效配置、逐键等价及验收仍 `NeedsEvidence`；四格 `NotRun`，`Stage3=GlobalLocked`，组及三个子门、P、M08 和全局正式门不动。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h75-waffle-mapping-packing-next)。

<a id="h75-waffle-mapping-packing-local"></a>
### H75 分格映射与打包（局部结转）

[九键静态证据](methods-h75-waffle-mapping-packing.md#h75-waffle-mapping-packing-review)已落盘并全文回读。**一次结转：** [H75（P）](checklist-004.md#h75-task) 局部 known／静态 Reviewed 各 **37 → 46**（H75a **27 → 33**，H75b **10 → 13**）。仅计分格状态初始化、设置及查询、两条接线和两条打包定义；H83、普通映射、共享扩展及已审写入只回链。物理账、`Confirmed`／`NotImplemented` 净增 0。

H75 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；C5 生产绑定、有效配置、逐键等价及验收仍 `NeedsEvidence`。四格 `NotRun`，`Stage3=GlobalLocked`；组及三个子门、P、M08 和全局正式门不动。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h75-outside-scan-closeout-next)。

<a id="h75-outside-scan-closeout-local"></a>
### H75 外部扫描区收尾（局部结转）

[十键静态证据](methods-h75-outside-scan-closeout.md#h75-outside-scan-closeout-review)已落盘并全文回读。**一次结转：** [H75（P）](checklist-004.md#h75-task) 局部 known／静态 Reviewed 各 **46 → 56**（H75a **33 → 36**，H75b **13 → 20**）。仅计外框启停、分层分流及收尾和直接内联读值；构造初始化支持、已有 `EndBuilding`、条带预留和刷新、管线及候选不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

H75 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；C5 生产绑定、有效配置、逐键等价及验收仍 `NeedsEvidence`。四格 `NotRun`，`Stage3=GlobalLocked`；组及三个子门、P、M08 和全局正式门不动。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h75-complex-scan-next)。

<a id="h75-complex-scan-local"></a>
### H75 复合扫描线生成（局部结转）

[三键静态证据](methods-h75-complex-scan.md#h75-complex-scan-review)已落盘并全文回读。**一次结转：** [H75（P）](checklist-004.md#h75-task) 局部 known／静态 Reviewed 各 **56 → 59**（H75a **36 → 38**、H75b **20 → 21**）。只计扫描主体和两个覆盖选择定义；空扫、裁剪零宽、首错返回及部分追加已留证。既有补形、预留、线／条带写入与分格仅回链，声明及候选不计；物理账、`Confirmed`／`NotImplemented` 净增 0。

H75 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；候选非顶行分格拓扑差异留本包，C5 生产绑定、有效配置、逐键等价及验收仍 `NeedsEvidence`。四格 `NotRun`，`Stage3=GlobalLocked`；组及三个子门、P、M08 和全局正式门不动。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h75-trapezoid-next)。

<a id="h75-trapezoid-local"></a>
### H75 梯形生成：普通条带与分格三角形（局部结转）

[三键静态证据](methods-h75-trapezoid.md#h75-trapezoid-review)已落盘并全文回读。**一次结转：** [H75（P）](checklist-004.md#h75-task) 局部 known／静态 Reviewed 各 **59 → 62**（H75a **38 → 41**、H75b 保持 **21**）。只计梯形入口及普通／分格两个专用助手；普通条带、退化点、分格无实际链仍走三角列表与首错部分留存已留证。已有补形、覆盖取值、预留、分格接线及终端写入只回链，声明、实例、生产者、候选不计；物理账、`Confirmed`／`NotImplemented` 净增 0。

H75 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；C5 生产绑定、有效配置、逐键等价及验收仍 `NeedsEvidence`。四格 `NotRun`，`Stage3=GlobalLocked`；组及三个子门、P、M08 和全局正式门不动。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h75-local-reconciliation-next)。

<a id="h75-local-reconciliation-boundary"></a>
#### H75 有限对账边界（含原七包历史快照）

[H75a/H75b 两个物理键](../../inventory/m08-device/files-002.md#L74-L75)的历史七包为 **3 + 1 + 4 + 6 + 6 + 2 + 3 = 25**（**18 + 7**）；其后结转见[普通映射与终结](#h75-mapping-finalization-local)、[构建开端与重置](#h75-build-start-reset-local)、[分格映射与打包](#h75-waffle-mapping-packing-local)、[外部扫描区收尾](#h75-outside-scan-closeout-local)、[复合扫描线](#h75-complex-scan-local)及[梯形生成](#h75-trapezoid-local)。已审定义各在原包，不因互相调用重计。此历史边界不另记增量。

梯形完整职责已交付，不再列作余项。[局部对账及一次结转](#h75-local-reconciliation-local)分开记录未归账定义、声明／实例及条件支持，不以局部交付数代替完整分母。H02／H57／H83 留原归属；C5 映射、配置和生产验收待证，不算漏审定义，无新证据不重搜。

<a id="h75-local-reconciliation-local"></a>
### H75 有限差集与普通数组访问（局部结转）

[有限差集与逐定义证据](h75-local-reconciliation.md#h75-local-reconciliation-review)已落盘并全文回读。**一次结转：** 局部 known／静态 Reviewed 各 **62 → 70**（H75a 保持 **41**、H75b **21 → 29**），只新增四组普通顶点数组的八个计数／借用内联定义。原未勾显式项为 **10 + 14**，扣除此批后 **10 + 6** 仅归簇未勾；物理账、`Confirmed`／`NotImplemented` 净增 0。

H75 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；宏、有效配置、生产绑定、C5 映射与验收仍 `NeedsEvidence`。组及三个子门、P、M08 和全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h75-factory-format-lifecycle-next)。

<a id="h75-factory-format-lifecycle-local"></a>
### H75 构建器选择、格式及生命周期（局部结转）

[逐定义证据](h75-local-reconciliation.md#h75-factory-format-lifecycle-review)已落盘并全文回读。**一次结转：** 局部 known／静态 Reviewed 各 **70 → 82**（H75a **41 → 48**、H75b **29 → 34**），只新增前轮 16 个未勾定义中的 12 个（**7 + 5**）。剩余 **3 + 1** 仅登记：字段表示与辅助定位三键、平行四边形入口和几何交付一键。物理账、`Confirmed`／`NotImplemented` 净增 0。

H75 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、宏展开／去重、生产绑定、C5 映射／等价／验收仍 `NeedsEvidence`。组及三个子门、P、M08 和全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h75-vertex-fields-next)。

<a id="h75-final-four-local"></a>
### H75 顶点字段表示与平行四边形交付（局部结转）

[四键逐定义证据与差集](h75-local-reconciliation.md#h75-final-four-review)已落盘并回读。**一次结转：** 局部 known／静态 Reviewed 各 **82 → 86**（H75a **48 → 51**、H75b **34 → 35**）。新增字段表示三键、平行四边形一键；本轮已定位未勾显式定义 **3 + 1 → 0 + 0**。物理账、`Confirmed`／`NotImplemented` 净增 0。

H75 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；宏、有效配置、布局与生产绑定、C5 映射／等价／验收留原账 `NeedsEvidence`。组及三个子门、P、M08 和全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h56-raster-geometry-next)。

<a id="h56-raster-geometry-local"></a>
### H56 扫描覆盖与梯形交接（局部结转）

[扫描覆盖](checklist-003.md#h56-scan-handoff)与[梯形交接](checklist-003.md#h56-trapezoid-handoff)的完整定义、声明及 H75 回链已核，且[组页实证](checklist-003.md#h56-raster-geometry-review)已写后回读。**一次结转：** 局部 known／原生静态 Reviewed 各净增 **2**（H56a +2，H56b +0）。两处头文件声明及 H75 已交付定义不重计；物理账、`Confirmed`／`NotImplemented` 净增 0。未核成 18 键，其余原位未审，不凭目标数补账。

H56 保持 `PendingExpansion`、正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、宏支持、C5 生产绑定、映射及验收仍 `NeedsEvidence`。H56 组及三个子门、P、M08 和全局正式门均不动，四格 `NotRun`，`Stage3=GlobalLocked`。剩余只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h56-raster-geometry-next)。

<a id="h56-rasterize-edges-local"></a>
### H56 有界扫描边驱动与首错传递（局部结转）

[`RasterizeEdges` 完整定义、声明及调用边证据](methods-h56-rasterize-edges.md#h56-rasterize-edges-review)已落盘并全文回读。**一次结转：** H56 局部 known／原生静态 Reviewed 各 **2 → 3**（H56a **2 → 3**，H56b **0 → 0**）。两条已审交接只回链、不重审、不重计；声明、源宏旁证及外部被调定义不计。其余 H56a/H56b 原位未审；物理账、`Confirmed`／`NotImplemented` 净增 0。

H56 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、宏支持及 C5 生产绑定／映射／验收仍 `NeedsEvidence`。H56 组及三个子门、P、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。续接已交付：[梯形终点与本地计算链](#h56-trapezoid-end-scan-local)。

<a id="h56-trapezoid-end-scan-local"></a>
### H56 梯形扫描终点与边界计算（局部结转）

[主定义及五个本地辅助](methods-h56-trapezoid-end-scan.md#h56-trapezoid-end-scan-review)已落盘、全文回读。**一次结转：** H56 局部 known／原生静态 Reviewed 各 **3 → 9**（H56a **3 → 9**，H56b **0 → 0**）。只计同一终点计算链六个定义；声明、算术支持、已审扫描驱动和交接不重计。其余留 H56a/H56b 原位；物理账、`Confirmed`／`NotImplemented` 净增 0，不按目标数补账。

H56 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、宏支持和 C5 生产绑定／映射／验收仍 `NeedsEvidence`。H56 组及三个子门、P、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。续接已交付：[路径工作集准备与清理](#h56-path-edge-setup-local)。

<a id="h56-path-edge-setup-local"></a>
### H56 路径工作集准备与清理（局部结转）

[逐键证据](methods-h56-path-edge-setup.md#h56-path-edge-setup-review)已落盘并回读：`RasterizePath`、构造、`Setup`、`SendGeometry` 四个本地定义。**一次结转：** H56 局部 known／原生静态 Reviewed 各 **9 → 13**（H56a **9 → 13**，H56b **0 → 0**）。头文件声明、隐式成员、共享边／覆盖支持和已审扫描链不计；物理账、`Confirmed`／`NotImplemented` 净增 0。

H56 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、宏支持及 C5 生产绑定／映射／验收仍 `NeedsEvidence`。H56 组及三个子门、P、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。续接已交付：[H56 普通图形尾包](#h56-geometry-tail-local)。

<a id="h56-geometry-tail-local"></a>
### H56 普通图形尾包（局部结转）

[实际差集与五键证据](methods-h56-geometry-tail.md#h56-geometry-tail-review)已落盘并全文回读。**一次结转：** H56 局部 known／原生静态 Reviewed 各 **13 → 18**（H56a **13 → 16**，H56b **0 → 2**）；手写显式定义局部差集 **5 → 0**。声明、既审回链、共享合同和宏生成运算符不计入此账。物理账、`Confirmed`／`NotImplemented` 净增 0。

H56 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；宏支持、有效配置、C5 生产绑定／候选映射／验收仍 `NeedsEvidence`。H56 组及三个子门、P、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下一包只在[唯一串行入口](../../reviews/m01-av/index.md#m08-h59-shader-builder-next)登记。

<a id="h59-shader-builder-local"></a>
### H59 普通着色器组装与生命周期（局部结转）

[逐签名证据及留账](methods-h59-shader-builder.md#h59-shader-builder-review)已落盘、全文回读。**一次结转：** H59 局部 known／原生静态 Reviewed 各 **0 → 5**（H59a **0 → 5**，H59b **0 → 0**）。只计构造、析构、`Setup`、`FinalizeOperations`、`GetHwShader`；H59a 旧转发旁证此前不计，H59b 声明及 H51a／H52a／H60a／H69a 边不重计。色源、混合、照明、条目与参数辅助、条件项及明确排除的范围均留原位。物理账、`Confirmed`／`NotImplemented` 净增 0。

[H59 组](checklist-003.md#h59-task)保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、C6 生产绑定／候选映射／验收 `NeedsEvidence`。H59 组及三个子门、S、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。续接已交付：[H60 缓存键遍历](#h60-cache-key-local)。

<a id="h60-cache-key-local"></a>
### H60 普通缓存键遍历与树寿命（局部结转）

[九个原定义键及失败／寿命证据](methods-h60-cache-key.md#h60-cache-key-review)已落盘并全文回读。**一次结转：** H60 局部 known／原生静态 Reviewed 各 **1 → 10**（H60a **1 → 10**，H60b **0 → 0**）。只新增键快照、子项查找、重置、推进四键及本地树寿命五键；[既审 `GetHwShader`](#pipeline-shader-consumer-local)、节点包装读写、声明、共享数组支持和跨组交接不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

[H60 组](checklist-003.md#h60-task)仍 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`；外部失效、设备寿命与有效配置留原位，C6 生产绑定／候选映射／验收仍 `NeedsEvidence`。H60 组及三个子门、S、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下一包仅在[唯一串行入口](../../reviews/m01-av/index.md#m08-h59-texture-source-next)登记。

<a id="h59-texture-source-local"></a>
### H59 普通纹理色源与混合条目提交（局部结转）

[六个逐签名定义及失败／引用证据](methods-h59-texture-source.md#h59-texture-source-review)已先落盘并全文回读。**一次结转：** H59 局部 known／原生静态 Reviewed 各 **5 → 11**（H59a **5 → 11**，H59b **0 → 0**）。仅新增 `Set_Texture`、`Mul_AlphaMask`、`Mul_BlendColorsInternal`、`Mul_TextureInternal`、`AddShaderPipelineItem`、`GetShaderParameterHandles`。上一包五键、H60、基类及清理旁证和 H59b 声明均不重计；物理账、`Confirmed`／`NotImplemented` 净增 0。

[H59 组](checklist-003.md#h59-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；生产绑定／候选映射／有效配置及 C6 验收仍 `NeedsEvidence`。H59 组及三个子门、S、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。未审职责留原位，后续常量主色与 Alpha 见[下节](#h59-constant-color-local)。

<a id="h59-constant-color-local"></a>
### H59 常量主色与常量 Alpha 合成（局部结转）

[两个逐签名定义及复用、引用和失败证据](methods-h59-texture-source.md#h59-constant-color-review)已落盘并回读。**一次结转：** H59 局部 known／原生静态 Reviewed 各 **11 → 13**（H59a **11 → 13**，H59b **0 → 0**）。仅新增 `Set_Constant`、`Mul_ConstAlpha`；配对声明、基类辅助及已审提交／句柄辅助不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

[H59 组](checklist-003.md#h59-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；生产绑定／候选映射／有效配置及 C6 验收仍 `NeedsEvidence`。H59 组及三个子门、S、M08 和全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。径向色源见[下节](#h59-radial-color-local)。

<a id="h59-radial-color-local"></a>
### H59 普通径向色源（局部结转）

[两个逐签名定义与直接边证据](methods-h59-radial-color.md#h59-radial-color-review)已先落盘并全文回读。**一次结转：** H59 局部 known／原生静态 Reviewed 各 **13 → 15**（H59a **13 → 15**，H59b **0 → 0**），仅新增 `Set_RadialGradient`、`Mul_RadialGradientInternal`。声明、H54／H55、既审提交／句柄、H60 与管线归还边不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

[H59 组](checklist-003.md#h59-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；生产绑定／候选映射／有效配置及 C6 验收仍 `NeedsEvidence`。H59 组及三个子门、S、M08 和全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。照明见[下节](#h59-lighting-local)。

<a id="h59-lighting-local"></a>
### H59 普通硬件照明组装（局部结转）

[两个逐签名定义及状态、引用和首错证据](methods-h59-lighting.md#h59-lighting-review)已先落盘并全文回读。**一次结转：** H59 局部 known／原生静态 Reviewed 各 **15 → 17**（H59a **15 → 17**，H59b **0 → 0**），仅新增 `Add_Lighting`、`SetupHwLighting`。声明、既审组装／提交／句柄及跨组直接边不重计；物理账、`Confirmed`／`NotImplemented` 净增 0。

**余项实核：** 对照 H59a 类限定定义清单、文件尾与 H59b 显式类体，普通非条件显式定义局部差集归零；[h109 声明](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.h#L109)未见配对定义，[cpp1376–1427](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.cpp#L1376-L1427)为 `#if NEVER` 下的 `ReplacePiggybackedItem`，不按普通定义另开包，不推定有效配置或候选缺失。条件支持及完整清册仍留 H59。

[H59 组](checklist-003.md#h59-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；生产绑定／候选映射／有效配置及 C6 验收仍 `NeedsEvidence`。H59 组及三个子门、S、M08 和全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。后续职责仅在[唯一串行入口](../../reviews/m01-av/index.md#m08-h48-lighting-source-next)登记。

<a id="h48-lighting-source-local"></a>
### H48 普通照明色源交接（局部结转）

[逐签名证据](methods-h48-lighting-source.md#h48-lighting-source-review)先落盘并全文回读。**一次结转：** H48 局部 known／原生静态 Reviewed 各 **0 → 15**（H48a **0 → 3**，H48b **0 → 12**）。对照 cpp 全文及头文件显式类体，自有普通显式定义局部差集归零；配对声明、共享宏／继承、H59 既审定义、H51 直接消费边不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

[H48 组](checklist-002.md#h48-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、C4 生产绑定、候选映射与验收仍 `NeedsEvidence`。H48 组及三个子门、B、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下一职责仅在[唯一串行入口](../../reviews/m01-av/index.md#m08-h49-linear-brush-next)登记。

<a id="h49-linear-brush-local"></a>
### H49 普通线性渐变画刷与色源交接（局部结转）

[逐签名证据](methods-h49-linear-brush.md#h49-linear-brush-review)先落盘并全文回读。**一次结转：** H49 局部 known／原生静态 Reviewed 各 **0 → 7**（H49a **0 → 7**，H49b **0 → 0**）。自有普通显式定义局部差集归零；配对声明、宏／继承及 H50／H54、池、目标和 builder 直接边不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

[H49 组](checklist-002.md#h49-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、C4 生产绑定、候选映射及验收仍 `NeedsEvidence`。H49 组及三个子门、B、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下一职责仅在[唯一串行入口](../../reviews/m01-av/index.md#m08-h50-linear-color-source-next)登记。

<a id="h50-linear-color-source-local"></a>
### H50 普通线性渐变色源（局部结转）

[逐签名证据](methods-h50-linear-color-source.md#h50-linear-color-source-review)已落盘。**一次结转：** H50 局部 known／原生静态 Reviewed 各 **0 → 13**（H50a **0 → 9**，H50b **0 → 4**）。自有普通显式定义局部差集归零；H49 既审定义、配对声明、宏／继承、显存管理、builder 和径向直接边均不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

[H50 组](checklist-002.md#h50-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、C4 生产绑定、候选映射、设备寿命及验收仍 `NeedsEvidence`。H50 组及三个子门、B、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下一职责仅在[唯一串行入口](../../reviews/m01-av/index.md#m08-h55-radial-color-source-next)登记。

<a id="h51-pipeline-execute-local"></a>
### H51 普通硬件管线执行、几何提交与清理（局部结转）

[逐签名证据](methods-h51-pipeline-execute.md#h51-pipeline-execute-review)先落盘并全文回读。**一次结转：** H51 局部 known／原生静态 Reviewed 各 **0 → 5**（H51a `{58,85,151,291,837}`，H51b **0**）。只计执行、两条轻量桥/分路及显式清理与基类析构；H75 提交、调用侧清理、派生 shader 所有权、既有消费边和声明不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

[H51 组](checklist-002.md#h51-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、C5 生产绑定、候选映射及验收 `NeedsEvidence`。H51 及三个子门、P、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[本批登记的后继](../../reviews/m01-av/index.md#m08-h51-pipeline-device-state-next)已按下段结转。

<a id="h51-pipeline-device-state-local"></a>
### H51 普通色源实现与设备状态提交（局部结转）

[逐键证据](methods-h51-pipeline-device-state.md#h51-pipeline-device-state-review)先落盘并全文回读。**一次结转：** H51 局部 known／原生静态 Reviewed 各 **5 → 10**（本批 H51a `{243,414,452,476,695}`，累计 H51a **10**／H51b **0**）。先前执行与清理、配对声明、静态表、H75 顶点格式、包装及下层状态边不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

[H51 组](checklist-002.md#h51-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、C5 生产绑定、候选映射及验收 `NeedsEvidence`。H51 及三个子门、P、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[本批登记的后继](../../reviews/m01-av/index.md#m08-h51-ff-initialize-next)已按下段结转。

<a id="h51-ff-handoff-local"></a>
### H51 固定功能整类与构建器交接（局部结转）

[共享差集表](checklist-002.md#h51-ff-handoff-review)归入现有组账。**一次结转：** H51 局部 known／原生静态 Reviewed 各 **10 → 15**；本批新增 H51a `{35,186,539}`、H51b `{345,397}`，累计 H51a **13**／H51b **2**。固定功能类和基类自有普通显式差集清零；旧定义与 H52／H75、H59 旁证只回链。物理账、`Confirmed`／`NotImplemented` 净增 0。

该批留下的 `CHwShaderPipeline` 普通显式差集由下段结转。H51 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、C5 生产绑定、候选映射及验收 `NeedsEvidence`。H51 及三个子门、P、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="h51-shader-class-local"></a>
### H51 着色器管线整类（局部结转）

[紧凑组账](checklist-002.md#h51-shader-class-review)内五键一次结转：局部 known／原生静态 Reviewed 各 **15 → 20**，新增 H51a `{595,611,748,809}`、H51b `{441}`，累计 H51a **17**／H51b **3**。H51 已定位的基类、固定功能类及着色器管线类自有普通显式差集清零。既有执行、状态提交、包装交接、声明和跨组边不重计；物理账、`Confirmed`／`NotImplemented` 净增 0。

H51 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、C5 生产绑定、候选映射及验收 `NeedsEvidence`，留原组，不作下一批。H51 及三个子门、P、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下一批仅在[唯一串行入口](../../reviews/m01-av/index.md#m08-h52-ordinary-builder-next)登记。

<a id="h52-builder-entry-local"></a>
### H52 固定功能构建入口、初始化与派发（局部结转）

[既有紧凑组账](checklist-002.md#h52-builder-entry-review)五键一次结转：H52 局部 known／原生静态 Reviewed 各 **0 → 5**（H52a `{98,134,172,893,914}`，H52b **0**）。43 个已定位候选在第一批后余 38 个，不作正式分母；当前余项见[后续局部结转](#h52-builder-effects-local)。配对声明、H51 既有调用边及本批未展开的被调逻辑不重计；物理账、`Confirmed`／`NotImplemented` 净增 0。

H52 仍 `PendingExpansion`；正式分母 `Unknown / MethodInventoryIncomplete`，配置、C5 生产绑定、候选映射及验收不结转。H52 及子门、P、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h52-ordinary-builder-next)。

<a id="h52-builder-effects-local"></a>
### H52 共有裁剪与效果处理入口（局部结转）

[紧凑组账四条证据](checklist-002.md#h52-builder-effects-review)写后回读，再一次结转：H52 局部 known／原生静态 Reviewed 各 **5 → 9**，新增 H52a `{270,304,357,419}`，累计 H52a **9**／H52b **0**。43 个已定位候选在第二批后余 34 个，不是正式分母；当前余项见[后续局部结转](#h52-vertex-builder-mapping-local)。H52b 配对声明、既有派发及未展开的色源与混合操作直接边不重计；物理账、`Confirmed`／`NotImplemented` 净增 0。

H52 仍 `PendingExpansion`；正式分母 `Unknown / MethodInventoryIncomplete`，配置、C5 生产绑定、候选映射及验收不结转。H52 及子门、P、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h52-ordinary-builder-next)。

<a id="h52-vertex-builder-mapping-local"></a>
### H52 顶点格式选择、构建器和映射交接（局部结转）

[紧凑组账七条证据](checklist-002.md#h52-vertex-builder-mapping-review)写后回读，再一次结转：局部 known／原生静态 Reviewed 各 **9 → 16**，新增 H52a `{514,751}`、H52b `{241,246,251,256,271}`，累计 H52a **11**／H52b **5**。43 个已定位候选在第三批后余 27 个，不是正式分母；当前余项见[后续局部结转](#h52-aa-blend-local)。前两批九键、配对声明、H51 调用及 H75 与色源的直接边不重计；物理账、`Confirmed`／`NotImplemented` 净增 0。

H52 仍 `PendingExpansion`；正式分母 `Unknown / MethodInventoryIncomplete`，配置、C5 生产绑定、候选映射及验收不结转。H52 及子门、P、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h52-ordinary-builder-next)。

<a id="h52-aa-blend-local"></a>
### H52 AA 覆盖率与混合位置协调（局部结转）

[紧凑组账八条证据](checklist-002.md#h52-aa-blend-review)写后回读，再一次结转：局部 known／原生静态 Reviewed 各 **16 → 24**，新增 H52a `{698,823,850,1690}`、H52b `{175,186,222,230}`，累计 H52a **15**／H52b **9**。43 个已定位候选在第四批后余 19 个，不是正式分母；当前余项见[后续局部结转](#h52-ff-stage-resource-local)。配对声明、既有构建与映射和未展开的直接边不重计；物理账、`Confirmed`／`NotImplemented` 净增 0。

H52 仍 `PendingExpansion`；正式分母 `Unknown / MethodInventoryIncomplete`，配置、C5 生产绑定、候选映射及验收不结转。H52 及子门、P、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h52-ordinary-builder-next)。

<a id="h52-ff-stage-resource-local"></a>
### H52 固定功能阶段与资源（局部结转）

[紧凑组账十三条证据](checklist-002.md#h52-ff-stage-resource-review)写后回读，**一次结转**：H52 局部 known／原生静态 Reviewed 各 **24 → 37**，新增 H52a `{221,247,1250,1357,1434,1490,1611,1661}`、H52b `{137,142,151,159,166}`，累计 H52a **23**／H52b **14**。该批后 43 个已定位候选曾余 6 个；见[混合与收尾结转](#h52-blend-finalize-local)，43 不是正式分母。配对声明、已审定义、H51 条目分配／清理及其他直接边不重计；物理账、`Confirmed`／`NotImplemented` 净增 0。

H52 仍 `PendingExpansion`；正式分母 `Unknown / MethodInventoryIncomplete`，配置、C5 生产绑定、候选映射及验收仍待证，不结转。H52 及子门、P、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h52-ordinary-builder-next)。

<a id="h52-blend-finalize-local"></a>
### H52 混合与收尾（局部结转）

[紧凑组账六条证据](checklist-002.md#h52-builder-remainder)写后回读，**一次结转**：H52 局部 known／原生静态 Reviewed 各 **37 → 43**，新增 H52a `{554,955,1513}`、H52b `{195,203,213}`，累计 H52a **26**／H52b **17**。仅 43 个已定位候选的局部差集清零；配对声明、调用边及已审键不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

H52 仍 `PendingExpansion`；正式分母 `Unknown / MethodInventoryIncomplete`，有效配置、C5 生产绑定、候选映射及验收仍待证。H52 及子门、P、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一串行入口](../../reviews/m01-av/index.md#m08-h52-ordinary-builder-next)。

<a id="h55-radial-color-source-local"></a>
### H55 普通径向渐变色源（局部结转）

[整类逐签名证据](methods-h55-radial-color-source.md#h55-radial-color-source-review)先落盘并全文回读。**一次结转：** H55 局部 known／原生静态 Reviewed 各 **0 → 7**（H55a **0 → 5**，H55b **0 → 2**）。自有普通显式定义局部差集归零；配对声明、字段结构、宏／继承、H50／H54／H59 与 shader 片段直接边不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

[H55 组](checklist-003.md#h55-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、C4 生产绑定、候选映射、设备寿命与验收仍 `NeedsEvidence`。H55 组及三个子门、B、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下一职责仅在[唯一串行入口](../../reviews/m01-av/index.md#m08-serial-after-h55)登记。

<a id="h54-radial-brush-local"></a>
### H54 普通径向渐变画刷与色源交接（局部结转）

[整类逐签名证据](methods-h54-radial-brush.md#h54-radial-brush-review)先落盘并全文回读。**一次结转：** H54 局部 known／原生静态 Reviewed 各 **0 → 4**（H54a **0 → 4**，H54b **0 → 0**）。自有普通显式定义局部差集归零；配对声明、宏／继承、H49／H50／H55／H59 及池和管线直接边不重计。H55 保留原局部 **7**；物理账、`Confirmed`／`NotImplemented` 净增 0。

[H54 组](checklist-003.md#h54-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、C4 生产绑定、候选映射、设备寿命与验收仍 `NeedsEvidence`。H54 组及三个子门、B、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下一职责仅在[唯一串行入口](../../reviews/m01-av/index.md#m08-serial-after-h54)登记。

<a id="h64-solid-brush-local"></a>
### H64 普通纯色画刷与色源交接（局部结转）

[整类逐签名证据](methods-h64-solid-brush.md#h64-solid-brush-review)先落盘并全文回读。**一次结转：** H64 局部 known／原生静态 Reviewed 各 **0 → 6**（H64a **0 → 3**，H64b **0 → 3**）。自有普通显式定义局部差集归零；配对声明、宏／继承、H59 已审提交及池、层合成和固定功能直接边不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

[H64 组](checklist-003.md#h64-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效宏配置、C4 生产绑定、候选映射、设备寿命与验收仍 `NeedsEvidence`。组及三个子门、B、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。续接见[唯一串行入口](../../reviews/m01-av/index.md#m08-serial-after-h64)。

<a id="h65-solid-color-texture-source-local"></a>
### H65 普通纯色纹理色源（局部结转）

[整类逐签名证据](methods-h65-solid-color-texture-source.md#h65-solid-color-texture-source-review)先落盘并全文回读。**一次结转：** H65 局部 known／原生静态 Reviewed 各 **0 → 10**（H65a **0 → 8**，H65b **0 → 2**）。自有普通显式定义局部差集归零；配对声明、宏／继承、颜色转换及池、锁定包装和设备直接边不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

[H65 组](checklist-003.md#h65-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效宏与设备配置、C4 生产绑定、候选映射、设备失效寿命及验收仍 `NeedsEvidence`。组及三个子门、B、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下一职责仅在[唯一串行入口](../../reviews/m01-av/index.md#m08-serial-after-h65)登记。

<a id="h66-solid-color-texture-source-pool-local"></a>
### H66 普通纯色纹理色源池（局部结转）

[整类逐签名证据](methods-h66-solid-color-texture-source-pool.md#h66-solid-color-texture-source-pool-review)先落盘并全文回读。**一次结转：** H66 局部 known／原生静态 Reviewed 各 **0 → 6**（H66a **0 → 5**，H66b **0 → 1**）。自有普通显式定义局部差集归零；配对声明、宏、隐式成员及 H65、数组和消费者直接边不重计。H65 保留原局部 **10**；物理账、`Confirmed`／`NotImplemented` 净增 0。

[H66 组](checklist-003.md#h66-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效宏与设备配置、C4 生产绑定、候选映射、复用边界与设备失效寿命及验收仍 `NeedsEvidence`。组及三个子门、B、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下一职责仅在[唯一串行入口](../../reviews/m01-av/index.md#m08-serial-after-h66)登记。

<a id="h71-textured-color-source-local"></a>
### H71 普通纹理色源：坐标与采样（局部结转）

[整类逐签名证据](methods-h71-textured-color-source.md#h71-textured-color-source-review)先落盘并全文回读。**一次结转：** H71 局部 known／原生静态 Reviewed 各 **0 → 25**（H71a **0 → 15**，H71b **0 → 10**）。自有普通显式定义局部差集归零；配对声明、两个 `DBG` 条件支持定义、宏、继承与隐式成员不入普通账。H50／H55／H59／H65／H66 的既审定义和其他直接边只回链；物理账、`Confirmed`／`NotImplemented` 净增 0。

[H71 组](checklist-003.md#h71-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、C4 生产绑定、候选映射、设备及遮罩寿命和退化行为、验收仍 `NeedsEvidence`。组及三个子门、B、M08 与全局正式门不动；x86 Managed／x64 Managed／x86 Native／x64 Native 四格 `NotRun`，`Stage3=GlobalLocked`。下一职责只在[唯一串行入口](../../reviews/m01-av/index.md#m08-serial-after-h71)登记。

<a id="h72-textured-source-brush-local"></a>
### H72 普通纹理色源画刷：提交与引用归还（局部结转）

[整类逐键证据](methods-h72-textured-source-brush.md#h72-textured-source-brush-review)先落盘并全文回读。**一次结转：** H72 局部 known／原生静态 Reviewed 各 **0 → 5**（H72a **0 → 5**，H72b **0 → 0**），两物理键的普通显式定义与复选框差集为空；五条配对声明与三条仅声明的分配运算符不计。H71 仍为原局部 **25**，基类、builder、目标消费点和候选边只回链；物理账、`Confirmed`／`NotImplemented` 净增 0。

[H72 组](checklist-003.md#h72-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`。有效配置、实际画刷工厂与 sender／遮罩委托、所有权及验收仍 `NeedsEvidence`。组及三个子门、B、M08 与全局正式门不动；x86 Managed／x64 Managed／x86 Native／x64 Native 四格 `NotRun`，`Stage3=GlobalLocked`。唯一续接只在[权威入口](../../reviews/m01-av/index.md#m08-serial-after-h72)登记。

<a id="h73-texture-target-lifetime-local"></a>
### H73 普通纹理渲染目标：创建、表面交接与释放（局部结转）

[逐键证据](methods-h73-texture-target-lifetime.md#h73-texture-target-lifetime-review)先落盘并全文回读。**一次结转：** H73 局部 known／原生静态 Reviewed 各 **0 → 7**（H73a **0 → 7**，H73b 本批净增 **0**）；范围仅目标表面生命周期。H02 既审项、配对声明、基类／包装边和候选不重计；物理账、`Confirmed`／`NotImplemented` 净增 0。

[H73 组](checklist-003.md#h73-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`。本片范围外的方法随后见[绘制与缓存结转](#h73-texture-target-content-local)；有效生产配置、实际绑定／释放序列与失败引用配对、验收仍 `NeedsEvidence`。组及三个子门、R、M08 与全局正式门不动；x86 Managed／x64 Managed／x86 Native／x64 Native 四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="h73-texture-target-content-local"></a>
### H73 普通纹理渲染目标：绘制、内容失效与位图缓存刷新（局部结转）

[逐键证据](methods-h73-texture-target-content.md#h73-texture-target-content-review)先落盘并全文回读。**一次结转：** H73 局部 known／原生静态 Reviewed 各 **7 → 22**（H73a **7 → 22**，H73b **0 → 0**）。新增 7 个绘制／效果入口、3 个位图出口、6 个同类直接入口；与前片 7 键互斥，类自有普通显式定义无剩余。配对声明、COM／分配宏、条件支持、基类／缓存／设备直接边和候选不重计；物理账、`Confirmed`／`NotImplemented` 净增 0。

[H73 组](checklist-003.md#h73-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`。有效配置与宏支持、C7 生产选路、失效／全幅更新在消费者的传播、设备与失败引用边及验收仍 `NeedsEvidence`。组及三个子门、R、M08 与全局正式门不动；x86 Managed／x64 Managed／x86 Native／x64 Native 四格 `NotRun`，`Stage3=GlobalLocked`。后继只在[唯一续接](../../reviews/m01-av/index.md#m08-serial-after-h73-content)登记。

<a id="h74-texture-transfer-local"></a>
### H74 普通矩形传输与纹理交接（局部结转）

[逐键实证](methods-h74-texture-transfer.md#h74-texture-transfer-review)先落盘并全文回读（1–24 行），再**一次结转**：H74 局部 known／原生静态 Reviewed 各 **0 → 2**；H74a 新增物理键 `39, 150`，H74b 只配声明，净增 **0**。调用者、直接支持与未审余项不计；物理文件账、`Confirmed`／`NotImplemented` 净增 0。

<a id="h74-d3d-failure-local"></a>
### H74 普通 D3D 错误分类与文件末差集（累计局部结转）

[续批逐键实证](methods-h74-texture-transfer.md#h74-d3d-failure-review)落盘回读后**一次结转**：H74 局部 known／原生静态 Reviewed 各 **2 → 3**，仅新增 H74a `345`；累计 H74a `{39, 150, 345}`、H74b `∅`。两文件普通显式定义与累计复选框差集为空；三条配对声明、配置内诊断块／签名宏、包含及 SDK 支持、H77 消费边均不加键。物理文件账、`Confirmed`／`NotImplemented` 净增 0。

[H74 组](checklist-003.md#h74-task)保留 `PendingExpansion`；正式分母 `Unknown / MethodInventoryIncomplete`。有效工具链／诊断配置、P／C5 生产绑定、托管等价及验收仍 `NeedsEvidence`。组及三个子门、P、M08 与全局正式门不动；x86 Managed／x64 Managed／x86 Native／x64 Native 四格 `NotRun`，`Stage3=GlobalLocked`。下一个独立构件只在[唯一续接](../../reviews/m01-av/index.md#m08-serial-after-h74-closeout)登记。

<a id="h40-destination-texture-pool-local"></a>
### H40 普通目的纹理池：获取、复用与清理（局部结转）

[逐签名证据](methods-h40-destination-texture-pool.md#h40-destination-texture-pool-review)先落盘并全文回读，再**一次结转**：H40 局部 known／原生静态 Reviewed 各 **0 → 10**，H40a `{37, 56, 99, 115, 146, 193, 213, 259, 279}`、H40b `{87}`；两文件普通显式定义无余键。声明、宏与支持、直接调用边和既审 H76／H66 仅回链，物理文件账及 `Confirmed`／`NotImplemented` 净增 0。

[H40 组](checklist-002.md#h40-task)保留 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`。有效配置、设备作用域及清理顺序、生产绑定、托管映射与验收仍 `NeedsEvidence`；组及三个子门、D、M08、全局正式门不动；x86 Managed／x64 Managed／x86 Native／x64 Native 四格 `NotRun`，`Stage3=GlobalLocked`。下一包见[唯一续接](../../reviews/m01-av/index.md#m08-serial-after-h40-destination-texture-pool)。

<a id="h39-destination-texture-local"></a>
### H39 普通目的纹理内容：填充、复用判定与失效（局部结转）

依据已落盘的[证据页尾计键](methods-h39-destination-texture.md#合同边界与局部收口)**一次结转**：H39 局部 known／原生静态 Reviewed 各 **0 → 15**（H39a **13**、H39b **2**）。只计普通显式定义；配对声明、计量分配／池引用宏、隐式方法、DBG／PERFMETER 旁证和 H40 等跨组调用边均不重计。物理文件账、`Confirmed`／`NotImplemented` 净增 0。

[H39 组](checklist-002.md#h39-task)保留 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`。有效配置、像素复用与消费者约束、生产绑定、托管映射及验收仍 `NeedsEvidence`；组及三个子门、D、M08、全局正式门不动；x86 Managed／x64 Managed／x86 Native／x64 Native 四格 `NotRun`，`Stage3=GlobalLocked`。下一包仅见[唯一续接](../../reviews/m01-av/index.md#m08-serial-after-h39-destination-texture)。

<a id="h41-device-bitmap-sync-local"></a>
### H41 普通设备位图色源：同步与释放（局部结转）

[逐签名证据](methods-h41-device-bitmap-sync.md#h41-device-bitmap-sync-review)先落盘并回读，再**一次结转**：H41 局部 known／原生静态 Reviewed 各 **0 → 5**，仅 H41a `{297, 588, 625, 692, 764}`，H41b 只配对声明。H01／H39、支持宏及直接调用边不重计；物理文件账、`Confirmed`／`NotImplemented` 净增 0。

[H41 组](checklist-002.md#h41-task)及三个子门不变，保留 `PendingExpansion`；正式分母 `Unknown / MethodInventoryIncomplete`。余下职责、有效配置、设备时序、生产绑定、托管映射与验收仍 `NeedsEvidence`；B、M08、全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下一包仅见[唯一续接](../../reviews/m01-av/index.md#m08-serial-after-h41-device-bitmap-sync)。

<a id="h27-bitblt-device-bitmap-local"></a>
### H27 普通 BitBlt 设备位图色源：复制与资源释放（局部结转）

[整类逐签名证据](methods-h27-bitblt-device-bitmap.md#h27-bitblt-device-bitmap-review)先落盘并全文回读，再**一次结转**：H27 局部 known／原生静态 Reviewed 各 **0 → 6**，H27a `{41, 60, 80, 141, 233, 316}`，H27b `∅`；两个文件内无普通显式定义余键。声明、支持宏、直接调用边及 H01／H39／H41 不重计；物理文件账、`Confirmed`／`NotImplemented` 净增 0。

[H27 组](checklist-001.md#L209)及三个子门不变，保留 `PendingExpansion`；正式分母 `Unknown / MethodInventoryIncomplete`。有效配置、适配器与设备时序、生产绑定、托管等价及验收仍 `NeedsEvidence`；B、M08、全局正式门不动，x86 Managed／x64 Managed／x86 Native／x64 Native 四格 `NotRun`，`Stage3=GlobalLocked`。后继仅见[唯一续接](../../reviews/m01-av/index.md#m08-serial-after-h27-bitblt-device-bitmap)。

<a id="h28-bitmap-brush-local"></a>
### H28 普通位图画刷：色源实现化与引用交接（局部结转）

[六键与交接旁证](methods-h28-bitmap-brush.md#h28-bitmap-brush-review)已落盘并全文回读；**一次结转**：H28 局部 known／原生静态 Reviewed 各 **0 → 6**，仅 H28a `H28-M01–M06`，H28b 仅配对声明。H30 派生出口、池借用、遮罩与 H59 管线旁证不重计；物理文件账、`Confirmed`／`NotImplemented` 净增 0。

[H28 组](checklist-001.md#h28-task)及三个子门仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`。有效配置、生产绑定、调用方恢复、托管等价与验收仍 `NeedsEvidence`；B、M08、全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。后继仅见[唯一续接](../../reviews/m01-av/index.md#m08-serial-after-h28-bitmap-brush)。

<a id="h29-bitmap-cache-local"></a>
### H29 普通位图缓存：键、插入与淘汰（局部结转）

[设备槽、内部列表及逐键边界](methods-h29-bitmap-cache.md#h29-bitmap-cache-review)已落盘并全文回读。**一次结转**：局部 known／原生静态 Reviewed 各 **0 → 12**，H29a **0 → 11**、H29b **0 → 1**；配对声明、调试分支及相邻色源调用边不重计。物理文件账、`Confirmed`／`NotImplemented` 净增 0。

[H29 组](checklist-001.md#h29-task)及三个子门仍 `PendingExpansion`，整组未关闭，正式分母 `Unknown / MethodInventoryIncomplete`。外层通用资源槽与设备管理器的生产失效时序、有效配置、托管等价及正式验收仍 `NeedsEvidence`；B、M08、全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。后继仅见[唯一续接](../../reviews/m01-av/index.md#m08-serial-after-h29-bitmap-cache)。

<a id="h30-texture-size-bounds-local"></a>
### H30 第一片：纹理实现尺寸与最小采样区域（局部结转）

[组页四键证据](checklist-002.md#h30-texture-size-bounds-review)先落盘并回读，再**一次结转**：H30 局部 known／原生静态 Reviewed 各 **0 → 4**，仅 H30a `{568, 619, 935, 955}`；H30b 仅配对声明，H29 与直接调用边不重计。物理文件账、`Confirmed`／`NotImplemented` 净增 0。

[H30 组](checklist-002.md#h30-task)及三个子门仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；余下方法、有效配置、生产绑定、托管映射与正式验收仍 `NeedsEvidence`。B、M08、全局正式门不动，x86 Managed／x64 Managed／x86 Native／x64 Native 四格 `NotRun`，`Stage3=GlobalLocked`。后继参数组装与布局见下列第二片结转。

<a id="h30-realization-parameters-layout-local"></a>
### H30 第二片：纹理实现参数组装与 U/V 布局判定（局部结转）

[组页三键证据](checklist-002.md#h30-realization-parameters-layout-review)已落盘并回读。**一次结转**：H30 局部 known／原生静态 Reviewed 各 **4 → 7**，只新增 H30a `{1161, 1547, 1630}`；H30b 仅配对声明，第一片四键、H29、寻址映射与下游边不重计。物理文件账、`Confirmed`／`NotImplemented` 净增 0。

[H30 组](checklist-002.md#h30-task)及三个子门仍未勾选，组仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；余下方法、有效配置、生产绑定、托管映射与正式验收仍 `NeedsEvidence`。B、M08、全局正式门不动，x86 Managed／x64 Managed／x86 Native／x64 Native 均 `NotRun`，`Stage3=GlobalLocked`。下一只见[唯一串行登记](../../reviews/m01-av/index.md#m08-serial-after-h30-realization-parameters-layout)。

<a id="h30-color-source-creation-local"></a>
### H30 第三片：普通色源创建与所需表面描述（局部结转）

[组页两键证据](checklist-002.md#h30-color-source-creation-review)已落盘并全文回读。**一次结转**：H30 局部 known／原生静态 Reviewed 各 **7 → 9**，只新增 H30a `{1451, 1667}`；H30b 配对声明、前两片七键、H29 与直接旁证均不重计。物理文件账、`Confirmed`／`NotImplemented` 净增 0。

[H30 组](checklist-002.md#h30-task)与三个子门仍未勾选，组仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；其余方法、有效配置、生产绑定、托管映射与正式验收保留 `NeedsEvidence`。B、M08、全局正式门不动，x86 Managed／x64 Managed／x86 Native／x64 Native 四格 `NotRun`，`Stage3=GlobalLocked`。后继仅见[唯一串行登记](../../reviews/m01-av/index.md#m08-serial-after-h30-color-source-creation)。

<a id="h30-bitmap-context-transform-local"></a>
### H30 第四片：普通位图上下文绑定与采样变换（局部结转）

[同批三键证据](checklist-002.md#h30-bitmap-context-transform-review)已落盘并全文回读。**一次结转**：H30 局部 known／原生静态 Reviewed 各 **9 → 12**，仅新增 H30a `{1882, 2128, 2220}`；H30b 只配对声明，旧九键、列表交接边及原侧／候选旁证均不重计。物理文件账、`Confirmed`／`NotImplemented` 净增 0。

[H30 组](checklist-002.md#h30-task)仍 `PendingExpansion`，组与三个子门均未勾选，正式分母 `Unknown / MethodInventoryIncomplete`；余下方法、有效配置、生产绑定、托管映射和正式验收仍 `NeedsEvidence`。B、M08、全局正式门不动，x86 Managed／x64 Managed／x86 Native／x64 Native 四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一串行登记](../../reviews/m01-av/index.md#m08-serial-after-h30-bitmap-context-transform)。

<a id="h30-reusable-realization-sources-local"></a>
### H30 第五片：普通可复用实现源的筛选、列表交接与释放（局部结转）

[组页四键实证及待证项](checklist-002.md#h30-reusable-realization-sources-review)先落盘并回读，再**一次结转**：H30 局部 known／原生静态 Reviewed 各 **12 → 16**；只新增 H30a `{2332, 2358, 2518, 2561}`，H30b 配对声明、候选及直接旁证均不重计。物理文件账、`Confirmed`／`NotImplemented` 净增 0。

[H30 组](checklist-002.md#h30-task)仍 `PendingExpansion`，组三子门未勾，正式分母 `Unknown / MethodInventoryIncomplete`。候选目标状态快照、脏区判据和旧链断链时序等留 H30 `NeedsEvidence`；有效配置、生产绑定、托管等价和正式验收未证。B、M08、全局正式门不动，x86 Managed／x64 Managed／x86 Native／x64 Native 均 `NotRun`，`Stage3=GlobalLocked`。后继仅见[唯一串行登记](../../reviews/m01-av/index.md#m08-serial-after-h30-reusable-realization-sources)。

<a id="h30-color-source-lifetime-texture-allocation-local"></a>
### H30 第六片：普通色源构析与显存纹理分配（局部结转）

[组页三键证据及待证项](checklist-002.md#h30-color-source-lifetime-texture-allocation-review)先落盘并全文回读，再**一次结转**：H30 局部 known／原生静态 Reviewed 各 **16 → 19**；仅新增 H30a `{1739, 1778, 2591}`。已结转的 16 键、H30b 配对声明、候选与直接旁证不重计；物理文件账、`Confirmed`／`NotImplemented` 净增 0。

[H30 组](checklist-002.md#h30-task)仍 `PendingExpansion`，组三子门未勾，正式分母 `Unknown / MethodInventoryIncomplete`；首分配／重分配时序、失败引用与释放顺序、有效配置、生产绑定、托管等价及正式验收留 `NeedsEvidence`。B、M08、全局正式门不动，x86 Managed／x64 Managed／x86 Native／x64 Native 四格 `NotRun`，`Stage3=GlobalLocked`。后继仅见[唯一串行登记](../../reviews/m01-av/index.md#m08-serial-after-h30-color-source-lifetime-texture-allocation)。

<a id="h30-texture-fill-transformed-source-local"></a>
### H30 第七片：普通纹理填充与变换源（局部结转）

[组页两键证据与合同归簇](checklist-002.md#h30-texture-fill-transformed-source-review)先落盘并回读，再**一次结转**：H30 局部 known／原生静态 Reviewed 各 **19 → 21**；仅新增 H30a `{2694, 2860}`，旧 19 键、H30b 声明及支持／候选边不重计。物理文件账、`Confirmed`／`NotImplemented` 净增 0。

[H30 组](checklist-002.md#h30-task)仍 `PendingExpansion`，组三子门未勾，正式分母 `Unknown / MethodInventoryIncomplete`。源适配、填充提交及失败清理的生产等价、有效配置和正式验收仍 `NeedsEvidence`。B、M08、全局正式门不动，x86 Managed／x64 Managed／x86 Native／x64 Native 四格 `NotRun`，`Stage3=GlobalLocked`。后继仅见[唯一串行登记](../../reviews/m01-av/index.md#m08-serial-after-h30-texture-fill-transformed-source)。

<a id="h30-dirty-prefilter-preparation-local"></a>
### H30 第八片：脏区、预滤与上传准备（局部结转）

[组六键证据与勾选](checklist-002.md#h30-dirty-prefilter-preparation-review)逐键落盘、回读、勾选并复读后，**一次结转**：H30 局部 known／原生静态 Reviewed 各 **21 → 27**。仅新增 H30a `{3121, 3155, 3363, 2635, 2082, 2110}`。旧 21 键、H30b 配对声明、条件参数、支持与候选边不重计；物理文件账、`Confirmed`／`NotImplemented` 净增 0。

[H30 组](checklist-002.md#h30-task)仍 `PendingExpansion`，组三子门未勾，正式分母 `Unknown / MethodInventoryIncomplete`。有效配置、生产绑定、锁与表面交接、失败状态、正式托管等价与验收留 `NeedsEvidence`。B、M08、全局正式门不动，x86 Managed／x64 Managed／x86 Native／x64 Native 四格 `NotRun`，`Stage3=GlobalLocked`。后继仅见[唯一串行登记](../../reviews/m01-av/index.md#m08-serial-after-h30-dirty-prefilter-preparation)。

<a id="h30-reuse-upload-realize-local"></a>
### H30 第九片：复用复制、剩余区域上传与实现调度（局部结转）

[组页三键证据与勾选](checklist-002.md#h30-reuse-upload-realize-review)已落盘并回读，**一次结转**：H30 局部 known／原生静态 Reviewed 各 **27 → 30**，仅新增 H30a `{3450, 3664, 4049}`。旧 27 键、H30b 配对声明、调用边及候选不重计；物理文件账、`Confirmed`／`NotImplemented` 净增 0。

[H30 组](checklist-002.md#h30-task)仍 `PendingExpansion`，三个子门未勾，正式分母仍 `Unknown / MethodInventoryIncomplete`。生产绑定、有效配置、失败与部分更新时序、正式托管等价及验收留 `NeedsEvidence`。B、M08、全局正式门不动；x86 Managed／x64 Managed／x86 Native／x64 Native 四格 `NotRun`，`Stage3=GlobalLocked`。cpp3944／4514 的后续结转见[第十片](#h30-system-memory-surface-borders-local)。

<a id="h30-system-memory-surface-borders-local"></a>
### H30 第十片：系统内存更新表面与边缘职责（局部结转）

[组页两键证据与勾选](checklist-002.md#h30-system-memory-surface-borders-review)先落盘并回读，**一次结转**：H30 局部 known／原生静态 Reviewed 各 **30 → 32**，仅新增 H30a `{3944, 4514}`。旧 30 键、H30b 配对声明、诊断／复制支持、调用边及候选均不重计；物理文件账、`Confirmed`／`NotImplemented` 净增 0。

H30 仍 `PendingExpansion`，组及三个子门未勾，正式分母 `Unknown / MethodInventoryIncomplete`。生产绑定、有效配置、表面／锁寿命、边缘行为、托管等价与正式验收仍 `NeedsEvidence`。B、M08、全局正式门不动，x86 Managed／x64 Managed／x86 Native／x64 Native 四格 `NotRun`，`Stage3=GlobalLocked`。不另派入口，差集仅待核对。

<a id="h30-cache-context-derive-local"></a>
### H30 第十一片：缓存上下文与色源派生（局部结转）

[五键证据与勾选](checklist-002.md#h30-cache-context-derive-review)已落盘并回读。H30 局部 known／原生静态 Reviewed 各 **32 → 37**，仅新增 H30a `{65, 81, 153, 177, 426}`；声明、条件诊断、缓存及已审消费边不重计。物理文件账、`Confirmed`／`NotImplemented` 净增 0。

组及三个子门未勾，H30 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；生产绑定、有效配置、引用寿命、托管等价与验收仍 `NeedsEvidence`。B、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[串行记录](../../reviews/m01-av/index.md#m08-serial-after-h30-cache-context-derive)。

<a id="h30-realization-bounds-status-local"></a>
### H30 第十二片：所需区域与状态查询（局部结转）

[四键证据与勾选](checklist-002.md#h30-realization-bounds-status-review)已落盘并回读。H30 局部 known／原生静态 Reviewed 各 **37 → 41**，仅新增 H30a `{1800, 2199, 4019, 4033}`；声明、既审消费边、物理文件账及 `Confirmed`／`NotImplemented` 不增。正式分母、组状态、待证与正式门不变。

<a id="h30-reusable-list-producer-local"></a>
### H30 第十三片：复用候选链生产（局部结转）

[单键证据](checklist-002.md#h30-reusable-list-producer-review)已落盘并全文回读；H30 局部 known／原生静态 Reviewed 各 **41 → 42**，仅 H30a `{4250}`。配对声明、H29 调用与既审消费边不重计；物理文件账、`Confirmed`／`NotImplemented` 净增 0。

组及三个子门未勾，H30 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；生产绑定、引用合同、有效配置、托管等价及验收仍 `NeedsEvidence`。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一串行记录](../../reviews/m01-av/index.md#m08-serial-after-h30-reusable-list-producer)。

<a id="h30-ordinary-tail-local"></a>
### H30 第十四片：普通图形路径六个尾键（局部结转）

[组页六键证据](checklist-002.md#h30-ordinary-tail-review)已落盘并逐条回读。一次结转：H30 局部 known／原生静态 Reviewed 各 **42 → 48**，仅新增 H30a `{4143, 4172, 4458}`、H30b `{66, 381, 386}`。cpp4458 是普通非成员定义，计一次；配对声明、既审定义和调用边、候选均不重计。物理文件账及 `Confirmed`／`NotImplemented` 净增 0。

已定位的普通尾键差集为 ∅，不等同完整正式分母。诊断变体、宏与有效配置、生产路径、托管等价及正式验收仍 `NeedsEvidence`。H30 仍 `PendingExpansion`，组及三个子门未勾，正式分母 `Unknown / MethodInventoryIncomplete`；B、M08、全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一串行续接](../../reviews/m01-av/index.md#m08-serial-after-h30-ordinary-tail)仅登记下一组。

<a id="h31-ordinary-box-local"></a>
### H31 普通盒形色源（局部结转）

[现有组页的整类证据](checklist-002.md#h31-ordinary-box-review)先落盘并逐条回读，随后一次结转：H31 局部 known／原生静态 Reviewed 各 **0 → 11**，仅计 H31a `{26,49,62,100,117,147,194,228}`（8）及 H31b `{53,69,92}`（3）。两物理文件的普通显式余键为 ∅；配对声明、宏与诊断支持、调用、H71／H76 既有定义及候选不重计。物理文件账、`Confirmed`／`NotImplemented` 净增 0；H30 仍为 48，H32 不入本批。

H31 保留 `PendingExpansion`，正式分母仍 `Unknown / MethodInventoryIncomplete`；有效配置、生产绑定、托管等价及验收仍 `NeedsEvidence`。组及三个子门、B、M08、全局正式门不动；x86 Managed／x64 Managed／x86 Native／x64 Native 仍 `NotRun`，`Stage3=GlobalLocked`。不同合同的 H32 只在[唯一续接](../../reviews/m01-av/index.md#m08-serial-after-h31-ordinary-box)登记，各 owner 保留。

<a id="h32-ordinary-brush-base-local"></a>
### H32 普通画刷基类（局部结转）

[整类证据](checklist-002.md#h32-ordinary-brush-base-review)先落盘并回读，随后一次结转：H32 局部 known／原生静态 Reviewed 各 **0 → 1**，唯一键 H32 `{38}`，已定位普通显式余键 `∅`。支持、隐式成员、派生定义、消费者及托管候选不重计；物理文件账、`Confirmed`／`NotImplemented` 净增 0，H30／H31 仍为 48／11。

H32 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；生产绑定、有效配置、实际设备寿命、托管等价及验收仍 `NeedsEvidence`。组及三个子门、B、M08 和全局正式门不动；x86 Managed／x64 Managed／x86 Native／x64 Native 均 `NotRun`，`Stage3=GlobalLocked`。下一包只在[唯一串行续接](../../reviews/m01-av/index.md#m08-serial-after-h32-ordinary-brush-base)登记。

<a id="h36-ordinary-component-local"></a>
### H36 普通预计算顶点分量色源（局部结转）

[组页整类证据](checklist-002.md#h36-ordinary-component-review)先落盘并逐条回读，随后一次结转：H36 局部 known／原生静态 Reviewed 各 **0 → 11**，仅计 H36a `{35,69}`（2）及 H36b `{52,67,82,98,120,136,144,148,160}`（9）。两文件普通显式余键 `∅`；配对声明、宏与诊断支持、隐式成员、基类和消费边、托管候选不重计。物理文件账、`Confirmed`／`NotImplemented` 净增 0；H37 不入本批。

H36 在轻量分区为「部分」，仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；宏与有效配置、生产绑定、托管等价及正式验收仍 `NeedsEvidence`。组及三个子门、B、M08 和全局正式门不动；x86 Managed／x64 Managed／x86 Native／x64 Native 四格 `NotRun`，`Stage3=GlobalLocked`。下一包仅在[唯一串行续接](../../reviews/m01-av/index.md#m08-serial-after-h36-ordinary-component)登记。

<a id="h37-color-source-contract-local"></a>
### H37 普通基础色源合同（局部结转）

[整类证据](checklist-002.md#h37-color-source-contract-review)先落盘并回读，再一次结转：H37 局部 known／原生静态 Reviewed 各 **0 → 2**，仅计 `{100,115}`，自有普通显式余键 `∅`。纯虚声明、继承、隐式成员、支持、派生／消费边及托管候选不重计；物理文件账、`Confirmed`／`NotImplemented` 净增 0。H38 未并入、未计数。

H37 排程归「部分」，仍 `PendingExpansion`；正式分母 `Unknown / MethodInventoryIncomplete`。有效配置、C4 生产绑定、所有权与托管行为等价、正式验收仍 `NeedsEvidence`。组及三个子门、B、M08、全局正式门不动；x86 Managed／x64 Managed／x86 Native／x64 Native 均 `NotRun`，`Stage3=GlobalLocked`。下一包见[唯一串行续接](../../reviews/m01-av/index.md#m08-serial-after-h37-color-source-contract)。

<a id="h38-constant-color-source-local"></a>
### H38 普通常量色源基类：颜色、纹理与提交（局部结转）

[逐签名证据](methods-h38-constant-color-source.md#h38-constant-color-source-review)落盘并回读后**一次结转**：H38 局部 known／原生静态 Reviewed 各 **0 → 11**，H38a `{46,65,80,97,119,181,210,241}`、H38b `{71,80,103}`。仅 `CHwConstantColorSource` 自有普通显式定义，本类无余键；派生类、声明、支持、调用边及候选均不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

[H38／B／C4](checklist-002.md#h38-task)排程为「部分」，仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`。有效配置、C4 生产绑定、两套顶点映射路径、UV→非 UV 的引用与状态转换、哨兵和四浮点提交合同及验收仍 `NeedsEvidence`。组及三个子门、B、M08 和全局正式门不动；x86 Managed／x64 Managed／x86 Native／x64 Native 四格 `NotRun`，`Stage3=GlobalLocked`。下一类仅在[唯一续接](../../reviews/m01-av/index.md#m08-serial-after-h38-constant-color-source)登记。

<a id="h38-milcolorf-color-source-local"></a>
### H38 普通 MilColorF 常量色源（累计局部结转）

[四键原证据](methods-h38-constant-color-source.md#h38-milcolorf-color-source-review)已落盘并逐条回读，主账**一次结转**：H38 局部 known／原生静态 Reviewed 各 **11 → 15**，仅新增 H38a `{287,321,339}`、H38b `{145}`；本类普通显式余键 `∅`。两种 Alpha 派生类未并入本次；分配／计量支持、引用及颜色写入直接边、候选不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

[H38／B／C4](checklist-002.md#h38-task)仍为「部分」、`PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`。有效配置、C4 生产绑定、首引用／延迟写色的候选合同与正式验收仍 `NeedsEvidence`。组及三个子门、B、M08、全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。见[串行续接](../../reviews/m01-av/index.md#m08-serial-after-h38-milcolorf-color-source)。

<a id="h38-constant-alpha-color-source-local"></a>
### H38 普通 ConstantAlpha：白色 Alpha 与 shader 提交（累计局部结转）

[七键证据](methods-h38-constant-color-source.md#h38-constant-alpha-color-source-review)落盘并逐条回读后**一次结转**：H38 局部 known／原生静态 Reviewed 各 **15 → 22**，仅新增 H38a `{366,385,399,420}`、H38b `{185,190,199}`；本类普通显式余键 `∅`。基类、MilColorF、Scalable 派生类、配对声明及直接支持边不重计；物理账、`Confirmed`／`NotImplemented` 净增 0。

[H38／B／C4](checklist-002.md#h38-task)仍为「部分」、`PendingExpansion`；正式分母 `Unknown / MethodInventoryIncomplete`。有效配置、C4 生产绑定、复用顺序、四浮点上传 ABI、候选等价及验收仍 `NeedsEvidence`。组及三个子门、B、M08、全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。下一包只在[唯一接续](../../reviews/m01-av/index.md#m08-serial-after-h38-constant-alpha-color-source)登记。

<a id="h38-constant-alpha-scalable-color-source-local"></a>
### H38 普通可缩放 Alpha 常量色源（累计局部结转）

[已回读的七键及四类差集](methods-h38-constant-color-source.md#h38-constant-alpha-scalable-color-source-review)一次结转：H38 局部 known／原生静态 Reviewed 各 **22 → 29**，仅新增 H38a `{463,497,524,540,566,583}`、H38b `{271}`。累计 H38a 21、H38b 8；四类 `11+4+7+7=29`，已定位普通显式余键 `∅`。配对声明、隐式成员、分配／计量支持及直接边不重计；物理账、`Confirmed`／`NotImplemented` 净增 0。

[H38／B／C4](checklist-002.md#h38-task)仅在上述静态口径显式齐，仍 `PendingExpansion`。正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、C4 生产绑定、scratch／引用时序、上传 ABI、候选等价及正式验收仍 `NeedsEvidence`。组、三个子门及上层正式门不勾；四格 `NotRun`，`Stage3=GlobalLocked`。[唯一入口](../../reviews/m01-av/index.md#m08-serial-after-h38-constant-alpha-color-source)。

<a id="h76-vidmem-texture-manager-local"></a>
### H76 普通显存纹理管理：生命周期与接口（局部结转）

[逐签名简表](methods-h76-vidmem-texture-manager.md#h76-vidmem-texture-manager-review)先落盘并全文回读，再**一次结转**：H76 局部 known／原生静态 Reviewed 各 **0 → 13**（H76a **0 → 11**、H76b **0 → 2**），只计 `CHwVidMemTextureManager` 的普通显式定义，两个文件对至末尾无普通显式余键。声明、隐式成员、调试分支、支持和消费边均不重计；物理文件账、`Confirmed`／`NotImplemented` 净增 0。

[H76 组](checklist-004.md#h76-task)保留 `PendingExpansion`；正式分母 `Unknown / MethodInventoryIncomplete`，生产绑定、托管行为映射、外部淘汰合同及验收仍 `NeedsEvidence`。组及三个子门、D、M08、全局正式门不动；x86 Managed／x64 Managed／x86 Native／x64 Native 四格 `NotRun`，`Stage3=GlobalLocked`。下一仅在[唯一续接](../../reviews/m01-av/index.md#m08-serial-after-h76)登记。

<a id="h77-interop-bitmap-lifetime-local"></a>
### H77 普通互操作位图：创建、分离与释放（局部结转）

[逐键证据](methods-h77-interop-bitmap-lifetime.md#h77-interop-bitmap-lifetime-review)先落盘并全文回读，再**一次结转**：H77 局部 known／原生静态 Reviewed 各 **0 → 8**，H77a `{29, 90, 251, 400, 435, 459, 491, 512}`，H77b `∅`（仅声明与支持）。候选、快照直接边、H74 既审项及其 `Present` 消费边不重计；物理账、`Confirmed`／`NotImplemented` 净增 0。

H77／D／C4 仍 `PendingExpansion`；正式分母 `Unknown / MethodInventoryIncomplete`。有效配置／导出、部分初始化回滚、回调 ABI 与分离后寿命、设备恢复的消费者可见状态及验收仍 `NeedsEvidence`。组及三个子门、D、M08 与全局正式门不动；x86 Managed／x64 Managed／x86 Native／x64 Native 均 `NotRun`，`Stage3=GlobalLocked`。续接只见[唯一入口](../../reviews/m01-av/index.md#m08-serial-after-h77-lifetime)。

<a id="h77-present-local"></a>
### H77 普通 Present：资源交接与 HRESULT（累计局部结转）

[逐键证据](methods-h77-present.md#h77-present-review)落盘并全文回读后**一次结转**：H77 局部 known／原生静态 Reviewed 各 **8 → 9**，仅新增 H77a `634`；累计 H77a `{29, 90, 251, 400, 435, 459, 491, 512, 634}`、H77b `∅`。配对声明、候选、前缓冲调用边及 H01／H74 既审键不重计；物理账、`Confirmed`／`NotImplemented` 净增 0。

H77／D／C4 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效诊断配置、设备路径与消费者状态及验收仍 `NeedsEvidence`。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。后继只在[唯一续接](../../reviews/m01-av/index.md#m08-serial-after-h77-present)登记。

<a id="h77-front-buffer-local"></a>
### H77 普通前缓冲：同次创建、更新与失败寿命（累计局部结转）

[逐签名证据](methods-h77-front-buffer.md#h77-front-buffer-review)落盘并全文回读后**一次结转**：H77 局部 known／原生静态 Reviewed 各 **9 → 12**，本批仅新增 H77a `{715, 833, 882}`；累计 H77a `{29, 90, 251, 400, 435, 459, 491, 512, 634, 715, 833, 882}`、H77b `∅`。`Present`、既审通知、配对声明、候选及直接支持边不重计；物理账、`Confirmed`／`NotImplemented` 净增 0。

[H77／D／C4](checklist-004.md#h77-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；有效配置、生产绑定、实际设备／显示路径、消费者状态、托管映射及验收仍 `NeedsEvidence`。组及三个子门、D、M08 与全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。后继只在[唯一续接](../../reviews/m01-av/index.md#m08-serial-after-h77-front-buffer)登记。

<a id="h77-dependent-color-source-local"></a>
### H77 普通跨设备依赖色源交接（累计局部结转）

[逐签名证据](methods-h77-dependent-color-source.md#h77-dependent-color-source-review)落盘并全文回读后**一次结转**：H77 局部 known／原生静态 Reviewed 各 **12 → 13**，仅新增 H77a `928`；累计 H77a `{29, 90, 251, 400, 435, 459, 491, 512, 634, 715, 833, 882, 928}`、H77b `∅`。配对声明、既审方法、同合同引用及候选不重计；[有界余索引](methods-h77-dependent-color-source.md#h77-bounded-remainder)未审、未计。物理账、`Confirmed`／`NotImplemented` 净增 0。

[H77／D／C4](checklist-004.md#h77-task)仍 `PendingExpansion`，正式分母仍 `Unknown / MethodInventoryIncomplete`；有效配置、生产绑定、实际设备路径与消费者状态、引用寿命、托管映射及验收仍 `NeedsEvidence`。组及三个子门、D、M08、全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。后继仅在[唯一续接](../../reviews/m01-av/index.md#m08-serial-after-h77-dependent-color-source)登记。

<a id="h77-software-snapshot-local"></a>
### H77 普通软件快照与状态读取（累计局部结转）

[逐键证据](methods-h77-software-snapshot.md#h77-software-snapshot-review)先落盘并全文回读，再与[前批累计键](#h77-dependent-color-source-local)按文件与定义行去重，**一次结转**：H77 局部 known／原生静态 Reviewed 各 **13 → 19**；净增 H77a `{162, 1032, 1069, 1146}`、H77b `{54, 55}`。累计 H77a `{29, 90, 162, 251, 400, 435, 459, 491, 512, 634, 715, 833, 882, 928, 1032, 1069, 1146}`、H77b `{54, 55}`。配对声明、直接消费者、既审方法及候选不重计；物理文件账、`Confirmed`／`NotImplemented` 净增 0。

[H77／D／C4](checklist-004.md#h77-task)仍 `PendingExpansion`，正式分母仍 `Unknown / MethodInventoryIncomplete`。截至快照批余 H77a `{113, 205, 576}`，当批未计；见[后续结转](#h77-dirty-update-local)。有效配置／导出、生产绑定、托管映射、引用寿命、像素新鲜度与验收仍 `NeedsEvidence`；组及三个子门、D、M08、全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。后继仅在[唯一续接](../../reviews/m01-av/index.md#m08-serial-after-h77-software-snapshot)登记。

<a id="h77-dirty-update-local"></a>
### H77 普通用户脏区入口与更新模式选择（累计局部结转）

[三键证据](methods-h77-software-snapshot.md#h77-snapshot-bounded-remainder)落盘并回读后，与[前批累计键](#h77-software-snapshot-local)按文件与定义行去重，**一次结转**：H77 局部 known／原生静态 Reviewed 各 **19 → 22**；仅新增 H77a `{113, 205, 576}`。累计 H77a `{29, 90, 113, 162, 205, 251, 400, 435, 459, 491, 512, 576, 634, 715, 833, 882, 928, 1032, 1069, 1146}`、H77b `{54, 55}`；两文件已定位普通显式余键均为 `∅`。物理账、`Confirmed`／`NotImplemented` 净增 0。

[H77／D／C4](checklist-004.md#h77-task)仍 `PendingExpansion`，正式分母仍 `Unknown / MethodInventoryIncomplete`；有效配置／导出、生产绑定、托管映射及验收仍 `NeedsEvidence`。组及三个子门、D、M08、全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。后继仅在[唯一续接](../../reviews/m01-av/index.md#m08-serial-after-h77-dirty-update)登记。

<a id="h68-3d-lifecycle-local"></a>
### H68 普通 3D 主生命周期（局部结转）

[现有组账逐签证据](checklist-003.md#h68-3d-lifecycle-review)落盘并定点回读后一次结转：[H68／R／C7](checklist-003.md#h68-task) 局部 known／原生静态 Reviewed 各 **0 → 10**，仅 H68a `{210, 296, 361, 448, 661, 2887, 2986, 3091, 3111, 3196}`；H68b 本批 **0**（声明配对不计）。共享状态入口、裁剪及 2D 调用边、条件支持、外组及候选不计；物理账与 `Confirmed`／`NotImplemented` 净增 0。

H68 当前部分有证，仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`。其他本组职责、有效配置、资源寿命、生产路由、行为映射与验收待证；组及三个子门、R、M08、全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[当时续接的普通 2D 职责](../../reviews/m01-av/index.md#m08-serial-after-h68-3d-lifecycle)已交付，累计见下。

<a id="h68-2d-state-local"></a>
### H68 普通 2D 裁剪、状态准备与直接派发（累计局部结转）

[五键逐定义共享证据](checklist-003.md#h68-2d-state-review)落盘并定点回读后，同[前批 3D 十键](#h68-3d-lifecycle-local)按物理文件与定义名行去重并**一次结转**：H68 局部 known／原生静态 Reviewed 各 **10 → 15**。本批仅新增 H68a `{117, 516, 3052, 3135, 3263}`；累计 H68a `{117, 210, 296, 361, 448, 516, 661, 2887, 2986, 3052, 3091, 3111, 3135, 3196, 3263}`，H68b 本批不增键。调用边、部分核读的定义、声明及条件支持不计；物理账与 `Confirmed`／`NotImplemented` 净增 0。

[H68／R／C7](checklist-003.md#h68-task) 仍为部分有证，`PendingExpansion`，正式分母仍 `Unknown / MethodInventoryIncomplete`，组内普通显式余键未盘尽。有效配置、资源寿命、生产路由、正式行为映射与验收仍 `NeedsEvidence`。组及三个子门、R、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[当时续接的路径职责](../../reviews/m01-av/index.md#m08-serial-after-h68-2d-state)已交付，累计见下。

<a id="h68-2d-path-local"></a>
### H68 普通 2D 路径填充与描边派发（累计局部结转）

[八键逐定义证据](checklist-003.md#h68-2d-path-review)落盘并回读后，按物理文件与定义名行去重并**一次结转**：H68 局部 known／原生静态 Reviewed 各 **15 → 23**；本包 H68a 新增 `{825, 904, 942, 1025, 1140, 1298, 1444, 1473}`，H68b 新增 **0**。[前两包 15 键](#h68-2d-state-local)只回链，不重计；物理账与 `Confirmed`／`NotImplemented` 净增 0。

[H68／R／C7](checklist-003.md#h68-task) 仍为部分有证，`PendingExpansion`；普通显式余键未盘尽，正式分母 `Unknown / MethodInventoryIncomplete`。有效配置、资源寿命、生产路由、正式行为映射与验收仍 `NeedsEvidence`；组及三个子门、R、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[当时续接的字形与视频位图职责](../../reviews/m01-av/index.md#m08-serial-after-h68-2d-path)已交付，累计见下。

<a id="h68-2d-glyph-local"></a>
### H68 普通 2D 字形与视频位图派发（累计局部结转）

[四键逐定义组账](checklist-003.md#h68-2d-glyph-review)写后全文回读，按物理文件与定义名行去重并**一次结转**：H68 局部 known／原生静态 Reviewed 各 **23 → 27**；仅新增 H68a `{1860, 1941, 2380, 2801}`，H68b 新增 **0**。[既结转 23 键](#h68-2d-path-local)只回链，不重计；物理账与 `Confirmed`／`NotImplemented` 净增 0。

[H68／R／C7](checklist-003.md#h68-task) 仍为部分有证、`PendingExpansion`；普通显式余键未盘尽，正式分母 `Unknown / MethodInventoryIncomplete`。有效配置、资源寿命、生产路由、正式行为映射及验收仍 `NeedsEvidence`。组与三个子门、R、M08 和全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。[当时续接的效果合成与图形提交](../../reviews/m01-av/index.md#m08-serial-after-h68-2d-glyph)已交付，累计见下。

<a id="h68-2d-effect-local"></a>
### H68 普通 2D 效果合成与图形提交（累计局部结转）

[两键逐定义组账](checklist-003.md#h68-2d-effect-review)落盘并全文回读后，按物理文件与定义名行去重并**一次结转**：H68 局部 known／原生静态 Reviewed 各 **27 → 29**；仅新增 H68a `{1666, 1765}`，H68b 新增 **0**。[既结转 27 键](#h68-2d-glyph-local)只回链，不重计；物理账与 `Confirmed`／`NotImplemented` 净增 0。

[H68／R／C7](checklist-003.md#h68-task) 仍为部分有证、`PendingExpansion`，普通显式余键未盘尽，正式分母仍 `Unknown / MethodInventoryIncomplete`。有效配置、资源寿命、生产路由、正式行为映射及验收仍 `NeedsEvidence`；组与三个子门、R、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[当时续接的普通 2D 层保存与合成](../../reviews/m01-av/index.md#m08-serial-after-h68-2d-effect)已交付，累计见下。

<a id="h68-2d-layer-local"></a>
### H68 普通 2D 层的保存与合成（累计局部结转）

[四键逐定义组账](checklist-003.md#h68-2d-layer-review)写后回读，按物理文件与定义名行去重并**一次结转**：H68 局部 known／原生静态 Reviewed 各 **29 → 33**；仅新增 H68a `{2264, 2403}`、H68b `{26, 31}`，累计 H68a **31**、H68b **2**。[前批 29 键](#h68-2d-effect-local)、配对声明及外组调用边不重计；物理账与 `Confirmed`／`NotImplemented` 净增 0。

[H68／R／C7](checklist-003.md#h68-task) 仍为部分有证、`PendingExpansion`；普通显式余键未盘尽，正式分母 `Unknown / MethodInventoryIncomplete`。有效配置、设备与资源寿命、生产路由、正式行为映射及验收仍 `NeedsEvidence`；组与三个子门、R、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[当时续接的中间位图创建与目标纹理出口](../../reviews/m01-av/index.md#m08-serial-after-h68-2d-layer)已交付，累计见下。

<a id="h68-bitmap-output-local"></a>
### H68 普通中间位图创建与目标纹理出口（累计局部结转）

[三键逐定义组账](checklist-003.md#h68-bitmap-output-review)写后全文回读；按物理文件与定义名行去重并**一次结转**：H68 局部 known／原生静态 Reviewed 各 **33 → 36**，只新增 H68a `{2114, 3371, 3405}`，累计 H68a **34**、H68b **2**。[前批 33 键](#h68-2d-layer-local)、配对声明及外组交接不重计；物理账与 `Confirmed`／`NotImplemented` 净增 0。

[H68／R／C7](checklist-003.md#h68-task) 仍为部分有证、`PendingExpansion`；普通显式余键未盘尽，正式分母 `Unknown / MethodInventoryIncomplete`。有效配置、设备与资源寿命、生产路由、正式行为映射和验收仍 `NeedsEvidence`；组与三个子门、R、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[当时续接的普通差集](../../reviews/m01-av/index.md#m08-serial-after-h68-bitmap-output)已交付，累计见下。

<a id="h68-ordinary-remainder-local"></a>
### H68 基类生命周期与查询（普通差集结转）

[九键逐定义组账](checklist-003.md#h68-ordinary-remainder-review)落盘并回读后，按物理文件与定义名行去重并**一次结转**：[H68／R／C7](checklist-003.md#h68-task) 局部 known／原生静态 Reviewed 各 **36 → 45**。新增 H68a `{39, 86, 2766, 3329, 3349}`、H68b `{200, 206, 211, 243}`，累计 H68a **39**、H68b **6**。[前批 36 键](#h68-bitmap-output-local)、配对声明、条件诊断及外组边不重计；物理账与 `Confirmed`／`NotImplemented` 净增 0。

已核普通差集为空，H68 仍部分有证、`PendingExpansion`；条件诊断和仅声明留原组，正式分母仍 `Unknown / MethodInventoryIncomplete`。有效配置、资源寿命、生产路由、正式行为映射与验收仍 `NeedsEvidence`；组与三个子门、R、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一串行续接](../../reviews/m01-av/index.md#m08-serial-after-h68-ordinary-remainder)仅登记，未启动。

<a id="h61-shader-effect-local"></a>
### H61 普通设备像素着色器效果包装（整类局部结转）

[逐定义及共享去重表](methods-h61-shader-effect.md#h61-shader-effect-review)落盘并全文回读后**一次结转**：[H61／S／C6](checklist-003.md#h61-task) 局部 known／原生静态 Reviewed 各 **0 → 7**，H61a `{28, 61, 91, 119}`、H61b `{36, 38, 120}`。已定位普通显式余键为空；现势为部分有证，以本节纠偏下方旧排程快照，不重算旧表。外组边、声明、宏和条件计量不重计；物理账、`Confirmed`／`NotImplemented` 净增 0。

H61 保持 `PendingExpansion`，正式方法分母 `Unknown / MethodInventoryIncomplete`；条件配置、生产绑定、资源失效时序、正式行为映射和验收留 `NeedsEvidence`。组及三个子门、S、M08 与全局门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一串行续接](../../reviews/m01-av/index.md#m08-serial-after-h61-shader-effect)仅登记。

<a id="h70-3d-software-fallback-local"></a>
### H70 普通 3D 软件回退（整类局部结转）

[逐签名与直接边证据](methods-h70-3d-software-fallback.md#h70-3d-software-fallback-review)落盘并全文回读后一次结转：[H70／R／C7](checklist-003.md#h70-task) 局部 known／原生静态 Reviewed 各 **0 → 12**，H70a `{33, 64, 80, 156, 309, 359, 410, 427, 490, 511, 662, 681}`，H70b 无普通显式键，已定位普通显式余键为空。三项 COM 宏转发、配对声明、条件诊断、外组及候选调用边不计；物理账及 `Confirmed`／`NotImplemented` 净增 0。

H70 保持 `PendingExpansion`；宏／ABI、软件设备及具体回调接线、资源与锁寿命、混合输出和错误合同留原组 `NeedsEvidence`。正式分母 `Unknown / MethodInventoryIncomplete`；组及三个子门、R、M08、全局门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[下一职责](../../reviews/m01-av/index.md#m08-serial-after-h70-3d-software-fallback)仅登记。

<a id="h82-software-fallback-local"></a>
### H82 普通图元软件回退（整类局部结转）

[整类逐签名与直接边证据](methods-h82-software-fallback.md#h82-software-fallback-review)落盘并全文回读后一次结转：[H82／R／C7](checklist-004.md#h82-task) 局部 known／原生静态 Reviewed 各 **0 → 17**。H82a `{25, 46, 132, 190, 239, 334, 448, 558, 588, 607, 658, 670, 715, 745, 762, 798}`（**16**），H82b `{46}`（**1**）；已定位普通显式余键为 `∅`。H77 的 **22** 键、直接调用／寿命边、配对声明、宏及隐式成员不重计；物理账、`Confirmed`／`NotImplemented` 净增 0。

H82 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`。有效配置及宏、位图生产消费边、ClearType 部分初始化后的再入、生产接口绑定、C7 映射与验收保留 `NeedsEvidence`；组及三个子门、R、M08、全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下一包只在[唯一续接](../../reviews/m01-av/index.md#m08-serial-after-h82-software-fallback)登记。

<a id="vector2-value-transfer-local"></a>
### X07／X33 二维向量构造与赋值至类末（局部结转）

[类末逐签名证据](methods-x19-x07-x33.md#vector2-value-transfer-review)落盘回读后一次结转：known／静态 Reviewed 各净增 **4**，[X07](checklist-005.md#x07-vector2-index-array) **5 → 7**、[X33](checklist-006.md#x33-vector2-index-array) **4 → 6**，各新增一个转发构造和一个复制赋值。两份显式类体无剩余本地定义；首片索引及快照、X19、X25、X02／SDK、隐式成员和实例化均不重计。X33 const 整数是表达式待证而非漏审方法。物理账、`Confirmed`／`NotImplemented` 净增 0；有效后端、SDK／ABI、生产消费者和候选映射仍待证，原组保留 `PendingExpansion`，正式分母仍 `Unknown / MethodInventoryIncomplete`。组子门、X 子域、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="vector4-value-class-end-local"></a>
### X09／X35 四维向量普通值合同至类末（局部结转）

[逐键证据及共性／例外表](methods-vector4-value-class-end.md#vector4-value-class-end-review)落盘并全文回读后一次结转：known／静态 Reviewed 各净增 **11**，[X09](checklist-005.md#x09-vector34-index-array) **5 → 7**（转发构造及复制赋值），[X35](checklist-006.md#x35-vector34-index-array) **5 → 14**（6 构造、1 赋值、1 比较、1 表示转换）。联合首片已对至两份显式类体末；索引、数组快照、X21、X27、X02／SDK、X14 比较器、工厂及隐式成员均不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。实际后端、SDK／ABI、消费者重载及候选映射待证留原组；两组仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`。组子门、X 子域、M08 及全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="x14-comparer-local"></a>
### X14 公共浮点比较（局部结转）

[两个定义及普通浮点边界](methods-x14-comparer.md#x14-comparer-review)落盘、回读后一次结转：X14 本地定义分子 **0 → 2**，known／静态 Reviewed 各净增 **2**；物理账、`Confirmed`／`NotImplemented` 净增 0。模板实例、消费者及其他支持不重计。X14 仍 `PendingExpansion`，完整分母仍 `Unknown / MethodInventoryIncomplete`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="h04-primitive-vertex-buffer-local"></a>
### H04 普通图元顶点缓冲（整组有限静态结转）

[逐签名证据](methods-h04-primitive-vertex-buffer.md#h04-primitive-vertex-buffer-review)落盘并全文回读后一次结转：H04 局部 known／原生静态 Reviewed 各 **0 → 15**，H04a `{38,57,72,102}` 共 **4**，H04b `{53,55,56,58,79,111,115,140,144,167,171}` 共 **11**。两文件已定位的普通显式差集清零；配对声明、继承／隐式成员、支持宏、H02 提交、H19 类型及候选不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

H04 仍 `PendingExpansion`；正式分母 `Unknown / MethodInventoryIncomplete`。有效配置、实际绑定、x86/x64 布局与候选差异的验收待证留原组；H04、组子门、P、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一串行入口](../../reviews/m01-av/index.md#m08-h04-primitive-vertex-buffer-next)。

<a id="h19-vertex-layout-fvf-local"></a>
### H19 三种普通图元顶点布局与 FVF（有限静态结转）

[逐签名、布局与直接接缝证据](methods-h19-vertex-layout-fvf.md#h19-vertex-layout-fvf-review)落盘并全文回读后一次结转：H19 局部 known／原生静态 Reviewed 各 **0 → 32**。DUV2 `{125,126,128,129,131,141,153}` 共 7；DUV6 `{244–249,251–256,259}` 共 13；XYZNDSUV4 `{198–201,204–207,209–212}` 共 12。三类已定位的普通显式差集清零；DUV8 不在本批。布局、枚举、宏、隐式成员、消费接缝及候选不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

[H19 组框](checklist-001.md#h19-vertex-layout-fvf)仍 `PendingExpansion`，C5 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`。生产配置、实际 ABI／FVF、使用端初始化与验收待证留原组；组子门、P、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一串行入口](../../reviews/m01-av/index.md#m08-h19-vertex-layout-fvf-next)。

<a id="h26-geometry-stream-local"></a>
### H26 三维几何流缓冲容量与区段选择（有限静态结转）

[定位器逐键证据](methods-h26-geometry-stream-buffer.md#h26-geometry-stream-review)落盘并回读，一次结转 H26 局部 known／原生静态 Reviewed 各 **0 → 9**：H26a `{66,87,148}`、H26b `{48,69,76,81,86,93}`。已定位的定位器普通显式定义无余键；配对声明、隐式成员及 H02/B36 既有交接旁证不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

[H26 组框](checklist-001.md#h26-geometry-stream-buffer)仍 `PendingExpansion`，C5 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`。实际资源生命周期、锁／写入／提交、生产配置与绑定、映射及验收仍待证；组子门、P、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。当前局部分子见下节。

<a id="h26-buffer-resource-local"></a>
### H26 顶点／索引缓冲资源生命周期（有限静态结转）

[组账十二键](checklist-001.md#h26-buffer-resource-lifecycle)一次结转 H26 局部 known／原生静态 Reviewed 各 **9 → 21**：本包 H26a +10、H26b +2（顶点 6、索引 6）；累计 H26a 13、H26b 8。既有定位器、配对声明、H02/B36 与共享边不重计；条件计量与分配／错误宏等只标待证。物理账、`Confirmed`／`NotImplemented` 净增 0。

组仍 `PendingExpansion`、C5 `NeedsEvidence`、正式分母 `Unknown / MethodInventoryIncomplete`。实际失效与析构归还、借用有效期、失败出参、生产配置与映射待证；锁／解锁、写入和提交不在本包。组子门、P、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="h26-buffer-lock-unlock-local"></a>
### H26 顶点／索引缓冲锁／解锁（有限静态结转）

[组账六键](checklist-001.md#h26-buffer-lock-unlock)先落盘并回读，一次结转 H26 局部 known／原生静态 Reviewed 各 **21 → 27**：H26a +4 `{323,395,558,629}`，H26b +2 `{143,220}`；累计 H26a 17、H26b 10。既有定位器、资源生命周期、配对声明与共享边不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

组仍 `PendingExpansion`、C5 `NeedsEvidence`、正式分母 `Unknown / MethodInventoryIncomplete`。生产绑定、实际出参、原生锁归还与资源寿命、候选映射及验收仍待证；本包不计写入、提交、渲染器。组子门、P、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[后续索引复制交付](../../reviews/m01-av/index.md#m08-h26-index-copy-next)。

<a id="h26-index-copy-local"></a>
### H26 索引输入复制、写入及归还（有限静态结转）

[组账一键](checklist-001.md#h26-index-copy-review)先落盘并回读，本次一次结转 H26 局部 known／原生静态 Reviewed 各 **27 → 28**：H26a +1 `{657}`、H26b +0；累计 H26a 18、H26b 10。配对声明、调用边及已结转的锁／解锁、定位器、生命周期不重计；同职责未见另一普通显式定义。物理账、`Confirmed`／`NotImplemented` 净增 0。

组仍 `PendingExpansion`、C5 `NeedsEvidence`、正式分母 `Unknown / MethodInventoryIncomplete`。生产绑定、实际出参与归还及资源寿命、候选映射与验收仍待证；顶点写入与提交不计入本包。组子门、P、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一串行续接（仅登记）](../../reviews/m01-av/index.md#m08-h26-renderer-next)。

<a id="h26-renderer-local"></a>
### H26 三维几何流渲染器（有限静态结转）

[非索引首链](methods-h26-geometry-renderer.md#h26-renderer-nonindexed)先落盘并回读，[索引与生成器余量](methods-h26-geometry-renderer.md#h26-renderer-remainder)补齐并回读，合并一次结转 H26 局部 known／原生静态 Reviewed 各 **28 → 42**：H26a +12 `{713,740,779,893,991,1081,1170,1220,1384,1403,1423,1443}`、H26b +2 `{306,367}`；累计 H26a 30、H26b 12。已定位类自有普通显式余键为零；既有 28 键（含 H26a:657）、声明、隐式成员、traits、实例化和交接不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

组仍 `PendingExpansion`、C5 `NeedsEvidence`、正式分母 `Unknown / MethodInventoryIncomplete`。生产配置和绑定、归还与绘制行为、候选映射和验收待证；组子门、P、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一串行后继](../../reviews/m01-av/index.md#m08-h58-mesh-shader-next)。

<a id="h58-mesh-shader-local"></a>
### H58 三维网格着色与回退（有限静态结转）

[整类证据](methods-h58-mesh-shader.md#h58-mesh-shader-review)先落盘并回读；局部 known／原生静态 Reviewed 各 **0 → 6**，H58a +6 `{35,56,125,199,305,413}`、H58b +0；已定位类自有普通显式余键为零。声明、隐式成员、H26／H51 与派生交接不重计。物理账及 `Confirmed`／`NotImplemented` 净增 0。

[组](checklist-003.md#h58-task)仍 `PendingExpansion`、C6 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`。生产绑定、候选顶点缓冲映射、资源与回退行为及验收待证；组子门、S、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一续接（仅登记）](../../reviews/m01-av/index.md#m08-h43-mesh-pass-next)。

<a id="h43-mesh-pass-local"></a>
### H43 三维网格材质逐遍准备与收尾（有限静态结转）

[十键简表](methods-h43-mesh-pass.md#h43-mesh-pass-review)已落盘并全文回读；局部 known／原生静态 Reviewed 各 **0 → 10**，H43a +10 `{149,210,235,265,326,359,389,450,475,505}`、H43b +0。仅计共用 Finish 和三种材质的 Setup／Begin／照明选择；配对声明及 H58／H26 不重计。本批职责内已定位余键为零，不代表 H43 整组覆盖；物理账及 `Confirmed`／`NotImplemented` 净增 0。

[组](checklist-002.md#h43-task)仍 `PendingExpansion`、C6 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`。生产绑定、状态和资源交接、候选等价及验收待证；组子门、S、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一串行后继（仅登记）](../../reviews/m01-av/index.md#m08-h43-ff-lifetime-next)。

<a id="h43-ff-lifetime-local"></a>
### H43 `CHwFFShader` 共用材质资源生命周期（有限静态结转）

[同页三键证据](methods-h43-mesh-pass.md#h43-ff-lifetime-review)已落盘并回读；一次结转 H43 局部 known／原生静态 Reviewed 各 **10 → 13**：H43a +3 `{42,62,78}`、H43b +0；累计 H43a 13、H43b 0。前十键、配对声明、派生工厂及引用释放调用边不重计。物理账及 `Confirmed`／`NotImplemented` 净增 0。

[组](checklist-002.md#h43-task)仍 `PendingExpansion`、C6 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`。生产绑定、实际资源寿命与失败归还、候选等价及验收待证；组子门、S、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一串行后继（仅登记）](../../reviews/m01-av/index.md#m08-h43-derived-factories-next)。

<a id="h43-derived-factories-local"></a>
### H43 派生材质构造／工厂及普通显式差集（有限静态结转）

[构造／工厂六键](methods-h43-mesh-pass.md#h43-derived-factories-review)与[普通显式余键](methods-h43-mesh-pass.md#h43-ordinary-remainder-review)已先落盘并回读。一次结转局部 known／原生静态 Reviewed 各 **13 → 20**：H43a +4 `{123,164,280,404}`、H43b +3 `{93,140,187}`，累计 H43a 17、H43b 3。普通显式差集归零；配对声明、隐式成员、引用／分配宏与跨组调用边不加键，builder 内部未打开。物理账及 `Confirmed`／`NotImplemented` 净增 0。

[组](checklist-002.md#h43-task)仍 `PendingExpansion`、C6 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`。宏／支持闭包、生产绑定、实际资源寿命与失败归还、候选映射及验收继续留账；组子门、S、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一串行后继（仅登记）](../../reviews/m01-av/index.md#m08-h45-fragments-next)。

<a id="h45-fragments-local"></a>
### H45 着色器片段图形语义、数据接口及所有权（有限静态结转）

[职责批证据](methods-h45-fragments.md#h45-fragments-review)先落盘并全文回读；局部 known／原生静态 Reviewed 各 **0 → 8**：H45a +0，H45b +8 `{42,48,183,234,346,437,479,498}`。已定位普通显式余键为零；阶段描述、组合表、枚举和特征不重计。物理账及 `Confirmed`／`NotImplemented` 净增 0。

[组](checklist-002.md#h45-task)仍 `PendingExpansion`，C6 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`。正式支持、生产绑定、实际寿命及运行验收留待证；发射、机器码及漏洞利用未审。组子门、S、M08 和全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一串行后继（仅登记）](../../reviews/m01-av/index.md#m08-h21-bounds-next)。

<a id="h21-delay-computed-bounds-local"></a>

### H21 延迟计算边界（有限静态结转）

[整类三签名及直接接缝](methods-h21-delay-computed-bounds.md#h21-delay-computed-bounds-review)先落盘并回读；一次结转 H21 局部 known／原生静态 Reviewed 各 **0 → 3**：H21 +3 `{38,46,60}`。普通显式差集归零；`DBG_ANALYSIS` 同定义内分支、隐式成员与模板实例、外组矩阵／消费者边及托管对应项不重计。物理账及 `Confirmed`／`NotImplemented` 净增 0。

[组](checklist-001.md#h21-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；候选只定位源码，C5 生产绑定、条件／实例、矩阵借用及失败输出消费、数值合同和验收仍 `NeedsEvidence`。组子门、P、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一串行后继（仅登记）](../../reviews/m01-av/index.md#m08-h18-texture-surface-next)。

<a id="h18-texture-surface-local"></a>
### H18 纹理与表面桥（有限静态结转）

[整类证据](methods-h18-texture-surface.md#h18-texture-surface-review)先落盘并全文回读；一次结转 H18 局部 known／原生静态 Reviewed 各 **0 → 5**：H18a +4 `{30,72,87,122}`，H18b +1 `{39}`（`PERFMETER` 条件定义）。普通显式差集为零；继承、宏、声明及直接调用边不重计。物理账及 `Confirmed`／`NotImplemented` 净增 0。

[组](checklist-001.md#h18-task)仍 `PendingExpansion`，C1 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`。管理器实际调度、生产配置／绑定、候选映射及双架构验收待证；组子门、D、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一串行后继（仅登记）](../../reviews/m01-av/index.md#m08-h17-texture-next)。

<a id="h17-texture-local"></a>
### H17 纹理包装（有限静态结转）

[整类简表](methods-h17-texture.md#h17-texture-review)先落盘并回读；一次结转 H17 局部 known／原生静态 Reviewed 各 **0 → 15**：H17a +9 `{28,41,63,103,158,174,193,255,307}`，H17b +6 `{31,42,50,52,59,76}`。普通显式差集为零；H18、配对声明、宏与直接交接边不重计。物理账及 `Confirmed`／`NotImplemented` 净增 0。

[组](checklist-001.md#h17-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`。[C1 真实余项](methods-h17-texture.md#交接与真实余项)保持 `NeedsEvidence`：实际失效和缓存归还、失败输出消费、映射、配置／生产绑定及验收。不为运行差异另派；组子门、D、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一串行续接（仅登记）](../../reviews/m01-av/index.md#m08-h20-vidmem-texture-next)。

<a id="h20-vidmem-texture-local"></a>
### H20 显存纹理包装（有限静态结转）

[整类证据](methods-h20-vidmem-texture.md#h20-vidmem-texture-review)已先落盘并全文回读；一次结转 H20 局部 known／原生静态 Reviewed 各 **0 → 6**：H20a +5 `{30,84,132,144,158}`、H20b +1 `{53}`（`PERFMETER` 条件定义）。已定位显式差集为零；继承、宏、声明及 H01／H17／H18／H76 等直接边不重计。物理账及 `Confirmed`／`NotImplemented` 净增 0。

[组](checklist-001.md#h20-task)仍 `PendingExpansion`，C1 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`。宏与有效配置、实际创建和共享句柄路径、失败输出消费、回收调度、生产绑定、候选等价及验收待证。组子门、D、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一串行后继（仅登记）](../../reviews/m01-av/index.md#m08-h53-primary-color-source-next)。

<a id="h53-primary-color-source-local"></a>
### H53 主色源普通接口（有限静态结转）

[整接口证据](methods-h53-primary-color-source.md#h53-primary-color-source-review)已先落盘并全文回读；一次结转 1 条声明级支持，H53 局部 known／原生静态 Reviewed 各 **0 → 0**。纯虚声明不是定义，H52／H59 消费和既审画刷实现不重计；物理账及 `Confirmed`／`NotImplemented` 净增 0。

[组](checklist-002.md#h53-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；C4 正式支持、有效配置、生产绑定、候选映射及验收仍 `NeedsEvidence`。组子门、B、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一串行后继（仅登记）](../../reviews/m01-av/index.md#m08-h44-graphics-card-table-next)。

<a id="h44-graphics-card-table-local"></a>
### H44 普通显卡标识与匹配（有限静态结转）

[同批数据支持证据](support-h44-graphics-card-table.md#h44-graphics-card-table-review)已落盘并全文回读；一次结转 1 包（两条枚举声明及直接消费者）。H44 局部 known／原生静态 Reviewed 各 **0 → 0**；没有本组普通显式定义，H02 只回链，M11 及候选不增账。物理账及 `Confirmed`／`NotImplemented` 净增 0。

[组](checklist-002.md#h44-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；C9 正式映射、有效配置、生产绑定和验收均 `NeedsEvidence`。组子门、A、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[唯一串行后继（仅登记）](../../reviews/m01-av/index.md#m08-h22-gpu-marker-next)。

<a id="h22-gpu-marker-local"></a>
### H22 普通 GPU marker 包装（有限静态结转）

[逐签名证据](methods-h22-gpu-marker.md#h22-gpu-marker-review)已落盘并全文回读；一次结转 H22 局部 known／原生静态 Reviewed 各 **0 → 6**：H22a +5 `{33,50,67,86,114}`，H22b +1 `{44}`。已定位普通显式差集为零；配对声明、宏、候选和 [H02 B31](checklist-001.md#h02-b31)／[B32](checklist-001.md#h02-b32) 均不重计。H23／H24 仅核合同边界，不结转。物理账及 `Confirmed`／`NotImplemented` 净增 0。

[组](checklist-001.md#h22-task)仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`。C9 正式映射、有效配置、生产绑定、查询归还与双架构验收 `NeedsEvidence`。组子门、A、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="h23-h24-hardware-support-local"></a>
### H23／H24 硬件聚合头与 RC 接线（有限静态结转）

[共用支持证据](support-h23-h24-hardware-header-resource.md#h23-h24-hardware-support-review)已落盘并全文回读，一次结转 **1 支持包、2 个原组／原文件键**。[H23](checklist-001.md#h23-task) 核聚合包含与消费者，[H24](checklist-001.md#h24-task) 核 RC 包含与资源 ID 直边；两组局部 known／原生静态 Reviewed 各 **0 → 0**。不重计 H22、H25／H78／H79 或其他组直边，物理账、`Confirmed`／`NotImplemented` 净增 0。

两组仍 `PendingExpansion`、正式分母 `Unknown / MethodInventoryIncomplete`；CA 的有效配置、实际 PCH/RC 与资源绑定、候选映射及验收 `NeedsEvidence`。组子门、A、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下一包仅由[唯一串行入口](../../reviews/m01-av/index.md#m08-h80-h81-text-shader-resource-next)登记。

<a id="h80-h81-text-shader-resource-local"></a>
### H80／H81 文字着色器 ID 与 RC 声明（有限静态结转）

[共用声明证据](support-h80-h81-text-shader-resource.md#h80-h81-text-shader-resource-review)已落盘并全文回读，一次结转 **1 支持包、2 个原组／原文件键**：[H80](checklist-004.md#h80-task) 的 16 个宏与 [H81](checklist-004.md#h81-task) 的 16 条同名 RCDATA 一一对应；两组局部 known／原生静态 Reviewed 各 **0 → 0**。H24／H25／H57／H78／H02 只作文本回链；H81 载荷未读，不推完整零方法分母。物理账、`Confirmed`／`NotImplemented` 净增 0。

两组仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`。CA 的有效包含／PCH／RC 配置、生成来源、实际资源编译／链接／嵌入及生产绑定、候选映射与验收仍 `NeedsEvidence`，分别留原组。组子门、A、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下一包仅见[唯一串行入口](../../reviews/m01-av/index.md#m08-effects-vs-support-next)。

<a id="effects-vs-support-local"></a>
### S05／S06／S07／S11／S12 效果源内 VS（有限静态结转）

[共性表与五个物理入口](methods-s05-s06-s07-s11-s12-effects-vs.md#effects-vs-support-review)已落盘并全文回读。**一次结转：** [S05](checklist-004.md#s05-task)、[S06](checklist-004.md#s06-task)、[S07](checklist-004.md#s07-task)、[S11](checklist-004.md#s11-task)、[S12](checklist-005.md#s12-task)的局部 known／原生静态 Reviewed 各 **1 → 2**，五组合计各 **5 → 10**。新增只计五个源内 VS；既审 PS、S10、结构、pragma 及目标条目不重计。已定位的普通显式余键归零；物理账、`Confirmed`／`NotImplemented` 净增 0。

五组继续 `PendingExpansion`、正式分母 `Unknown / MethodInventoryIncomplete`，仍在部分区。有效配置的入口选择、生产绑定、C6 逐键映射及正式验收继续 `NeedsEvidence`，分别留原组；组子门、Q、M08 和全局正式门不变，四格 `NotRun`，`Stage3=GlobalLocked`。后续 S13 支撑见[下方结转](#s13-text-shader-source-local)；下一包只见[唯一串行入口](../../reviews/m01-av/index.md#m08-s13-text-shader-source-next)。

<a id="s13-text-shader-source-local"></a>
### S13 文字着色器源（有限静态结转）

[四变体证据](support-s13-text-shader-source.md#s13-text-shader-source-review)已落盘并全文回读；[原组](checklist-005.md#s13-task)一次结转 **1 支撑包／4 个原文件键／16 条 technique 声明**。`P0`／内嵌像素着色器不另计方法，局部 known／原生静态 Reviewed 各 **0 → 0**；[H80／H81](#h80-h81-text-shader-resource-local)仅回链，不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

S13 列部分区，保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`。生成、发射、二进制／RC 载荷未审；有效来源与生产绑定、C6 候选映射和验收仍 `NeedsEvidence`，留原组。组子门、Q、M08 与全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。下一包只见[唯一串行入口](../../reviews/m01-av/index.md#m08-s13-text-shader-source-next)。

<a id="s03-s04-effect-resource-local"></a>
### S03／S04 效果着色器资源模板与 ID 声明（有限静态结转）

[共用证据](support-s03-s04-effect-resources.md#s03-s04-effect-resource-review)已落盘并全文回读，一次结转 **1 支持包、2 个原组／原文件键、8 组声明配对**：[S03／CA](checklist-004.md#s03-task) 的 RC 模板与 [S04／C6](checklist-004.md#s04-task) 的 ID 宏及 H79 输出名称逐项配对；两组局部 known／原生静态 Reviewed 各 **0 → 0**。H24 既有取样、H79 及直接消费者只回链；文字资源、着色器体、生成器和载荷均不重计。物理账、`Confirmed`／`NotImplemented` 净增 0。

两组列部分区并保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`。有效导入及目标顺序、RC 包含／相对路径解析、嵌入载荷、生产绑定和候选映射仍 `NeedsEvidence`。组子门、Q、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。后继只见[唯一串行入口](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="s01-historical-shader-build-local"></a>
### S01 历史着色器编译入口（静态整组结转）

[15 行全文、八组输入输出和现行目标直边](support-s01-historical-shader-build.md#s01-historical-shader-build-review)已落盘并全文回读。S01 一组一文件静态关组，零定义，known／Reviewed 各净增 0；命令未执行，目标生效及真实产物留待证，正式门不动。

<a id="s14-code-generator-local"></a>
### S14 ShaderGen C++ 输出链（静态整组结转）

[两文件、十键和入口直边](methods-s14-code-generator.md#s14-code-generator-review)已落盘并全文回读。S14a +10、S14b +0，静态 known／Reviewed 各 +10，S14 静态关组；项目生效、输出与 CA 候选留待证。正式门四格不动。

<a id="s15-fake-device-local"></a>
### S15 ShaderGen fake device（静态整组结转）

[两文件逐行定义与接口合同](methods-s15-fake-device.md#s15-fake-device-review)已落盘并全文回读。S15a **137** 个静态键（显式正文 15、仓内 `STUB` 实例 122），S15b 0；静态 known／Reviewed 各 +137。S15 静态关组，ABI、实际 D3DX 消费及运行待证，正式门不动。

<a id="s16-resource-generator-local"></a>
### S16 ShaderGen 资源输出（静态整组结转）

[两文件、十键、ID 与输出合同](methods-s16-resource-generator.md#s16-resource-generator-review)已落盘并全文回读。S16a +10、S16b +0；静态 known／Reviewed 各 +10，S16 静态关组。S14/S15/H80/H81 不重计；有效目标、真实产物和映射待证，正式门不动。

<a id="s17-shadergen-entry-support-local"></a>
### S17 ShaderGen 调度与构建支持（静态整组结转）

[六文件原证](methods-s17-shadergen-entry-support.md#s17-shadergen-entry-support-review)已全文回读并一次结转：S17a `main` +1，S17b–f 均为支持、定义 +0；S17 静态关组。仅按已登记整组计算为 5/126（原账余 121）；有效项目、产物、映射和正式门不动。

<a id="effect-support-static-local"></a>
### S02／S03／S04／S09 效果资源合同（静态整组结转）

[四组闭合证据](static-group-s02-s03-s04-s09.md#effect-support-static-closure)全文回读后一次结转，四个原组独立出差，known／Reviewed 净增 0；累计登记 **9/126，余 117**。正式门不动。

<a id="s13-static-local"></a>
### S13 文字着色器源（静态整组结转）

[四变体 16 个源块证据](static-group-s13-text-shader-bodies.md#s13-static-closure)全文回读后一次结转；S13 一组四文件出差，既有声明和方法计数不变，Q 的 17 个组均已静态闭合。正式门不动。

<a id="h23-h24-static-local"></a>
### H23／H24 硬件资源入口（静态整组结转）

[两组全文与边证](static-group-h23-h24-hardware-entries.md#h23-h24-static-closure)全文回读后一次结转，两个原组各零定义，静态差集减二；其他组只回链，正式门不动。

<a id="h25-h78-h79-static-local"></a>
### H25／H78／H79 本地构建合同（静态整组结转）

[项目、PCH 与效果资源目标原证](static-group-h25-h78-h79-build-support.md#h25-h78-h79-static-closure)全文回读后一次结转。三个原组、四文件出差，方法净增 0；未求值、未运行，正式门不动。

<a id="h80-static-local"></a>
### H80 文字资源 ID（静态整组结转）

[全文及 16 个 ID 的生产／消费边](static-group-h80-text-resource-ids.md#h80-static-closure)全文回读后一次结转，H80 出差、方法净增 0；H81 保留差集，正式门不动。

<a id="m08-static-group-difference"></a>
### M08 静态组级差集（现行）

[七组效果源闭合证据](static-group-effect-shader-sources.md#effect-sources-static-closure)全文回读后一次结转。S05–S08、S10–S12 的 12 个既审键只对账、不增计。静态闭合须覆盖本组所有原文件的定义与本地支持合同；仅局部 Reviewed、旧排程标签、有效构建或运行待证均不代替整组证据。

[H70／H82 软件回退整组对账](static-group-h70-h82-software-fallback.md#h70-h82-static-closure)全文回读后一次结转；两原组四文件出差，既有键不重计。

[六组画刷与色源整组对账](static-group-brush-source-lifetimes.md#brush-source-static-closure)全文回读后一次结转；H54/H55、H64–H66、H72 十二文件出差，38 个既有手写键不重计。

[H49/H50/H71 线性渐变及纹理整组对账](static-group-h49-h50-h71-linear-texture.md#h49-h50-h71-static-closure)全文回读后一次结转，三组六文件出差；两个 DBG 体只补支持，45 个既有普通键不重计。

[H56/H83/H84 栅格几何与分格整组对账](static-group-h56-h83-h84-geometry.md#h56-h83-h84-static-closure)全文回读后一次结转，三组五文件出差，说明与两实现各保留原键。

[H15/H16/H46 交换链与 HWND 整组对账](static-group-h15-h16-h46-swapchains.md#h15-h16-h46-static-closure)全文回读后一次结转，三组六文件出差，条件体不混入 24 个既有普通键。

[H17/H18/H20 纹理与表面包装整组对账](static-group-h17-h18-h20-textures.md#h17-h18-h20-static-closure)全文回读后一次结转，三组六文件出差。

[H39/H40/H76 目的纹理与显存复用整组对账](static-group-h39-h40-h76-texture-reuse.md#h39-h40-h76-static-closure)全文回读后一次结转；三组六文件出差，H39 两个条件体单列支持，旧键不重计。

[H04/H19/H21 图元顶点与边界整组对账](static-group-h04-h19-h21-vertex-bounds.md#h04-h19-h21-static-closure)全文回读后一次结转，三组四文件出差；H19 DUV8 新增 16 个键，原静态 32 → 48。

[H22/H44/H47 设备诊断、标识与启动整组对账](static-group-h22-h44-h47-device-support.md#h22-h44-h47-static-closure)全文回读后一次结转，三组五文件出差，旧键不重计。

[H58/H61/H63 着色器设备职责对账](methods-h63-float-constants.md#shader-device-static-closure)全文回读后一次结转，三组六文件出差；H63 四个普通键补齐（9→13），H61/H63 条件支持单列，旧键不重计。

[H43/H53 固定功能材质与主色源整组对账](methods-h53-primary-color-source.md#material-primary-static-closure)全文回读后一次结转，二组三文件；20 个旧键不重计。

[H36/H37/H48 分量、基础与照明色源整组对账](methods-h48-lighting-source.md#component-base-lighting-static-closure)全文回读后一次结转，三组五文件；28 个旧键不重计。

[H38/H51 常量色源与管线整组对账](methods-h38-constant-color-source.md#constant-pipeline-static-closure)全文回读后一次结转，二组四文件；49 个旧键不重计。

[H69/H74 共享目标资源与纹理传输整组对账](methods-h69-ordinary-remainder.md#shared-transfer-static-closure)全文回读后一次结转，二组四文件；27 个旧键不重计。

[H67 状态表覆盖矩阵](methods-h67-state-table-lifecycle-support.md#h67-static-closure)全文回读后一次结转，一组两文件；11 个独立静态 Reviewed 与 14 个支持正文不重新加计。

[H73/H77 纹理目标与互操作寿命覆盖矩阵](methods-h77-software-snapshot.md#texture-target-interop-static-closure)全文回读后一次结转，二组四文件出差，旧键不重计。

[H05/H06 硬件文字覆盖矩阵](h05-h06-local-reconciliation.md#h05-h06-static-closure)全文回读后一次结转，二组四文件出差；两个计量条件体单列支持，不重计 64 个既有普通键。

[H26 几何流覆盖矩阵](methods-h26-geometry-renderer.md#h26-static-closure)全文回读后一次结转，一组两文件；两个 `PERFMETER` 入口和 traits/实例单列支持，不重计普通键。

[H75 顶点构建、分格与提交整组覆盖](h75-static-coverage.md#h75-static-closure)全文回读后一次结转，一组两文件；86 个既有键不重复计，DBG 构造、条件表与实例保持各自归属。

[X10–X12 工厂选择整组覆盖](support-x10-x12-static-coverage.md#x10-x12-static-closure)全文回读后一次结转，三组三文件出差，各零本地方法。

[H60 缓存树整组覆盖](methods-h60-cache-key.md#h60-static-closure)全文回读后一次结转，一组两文件；H60b 三个内联定义补入，普通静态 Reviewed 10→13。

[X01/X13/X28 颜色主模板与后端特化](support-color-specializations.md#color-specializations-static-closure)全文回读后一次结转，三组三文件出差；公有继承和隐式成员不加定义。

[H32 画刷基类整组复核](checklist-002.md#h32-static-closure)全文回读后一次结转，一组一文件出差；原构造一键不重计。

[H31 盒色源整组复核](checklist-002.md#h31-static-closure)全文回读后一次结转，一组两文件，DBG 标记未另计定义。

[H28 位图画刷整组复核](methods-h28-bitmap-brush.md#h28-static-closure)全文回读后一次结转，一组两文件，既有六键不重计。

[H29 本地缺口复核](methods-h29-bitmap-cache.md#h29-static-gap)全文回读后登记：源选择、设备色源工厂与缓存构析等仍有本地未审体；不减组、不加 Reviewed。

[X16/X19/X21 主模板静态覆盖](methods-public-math-templates.md#public-math-static-closure)全文回读后一次结转，三组三文件；原三个构造键不重计。

[X17/X20 主模板整组覆盖](methods-public-math-templates.md#quaternion-vector3-template-static-closure)全文回读后一次结转，二组两文件；三个原键不重计。

[X02/X14/X36 公共后端类型与断言整组覆盖](support-x14-x36.md#backend-common-static-closure)全文回读后一次结转，三组三文件；X14 新增 20 个普通键（2→22），X02/X36 零方法。

[X05/X24/X31 四元数整组复核](methods-quaternion-base.md#quaternion-backend-static-closure)全文回读后一次结转，三组三文件；37 个原键不重计，const 重载差异留证。

[X25/X26/X27 向量值基类覆盖](static-vector-base-coverage.md#vector-base-static-closure)全文回读后一次结转，三组三文件，61 个旧键不重计。

[X07/X33、X09/X35 后端覆盖](static-vector24-backends.md#vector24-backend-static-closure)全文回读后一次结转，四组四文件出差；X33 不补造 const 整数成员，原 34 键不重计。

[X08/X34 三维后端整组覆盖](static-vector3-backends.md#vector3-backend-static-closure)全文回读后一次结转，二组两文件；原 45 键不重计，保留两后端包围盒和派生算术差异。

[X22/X23 颜色与矩阵值基类覆盖](static-color-matrix-base.md#color-matrix-base-static-closure)全文回读后一次结转，二组两文件；52 个旧键不重计。

[X04/X30 矩阵后端整组覆盖](static-matrix-backends.md#matrix-backends-static-closure)全文回读后一次结转，二组两文件；65 个旧键不重计。

[X03/X15/X29 数学扩展整组覆盖](static-math-extensions.md#math-extensions-static-closure)全文回读后一次结转，三组三文件，12 个旧键不重计。

[X06/X18/X32 着色器包装整组覆盖](static-shader-wrapper-coverage.md#shader-wrapper-static-closure)全文回读后一次结转，三组三文件；23 个旧键不重计。X 静态差集归零，不改正式子域门。

[H29 位图缓存本地收口](methods-h29-bitmap-cache.md#h29-static-closure)全文回读后一次结转，一组两文件，普通静态 Reviewed 12→23，`PERFMETER` 一体单列支持。

[H27 BitBlt 色源整组复核](methods-h27-bitblt-device-bitmap.md#h27-static-closure)全文回读后一次结转，一组两文件，原六键不重计。

[H41 设备位图色源基类收口](methods-h41-device-bitmap-sync.md#h41-static-closure)全文回读后一次结转，一组两文件；普通静态 Reviewed 5→18。

[H52 固定功能构建器本地覆盖](h52-static-coverage.md#h52-static-closure)全文回读后一次结转，一组两文件，43 个普通旧键不重计。

[H45 片段及本地接口覆盖](methods-h45-fragments.md#h45-static-closure)全文回读后一次结转，一组两文件，八个 C++ 旧键及片段数据不重计。

[H81 RC 源声明和数据范围核对](h81-rc-static-coverage.md#h81-static-closure)全文回读后一次结转，一组一文件，零定义；真实编译/嵌入未证。

[H57 渲染状态管理器覆盖矩阵](h57-static-coverage.md#h57-static-closure)全文回读后一次结转，一组两文件，66 个既有键不重计。

[H59 着色器构建器源码覆盖](h59-static-coverage.md#h59-static-closure)全文回读后一次结转，一组两文件；17 个普通键不重计，另核 `#if NEVER` 一体。

[H62 本地真差](methods-h62-converter-contract.md#h62-static-gap)全文回读后登记，内部转换职责仍未逐签覆盖，不增 Reviewed、不减组。

[H68 硬件渲染目标覆盖](h68-static-coverage.md#h68-static-closure)全文回读后一次结转，一组两文件；九个条件体分开核，45 个普通键不重计。

[H42 显示目标与呈现整组覆盖](h42-static-coverage.md#h42-static-closure)全文回读后一次结转，一组两文件；普通静态 Reviewed 20→22，七个条件体单列支持。

[H01 设备位图整组复核](methods-h01.md#h01-static-closure)全文回读后一次结转，一组两文件；24 个旧键不重计，不迁入 H01 以外资源管理器实现。

[H03 设备管理器整组覆盖](h03-manager-static-coverage.md#h03-static-closure)全文回读后一次结转，一组两文件，28 个旧键不重计。

[H30 位图色源整组覆盖](h30-static-coverage.md#h30-static-closure)全文回读后一次结转，一组两文件，七个条件体单列，48 个普通键不重计。

[H62 计长、缓冲和寿命证据](methods-h62-converter-contract.md#h62-buffer-lifetime-review)全文回读后一次结转：局部 known 1→6、静态 Reviewed 0→5；入口仍只沿旧账，文本构造余体未审，不移出 H62。

[H02 能力、滤波与上限读口](h02-capability-read-contract.md#h02-capability-read-review)全文回读后一次结转：H02 普通/既有静态 Reviewed 131→152（a95/b57），b 新增 21 个普通键，DBG 条件体单列支持。其他内联/自由函数及源内支持仍有缺口，不减 H02 整组。

[H02 图元缓冲交接](h02-primitive-buffer-handoff.md#h02-primitive-buffer-review)全文回读后一次结转，两重载净增 2，静态 Reviewed 152→154（a95/b59）；结束和借用旧键不重计。

[H02 纹理需求与管理池](h02-texture-pool-contract.md#h02-texture-pool-review)全文回读后一次结转，两个普通读口使静态 Reviewed 154→156（a95/b61）；外部助手与 Init 不重计。

[H02 条件诊断与步进接线](h02-diagnostic-condition-contract.md#h02-diagnostic-condition-review)全文回读后一次结转，8 个条件物理体单列支持，不改变 156 普通/历史 Reviewed 分子。

[H02 设备包装整组覆盖](h02-static-coverage.md#h02-static-closure)全文回读后一次结转，一组两文件。156 个历史 Reviewed 与九个单列支持体均不重计，正式门不动。

[H62 通用辅助与剩余清单](methods-h62-converter-contract.md#h62-text-input-remaining)全文回读后一次结转：known 6→10、静态 Reviewed 5→9；19 个已定位生成职责仍未审，入口保持 known，未移出 H62。

[H62 末 19 体、入口及 M08 独立静态核对](h62-static-coverage.md#h62-static-closure)全文回读后一次结转：known **10→29**、静态 Reviewed **9→29**，入口不重复加 known。H62a 29 个源定义、H62b 零正文；一组两文件移出差集。

以 [C14 原组与文件双向表](../coverage-008-m08.md)为全集，[独立静态对账](h62-static-coverage.md#m08-独立静态对账)确认 **126/126 原组、197/197 原文件** 均有整组静态覆盖，未闭集合 **∅（0 组、0 文件）**。这是静态组覆盖结论，不是模块规范方法键分母、实际配置展开或正式验收；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="m08-method-keys-local"></a>
### M08 源级规范方法键（有限结转）

[S／X 独立证据](module-method-key-reconciliation-sx.md)已全文回读；三个实物根与原清单逐路径匹配，独立结转 **53 组／64 文件／527 键**（S 170、X 357），批内双向差集为空。H 直属路径差集不影响本批。known／Reviewed／Confirmed／NotImplemented 净增均为 0，正式分母保持 `Unknown / MethodInventoryIncomplete`；四格 `NotRun`，`Stage3=GlobalLocked`。调度只见[唯一动态](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

[当前物理差集](../../inventory/reconciliation/m08-h-physical-baseline-delta.md)已全文回读：直属原账 133、当前实物 154，差 21；均属 M08 当前缺列，加入／恢复时点未证，不改原 ID 或历史分母。

[H 批一](module-method-key-reconciliation-h01.md)已全文回读并一次结转：H05/H06/H15/H16/H22/H27/H28/H45/H46/H47/H62/H67/H75，**13 组／26 文件／260 键**。原字面差集 H62a:488 各向一条，已按源码修正[原签名账](methods-h62-converter-contract.md#h62-text-input-remaining)，修正后批内双向无余差；旧合同和计数不变。本批后累计 **66 组／90 文件／787 键**（中间快照）。

[H 批二](module-method-key-reconciliation-h02.md)已全文回读并一次结转：H01/H02/H03/H04/H30/H42/H68，**7 组／14 文件／363 键**，七对条件体各合一键，批内双向无余差。本批后累计 **73 组／104 文件／1,150 键**（中间快照）。

[H 批三](module-method-key-reconciliation-h03.md)已全文回读并一次结转：H17/H18/H19/H20/H21/H26/H29，**7 组／12 文件／145 键**；两组计量同名体各保留限定类，renderer 实例不重计，批内双向无余差。累计 **80 组／116 文件／1,295 键**。原 H 余 **46 组／81 文件**：H23–H25、H31–H32、H36–H41、H43–H44、H48–H61、H63–H66、H69–H74、H76–H84；另有 21 路径待基线登记。正式门不变。

[H 批四](module-method-key-reconciliation-h04.md)全文回读后一次结转：19 组／31 文件／217 键，双向无余差。累计 **99 组／147 文件／1,512 键**；原 H 余 **27 组／50 文件**（H54–H61、H63–H66、H69–H74、H76–H84）。21 路径仍单列，正式门不动。

[H 批五](module-method-key-reconciliation-h05.md)已全文回读并一次结转：27 组／50 文件／337 键，所列双向投影无余差。H 五批合计 **73 组／133 文件／1,322 键**（260＋363＋145＋217＋337）；S/X 527 键，合计 **126/126 原组、197/197 原文件、1,849 源级规范键**。原基线组／文件补集为空；此前 H62a:488 的签名异文已修正，不据静态投影反推生产配置。旧局部 Reviewed 不重算，正式分母仍 `Unknown / MethodInventoryIncomplete`、四格 `NotRun`、`Stage3=GlobalLocked`。

[21 条当前物理差集](../../inventory/reconciliation/m08-h-physical-baseline-delta.md)已按根规则单列登记。原 197 不变，不恢复旧 ID。

<a id="m08-delta-local"></a>
[独立文件账](../../inventory/m08-device/files-delta-001.md)与[审查路径](delta-001.md)全文回读后一次结转：M08-HDF001–021／HD01–HD11，21 条均唯一归 M08，对原账与增量并集物理无余差。[HD11 方法账](../../inventory/m08-device/methods-delta-001.md#hd11-methods)全文回读后结转四个源级方法、四个静态 Reviewed，仅计增量；[HD01 方法账](../../inventory/m08-device/methods-hd01.md#hd01-methods)全文回读后一次结转 21 键。[HD02 方法账](../../inventory/m08-device/methods-hd02.md#hd02-methods)全文回读后一次结转 17 键。[HD03 方法账](../../inventory/m08-device/methods-hd03.md#hd03-methods)全文回读后一次结转 7 DBG 键。[HD04 方法账](../../inventory/m08-device/methods-hd04.md#hd04-methods)全文回读后一次结转 8 键。[HD05 方法账](../../inventory/m08-device/methods-hd05.md#hd05-methods)全文回读后一次结转 79 体／76 键。[HD06 方法账](../../inventory/m08-device/methods-hd06.md#hd06-methods)全文回读后一次结转 45 键。[HD07 方法账](../../inventory/m08-device/methods-hd07.md#hd07-methods)全文回读后一次结转 7 DBG 键。[HD08 方法账](../../inventory/m08-device/methods-hd08.md#hd08-methods)全文回读后一次结转 15 键。[HD09 方法账](../../inventory/m08-device/methods-hd09.md#hd09-methods)全文回读后一次结转 11 键。[HD10 方法账](../../inventory/m08-device/methods-hd10.md#hd10-methods)全文回读后一次结转 24 键。累计 HD01–HD11 共 11 组／21 文件／235 个显式规范键静态 Reviewed，已登记源组与源文件无未枚举项。[独立总对账](../../inventory/m08-device/delta-001-reconciliation.md#delta-closeout)全文回读后一次同步：238 体／235 键，显式余差 0，候选尚无确立映射 235，反向未知。正式支持、绑定、候选映射及验收继续待证；下一项只见[唯一动态](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="m08-scheduling-inventory"></a>
## M08 轻量分区盘点（仅排程）

以[六页清单](#分页与创建覆盖对账)和 [C14 逐组反查](../coverage-008-m08.md)的实体归属键为底账，以本索引及其已落盘的签名／支持记录为状态凭据。下表为互斥的**组级排程标签**，不改正式状态；范围端点均含。文件键、条件及实例化不因排程合并。

| 区 | 归属组键（互斥） | 落盘依据与覆盖边界 |
|---|---|---|
| 有证 | 无满足整组有证条件的组 | 文件归属已对账，不等于方法／支持全覆盖；已有逐签名静态证据在下行局部结转。 |
| 部分 | H01–H04、H15–H28、H32、H36–H38、H41–H51、H53、H57–H58、H67、H72–H82、H84、S02–S13、X01–X36 | [S03／S04 效果资源模板与 ID 声明](#s03-s04-effect-resource-local)共一支持包、零定义，实际绑定及验收待证；[S13 文字着色器源](#s13-text-shader-source-local)结转四变体声明支撑，方法键不增，发射、二进制及验收未审；[H80／H81](#h80-h81-text-shader-resource-local)共一声明支持包，载荷与构建绑定待证；[H23／H24](#h23-h24-hardware-support-local)共一静态支持包，方法键不增；[H22 GPU marker 包装](#h22-gpu-marker-local)结转六键，正式映射与验收待证；[H44 显卡标识与匹配](#h44-graphics-card-table-local)结转数据支持包，方法键不增；[H53 主色源](#h53-primary-color-source-local)有声明级支持，方法键不增；[H20 显存纹理包装](#h20-vidmem-texture-local)结转六键，正式支持及验收待证；[H17 纹理包装](#h17-texture-local)普通显式差集为零，生产绑定及验收待证；[H18 纹理与表面桥](#h18-texture-surface-local)结转 5 个显式定义，配置、绑定及验收待证；[H21 延迟计算边界](#h21-delay-computed-bounds-local)结转 3 个显式定义，正式条件、绑定与验收待证；[H45 片段语义、数据及所有权](#h45-fragments-local)结转 8 个普通显式定义，正式支持、绑定与验收待证；H43 [逐遍准备与收尾](#h43-mesh-pass-local)、[共用材质生命周期](#h43-ff-lifetime-local)及[派生构造／工厂与差集](#h43-derived-factories-local)累计结转 20 个普通显式定义，已定位普通显式差集归零；宏／支持闭包、实际资源寿命、失败归还、候选映射及验收仍待证；H26 [容量与区段选择](#h26-geometry-stream-local)、[资源生命周期](#h26-buffer-resource-local)、[锁／解锁](#h26-buffer-lock-unlock-local)、[索引复制归还](#h26-index-copy-local)与[三维几何流渲染器](#h26-renderer-local)累计结转 42 键，实际绑定及下游合同待证；H19 [三种顶点布局与 FVF](#h19-vertex-layout-fvf-local)已结转 32 个普通显式定义，DUV8 及验收待证；H04 [普通图元顶点缓冲](#h04-primitive-vertex-buffer-local)已结转 15 个普通显式定义，正式验收待证；H51 至[着色器管线整类](#h51-shader-class-local)累计结转 20 键，已定位普通显式差集清零，正式支持与验收待证；[H46 交换链换代](#h46-resize-local)已局部结转 2 键，组余项与映射待证；[H38 常量色源基类](#h38-constant-color-source-local)已局部结转，派生类未审；[H37 基础色源合同](#h37-color-source-contract-local)已结转 2 个普通显式定义，生产绑定及验收待证；[H36 预计算顶点分量色源](#h36-ordinary-component-local)已结转 11 个普通显式定义，配置、生产绑定及验收待证；[H32 画刷基类](#h32-ordinary-brush-base-local)已结转一个普通显式定义，正式支持及验收待证；[H27 BitBlt 设备位图色源](#h27-bitblt-device-bitmap-local)已结转整类普通显式定义，配置及验收待证；[H41 普通设备位图色源同步与释放](#h41-device-bitmap-sync-local)仅结转 5 个定义，组余项与验收待证；[H82 普通图元软件回退](#h82-software-fallback-local)已结转整类普通显式定义，生产绑定及验收待证；H77 的[生命周期](#h77-interop-bitmap-lifetime-local)、[Present](#h77-present-local)、[前缓冲创建／更新](#h77-front-buffer-local)、[跨设备依赖色源](#h77-dependent-color-source-local)、[软件快照及状态读取](#h77-software-snapshot-local)与[用户脏区及更新模式选择](#h77-dirty-update-local)已局部结转，已定位普通显式余键归零，正式分母与验收仍待证； [H76 普通显存纹理管理](#h76-vidmem-texture-manager-local)已结转类自有普通显式定义，生产绑定与正式验收待证；[H74 普通矩形传输、纹理交接与 D3D 错误分类](#h74-d3d-failure-local)已结转两文件普通显式定义，正式支持、生产绑定和验收待证；[H73 纹理目标](#h73-texture-target-content-local)已结转类自有普通显式定义，正式支持、生产绑定与验收待证；[H72 普通纹理色源画刷](#h72-textured-source-brush-local)仅结转普通显式定义，正式支持与验收待证；[H50 普通线性渐变色源](#h50-linear-color-source-local)仅结转显式定义，支持与验收待证；[H49 普通线性渐变画刷](#h49-linear-brush-local)仅结转显式定义，支持与验收待证；[H48 普通照明色源](#h48-lighting-source-local)仅结转显式定义，支持与验收待证；[H75 已定位显式余键](#h75-final-four-local)已结转，正式分母与验收仍待证； [S09／S02](#s09-s02-shader-source-notes-local)各有零定义文档支持，正式验收待证；[S08／S10](#s08-s10-pass-through-local)各结转一条定义，运行绑定与验收待证；[S07／S12](#s07-s12-multi-blur-ps-local)只结转双输入 Blur PS，VS 与验收待证；[S06／S11](#s06-s11-single-input-blur-ps-local)只结转单输入 Blur PS，VS 与验收待证；[S05](#s05-drop-shadow-ps-local)只结转 DropShadow PS，VS 与验收待证；H84 有[零定义文档支持](#h84-waffling-notes-local)，正式验收待证；H67 有[判重、读回与失效](#h67-state-table-contract-local)和[存储生命周期与 DBG 标记](#h67-state-table-lifecycle-support-local)两片局部证据； [H57](#viewport-state-local) 仅绑定、常量、普通变换、默认纹理坐标索引、顶点输入、裁剪及普通视口七片局部证据； [X18／X06／X32 及 X02 归属](#shader-compiler-ownership-local)仅为本地普通缓冲定义与归属证据，非编译器行为验收；[X16／X19／X21 公共数学模板](#public-math-templates-local)交付本地转发定义与声明归属，生产绑定待证；[X29／X03／X15 扩展数学](#math-extensions-local)交付本地特化定义及主模板声明支持，绑定与正式验收待证；[X28／X01／X13 颜色](#color-specializations-local)交付空类体及直接支持边，绑定与正式验收待证；[X24 四元数基类](#quaternion-base-local)覆盖显式类体，绑定与正式验收待证；[X05/X17/X31 四元数普通值](#quaternion-value-local)覆盖三个显式类体，绑定与正式验收待证；X04/X30 有[矩阵复合与值操作](#matrix-backends-local)、[相机／投影](#matrix-camera-projection-local)和[求逆／行列式／分解](#matrix-inverse-local)局部交付，当前分子见最后一批权威账，正式验收待证；[X23 矩阵基类](#matrix-base-local)覆盖显式类体，正式验收待证；[X22 颜色基类](#color-base-local)覆盖显式类体，正式验收待证；[X27 四维基类](#vector4-base-local)覆盖显式类体，正式验收待证；[X25 二维基类](#vector2-base-local)覆盖显式类体，正式验收待证；[X26 基类值操作与比较](#vector3-base-local)仅 9 个新登记定义；[三维算术与复合回写](#vector3-arithmetic-local)仅 X34/X26 的算术登记范围；[三维值交接](#vector3-value-transfer-local)仅构造、复制与表示交接，X02/X26 仅边证；[三维长度与积](#vector3-length-products-local)仅平方长度、点积与叉积；[三维轴对齐包围盒](#vector3-bounding-box-local)仅三个重载；[三维／四维职责片](#vector34-index-array-local)仅分量访问和定长数组转换；合并[X09／X35 类末续片](#vector4-value-class-end-local)后，两份四维特化显式类体已核完，生产绑定与正式验收待证；[二维索引及快照](#vector2-index-array-local)与[X07／X33 类末续片](#vector2-value-transfer-local)合计覆盖两特化显式类体，生产绑定与正式验收待证；[X14/X36](#x14-x36-common-support-local) 仅公共表示有限支持，ABI 和绑定待证；[X10–X12](#x10-factory-support-local) 仅首层工厂接线，实际绑定待证；[H25/H78/H79](#h25-support-local) 仅共享配置有限支持，实际绑定待证； [H01](#h01-local) 两类 24 个显式签名、L1–L4 未闭；[H02](#h02-local) B01–B47 局部静态交付、E1/E2 未闭；[试点二](#m08-shared-context-pilot) 三组仅有限静态交付；H03 有[硬件关停交接](#m08-shutdown-handoff-next)、[租期](#h03-manager-caller-lifetime-next)、[创建与管理锁生命周期](#h03-manager-initialization-next)、[D3D 引用取得](#h03-d3d-reference-loading-next)、[显示变化与引用交接](#h03-display-change-handoff-next)、[设备池失效／适配器监听](#h03-device-pool-adapter-listeners-next)、[可用设备匹配与复用](#h03-available-device-match-next)、[设备取得与呈现参数交接](#h03-device-acquisition-next)、[新建设备与创建引用交付](#h03-new-device-creation-next)及[普通软件设备取得与单例引用交接](#h03-software-device-handoff-next)局部静态交付；H47 已有[关停](#m08-shutdown-handoff-next)与[启动](#h47-startup-local)交接证据，普通显式差集为空。各组均仍 PendingExpansion。 |
| 未审 | H05–H06、H29–H31、H39–H40、H52、H54–H56、H59–H66、H68–H71、H83 | 清单保留未展开、无本组正式签名或支持交付；旧批引用这些组的调用或包装边不是该组已审。 |
| 待核 | S01、S14–S17 | 同为未完成组，保留[shader 源和工具、DirectXLayer 来源与模板适用性](../../plans/m08-device/dependencies.md)专项证据缺口。S17 各文件、X 的特化分别保留。 |

**本轮排程核对（仅局部纠偏）：** 上表的旧“未审”行不是现势全量状态；H05/H06 实际为部分（[T 局部证据](#m08-hardware-text-package)），H29 也已有[本组结转](#h29-bitmap-cache-local)，不可按旧标签顺排或重算全表。交叉核对 [R 分区](../../plans/m08-device/index.md#互斥子域与组)、[C14 的 H70 归属](../coverage-008-m08.md#L91)、[物理键](../../inventory/m08-device/files-002.md#L64-L65)、[队列](../../plans/m08-device/queue-001.md#L70)与[组清单](checklist-003.md#h70-task)：H70／R／C7 由原“仅见外组旁证”改为实际部分有证，见[普通 3D 回退局部权威账](#h70-3d-software-fallback-local)；H68／R／C7 已有[普通 3D 主生命周期](#h68-3d-lifecycle-local)、[普通 2D 裁剪、状态准备与直接派发](#h68-2d-state-local)、[普通 2D 路径填充与描边](#h68-2d-path-local)、[普通 2D 字形与视频位图派发](#h68-2d-glyph-local)、[普通 2D 效果合成与图形提交](#h68-2d-effect-local)、[普通 2D 层保存与合成](#h68-2d-layer-local)、[中间位图创建与目标纹理出口](#h68-bitmap-output-local)及[基类生命周期与查询累计局部结转](#h68-ordinary-remainder-local)，已核普通差集为空，当前仍为部分有证。不据局部结转重算旧快照或改正式门。[唯一续接](../../reviews/m01-av/index.md#m08-serial-after-h68-ordinary-remainder)仅登记。

[X 区轻量核对与余包](methods-x14-comparer.md#x-partition-remainder)：**36 组／36 文件键，36 组部分，整组有证、待核、未审各 0**。未核合同和验收缺口留在原组，不按已审定义数倒推方法余数。[普通编译与诊断](#shader-compile-local)及[设备 profile 与对象交接](#device-shader-profile-resource-local)均已局部结转；下一实质批仅在[唯一续接入口](../../reviews/m01-av/index.md#m08-pipeline-shader-ownership-next)登记。

反查：H 区的 `H01–H06 ∪ H15–H32 ∪ H36–H84`，加 S01–S17、X01–X36，复原 73＋17＋36＝126 组／197 物理文件；H07–H14、H33–H35 不在底账。H02a (`d3ddevice.cpp`) 与 H02b (`d3ddevice.h`) 的[权威账计数](#h02-local)**只是静态 Reviewed 分子，不是方法分母**；全组及模块分母仍 Unknown / MethodInventoryIncomplete，不推算剩余方法数。零方法、生成豁免和候选等价均无默认结论。

<a id="h02-scheduling-remainder"></a>
### H02 职责对账与可派余包

[完整剩余盘点首轮窗口](h02-remainder-inventory.md)已落盘回读：分别列 H02a/H02b 已覆盖及未覆盖物理区间、B01–B44 已勾键回链、未勾定义职责分团和 E1/E2 缺口。仅索引，Reviewed 净增 0；下一窗口只由[唯一串行入口](../../reviews/m01-av/index.md#h02-complete-remainder-next)登记。

原排程签名索引复用[原 H02a/H02b 文件键](../../inventory/m08-device/files-001.md#L16)及 [H02 B01–B28 逐签名记录](checklist-001.md#h02-b01)，不另建方法账。职责减重：B01–B06 创建／能力／兼容；B07–B13 场景、目标／深度绑定、裁剪／变换、清屏及采样；B14–B16 着色器／浮点能力／常量（B16 只有继承边，原定义新增为零）；B17–B19 已绑定流、UP 及切分（`HandleDIE` 已归 B17）；B20–B26 复制、上传、纹理／表面创建、读回；B27–B28 取得链与包装（不含呈现执行）。构造已归 B01、析构已归 B14、`ReleaseUseOfDepthStencilSurface` 已归 B09、`SetSurfaceToClippingMatrix` 已归 B10，不因旁路调用重复排入。B01–B28 中的候选／引用／配置旁证仍不是新的 Reviewed 签名。

下列行号是源码签名或调用**定位点**，不是审读区间；未标已交付的条目均为候选余包；派领以唯一续接为准。包按合同切分；提交、节拍、失效等各自只收自己的原定义，共享助手回链，内部过大再拆。

| 顺序／行为包 | H02 本地入口与停止点 |
|---|---|
| 已交付 · 一次交换链呈现 | [B29](checklist-001.md#h02-b29) 入口 `Present`（a:3118，b:441 配对声明）；同次直达分支 `PresentWithD3D`（a:3295）、`HandlePresentFailure`（a:3412）、`PresentWithGDI`（a:3503）。详见试点一。 |
| 已交付 · 呈现节拍／栅线 | [B30](checklist-001.md#h02-b30) 栅线能力、查询与同步等待三项；不纳入目标调度及 marker。 |
| 已交付 · GPU marker 插入与同次失败清理 | [B31](checklist-001.md#h02-b31) 覆盖 `InsertGPUMarker`、`ResetMarkers` 及五个启用／已探测状态助手；生产调用、查询归属、状态观察及配置绑定仍见原组 E1/E2。 |
| 已交付 · 呈现排队计量 | [B32](checklist-001.md#h02-b32) 含计数入口、逆序消费、查询、正常回收及三个直属条件／状态助手；止于返回、计数出参、消费状态与 active/free 归属。B31 仅回链，H22 仅作直接边证。 |
| <a id="h02-advance-frame-next"></a>已交付 · 普通帧推进 | [B33](checklist-001.md#h02-b33) 仅计 `AdvanceFrame`；同次帧号和资源生命周期直接边不计，B31／B32 只回链。 |
| <a id="h02-device-unavailable-next"></a>已交付 · 设备不可用 | [B34](checklist-001.md#h02-b34) 仅计 `MarkUnusable`、`CheckDeviceState`；止于 HRESULT、失效与已处理标志、同次通知／资源清理，既有签名与直接边不重计。 |
| <a id="h02-entry-protection-next"></a>已交付 · 普通图形入口保护 | [B35](checklist-001.md#h02-b35) 核四个入口和锁有效性助手；止于深度／线程归属、保护判定及同次配对退出。生产映射与观察留 E1，实际行为位、诊断配置和两架构绑定留 E2。 |
| <a id="h02-buffer-creation-next"></a>已交付 · 顶点／索引缓冲创建 | [B36](checklist-001.md#h02-b36) 核两个原定义，止于同次参数、返回、出参与所有权及失败清理；配对声明和直接边不重计。 |
| <a id="h02-state-block-creation-next"></a>已交付 · 状态块创建与同次交接 | [B37](checklist-001.md#h02-b37) 含 `CreateStateBlock` 及共用管理器的薄入口 `GetResourceManager`；止于创建返回、借用与登记接缝。 |
| <a id="h02-depth-buffer-creation-next"></a>已交付 · 深度缓冲创建与同次表面交接 | [B38](checklist-001.md#h02-b38) 仅 `CreateDepthBuffer`；回收、调用侧回退、包装及归还为直接边，不重计 [B09](checklist-001.md#h02-b09) 或 [B25](checklist-001.md#h02-b25)。 |
| <a id="h02-textured-fan-next"></a>已交付 · 纹理矩形与同次扇形提交 | [B39](checklist-001.md#h02-b39) 核 `RenderTexture`、DUV2 `StartPrimitive`、`EndPrimitiveFan` 和 `FlushBufferFan`；止于 UP 提交与 HRESULT，已审状态与 UP 只回链。 |
| <a id="h02-resource-use-release-next"></a>已交付 · 资源使用、借用与释放 | [B40](checklist-001.md#h02-b40)；使用期记账／作用域、共享缓冲与字形库借用、当前目标解除、释放队列交接分别取证，止于直接助手和同次交接，不展开管理器遍历。 |
| <a id="h02-media-handoff-next"></a>已交付 · 媒体设备与帧交接 | [B41](checklist-001.md#h02-b41)；帧入口止于 `BeginRender` 出参、返回及调用方配对责任；设备入口止于底层指针交接及已定位接收方的引用边。两者独立，不展开媒体生产与消费者本体。 |
| <a id="h02-compose-rects-next"></a>已交付 · 9Ex 字形矩形提交 | [B42](checklist-001.md#h02-b42)；一次 `ComposeRects` 提交与同一 Ex 接口能力读口，止于参数、状态／资源使用及返回。 |
| 已交付 · 线性调色板建立与选中 | [B43](checklist-001.md#h02-b43) 仅计 `SetLinearPalette`（a:4956），P8 选路只作边证，B02 不重计。 |
| 已交付 · 设备标识、分级与类型快照 | [B44](checklist-001.md#h02-b44) 仅缓存 LUID、Tier、HAL／SW 分类四条只读定义；既有能力读口不重计。 |
| <a id="m08-shutdown-handoff-next"></a>已交付 · 硬件关停交接 | 原组证据先落盘并回读后一次结转，静态 Reviewed **净增 2**：[H47a `HwShutdown`](checklist-002.md#h47-shutdown-handoff) 1、[H03a `CD3DDeviceManager::Delete`](checklist-001.md#h03-shutdown-handoff) 1，H47b／H03b 各 0。单一合同止于 D3D／当前及待切换显示集引用归还与加载位；共享判据、配对声明及调用边不计。[H02](#h02-local) 净增 0，仍 124（H02a 88、H02b 36）。H47、H03 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。 |
| <a id="h03-manager-caller-lifetime-next"></a>已交付 · 管理器调用者租期与末次归还 | [四个签名及待证](checklist-001.md#h03-manager-caller-lifetime)落盘回读后一次结转，静态 Reviewed **净增 4**（H03a 4、H03b 0）；含既审 `Delete`，H03 累计 **5**（H03a 5、H03b 0），H47/H02 不重计。止于配对计数、管理锁及归零的同次引用和状态归还。H03 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。 |
| <a id="h03-manager-initialization-next"></a>已交付 · 管理器创建与管理锁生命周期 | [四签名及待证](checklist-001.md#h03-manager-initialization)落盘回读后一次结转，静态 Reviewed **净增 4**（H03a 4、H03b 0），H03 从 5 到 **9**（H03a 9、H03b 0）。仅 `Create`／`Init` 与同合同的构析；既审 `Delete`／租期、H47／H02 均不重计。H03 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。 |
| <a id="h03-d3d-reference-loading-next"></a>已交付 · 管理器 D3D 引用取得、交接与失败清理 | [原组签名及证据](checklist-001.md#h03-d3d-reference-loading)先落盘回读，再一次结转静态 Reviewed **净增 1**（H03a 1、H03b 0），H03 累计 **10**（H03a 10、H03b 0）。声明、三处调用及显示集／注册表直接边不计；H02/H47 不重计。H03 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。[整类余项](#h03-class-remainder)仅归并，不自动领下一入口。 |
| <a id="h03-display-change-handoff-next"></a>已交付 · 显示变化通知与当前／待切换显示集引用交接 | [两条原组勾证](checklist-001.md#h03-display-change-handoff)落盘回读后一次结转，静态 Reviewed **净增 2**（H03a 2、H03b 0），H03 从 10 到 **12**（H03a 12、H03b 0）。只计 `NotifyDisplayChange`、`HandleDisplayChange`；`InitializeD3DReferences` 已入账，声明、宏及跨组直接边不计。设备池迁移和监听只留边界。H03 仍 PendingExpansion，方法分母 Unknown / MethodInventoryIncomplete；E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。 |
| <a id="h03-device-pool-adapter-listeners-next"></a>已交付 · 设备池失效／适配器监听 | [五条原组勾证及待证](checklist-001.md#h03-device-pool-adapter-listeners)落盘回读后一次结转，静态 Reviewed **净增 5**（H03a 5、H03b 0），H03 从 12 到 **17**（H03a 17、H03b 0）。配对声明、恢复通知边、接收侧和既审直接边不计。H03 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。 |
| <a id="h03-available-device-match-next"></a>已交付 · 可用设备匹配、复用与引用归还 | [两条原组勾证及待证](checklist-001.md#h03-available-device-match)回读后一次结转，静态 Reviewed **净增 2**（H03a 2、H03b 0），H03 从 17 到 **19**（H03a 19、H03b 0）。只计 `FindDeviceMatch`、`GetAvailableDevice`；声明、存在性／取得边、位图、共享归还与既审定义不计。H03 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。 |
| <a id="h03-device-acquisition-next"></a>已交付 · 设备取得与呈现参数交接 | [原组可证表与 E1/E2](checklist-001.md#h03-device-acquisition)落盘回读后一次结转：静态 Reviewed **净增 4**（H03a 4、H03b 0），从 19 到 **23**（H03a 23、H03b 0）。仅计取得入口及创建参数、显示模式、呈现参数三个同职责成员；既有 19、创建本体、配对声明及直接边不重计。H03 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。 |
| <a id="h03-new-device-creation-next"></a>已交付 · 新建设备、兼容重试、池登记与创建引用交付 | [既有原组勾证及待证](checklist-001.md#h03-new-device-creation)回读后一次结转：静态 Reviewed **净增 1**（H03a 1、H03b 0），H03 从 23 到 **24**（H03a 24、H03b 0）。仅计 `CreateNewDevice`；配对声明、直接边及既审定义不重计。H03 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。 |
| <a id="h03-software-device-handoff-next"></a>已交付 · 普通软件设备取得与单例引用交接 | [原组勾证及待证](checklist-001.md#h03-software-device-handoff)落盘回读后一次结转：静态 Reviewed **净增 1**（H03a 1、H03b 0），H03 从 24 到 **25**（H03a 25、H03b 0）。只计 `GetSWDevice`；配对声明、H02 包装和既审直接边不重计。续接见[动态索引回链](../../reviews/m01-av/index.md#h03-software-device-handoff-next)。H03 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。 |
| <a id="h03-windowed-hw-device-existence-next"></a>已交付 · 窗口化硬件设备可用性判断 | [原组勾证及待证](checklist-001.md#h03-windowed-hw-device-existence)落盘回读后一次结转：静态 Reviewed **净增 1**（H03a 1、H03b 0），H03 从 25 到 **26**（H03a 26、H03b 0）。只计 `DoesWindowedHwDeviceExist`；加载、合参、空出参匹配及实际调用方判断／归还只作边证，不计取得或创建。[动态索引](../../reviews/m01-av/index.md#h03-windowed-hw-device-existence-next) · [职责余额](#h03-class-remainder)。H03 仍 PendingExpansion，分母 Unknown / MethodInventoryIncomplete；E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。 |
| <a id="h03-format-helpers-next"></a>已交付 · 窗口化目标格式选择与显示格式检查 | [原组两条勾证及待证](checklist-001.md#h03-format-helpers)回读后一次结转：静态 Reviewed **净增 2**（H03a 2、H03b 0），H03 从 26 到 **28**（H03a 28、H03b 0）。仅计 `ChooseTargetFormat`、`CheckDisplayFormat`；既审成员、声明与直接边不重计。E1/E2 待证，正式门不动，四格 NotRun，Stage3=GlobalLocked。[动态索引](../../reviews/m01-av/index.md#h03-format-helpers-next) · [局部余额](#h03-class-remainder)。 |
| 独立共享配置与索引余额（未排程） | `DBG==1` 创建失败跟踪（b:54–59、a:4760–4771）与 `IsPureDevice`（b:604–606），以及 `DBG_STEP_RENDERING` 保存／恢复（a:4978–5067），各按实际配置隔离；`DrawBox`（a:5082）按普通绘制合同另核，不并入配置。未复核能力内联、宏／自由函数及同文件其它类型仍留原归属；本表不是方法分母。 |

余包只做职责归并和去重，不逐入口排程、不预勾或预记；调度只认[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。

<a id="h03-class-remainder"></a>
H03 现行局部账以[格式自由函数结转](#h03-format-helpers-next)为准：类成员 26、自由函数 2，合计 28 个静态 Reviewed（H03a 28、H03b 0）。[窗口化硬件设备存在性查询](#h03-windowed-hw-device-existence-next)已交付，不再作为续接。其他支持余项未领取；H03 仍 PendingExpansion、分母 Unknown / MethodInventoryIncomplete，E1/E2 与正式子门不关闭。已交付定义只回链，不重计。[H02 完整剩余盘点的首轮有限窗口](h02-remainder-inventory.md)已交付；下一窗口见[唯一续接](../../reviews/m01-av/index.md#h02-complete-remainder-next)，未领取。

<a id="h02-present-pilot"></a>
### 试点一：H02 一次有界呈现链

本次唯一串行领取已交付：[B29 逐签名与验收判据](checklist-001.md#h02-b29) · [原队列 H02](../../plans/m08-device/queue-001.md#L13) · [主账结转](#h02-local) · [动态入口](../../reviews/m01-av/index.md#stage2-evidence-blocker)。仅 H02a `Present` 及三条本地直达处理；止于原生交换链、包装 DC 借还、`MarkUnusable`、`InsertGPUMarker` 调用接缝。不重审既有 66 项，不展开节拍／排队、通用失效或跨组本体。

执行记录：本包实际再委派 0 次；落盘组账后回读，主账结转及入口回链后各回读一次，同一已写片段不重复回读。四个签名均已落盘；生产路由、配置、实际绑定和运行观察未交付，留 E1/E2。仅改审计文档，未执行或复现。

<a id="m08-shared-context-pilot"></a>
### 试点二：M08 呈现调用方与交换链 DC 借还轻量组合

本轮授权分两包串行落实本段，不改既有[试点一／H02 B29](#h02-present-pilot)。共用判据：① 记录本次呈现矩形／脏区与链、后备面身份；② 记录 DC 成功借出、交回与失败时的清理责任；③ 分列未提交、成功状态与失败 HRESULT／状态变化，区分静态判据和未核实运行结果。各定义留原 owner，配对声明、重复调用及边证不计。

| 顺序 | 本地结转 |
|---|---|
| 包一 · 呈现调用方 | [H42](checklist-002.md#h42-present-caller)：有限 Reviewed 2（H42a 2、H42b 0）；生产路由与运行待证。 |
| 包二 · 交换链 DC 借还 | 已有限交付并回读：[H15 普通链](checklist-001.md#h15-dc-pilot) 3（H15a 3、H15b 0）＋[H16 软件 DC](checklist-001.md#h16-dc-pilot) 2（H16a 2、H16b 0）；[共用可判合同／待证](checklist-001.md#h15-h16-dc-contract)。 |

本轮包二一次结转，**净增静态 Reviewed 5**；包一 H42 的 2 个是既有底账，净增 0，定义未重审、未重计。不可用局部计数推完整方法分母。H02 只回链，不新增、不重计。H46 的 HWND 转发、H68 输出接缝、H22 marker、H03 设备管理器、外部 API 只留边界。撤销旧键如需记边只标[归属待核](../../inventory/reconciliation/part-02-m05-m08.md#L76)，不恢复或迁账。各组仍 PendingExpansion，完整分母未知；正式门不动，四格（x86/x64 × 原生/托管）均 NotRun，Stage3=GlobalLocked。

执行小结：试点二原先按 H42、H15/H16 分次结转，包一已在账、包二未写时形成中间状态，需重对原组、主账与入口，排程表也会滞后于组证据。本轮先写并回读包二原组，再合并结转，不逐组更新调度，不补计 H42。下包仅在[唯一续接入口](../../reviews/m01-av/index.md#stage2-evidence-blocker)登记，未领取。未采集可比耗时，不作节省工时结论。

## 历史创建调度边界

本轮唯一C08，仅创建本索引与六份组页并全部写后回读；不读取源码或领取方法，不改其他审查勾选。创建后继为C09 M09，未启动；审查唯一续接仍为M01-B004，另派串行。全部13模块阶段二达门前第三阶段全局锁定，达门后仍须独立授权。未子委派、未终端/脚本/运行/构建/测试/发布、未源码审查修改、未整理artifacts。
