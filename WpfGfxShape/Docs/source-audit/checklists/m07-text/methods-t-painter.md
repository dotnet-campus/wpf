# M07 / T-painter · `CBaseGlyphRunPainter` 签名与静态证据账

<a id="cbaseglyphrunpainter"></a>

[模块现行账](index.md#next-base-glyph-painter-class) · [组任务](checklist-001.md#t-painter-task) · [F001/F002](../../inventory/m07-text/files-001.md#L15) · [原队列](../../plans/m07-text/queue-001.md#L16)。本页兼方法清单、review 与待证账；勾选仅代表原本体静态 Reviewed，不代表候选等价或运行通过。

## 原定义与逐签名证据

原根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`；实读 F001 `core/glyph/baseglyphpainter.cpp:1–257`、F002 `core/glyph/baseglyphpainter.h:1–161`。定义均属 `CBaseGlyphRunPainter`，本地无显式预处理分支；断言、SAL 和 `RRETURN` 不另计定义，其配置展开未核。F002:22–48,126–133 区分 U（用户）、R（通常设备）、G（归一化、锚定首字形）、W（工作）、F（工作空间横向三倍、alpha 纹素）；预合成的 R 例外仅见注释（T1）。

**F001 · 类外定义（4）**

- [x] F001:M001 `CBaseGlyphRunPainter::~CBaseGlyphRunPainter()`（16–19；F002:73 声明为 virtual）：调用 `ReleaseInterface` 释放 realization 引用；本体不释放借用的上下文、资源、工作内存或 alpha（T2）。
- [x] F001:M002 `bool CBaseGlyphRunPainter::Init(CGlyphPainterMemory* pGlyphPainterMemory, CGlyphRunResource* pGlyphRunResource, CContextState* pContextState)`（34–167）：保存借用参数，提取 U→R 仿射量、清空 alpha 指针与大小，组合字号及首字形原点得到 G→R；退化直接返回 `false`。按基向量及行列式求期望比例，请资源按显示设置、文字模式、hinting/DPI 选择 realization、比例及混合建议；不可用则返回 `false`，初始化可不完整。成功且 display-measured 或 bilevel 时，平移/缩放分支对齐 X，近似保轴的另一分支对齐 X/Y。重入仅见断言；不把注释中的可见性描述当作本体执行了 clip 相交（T1/T2）。
- [x] F001:M003 `HRESULT CBaseGlyphRunPainter::PrepareTransforms()`（183–228）：用选定比例建 G→W，并以其逆与 G→R 组合 W→R；按 W→R 的有符号行列式与 `0.45` 比较设置禁用 ClearType 标记。非空 snapping frame 只回写 Y，之后建立 R→W。局部 `hr` 从 `S_OK` 初始化，本体无显式求逆失败分支；不从返回值推断退化/非有限输入必被拦截（T1）。
- [x] F001:M004 `void CBaseGlyphRunPainter::MakeAlphaMap(CBaseGlyphRun* pRun)`（242–256）：从 realization 取借用 alpha 地址/大小，写入 run 的滤波矩形；空矩形时置 Empty，不在非空路径清旧位，也不设置 AlphaValid；本体不复制、不释放、不返回错误码（T2）。

**F002 · 类内定义（9）**

- [x] F002:M001 `CBaseGlyphRunPainter::CBaseGlyphRunPainter()`（68–71，protected）：仅将 realization 置空；本体不初始化其他成员，不替代后续 `Init`（T2）。
- [x] F002:M002 `float CBaseGlyphRunPainter::GetScaleX() const`（89）：返回保存的 X 比例，不重算或验证；成功 `Init` 后可能已被资源选择改写（T1）。
- [x] F002:M003 `float CBaseGlyphRunPainter::GetScaleY() const`（90）：返回保存的 Y 比例，不重算或验证；同 M002 的初始化边界（T1）。
- [x] F002:M004 `CGlyphRunRealization* CBaseGlyphRunPainter::GetRealizationNoRef() const`（93）：直接返回地址，不 AddRef；构造后或不可用时不能假定非空（T2）。
- [x] F002:M005 `CGlyphRunResource const* CBaseGlyphRunPainter::GetGlyphRunResource() const`（94）：返回只读借用，不增引用、不延长寿命（T2）。
- [x] F002:M006 `CGlyphPainterMemory* CBaseGlyphRunPainter::GetGlyphPainterMemory() const`（95）：返回可变工作内存借用，不分配或转交所有权（T2）。
- [x] F002:M007 `void CBaseGlyphRunPainter::GetAlphaArray(BYTE** ppAlphaArray, UINT32* pAlphaArraySize) const`（97–104）：经两个输出地址返回当前借用指针和大小；不验证输出、不复制数据；常规 `Init` 起始时重置为 null/0（T2）。
- [x] F002:M008 `bool CBaseGlyphRunPainter::HasAlphaArray()`（106–109）：仅比较指针是否非空，不检查大小、矩形或缓存有效位（T2）。
- [x] F002:M009 `CContextState* CBaseGlyphRunPainter::GetContextState() const`（113–116）：返回 `Init` 保存的可变上下文借用，不判空或延长寿命（T1/T2）。

## 去重、调用边与待证

- **定义/支持边界。** F002:73,76–80,92,111 的四条声明归 F001 同签名；F002:65 `void* __cdecl operator new(size_t cb)` 是私有的栈使用约束声明，F002:81–87 `MILMatrix3x2 const& InitForPrecomp(CGlyphPainterMemory*, CGlyphRunResource*, float, float, FontFaceHandle)` 仅声明。`WpfGfx` 内按 `\bInitForPrecomp\b|CBaseGlyphRunPainter::operator new` 搜索只见 F002:81,129，不为声明编造方法键，也不判跨配置无实现；扩展排查与非方法范围见[组对账](t-painter-group-reconciliation.md#t-painter-reconciliation)。重复前置声明、常量及数据成员不计；F001:12 的 PCH 与实际配置闭包留 A 域。
- **T1／空间、对齐与预合成（NeedsEvidence，owner M07 T-painter）。** 本体的矩阵组合/求逆、snapping、混合选择是 M04/M03 合同调用边；M05 `core/sw/swlib/swglyphrun.cpp:57` 与 M08 `core/hw/d3dglyphrun.cpp:156` 调用 `PrepareTransforms`，不重审消费者。C2 候选 `Core/Direct3D9SurfaceRenderTarget.cs:3297–3303` 把混合模式和支持条件合成的 ClearType 标志交给 painter；`Core/Direct3D9GlyphModel.cs:235–261` 保存标志并转给绘制委托，不能证明等价于原变换/阈值/对齐。预合成定义、矩阵边界返回与候选空间未闭合；后续按实际配置及调用路径比较同一 glyph run 的旋转/退化、对齐坐标和 ClearType 决策。
- **T2／引用、alpha 与状态（NeedsEvidence，owner M07 T-painter）。** 先核 [S-storage](methods-s-storage.md#cglyphrunstorage)、[S-base B1–B3](methods-s-base.md#共享合同兼容边界与待证) 和 [M03 Q41](../../reviews/m03-resources/q41-glyph-run-realization.md#f078--生命周期设备槽及-alpha)：源字体/字形、设备槽与 alpha 属不同责任；Q41 的 alpha 清理可早于槽销毁。原调用定位：M05 `core/sw/swlib/swglyphrun.cpp:64–65` 拉取并保存，M08 `core/hw/d3dglyphpainter.cpp:282,289,403` 借槽/取图、`core/hw/d3dglyphrun.cpp:90` 取数组。候选在 `WpfGfxShape/Code/WpfGfxShape/Core` 按 `Direct3D9GlyphRunPainter|class Direct3D9ProductionGlyphRenderer` 和 `new Direct3D9GlyphRunPainter|GeneratedGlyphAlpha.Create` 定位，另见 `GeneratedVisualRenderer.cs:779` 的 alpha 创建调用；仅实读上述 target 切片与 `Direct3D9GlyphModel.cs:227–273`，所见 `using` / 一次性 release 委托不证明与原引用或借用等价。后续核 alpha 产生、空状态、失效、设备切换和释放顺序，然后对照候选实际消费者；不判缺实现，不新增确认问题。
