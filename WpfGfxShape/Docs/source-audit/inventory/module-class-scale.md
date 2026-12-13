# 13 模块 class/struct 粗盘点账

范围以[独占物理归属](ownership.md)和[原始根对账](root-reconciliation.md#各模块实际分母与分片)为准。`R` = `src/Microsoft.DotNet.Wpf/src/WpfGfx/`。仅计官方源码定义，不计移植候选；本账是调度依据，不是正式覆盖率。revision/dirty/hash 未知。

具名 `class`/`struct` 以命名空间、外层类型和类型名（模板区分实际定义）去重；原模板有定义体算一项，不计模板参数、显式实例化或使用。仅前置、友元、注释与成员函数定义不计类型；条件分支同一类型只计一次并记条件；匿名结构体单列，以物理文件和声明行定位。自由函数、构建/数据/调试支持等另列为调度切片，不进入类数。行首和宽口径搜索用于找候选，不以命中行数作计数；只计有定义体或既有类型页明确记录定义体的项。

| 模块 | 独占范围（相对 R） | 确认：手写显式具名 | 未决候选/其他显式 | 宏生成类型 | 生成文件类型 | 已核范围与剩余 |
|---|---|---:|---|---|---|---|
| M01 AV | `core/av/**` | **约 50**；已核 ≥10；排程 45–55 | 具名 C++ `class`/`struct`；2 个 `interface`、2 个匿名 struct 及已登记 lambda 单列 | 另见 2 个显式接口宏入口；展开总量未知（含 WPP） | 未知：含 `.tmh` 产物，未读产物 | [85 文件独占范围分窗](#m01-av)；候选未逐体核验 |
| M02 合成 | `core/uce/**` | **约 59**；已核 ≥7；排程 55–65 | 2 个 `interface` 定义候选与 1 个无标签成员 struct 单列 | 未知 | ≥1 个生成 class（`CResourceFactory`） | [91 文件独占范围分窗](#m02-uce)；候选未逐体核验、生成形式未穷尽 |
| M03 资源 | `core/resources/**` | **约 100**；已核 ≥11；排程 90–110 | 资源头及嵌套候选未逐体复核；生成 `_Data` 不混计 | 未知；已见分配宏不另计类 | 55 个已提交生成 struct（4 个 `*_generated` 文件的显式类型口径） | [201 文件宽筛；8 个手写头已核](#m03-resources)；已提交生成区已核，其余手写候选未逐体盘点 |
| M04 几何 | `core/geometry/**` | **约 106**；已核 ≥6；排程 100–115 | `interface` 2 项另列；候选未逐体复核 | 未知 | 未知 | [60 文件全树分窗](#m04-geometry)；宏和生成产物未查 |
| M05 软件光栅 | `core/sw/**`、`common/scanop/**` | **约 93**；已核 ≥4；排程 85–100 | 两支主窗无截断提示；特殊宣告写法未系统补筛 | 未知 | 未知 | [74 文件双分支主窗](#m05-raster)；候选未逐体复核 |
| M06 效果 | `core/fxjit/**`、`common/effects/**` | **约 130**；已核 ≥2；排程 115–150 | SDK 兼容布局和指令参数族按支持处理，不混入主类估数 | 未知 | 未知 | [136 文件范围分窗](#final-module-estimates)；支持窗有截断，未报总量 |
| M07 字形 | `core/glyph/**` | **粗总数 10**（10 个显式具名 class，含条件定义） | 全树词法命中已判；外部声明不入账 | 未知；本地性能宏只建对象 | 物理清单未发现已提交生成文件；构建产物未知 | [13/13 物理文件的全树宽筛](#m07-glyph)；未展开包含树/预处理 |
| M08 硬件设备 | `core/hw/**`、`common/DirectXLayer/**` | **约 210**；已核 ≥6；排程 190–230 | HLSL 和无标签 struct 单列；有独立定义的模板特化按职责计 | 未知 | 未知；存在 `Shaders.h/.rc` | [197 文件双分支主窗](#m08-device)；候选未逐体复核 |
| M09 渲染目标 | `core/targets/**`、`core/meta/**` | **粗估 22** 个显式具名（本账已核 ≥13） | `MetaData` 内 2 个匿名 struct 单列；其余候选不在本次类型对账内 | 未知；已见调试基类/字段宏不另计类 | 未知，未核生成来源/产物 | [两支初筛与 M10 类型补核](#m09-targets)；不是完整逐体盘点 |
| M10 ABI | `core/api/**`、`core/dll/**`、`core/control/**`、`include` 其余（剔除 `Generated/`、`processed/`） | **约 80**；已核 ≥4；排程 70–90 | `.w` 输入及接口宏不计；`Generated`、`processed` 归 M12 | 未知 | 未知 | [70 文件范围分窗](#final-module-estimates)；未逐体验证来源 |
| M11 基础设施 | `core/common/**`、`core/regkeys/**`、`common/DynamicCall/**`、`common/shared/**`、`shared/**` | **约 155**；已核 ≥5；排程 140–175 | 模板参数、重复条件分支及宏形参另排除 | 未知 | 未知 | [229 文件五支宽筛](#final-module-estimates)；非常规声明未穷尽 |
| M12 生成 | `codegen/**`、`tools/**`、`include/Generated/**`、`include/processed/**` | **约 95**；已核 ≥4；排程 85–110 | 只估工具/生成器手写实现；模板文本、测试样例及生成部分不重复计 | 未知 | 已核 ≥9 个生成 struct，总量未知 | [手写工具范围宽筛](#final-module-estimates)；[生成区仅有限初盘](#m12-generated) |
| M13 支持 | `DbgXHelper/**`、`exts/**`；`R`、`core`、`common` 各自直属文件 | **约 31**；已核 ≥4；排程 25–35 | 调试实现计，直属构建支持不计；不含 `core/common/**` | 未知 | ≥1 个生成 struct（`MILCOMMAND`），总量未知 | [45 文件范围两支宽筛及直属清单](#final-module-estimates) |

粗总数/粗估只适用于标明的显式源码口径，不含未知宏、构建生成物或配置展开；`≥` 是已确认下界，不是完整分母。类型数量不改变方法 Reviewed、映射、问题或验收状态。

<a id="m01-av"></a>
## M01：`core/av` 85 文件粗估与已有类型页

按[独占文件对账](root-reconciliation.md#各模块实际分母与分片)覆盖整个 `core/av`。分窗查行首无分号候选、带分号及宏定义行、其余位置和接口拼写；各窗无匹配截断提示，保留下一行才开 `{` 及继承列表跨行的候选。主窗 50 条高置信具名候选，含 `avloader.cpp:29` 的 `CAVLoaderInternal` 和嵌套类型；分号窗仅见前置，不增加定义。候选折算为 **约 50**，排程可按 **45–55** 预留。这个区间是预留容量，不是统计误差或证实上下界：未逐体排除块注释伪命中，也不保证各种修饰符、宏或生成形式无漏项。

`ClockWrapper.h:24` 的 `RenderClock`、`internal.h:27` 的 `IMediaDeviceConsumer` 是以 `interface` 拼写的定义；`internal.h:35,72` 是带定义体的接口宏入口。四项均另列，不混入 50。`wmpstateengine.cpp:2144,4229` 的两个 `static const struct` 候选无具名类型标签，另列。

- [001/F012–F013](m01-av/types-001.md#非定义与声明登记不重复类型分母)：`CompositionNotifier`（`CompositionNotifier.h:24`）。
- [002/F019–F020](m01-av/types-002.md#类型定位)：`CEventProxyDescriptor`、`CEventProxy`（`eventproxy.h:29,51`）；两个匿名 lambda 闭包另列，不计显式结构类型。
- [003/F060–F061](m01-av/types-003.md#定义声明宏及配置闭包)：`CStateThreadItem`、`CStateThread`（`StateThread.h:29,88`）。
- [B01/F045–F046](m01-av/types-b01.md)：`Optional<T>`、`OptionalString`、`PlayerState`（`playerstate.h:44,76,115`）；不计 `ActionState::Enum` 和 `Optional<double>` 实例。
- 上列 5 class + 3 struct，加本轮核体的 `avloader.cpp:29` `CAVLoaderInternal`、`ClockWrapper.h:34` `TimerWrapper`，已确认下界 **10**。分配宏只生成成员方法，不增加类；WPP 仍未知。51 组和 1026 个方法键均不作类型分母。

<a id="m02-uce"></a>
## M02：`core/uce` 91 文件粗估

按[独占文件对账](root-reconciliation.md#各模块实际分母与分片)覆盖整个 `core/uce`。把行首定义候选拆为名称首字母 A–M 和其余（含 `__declspec`、无标签 typedef）；另搜非行首、接口与同一行含 `{` 和 `;` 的形式，避开原样本的文件返回上限。本轮各窗无匹配截断提示：A–M 窗 55 条中扣两处块注释（`clientchanneltables.cpp:18`、`handletable.h:57`）及 1 个已确认生成类型，剩 52；其他窗补 7 个具名候选，含无标签但有唯一 typedef 名的 `CMilSlaveGlyphCache::AnimatingGlyphRunCallbackRequest`。两个 `interface` 定义候选与 `resslave.h:293` 无标签成员 struct 单列。两个作用域内同名的 `HANDLE_ENTRY` 不合并。

手写显式具名 **约 59**，排程可按 **55–65** 预留；区间不是严格上下界，未核体、特殊写法和未识别的生成来源仍可能改变估数。确认下界 **7**：前期样本 5 项，另核 `handletable.h:75` `HANDLE_TABLE`、`glyphcacheslave.h:87–90` `AnimatingGlyphRunCallbackRequest`。`generated_resource_factory.h:8,18` 明示生成并定义 `CResourceFactory`，归 M02 生成列，不移 M12；同名 `.cpp` 与 `generated_process_message.inl` 不从文件数推定类型数。

<a id="m07-glyph"></a>
## M07：`core/glyph/**`

递归目录 13 条物理路径，与[文件清单](m07-text/files-001.md)吻合。全树宽筛 `class`/`struct`、接口宏及本地宏定义，未达文件返回上限、无命中截断标记；按定义体与限定名去重并排除声明后，得模块调度粗总数 **10**，其中无显式条件包裹 3 项、条件定义 7 项。无显式 struct 候选；不把配置是否启用或预处理生成量算入。确认定义：

- `baseglyphpainter.h:58` `CBaseGlyphRunPainter`；`baseglyphrun.h:28` `CBaseGlyphRun`；`GlyphRunCore.h:43` `CGlyphRunStorage`。
- `BitmapDbgIO.h:52,89,134,182`：`CFileReader`、`CFileWriter`、`CBitmapReader`、`CBitmapWriter`，均在 `BITMAP_IO` 下；调试支持用途不抹掉实际定义。
- `perf.h:64,111,170`：`CPerfAcc`、`CPerfAcc::CDumper`、`CPerfMeasure`，均在 `ENABLE_SIMPLE_PERF` 下；`DeclarePerfAcc`、`MeasurePerf` 生成对象而非类定义，不重复计入。条件是否在产物启用未证。
- `CGlyphRunRealization` 的两处前置、`CContextState`、`CMILGlyphRun`、`CSWGlyphRun`、`CSWGlyphRunPainter`、`CGlyphRunResource` 等前置，以及 `friend class`、注释均剔除；包含文件不转移 owner。工程与聚合/PCH、性能支持另列，不据此关闭任何支持门。

<a id="m03-resources"></a>
## M03：`core/resources` 201 文件粗估及生成边界

全树主窗查行首 `class`/`struct`（允许跨行体和继承列表），将 `CMil…_Data` 生成定义独立分窗；主窗无命中截断提示。分号窗用于识别前置，不能把 `resources_generated.h` 的前置计入。由约百条显式具名候选折算为 **约 100** 个手写类型，排程 **90–110**；确认下界仍是下列 11 项。非惯常宣告、未识别生成来源和宏展开未知；排程区间是容量预留，不是统计误差或证明上下界。

- `BitmapCacheBrush.h:23` `CMilBitmapCacheBrushDuce`、`BitmapCacheMode.h:20` `CMilBitmapCacheDuce`（[Q05 既有方法证据](../reviews/m03-resources/q05-bitmap-cache-mode.md)）；生成的成员实现不使这两个类型重复计数。
- `BrushContext.h:37` `BrushContext`；`BrushIntermediateCache.h:36,50` `CachedBrushRealizationState`、`CBrushIntermediateCache`；`BrushIntermediateRealizer.h:42` `CBrushIntermediateRealizer`。
- `BrushRealizer.h:40,143,204` `CBrushRealizer`、`CBrushResourceRealizer`、`CImmediateBrushRealizer`；`BrushTypeUtils.h:23` `CBrushTypeUtils`（[Q13 既有证据](../reviews/m03-resources/q13-brush-type-utils.md)）。
- `d3dimage.h:16` `CMilD3DImageDuce`：仅核类型定义开头，回挂 [Q18 既有签名证据](../checklists/m03-resources/methods-q18.md)，不领取组末对账、不增加 Reviewed。
- 已提交生成区：`data_generated.h:8–618` 分段证实 **55 个互异 `CMil…_Data` struct 定义**，按 `CMil` 后首字母 A–G/H–P/Q–Z 交叉数为 20/17/18，覆盖先前的 7 项，不叠加。`resources_generated.h:8–32` 通读至 EOF，18 条 `class` 都是前置。`marshal_generated.cpp`、`renderdata_generated.cpp` 在递归类型行首/前置搜索中未命中定义，成员实现不另建类型；该零命中只适用显式词法口径，不表示全文审查、宏展开或构建生成物已证。已提交的四个 `*_generated` 文件至此完成粗盘点；其他生成方式、宏与手写范围仍未穷尽。

<a id="m09-targets"></a>
## M09：`core/targets` 与 `core/meta`

对[根对账的 33 个文件](root-reconciliation.md#各模块实际分母与分片)所在两支做全树词法宽筛（`class`/`struct` 和常见接口宏），本轮未达上限、无命中截断标记。排除注释、前置、友元、模板参数及显式实例化；两支得到 8 + 14 个具名定义或高置信候选，调度粗估 **22**（已核体 11）；2 个匿名 struct 另列。22 是显式源码的候选折算，不是预处理结果或严格上界。

- `core/targets` 行首候选逐体核出 **8 class**：`BaseRT.h:24` `CBaseRenderTarget`；`BaseSurfRT.h:35,49,61` `ISteppedRenderingSurfaceRT`、`ISteppedRenderingDisplayRT`（两项受 `DBG_STEP_RENDERING` 控制）、`CBaseSurfaceRenderTarget<T>`；`RTLayer.h:40,97` `CRenderTargetLayer<TBounds,TTargetSpecificData>`、`CRenderTargetLayerStack<TBounds,TTargetSpecificData>`；`ShapeClipperForFEB.cpp:158` `CSnappingTask`；`ShapeClipperForFEB.h:47` `CShapeClipperForFEB`。前置 `C...Stack`、`CD3DSurface`、`CSnappingFrame` 不重计。非行首写法和宏展开未系统穷尽。
- `core/meta` 已核 `metaadjustobject.h:35` `CAdjustObject<TAdjustor>`、`metart.h:35` `MetaData`，另有 `MetaData` 内第 58、74 行的两个匿名 struct，独立记位置但不进具名下界。`CMetaRenderTarget` 体的开头也已在 `metart.h:86–90` 确认，计入具名 class。其余初筛候选包括桌面/HWND 目标、dummy 的两个类型、clip/bitmap/bounds/transform 调整器、矩阵包装、meta bitmap 目标及 iterator。类型模板只计定义，友元、typedef 的类型实例以及条件宏注入的基类/字段不计。
- M09／M10 [本次实核](../checklists/m09-targets/m10-adjust-transforms.md#m10-adjust-transforms-evidence)将上述候选中的 `metaadjusttransforms.h:37–57` `PVariantInMultiOutSpaceMatrix`、`:71–103` `CAdjustTransform` 转为已核，故本账确认下界从 11 到 13、粗估 22 不变。不借此对账其他候选，不改变方法分母或验收。

<a id="m04-geometry"></a>
## M04：`core/geometry` 60 文件粗估

从 60 文件独占范围重做行首无分号主窗，容纳声明头与 `{` 跨行的定义。主窗无命中截断提示，约 **106** 个具名 C++ 候选，排程 **100–115**；确认下界 **6**。补窗检出 `GeometrySink.h:39,151` 两个 `interface` 候选，单列。补窗在聚合头 `geometry.h` 截断，另读全文确认溢出项为前置声明，未补加类；文档、友元与前置均不计。排程区间不是统计误差或严格边界。

- `AnimationPath.h:39,53,237`：`CAnimationSegment`、`CAnimationSegment::CSquaredSpeedDerivative`、`CAnimationPath`；`area.h:25`：`CArea`；`AxisAlignedStripClipper.h:49`：`CAxisAlignedStripClipper`。
- `bezier.cpp:145`：`_BEZIERCONTROLS` 结构体，`BEZIERCONTROLS` 是同一定义的别名。其他候选（如 `bezier.h`、`Boolean.h`、`CompactShapes.h`）未逐体核验，估数不是正式分母；`CAnimationPath` 中分配成员宏不另计类型。

<a id="m05-raster"></a>
## M05：`core/sw` 与 `common/scanop` 74 文件粗估

按独占两支各自搜索行首 `class`/`struct` 非分号候选，容纳跨行定义；两支未达文件返回上限、无命中截断提示。`core/sw` 约 66 个，含 `CScanPipelineRendering::Builder2` 等具名内层类型；`common/scanop` 约 27 个，合计 **约 93**，排程 **85–100**。确认下界仍是 [`scanoperation.h` 的 4 项](#remaining-module-samples)。未逐体判条件、特殊声明或生成来源；不把区间当统计误差或严格边界。

<a id="m08-device"></a>
## M08：`core/hw` 与 `common/DirectXLayer` 197 文件粗估

按独占两支各自全树搜索行首 `class`/`struct` 非分号候选，容纳跨行体和限定名；两支搜索无截断提示。`core/hw` 去掉 `.fx` 中约 8 条 HLSL 结构体声明和无标签 struct 后，具名 C++ 候选约 160；`common/DirectXLayer` 约 45 个（D3DX9、接口层、XMath），不同后端有独立定义的特化按各自限定名计，不将模板实例化算作定义。合计按 **约 210** 调度，预留 **190–230**；已确认下界包括 [`D3DDeviceManager.h` 的 4 项](#remaining-module-samples)和 [H01b 的 `CDeviceBitmap`、`CDeviceBitmap::DeviceBitmapInfo`](../checklists/m08-device/methods-h01.md#h01-source-lifetime)；前置声明不计。B01–B02 不增类型数，[两类本地已审与余项](../checklists/m08-device/methods-h01.md#h01-class-remainder)不用于改变模块估数。`Shaders.h/.rc` 有生成标记，不以两个文件推算类型数；着色器布局及其他生成形式未核，宏与非常规写法可能影响估数。预留区间不是统计误差或严格边界。

H17 已定位 `d3dtexture.h:14` 的单一具名类型 `CD3DTexture`；[两文件证据](../checklists/m08-device/methods-h17-texture.md#h17-texture-review)归原组，已含在 M08 粗估口径内，不另增模块估数。

<a id="m13-support"></a>
## M13：`exts` 抽查

- `argparse.hxx:8,11`：`CommandLine`、`CommandLine::ARGUMENT`；`helpers.hxx:30,48`：`_DEBUG_TYPE_ENTRY`、`_DEBUG_FIELD_ENTRY`，对应 typedef 和指针别名不重计。这里只核显式类型定义，不判定实际调试工具入口或构建绑定。
- `cmdstruct.h:7,26–35`：文件明示自动生成，无标签结构体以 typedef 名 `MILCOMMAND` 定位，一次计入生成列；后续 `MarshalCommands` 是数组，不是另一个类型。归属按[既有 M13 文件清单](m13-support/files-001.md) F021，不移至 M12。
- `stackcapture.cxx` 7 处与 `stackcapture.hxx` 1 处尚待核体和限定名。未扫 `DbgXHelper` 及各直属范围；宏、其他生成输出和其他支持合同不作零值结论。

<a id="remaining-module-samples"></a>
## 原先无数字的七个模块：源码样本

搜索按下列 owner 子树过滤行首 `class`/`struct`（C# 同时识别修饰符），不将命中当成定义；只把随后正文看到定义体的项计入各行下界。搜索达到返回上限的分支不报候选总量。

- **M02 `core/uce`**：`clipstack.h:15,43,68` 的 `CBaseClipStack`、`CGenericClipStack`、`CClipStack<CoordSpace>`；`clientchanneltables.h:24,33` 的 `CLIENT_CHANNEL_HANDLE_ENTRY`、`CMilClientChannelTable`。`CMilChannel;` 是前置；`.cpp` 搜索中同名条目不重计。
- **M05 `common/scanop`**：`scanoperation.h:25,45,71,88` 的 `PipelineParams`、`OpSpecificData`、`COwnedOSD`、`ScanOpParams`。已见 `DBG` 只控制成员，不增加类型；其余位图/流水线候选未核体。
- **M06 `common/effects`**：`effectlist.h:25,32` 的 `CEffectList`、`CEffectList::ParamBlock`，是该子树本轮行首过滤的全部 2 条可见命中，不外推到 FXJIT。
- **M08 `core/hw`**：`D3DDeviceManager.h:35,41,89,97` 的 `IAdapterStatusListener`、`CD3DDeviceManager`、`CD3DDeviceManager::D3DDeviceCreationParameters`、`CD3DDeviceManager::D3DDeviceInformation`。`common/DirectXLayer` 已筛到 D3DX9 特化行，未核体，不计入本轮。
- **M10 `core/control`**：`util/control.h:33,62,116,119` 的 `CPerformanceCounter`、`CMediaControlFile`、`CMediaControl`、`CMediaControl::MemoryMappedFile`。4 条命中均见定义体；不外推到 `include` 或 ABI 宏。
- **M11 `common/DynamicCall`**：`DelayCall.h:29,41,54,61,97` 的 `wpf::util::DynamicCall::{result_of,is_function_ptr,ModuleCache,ModuleCache::ModuleCacheKey,ModuleCache::ModuleCacheValue}`。过滤合计 10 条；`is_function_ptr<T,false>` 虽看到体，本次保守不增加下界，另外 4 条未核体；不将模板参数或实例计入。
- **M12 `codegen/mcg/generators`**：`AnimatableTemplate.cs:27,29` 和 `AnimationBaseTemplate.cs:30,32` 各确认一个手写生成器 class 和一个同名加 `Instance` 的嵌套 struct。带 `[[…]]` 的模板文本不计已编译类型，也不推算生成数。

<a id="m12-generated"></a>
## M12：`include/Generated` 有限初盘

递归枚举 11 文件、无子目录，与[原始根对账](root-reconciliation.md#独立外层枚举与范围闭包证据)一致。对 11 文件行首筛查 C++ `typedef struct`、C# 修饰符及 `class`/`struct`；`wgx_commands.cs/.h`、`wgx_misc.h`、`wgx_renderdata_commands.h` 有逐文件截断，不报候选总量。重复 `DUCE` partial 是待归并边界；同名跨语言结构按语言及限定名区分，不当成同一个物理定义。

核读 `wgx_render_types_generated.h:120–355`，确认 9 个无标签 struct 的定义体，以 typedef 名去重：`MilRectU`、`MilPointAndSize3F`、`MilIccProfile`、`MilIccProfileHeader`、`MilVertexXYD`、`MilVertexXYUV`、`MilVertexXYDUV`、`MilVertexXYZDUV2`、`MilVertexXYZNDSUV4`。其他 10 文件未逐体核实；本项只给已提交生成区下界，不外推到 `include/processed` 或构建生成物。

<a id="final-module-estimates"></a>
## M06/M10/M11/M12/M13 排程估算口径

- **M06**：`core/fxjit` 与 `common/effects` 分树查行首 `class`/`struct`，能纳入跨行定义。Compiler 约 44、Public 约 70（不计 `typedefs.h` 的平台兼容声明族）、PixelShader 主窗补扫得到 10 个 class 候选与约 7 个主要数据结构，另加 effects 2 项，取约 130。`d3d9types.h`、`pstrans.hpp` 广窗截断；SDK 兼容布局、`_PSTRINST_*` 同族指令参数列为支持，不为这些家族报数量，不当漏扫为零。J-C_f32x4 局部盘点确认 F041:26 `f32x4`（结构体无显式方法）、F041:42 `C_f32x4`（有显式方法）；二者回挂原 Public 粗估，不另加估数。F011 是配对实现，不另计类型。[J-C_u16x8 局部盘点](../checklists/m06-effects/methods-j-u16x8.md#j-u16x8-first)：F048:26 `u16x8` 为零显式方法布局支持，F048:42 `C_u16x8` 为本地有显式方法的类，均回挂 Public 原粗估。F017 配对实现及 F048:127–128 的 `C_u32x4` 成员定义不新增类型。[J-C_u8x16 局部盘点](../checklists/m06-effects/methods-j-u8x16.md#j-u8x16-layout)：F055:26 `u8x16` 为零显式方法布局支持，F055:43 `C_u8x16` 为有显式方法的类，均回挂 Public 原粗估；F024 配对实现及 F055:102–105 的 `C_u16x8` 成员定义不新增类型。估数不动。
- **M10**：`core/api` 约 30，`core/control` 4 项，`core/dll` 主窗未命中。`include` 宽窗因 `exports.cs` 截断，按 A–M 和 N–Z/小写/下划线补窗；只取本模块直属 `include` 匹配，另排除 `.w` 生成输入。不含 M12 生成/处理目录的截断命中。直属手写约 45（含 `exports.cs` 的嵌套类型、其他托管和原生声明），总计取约 80；ABI 接口宏不估。[A01 局部核读](../checklists/m10-abi/a01-interface-identity.md#a01-identity-evidence)：A01b:24 `CMILObject`、A01b:69–70 `LocalMILObject<MILObject>` 分列，A01a 为前者配对实现，不另计类型；原粗估不动。
- **M11**：五支覆盖 `core/common` 约 70、`core/regkeys` 主窗未命中、`common/DynamicCall` 约 10、`common/shared` 约 50 多、`shared` 约 22，合取约 155。`WatermarkStack` 的 `class TValue` 是模板参数，`milcom.h` 的条件变体和 `DelegatingIUnknown.h` 的宏占位不重复计；宏与生成未知。各拥有目录本轮主窗未见截断。
- **M12**：`codegen` 以 C# 修饰符和声明头宽筛，主体约 85；`tools` 主体约 9，合取约 95。剔除 `[[…]]` 及生成字符串中的声明、`readme.txt` 和 `asmmeta` 文本、`tools/csp/test` 样例；同一 `ManagedResources` partial 合并，`ResourceModel/Generated` 独立列为生成部分，不重复加到手写项。`include/Generated` 和 `include/processed` 位于生成列，总量未知。
- **M13**：`DbgXHelper` 约 19、`exts` 约 12（去掉生成的 `MILCOMMAND`），合取约 31；两支主窗未截断。其余采用[直属文件对账 F042–F045](m13-support/files-001.md#唯一归属对账)的具体构建范围：三个根构建文件、一个 `core` 构建文件，`common` 无直属文件；不把这些支持文件当类型。调试类的来源、非常规写法及匿名 typedef 名尚未逐体核验。

<a id="global-class-estimate"></a>
## 全局排程粗和

十三模块排程点估算：50 + 59 + 100 + 106 + 93 + 130 + 10 + 210 + 22 + 80 + 155 + 95 + 31 = **约 1,140 个主类型**（点值加总 1,141 后取整）。这是独占物理 owner 口径的工作量估计，不是精确类型总量、编译配置下的类型数或验收分母。M06 参数/兼容布局、自由函数及其他支持另排；接口、匿名类型、宏和生成量单列，不纳入粗和。生成总体未知，不以已核生成下界代替。未逐体核验的候选和排程预留不能当严格界限。

<a id="next-class-inventory"></a>
## 唯一续接入口

十三模块排程数字已齐。下一任务见[动态索引](../reviews/m01-av/index.md#stage2-evidence-blocker)，不在本账另设领取入口。本轮只登记下一类批，未推进 Q18。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 `NotRun`，`Stage3GlobalLocked`。
