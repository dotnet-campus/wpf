# M07 / S-storage · `CGlyphRunStorage` 签名与静态证据账

<a id="cglyphrunstorage"></a>

[模块现行账](index.md#first-glyph-class) · [组任务](checklist-001.md#s-storage-task) · [物理 F008/F009](../../inventory/m07-text/files-001.md#L22) · [原队列](../../plans/m07-text/queue-001.md#L14)。本页兼方法清单与 review；`Fxxx:Mxxx` 为首次落盘的模块内定义键，一处定义只登记一次。复选框仅表示本体静态 Reviewed，不表示行为等价或运行通过。

## 定义与勾选

F008=`glyphruncore.cpp`，F009=`GlyphRunCore.h`，均在 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/glyph/`。实读 F008:22–155、F009:24–142；本表定义无显式预处理包裹。F009:52、54–57 分别配对 F008 的析构和 InitStorage，不另计。空运行、只读借用及条件值按各签名记账；候选列为职责回链，不认定逐方法等价。

- [x] F009:M001 `CGlyphRunStorage::CGlyphRunStorage()`（46–51）：依赖外部零填充；断言索引为空并原子增加活实例数，本体不分配也不接管字体。候选 C1 有资源初始状态，未确认同一计数合同。
- [x] F008:M001 `CGlyphRunStorage::~CGlyphRunStorage()`（30–38）：释放本实例字体引用，请求重置共享字体面缓存，归还索引指向的存储块，原子减计数。缓存忙时不保证清空（L1）；C1 最终释放与租约退役不是同一缓存。
- [x] F008:M002 `HRESULT CGlyphRunStorage::InitStorage(MILCMD_GLYPHRUN_CREATE const* pPacket, UINT cbSize)`（49–153）：读创建头及字形元数据，接管发送方的字体引用；把索引、推进量和可选偏移复制进实例所持的单块存储。无偏移时偏移指针为空；错误返回 HRESULT 并将字形数置零，不等于所有字段或外部引用均回滚（L1/L2）。C1 对应头与数组复制、字体交接，C2 仅为消费模型。
- [x] F009:M002 `UINT16 CGlyphRunStorage::GetGlyphCount() const`（65–68）：直接返回存储计数；初始化出错时为零，不独立判断可绘制性。候选 C1 `Command.GlyphCount`、C2 `GlyphIndices.Count`。
- [x] F009:M003 `const USHORT * CGlyphRunStorage::GetGlyphIndices() const`（71–74）：借用索引区首地址，不复制、不转移所有权、不延长实例寿命；不保证初始化前可用。候选 C1 `Indices`、C2 `GlyphIndices`，不代表原生指针寿命。
- [x] F009:M004 `bool CGlyphRunStorage::HasOffsets() const`（76–79）：仅查 `MilGlyphRun::HasOffsets`，不检查指针或偏移数值。C1 `ProcessCreate` 有标志判断，缺省数组表示不同。
- [x] F009:M005 `double CGlyphRunStorage::GetMUSize() const`（82）：返回 MIL 单位 em 大小，`float` 扩宽为 `double`，不换算单位。候选 C1 `Command.EmSize`、C2 `EmSize`。
- [x] F009:M006 `MilPoint2F const & CGlyphRunStorage::GetOrigin() const`（85）：借用实例的逻辑基线原点，不复制、不施加变换；引用不独立于实例寿命。候选 C1 `OriginX/Y`；C2 变换不能等同原点 getter。
- [x] F009:M007 `bool CGlyphRunStorage::IsSideways() const`（88）：仅查 `MilGlyphRun::Sideways` 位，不旋转坐标。C1 保存 `Flags`；限 C1/C2 未确认专用判定。
- [x] F009:M008 `bool CGlyphRunStorage::IsRightToLeft() const`（91）：双向级别为奇数时为真，不改字形顺序。C1 保存 `BidiLevel`；限 C1/C2 未确认奇偶判定。
- [x] F009:M009 `bool CGlyphRunStorage::IsDisplayMeasured()`（93–97）：仅对 `GDI_CLASSIC` 或 `GDI_NATURAL` 返回真，不据此推断渲染模式。C1 保存 `MeasuringMethod`；限 C1/C2 未确认该分类。

## 共享合同、待证与去重

- **C1/C2 候选窗口：** [M07 映射计划](../../plans/m07-text/mapping.md)指向 `WpfGfxShape/Code/WpfGfxShape/Core/`；实读 `GeneratedGlyphRunResource.cs:5–106`（C1，本页自用标签）及 `Direct3D9GlyphModel.cs:11–62`（C2，本页自用标签）。C1 将字体面放入槽、捕获值时可 pin、终结时退役；C2 是字形绘制数据模型。信息形状相近不等于借用、布局、错误或缓存寿命等价。无候选分支仅指该窗口，非 NotImplemented。
- **L1／字体与缓存（NeedsEvidence，owner M07 S-storage，回链 M03/M10）：** `PresentationCore/System/Windows/Media/GlyphRun.cs:1866–1878` 写入 AddRef 字体；[M03 Q41](../../reviews/m03-resources/q41-glyph-run-resource.md#f079--cglyphrunresource-内联和-clear) 记录 `ProcessCreate` 先调 InitStorage、成功才借用 glyph cache，以及 `ResetFontFaceCache` 委派共享缓存。槽另持字体和 face，Reset 未取得门时不等待，因此析构发出重置请求不等于立即清空缓存。未证：从队列到资源创建失败/撤销及最终析构的引用交接闭环、与候选租约的等价性。影响：不能确认每条路径都及时释放引用；后续按 M10 调度和 M03 回滚合同回查唯一持有者。
- **L2／命令、存储及配置（NeedsEvidence，owner M07 S-storage，回链 M10/M11/A 域）：** `GlyphRun.cs:1887–1980` 印证正常发送顺序索引→推进量→可选成对偏移。`MemUtils.h:45–50` 的同堆清零分配/释放与 M03 Q41 的 CLEAR 只作为静态合同；`core/common/utils.cpp:127–150` 文本显示 x86/AMD64 返回原大小、ARM/ARM64 分别按 4/8 字节填充，不推实际配置。F009:119–136 的旧字段/布局注释不作为现行实现依据。未证：实际 ABI/配置绑定、跨层分配与失败收尾、候选行为闭包。影响：不宣称平台布局或生命周期等价；后续回查 M10 原生命令/派发、M11 堆合同及 A 域包含/配置。
- **L3／仅声明（NeedsEvidence，owner M07 S-storage）：** F009:60 的 `HRESULT SecurityCheck();` 无本体；限 `core/glyph` 文本及 `WpfGfx` 范围限定名搜索未找到相应定义。不建定义键、不勾、不计入类定义分母，也不判缺实现；若正式支持闭包要求，再核配置/生成来源和引用关系。F008 的 [meter 与活实例计数支持](s-storage-meter-support.md#s-storage-meter)已展开，不计定义键；[两文件组对账](s-storage-group-reconciliation.md#s-storage-reconciliation)已交付；有效配置与产物仍待证。
- 本批仅普通字形/字体引用和缓存生命周期。未决项不改变已核本体的静态复选框；不包含 S-base、绘制、效果或条件辅助类。正式门见[模块现行账](index.md#first-glyph-class)。
