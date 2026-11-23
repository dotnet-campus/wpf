# E01 F014 方法checklist 006：第126–128项

[组门](checklist-002.md) · [E01索引](../../inventory/m01-av/types-e01.md) · [inventory005](../../inventory/m01-av/methods-e01-005.md)

唯一owner M01/E01/F014/CD3DDeviceWrapper；签名隐含 `CD3DDeviceWrapper::`，保留原ABI及THIS_宏。以下3项均为N（NOTIMPL_METHOD有体），不因宏体后分号漏计。[三独立段报告](../../reviews/m01-av/M01-E01-H793-H811.md)已写后全文回读1–32行，随后勾以下三Reviewed框；source-review/candidate-review=Reviewed/Reviewed仅约定有限静态交付，候选NeedsEvidence，mapping Unknown，非等价或Passed。

- [x] M01-F014-H793 · `STDMETHOD(GetDXVACompressedBufferInfo)(THIS_ GUID* pGuid, DXVAUncompDataInfo* pUncompData, DWORD* pNumBuffers, DXVACompBufferInfo* pBufferInfo)` · [source H793–798][H] · [review](../../reviews/m01-av/M01-E01-H793-H811.md#m01-f014-h793)
- [x] M01-F014-H805 · `STDMETHOD(GetDXVAInternalInfo)(THIS_ GUID* pGuid, DXVAUncompDataInfo* pUncompData, DWORD* pMemoryUsed)` · [source H805–809][H] · [review](../../reviews/m01-av/M01-E01-H793-H811.md#m01-f014-h805)
- [x] M01-F014-H811 · `STDMETHOD(GetUncompressedDXVAFormats)(THIS_ GUID* pGuid, DWORD* pNumFormats, D3DFORMAT* pFormats)` · [source H811–815][H] · [review](../../reviews/m01-av/M01-E01-H793-H811.md#m01-f014-h811)

## 验收gate（非方法计数）
- [ ] 3项逐方法证据与候选映射验收完成。
- [ ] 声明owner、支持/包含/SDK/ABI/配置与隐式实体闭包验收完成。

Reviewed3/3；M01 Reviewed647/known647，E01 Reviewed128/known128。Confirmed/候选NotImplemented新增0；20仅声明、外部定义owner及配置/candidate闭包Unknown，完整分母Unknown / MethodInventoryIncomplete，支持父门、E01组及全局父门未勾。Stage3GlobalLocked：全部13模块二阶段完成前禁止修复，之后仍须另获授权。x86/x64/托管NotRun，不修复、不运行；下一真实queue组仅名称E02 dxvamanagerwrapper，未展开。

[H]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/d3ddevicewrapper.h
