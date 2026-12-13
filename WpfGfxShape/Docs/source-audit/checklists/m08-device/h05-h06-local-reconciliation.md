# M08／T／C3：H06 尾部支持与 H05/H06 有限对账

<a id="h06-tail-support"></a>

## H06 文件尾条件绑定及编译／诊断支持

本轮只回读审计文档，不重新读取源码、配置或发射实现。a/b 为 [H06a/H06b](../../inventory/m08-device/files-001.md#L24-L25)。下表合并既有[画刷选择](h06-painter-brush.md)、[绑定证据](h06-painter-draw.md)和[文件尾定位](h06-painter-vertex.md)。`b:117–125` 是模板声明、别名和成员声明的共同窗口；`a:678–687` 是 PREfix 注记和初始化窗口，至 `a:691` 未登记后续显式方法。

| `sc_pfnDrawRectangle_` 声明后缀（b:118–124） | `a` 初始化行：`TDrawRectangle` 参数 | `Paint` 选择行（a） |
| --- | --- | --- |
| `CVertM1_1Pass` | 682：`CVertM1`／`CRenderFan1Pass` | 129–130：实色灰度 |
| `CVertBM_1Pass` | 683：`CVertBM`／`CRenderFan1Pass` | 142–143：纹理灰度 |
| `CVertM3_1Pass` | 684：`CVertM3`／`CRenderFan1Pass` | 121–125：非 PS2.0 实色 ClearType |
| `CVertBM_3Pass` | 685：`CVertBM`／`CRenderFan3Pass` | 137–138：纹理 ClearType |
| `CVertM1_CT_1Pass` | 686：`CVertM1_CT`／`CRenderFan1Pass` | 121–125：PS2.0 实色 ClearType |

五路汇合到 `Paint` 的同一成员函数指针调用（a:210–221，[循环与收尾](h06-painter-loop.md)）。既有证据表明 `#ifndef _PREFIX_` 只包围五个初始化，不包围模板定义；定义了 `_PREFIX_` 时不能用这五个初始化证明替代绑定或生产路径。两条 BM 绑定共享顶点定义；M1_CT 的继承填充不另计。声明、静态数据绑定、模板实例、宏与外部直接边均不造方法键，既审 `Paint`、策略和顶点定义不重计。

| 支持边 | 已有文档所证／仍待证 |
| --- | --- |
| H06 `Paint` a:165–183 ← `d3dlog.h:21–31` | [循环证据](h06-painter-loop.md)把 `D3DLOG_ENABLED` 关联到重建与复用计量，区分 `DBG` 编译门和 `tagD3DLog` 运行时门。重建计量先于验证，不能代替成功计数；有用面积更新不受日志门控。当前包含来源和有效宏、日志标志值仍待证。`d3dlog.h` 是旧直接引用；[物理对账](../../inventory/reconciliation/part-02-m05-m08.md#m08原悬空项完整集合与最小修订)已撤下悬空 H09a/b，不恢复 ID 或推断替代路径。 |
| H25 `hw.vcxproj:66` → H06a；H23 `hw.h:89` → H06b | 既有[续接定位](../../reviews/m01-av/index.md#m08-h06-painter-support-next)分别登记编译项与聚合头入口；[H25 共享配置](index.md#h25-support-local)只作既有声明背景，本轮未重新核源码。以上是声明接线定位，不是有效配置或实际消费者证据；H23/H25 原归属与 H78/H79 既有支持归属不变。待证包括有效项目项与导入覆盖、包含路径、`_PREFIX_`／`DBG`／`D3DLOG_ENABLED` 的逐配置来源及生产绑定。 |

<a id="h05-glyph-tank-review"></a>

## H05 `CD3DGlyphTank` 普通定义实证

仅覆盖此类的普通显式定义。a/b 沿用 [H05a/H05b 物理归属](../../inventory/m08-device/files-001.md#L22-L23)，分别是 [`d3dglyphbank.cpp`][tank-cpp] 和 [`d3dglyphbank.h`][tank-header]。以定义起始签名行作键；b:97–103、106–118、138–143 仅配对声明。b:146 的 `GetPerfMeterTag` 在 `#if PERFMETER` 内，不计；字段、分配宏、隐式成员与基类定义不另计。

**持有、复用、释放（五键）**

- a:643–674 `CD3DGlyphTank(IDirect3DTexture9*, IDirect3DSurface9*, UINT, UINT, IMILPoolManager*)`：分别对纹理和表面 `AddRef`，保存宽高与倒数，再初始化资源。游标、计量和链指针的初始清零依赖类的 `DECLARE_METERHEAP_CLEAR`（b:95），构造体中没有对应赋零语句。
- a:836–854 `void InitResource(IMILPoolManager*)`：以宽×高为资源大小传给 `CD3DResource::Init`；源码注记列举 A8/L8/P8 的每像素一字节假设，不证明实际设备选择。
- a:687–701 `CD3DGlyphTank* StubifyForReuseAndRelease()`：仅在旧包装有效时尝试以同一纹理、表面、尺寸和管理器构造新包装；新包装按构造路径取得自己的底层引用，不继承旧游标或负载。无论是否得到新包装，都对旧包装执行 `DestroyAndRelease`；无新包装则返回空。不等同于无条件立即删除旧包装。
- a:869–881 `void ReleaseD3DResources()`：断言资源已失效或包装引用为零，并核对有效标志；先对表面槽、后对纹理槽调用 `ReleaseInterface`。调用约束见本体注记和 b:142–143；不以此证明外部设备串行化。
- b:104 `~CD3DGlyphTank()`：直接调用上述释放回调。管理器使底层资源失效与最后一个包装引用归还分别记账，不将二者视为同一时点。

**矩形分配与计量（五键）**

- a:713–766 `HRESULT AllocRect(UINT, UINT, POINT*)`：尺寸超出整 tank 立即返回 `E_FAIL`。优先尝试当前横带；余宽足够、带高不足但剩余高度足够时，按源码中的严格面积比较决定是否扩高。若当前带不能放置，先关闭它并推进 Y，再试新带；新带高度不足也返回 `E_FAIL`，但不撤销已关闭的带。两处成功均写位置、推进 X、增加矩形面积并返回 `S_OK`；两个失败出口均不写位置。
- a:787–824 `void FreeRect(UINT, UINT, POINT)`：矩形右边等于当前 X 且 Y 等于当前带 Y 时回退 X，X 归零则清带高，并走 `ReclaimLoad`；其他位置不回退游标，只走 `SubLoad`。临时 tank 只持一块时，这一尾部规则使首带恢复为空；此方法不释放包装引用。
- b:152 `void AddLoad(UINT)` 增加峰值计数；b:153 `void SubLoad(UINT)` 用 `InterlockedExchangeAdd` 增加损失计数；b:154 `void ReclaimLoad(UINT)` 减去峰值计数。以前述方法体为准，不把 b:177–184 的注记视为三路都用原子更新的证明。

**访问器与跨帧状态（十二键）**

- b:124 `IDirect3DTexture9* GetTextureNoAddref() const`、b:125 `IDirect3DSurface9* GetSurfaceNoAddref() const`：各返回对应裸指针槽，不另取引用、不检验有效性；借用不延长底层对象寿命。
- b:126 `float GetWidTextureRc() const`、b:127 `float GetHeiTextureRc() const`：分别读构造时保存的宽、高倒数。b:157 `UINT GetHeight() const` 读总高；b:158 `UINT GetFilledHeight() const` 返回当前 Y 加带高，不是矩形面积。
- b:128 `UINT GetLoad() const` 返回峰值减损失；b:129 `UINT GetPeakLoad() const`、b:130 `UINT GetLostLoad() const` 分别读取两个计数。
- b:132 `UINT GetUsefulLoad() const` 取当前帧与前一帧面积的较大值；b:133 `void NewFrame()` 将当前帧移至前一帧并清当前帧，不动矩形负载；b:134 `void AddUsefulArea(UINT)` 只向当前帧累加。

**直接边只回链。** [bank 分配与回收](index.md#h05-glyph-bank-allocation-local)保持原计数：a:515–548 的创建方为包装取引用并归还自己的临时 COM 引用；a:229–270 的复用方先摘旧项，收到新包装才 `AddRef`，高度不足则销毁再走创建。a:133–135 为持久链滚动帧计量，a:619 用损失与峰值判断回收，a:236–245 用有用面积选复用对象；两类计量不可互换。a:330 借出目标表面用于上传。[子字形取得与归还][tank-run]在分配后 `AddRef`，失败或脱离时先 `FreeRect`、再 `Release` 并清槽。[绘制消费](h06-painter-loop.md)只回链纹理借用和有用面积累加。借用边、调用方、管理器生命周期与原 bank 证据均不再计。

**待证（M08/H05）。** 保留生产绑定、设备串行化与失效时借用寿命、有效诊断配置、双架构 ABI、托管所有权／HRESULT 等价与验收。不据既有 realization 委托判定等价或缺实现。验收留待观察：同带／换带与空间不足，尾块／非尾块回收，复用时新旧包装引用交接与借用寿命，帧用量滚动和设备失效后的重建。未运行。其余类、条件定义和 H06 不并入此包。

[tank-cpp]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dglyphbank.cpp#L643-L881
[tank-header]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dglyphbank.h#L92-L205
[tank-run]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dglyphrun.cpp#L56-L137

<a id="h05-h06-difference"></a>

## 有限显式定义差集与待证

按既有物理文件和签名行键对账；余键定位不视为已逐签审查。`CD3DGlyphTank` 证据先落盘并回读，再在本表一次结转；原 b `{124–134}` 定位窗口的 b:131 是空行，不是定义键。差集只适用于已记窗口，不能外推到完整方法分母。

| 范围 | 已结转 known／原生静态 Reviewed（各） | 已定位普通显式余键（不计） |
| --- | --- | --- |
| H05 `CD3DGlyphBank` | **15**：a `{52,87,128,160,315,418,490,562,609}`；b `{250,251,252,253,255,285}` | a `∅`；b `∅` |
| H05 [`CD3DGlyphTank`](#h05-glyph-tank-review) | **0 → 22**：a `{643,687,713,787,836,869}`；b `{104,124–130,132–134,152–154,157–158}` | a `∅`；b `∅` |
| H05 [`CD3DGlyphBankTemporarySurface`](methods-h05-temporary-surface.md#h05-temporary-surface-review) | **0 → 7**：a `{893,918,932}`；b `{52,53,54,56}` | a `∅`；b `∅` |
| H06 绘制器及本文件模板／顶点窗口 | **20**：a `{24,29,44,238,275,313,396,423,453,511,553,566,580,598,617,641,664}`；b `{92,93,94}` | 已登记窗口 a `∅`；b `∅`；文件尾五条条件绑定不是显式方法 |

H05b `{66,146}` 分别是暂存表面、tank 的 `PERFMETER` 条件余项，独列且不计。上表新增键与原 bank 键、当前余键无交集；逐签证据与新增键双向一致。H05 的暂存内存借用由 H05b `{255}` 独占，H06 消费边只回链。前次仅文档对账净增 0；此次 [tank 结转](index.md#h05-glyph-tank-local)仅增方法 **22**，文件和新确认问题净增 **0**。局部 known／原生静态 Reviewed 各：bank **15 → 15**，H05 **15 → 37**（a **9 → 15**、b **6 → 22**），H06 **20 → 20**，T 两组局部小计 **35 → 57**。

暂存表面[七键实证](methods-h05-temporary-surface.md#h05-temporary-surface-review)先落盘并回读，再按[权威账](index.md#h05-temporary-surface-local)一次结转。七键与 bank／tank 原 **37** 键无交集。局部 known／原生静态 Reviewed 各：H05 **37 → 44**（a **15 → 18**、b **22 → 26**），H06 **20 → 20**，T 两组 **57 → 64**；原物理文件及新确认问题净增 **0**。H05 已定位普通显式余键全部为空；已定位余项仅上述两条条件定义和声明、宏及配置等支持边界，不外推到正式分母。

- **M08/H05：** 生产绑定、设备串行化、失效与借用寿命、帧末回收、有效诊断配置、x86/x64 ABI、HRESULT／所有权及验收仍待证。条件与支持留原账，不另派 H05 普通包。
- **M08/H06：** 五路选择在实际配置中的绑定、顶点布局／步长、单／三遍与状态恢复、验证失败及提交失败的清理、HRESULT／所有权、候选映射与运行验收仍待证。现有托管委托线索不证明等价，也不证明缺实现。
- H05/H06 保持 `PendingExpansion`、候选映射 `NeedsEvidence`；组子门、T、M08 和全局正式门不勾。正式分母 `Unknown / MethodInventoryIncomplete`，x86/x64 × 原生/托管四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="h05-h06-static-closure"></a>

## 硬件文字整组覆盖矩阵

| 原组 | 差集核对 |
| --- | --- |
| H05 | 上表 bank/tank/暂存面全部 44 个普通键对账；[b65–70](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dglyphbank.h#L65-L70) 暂存面的 `PERFMETERTAG GetPerfMeterTag() const` 返回 `D3DResource_GlyphBankTempSurface`，[b145–150](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dglyphbank.h#L145-L150) tank 同名体返回 `D3DResource_GlyphTank`，各归自身类、不改槽或寿命。两个现已静态核对的条件体仅单列支持，不抬普通计数。计量、分配、聚合声明按原物理键保留。 |
| H06 | 上表覆盖构析、绘制入口、循环、顶点及单遍/多遍 20 键。a165–176 只在 alpha map 无效时按 `D3DLOG_ENABLED` 统计再生、像素、持久和淘汰，不代替 `ValidateAlphaMap` 或改变其 HRESULT。a681–687 在非 `_PREFIX_` 情形接五条成员函数指针（普通、混合、三路纹理、三遍及 ClearType），属于已有模板选择而非五个手写方法；读至 691 未见尾体。 |

两组本地静态差集为空，64 个既有普通键不重计；不判实际模板展开、设备寿命或运行结果。
