# E01 F014 方法checklist 003：第51–75项

[组门](checklist-002.md) · [E01索引](../../inventory/m01-av/types-e01.md) · [inventory003](../../inventory/m01-av/methods-e01-003.md)

唯一owner M01/E01/F014/CD3DDeviceWrapper；签名隐含 `CD3DDeviceWrapper::`，保留原ABI宏。H475/H482显式有体，其余23项N（NOTIMPL_METHOD有体）。每个框独立表示Reviewed；H377/H382/H387/H392/H395 source-review/candidate-review=Reviewed/Reviewed，仅[第十一批报告](../../reviews/m01-av/M01-E01-H377-H395.md)窗口；H399/H403/H407/H412/H417 source-review/candidate-review=Reviewed/Reviewed，仅[第十二批报告](../../reviews/m01-av/M01-E01-H399-H417.md)窗口；H423/H429/H435/H441/H445 source-review/candidate-review=Reviewed/Reviewed，仅[第十三批报告](../../reviews/m01-av/M01-E01-H423-H445.md)窗口；H450/H455/H459/H463/H467 source-review/candidate-review=Reviewed/Reviewed，仅[第十四批报告](../../reviews/m01-av/M01-E01-H450-H467.md)窗口；H471/H475/H478/H482/H485 source-review/candidate-review=Reviewed/Reviewed，仅[第十五批报告](../../reviews/m01-av/M01-E01-H471-H485.md)完整源体及必要候选局部；本页25项均为有限窗口Reviewed/Reviewed。候选NeedsEvidence，mapping Unknown。

- [x] M01-F014-H377 · `STDMETHOD(SetRenderState)(D3DRENDERSTATETYPE State, DWORD Value)` · [source H377–380][H]
- [x] M01-F014-H382 · `STDMETHOD(GetRenderState)(D3DRENDERSTATETYPE State, DWORD* pValue)` · [source H382–385][H]
- [x] M01-F014-H387 · `STDMETHOD(CreateStateBlock)(D3DSTATEBLOCKTYPE Type, IDirect3DStateBlock9** ppSB)` · [source H387–390][H]
- [x] M01-F014-H392 · `STDMETHOD(BeginStateBlock)()` · [source H392–393][H]
- [x] M01-F014-H395 · `STDMETHOD(EndStateBlock)(IDirect3DStateBlock9** ppSB)` · [source H395–397][H]
- [x] M01-F014-H399 · `STDMETHOD(SetClipStatus)(CONST D3DCLIPSTATUS9* pClipStatus)` · [source H399–401][H]
- [x] M01-F014-H403 · `STDMETHOD(GetClipStatus)(D3DCLIPSTATUS9* pClipStatus)` · [source H403–405][H]
- [x] M01-F014-H407 · `STDMETHOD(GetTexture)(DWORD Stage, IDirect3DBaseTexture9** ppTexture)` · [source H407–410][H]
- [x] M01-F014-H412 · `STDMETHOD(SetTexture)(DWORD Stage, IDirect3DBaseTexture9* pTexture)` · [source H412–415][H]
- [x] M01-F014-H417 · `STDMETHOD(GetTextureStageState)(DWORD Stage, D3DTEXTURESTAGESTATETYPE Type, DWORD* pValue)` · [source H417–421][H]
- [x] M01-F014-H423 · `STDMETHOD(SetTextureStageState)(DWORD Stage, D3DTEXTURESTAGESTATETYPE Type, DWORD Value)` · [source H423–427][H]
- [x] M01-F014-H429 · `STDMETHOD(GetSamplerState)(DWORD Sampler, D3DSAMPLERSTATETYPE Type, DWORD* pValue)` · [source H429–433][H]
- [x] M01-F014-H435 · `STDMETHOD(SetSamplerState)(DWORD Sampler, D3DSAMPLERSTATETYPE Type, DWORD Value)` · [source H435–439][H]
- [x] M01-F014-H441 · `STDMETHOD(ValidateDevice)(DWORD* pNumPasses)` · [source H441–443][H]
- [x] M01-F014-H445 · `STDMETHOD(SetPaletteEntries)(UINT PaletteNumber, CONST PALETTEENTRY* pEntries)` · [source H445–448][H]
- [x] M01-F014-H450 · `STDMETHOD(GetPaletteEntries)(UINT PaletteNumber, PALETTEENTRY* pEntries)` · [source H450–453][H]
- [x] M01-F014-H455 · `STDMETHOD(SetCurrentTexturePalette)(UINT PaletteNumber)` · [source H455–457][H]
- [x] M01-F014-H459 · `STDMETHOD(GetCurrentTexturePalette)(UINT *PaletteNumber)` · [source H459–461][H]
- [x] M01-F014-H463 · `STDMETHOD(SetScissorRect)(CONST RECT* pRect)` · [source H463–465][H]
- [x] M01-F014-H467 · `STDMETHOD(GetScissorRect)(RECT* pRect)` · [source H467–469][H]
- [x] M01-F014-H471 · `STDMETHOD(SetSoftwareVertexProcessing)(BOOL bSoftware)` · [source H471–473][H]
- [x] M01-F014-H475 · `STDMETHOD_(BOOL, GetSoftwareVertexProcessing)()` · [source H475–476][H]
- [x] M01-F014-H478 · `STDMETHOD(SetNPatchMode)(float nSegments)` · [source H478–480][H]
- [x] M01-F014-H482 · `STDMETHOD_(float, GetNPatchMode)()` · [source H482–483][H]
- [x] M01-F014-H485 · `STDMETHOD(DrawPrimitive)(D3DPRIMITIVETYPE PrimitiveType, UINT StartVertex, UINT PrimitiveCount)` · [source H485–489][H]

## 验收gate（非方法计数）
- [ ] 25项逐方法证据与候选映射验收完成。
- [ ] 声明owner、支持/包含/SDK/ABI/配置与隐式实体闭包验收完成。

Reviewed25/25，余0；第十五批报告已写后全文回读，H471/H475/H478/H482/H485五完整签名与inventory003逐项核对，五Reviewed框已勾；登记口径M01 Reviewed594/known647、E01 Reviewed75/known128。Reviewed仅报告有限静态窗口，NeedsEvidence不等于等价或缺实现；mapping Unknown，完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown。支持父门、E01组及全局父门未勾。Stage3GlobalLocked：全部13模块二阶段完成前禁止修复，之后仍须另获授权。本批闭环后才继续真实inventory后五项，不创建空review。

[H]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/d3ddevicewrapper.h
