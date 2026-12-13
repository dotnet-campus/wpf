# HD01 字形运行：独立静态证据

<a id="hd01-methods"></a>

[当前增量物理账](files-delta-001.md) · [HD01 入口](../../checklists/m08-device/delta-001.md#hd01)。实读 [`d3dglyphrun.cpp`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dglyphrun.cpp) 1–262 与 [`d3dglyphrun.h`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dglyphrun.h) 1–122 至 EOF。如下 `001/002-Mnnn` 补全为 `M08-HDF001/002-Mnnn`，各文件按定义顺序编号；全表 `SourceLocated / Reviewed / Unmapped`，仅指显式源体静态审查。

| 键 | 限定签名／物理行 | 静态合同 |
|---|---|---|
| 001-M001 | `CD3DSubGlyph::~CD3DSubGlyph()` 40–43 | 析构调用 `FreeAlphaMap`。 |
| 001-M002 | `HRESULT CD3DSubGlyph::ValidateAlphaMap(CD3DGlyphRunPainter*)` 56–109 | 先归还旧 tank，确保 alpha；按 filtered 尺寸及 run 持久位分配，成功才 AddRef；以分配起点差记偏移，再填 alpha；失败归还。数组尺寸虽取出，却未传给填充口。 |
| 001-M003 | `void CD3DSubGlyph::FreeAlphaMap()` 122–137 | 有 tank 才由矩形和偏移重建位置，FreeRect、Release、置空；不清几何。 |
| 001-M004 | `HRESULT CD3DGlyphRun::ValidateGeometry(CD3DGlyphRunPainter*)` 152–169 | 先准备变换；仅无有效几何时确保 alpha，且非空才建几何；传播失败。 |
| 001-M005 | `HRESULT CD3DGlyphRun::MakeGeometry(CD3DGlyphRunPainter*)` 188–241 | 扩边，步长为 bank 上限减重叠；倒序分片后头插；全成才置 GeomValid 与 Big，失败清部分链。 |
| 001-M006 | `void CD3DGlyphRun::DiscardAlphaArrayAndResources()` 250–258 | 逐片归还 alpha map，不清链；正文不直接释放独立 alpha 数组。 |
| 002-M001 | `TChain<T>::~TChain()` 37 | 委托 Clean。 |
| 002-M002 | `T* TChain<T>::GetFirst() const` 39 | 借用首节点。 |
| 002-M003 | `bool TChain<T>::IsEmpty() const` 40 | 判首指针空。 |
| 002-M004 | `void TChain<T>::AddAsFirst(T*)` 42 | 把旧首挂为入参后继，再换首。 |
| 002-M005 | `void TChain<T>::Clean()` 44–52 | 保存后继并推进链头，再删除原首，直至空。 |
| 002-M006 | `CD3DGlyphTank* CD3DSubGlyph::GetTank()` 69 | 借用 tank，无引用增加。 |
| 002-M007 | `IDirect3DTexture9* CD3DSubGlyph::GetTextureNoAddref() const` 70 | 断言 tank，转借纹理。 |
| 002-M008 | `float CD3DSubGlyph::GetWidTextureRc() const` 71 | 断言 tank，转读宽倒数。 |
| 002-M009 | `float CD3DSubGlyph::GetHeiTextureRc() const` 72 | 同上，读高倒数。 |
| 002-M010 | `RECT const& CD3DSubGlyph::GetFilteredRect() const` 73 | 借用片矩形。 |
| 002-M011 | `SIZE const& CD3DSubGlyph::GetOffset() const` 74 | 借用偏移。 |
| 002-M012 | `bool CD3DSubGlyph::IsAlphaMapValid() const` 76 | 有 tank 且有效。 |
| 002-M013 | `bool CD3DSubGlyph::WasEvicted() const` 77 | 有 tank 但无效；无 tank 时两谓词均假。 |
| 002-M014 | `CD3DSubGlyph* CD3DSubGlyph::GetNext() const` 78 | 借用下一片。 |
| 002-M015 | `CD3DSubGlyph* CD3DGlyphRun::GetFirstSubGlyph() const` 106 | 委托链的首项查询。 |

## 条件、支持与反查

两文件无本地预处理替代体。头 63/65/66、104/108/111 六声明回配 001 六体；25–27、81/83/84 为前置／友元，101–102 是注释，55、86–92、113/115 为成员数据。头 113 持有 `TChain<CD3DSubGlyph>` 并由实现调用，不是显式实例化定义；五个主模板体只计一次。未显式写出的构造／析构不计。

`precomp.hpp`（实现 22）、项目 67、`hw.h` 88 为静态纳入边。头 119–120 的 X=3/Y=1 分别供扩边及片重叠；实现 26 `MtDefine` 与头 23 `MtExtern` 是同一计量支持。头 61 与 99 两处 `DECLARE_METERHEAP_CLEAR(ProcessHeap, Mt(CD3DGlyphRun))` 各自归对应类；`MemUtils.h:229–235` 模板文本提供标量／数组 new/delete 与 placement new/delete 六重载，各调用点各一套（12 个宏体位，不计显式键）。分配走清零堆，placement 清给定缓冲，删除走对应堆。`Assert`、`IFC`、`IFCOOM`、`RRETURN` 为诊断／错误支持；未验证有效展开。H05 的 bank/tank、H06 的 painter 及 M07 基类只回关联，不搬入键。

## 候选证据与差集

候选 `Code/WpfGfxShape/Core/Direct3D9GlyphModel.cs`：`Direct3D9GlyphRun.Validate()` 24–60 是输入验证，不是几何缓存；`Direct3D9GlyphRealization.Dispose()` 104–113 一次调用整体回收委托，不证明逐片 `FreeRect/Release`；`Direct3D9GlyphBank.GetOrCreate(Direct3D9GlyphRun, Direct3D9GlyphBankKey, Direct3D9CreateGlyphRealization, out Direct3D9GlyphRealization?)` 136–185 是按键委托创建和淘汰；`Direct3D9GlyphRunPainter.Paint()` 255–261 仅空项短路或委托绘制。上述均为候选邻接证据，不证明原重叠、片顺序、tank 所有权及失败回滚等价；21 键无确立映射，非 `NotImplemented` 判定。

组内双向显式定义差集为空：6 实现体＋15 头内体＝21 键（含 5 模板体），无本地替代体；12 宏体位单列。有效宏、生产绑定、候选映射及验收仍待证，四格 `NotRun`，`Stage3=GlobalLocked`。
