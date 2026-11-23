# E01 F014 方法checklist 004：第76–100项

[组门](checklist-002.md) · [E01索引](../../inventory/m01-av/types-e01.md) · [inventory003](../../inventory/m01-av/methods-e01-003.md) · [inventory004](../../inventory/m01-av/methods-e01-004.md)

唯一owner M01/E01/F014/CD3DDeviceWrapper；签名隐含 `CD3DDeviceWrapper::`，保留原ABI宏。以下25项均为N（NOTIMPL_METHOD有体）。每个框独立表示Reviewed；H491/H500/H507/H518/H527 source-review/candidate-review=Reviewed/Reviewed，仅[第十六批报告](../../reviews/m01-av/M01-E01-H491-H527.md)完整源宏与必要候选局部，报告已全文回读；H532/H536/H540/H544/H548亦为Reviewed/Reviewed，仅[第十七批报告](../../reviews/m01-av/M01-E01-H532-H548.md)完整源宏与必要候选布局/FVF/shader局部，报告1–43行已全文回读；H553/H557/H561/H567/H573亦为source-review/candidate-review=Reviewed/Reviewed，仅[第十八批五独立段报告](../../reviews/m01-av/M01-E01-H553-H573.md)完整源宏及必要候选绑定/float4设置/查询旁证，报告1–38行已全文回读；H579/H585/H591/H597/H604亦为source-review/candidate-review=Reviewed/Reviewed，仅[第十九批五独立段报告](../../reviews/m01-av/M01-E01-H579-H604.md)完整源宏与必要常量/stream候选局部，报告1–42行已全文写后回读；H611/H616/H621/H625/H629亦为source-review/candidate-review=Reviewed/Reviewed，仅[第二十批五独立短段报告](../../reviews/m01-av/M01-E01-H611-H629.md)完整源宏及必要buffer绑定/查询/索引/shader创建与错误局部，报告1–41行已全文写后回读。Reviewed25/25；候选NeedsEvidence，mapping Unknown；验收及父门未勾。

- [x] M01-F014-H491 · `STDMETHOD(DrawIndexedPrimitive)(D3DPRIMITIVETYPE, INT BaseVertexIndex, UINT MinVertexIndex, UINT NumVertices, UINT startIndex, UINT primCount)` · [source H491–498][H]
- [x] M01-F014-H500 · `STDMETHOD(DrawPrimitiveUP)(D3DPRIMITIVETYPE PrimitiveType, UINT PrimitiveCount, CONST void* pVertexStreamZeroData, UINT VertexStreamZeroStride)` · [source H500–505][H]
- [x] M01-F014-H507 · `STDMETHOD(DrawIndexedPrimitiveUP)(D3DPRIMITIVETYPE PrimitiveType, UINT MinVertexIndex, UINT NumVertices, UINT PrimitiveCount, CONST void* pIndexData, D3DFORMAT IndexDataFormat, CONST void* pVertexStreamZeroData, UINT VertexStreamZeroStride)` · [source H507–516][H]
- [x] M01-F014-H518 · `STDMETHOD(ProcessVertices)(UINT SrcStartIndex, UINT DestIndex, UINT VertexCount, IDirect3DVertexBuffer9* pDestBuffer, IDirect3DVertexDeclaration9* pVertexDecl, DWORD Flags)` · [source H518–525][H]
- [x] M01-F014-H527 · `STDMETHOD(CreateVertexDeclaration)(CONST D3DVERTEXELEMENT9* pVertexElements, IDirect3DVertexDeclaration9** ppDecl)` · [source H527–530][H]
- [x] M01-F014-H532 · `STDMETHOD(SetVertexDeclaration)(IDirect3DVertexDeclaration9* pDecl)` · [source H532–534][H]
- [x] M01-F014-H536 · `STDMETHOD(GetVertexDeclaration)(IDirect3DVertexDeclaration9** ppDecl)` · [source H536–538][H]
- [x] M01-F014-H540 · `STDMETHOD(SetFVF)(DWORD FVF)` · [source H540–542][H]
- [x] M01-F014-H544 · `STDMETHOD(GetFVF)(DWORD* pFVF)` · [source H544–546][H]
- [x] M01-F014-H548 · `STDMETHOD(CreateVertexShader)(CONST DWORD* pFunction, IDirect3DVertexShader9** ppShader)` · [source H548–551][H]
- [x] M01-F014-H553 · `STDMETHOD(SetVertexShader)(IDirect3DVertexShader9* pShader)` · [source H553–555][H]
- [x] M01-F014-H557 · `STDMETHOD(GetVertexShader)(IDirect3DVertexShader9** ppShader)` · [source H557–559][H]
- [x] M01-F014-H561 · `STDMETHOD(SetVertexShaderConstantF)(UINT StartRegister, CONST float* pConstantData, UINT Vector4fCount)` · [source H561–565][H]
- [x] M01-F014-H567 · `STDMETHOD(GetVertexShaderConstantF)(UINT StartRegister, float* pConstantData, UINT Vector4fCount)` · [source H567–571][H]
- [x] M01-F014-H573 · `STDMETHOD(SetVertexShaderConstantI)(UINT StartRegister, CONST int* pConstantData, UINT Vector4iCount)` · [source H573–577][H]
- [x] M01-F014-H579 · `STDMETHOD(GetVertexShaderConstantI)(UINT StartRegister, int* pConstantData, UINT Vector4iCount)` · [source H579–583][H]
- [x] M01-F014-H585 · `STDMETHOD(SetVertexShaderConstantB)(UINT StartRegister, CONST BOOL* pConstantData, UINT BoolCount)` · [source H585–589][H]
- [x] M01-F014-H591 · `STDMETHOD(GetVertexShaderConstantB)(UINT StartRegister, BOOL* pConstantData, UINT BoolCount)` · [source H591–595][H]
- [x] M01-F014-H597 · `STDMETHOD(SetStreamSource)(UINT StreamNumber, IDirect3DVertexBuffer9* pStreamData, UINT OffsetInBytes, UINT Stride)` · [source H597–602][H]
- [x] M01-F014-H604 · `STDMETHOD(GetStreamSource)(UINT StreamNumber, IDirect3DVertexBuffer9** ppStreamData, UINT* OffsetInBytes, UINT* pStride)` · [source H604–609][H]
- [x] M01-F014-H611 · `STDMETHOD(SetStreamSourceFreq)(UINT StreamNumber, UINT Divider)` · [source H611–614][H]
- [x] M01-F014-H616 · `STDMETHOD(GetStreamSourceFreq)(UINT StreamNumber, UINT* Divider)` · [source H616–619][H]
- [x] M01-F014-H621 · `STDMETHOD(SetIndices)(IDirect3DIndexBuffer9* pIndexData)` · [source H621–623][H]
- [x] M01-F014-H625 · `STDMETHOD(GetIndices)(IDirect3DIndexBuffer9** ppIndexData)` · [source H625–627][H]
- [x] M01-F014-H629 · `STDMETHOD(CreatePixelShader)(CONST DWORD* pFunction, IDirect3DPixelShader9** ppShader)` · [source H629–632][H]

## 验收gate（非方法计数）
- [ ] 25项逐方法证据与候选映射验收完成。
- [ ] 声明owner、支持/包含/SDK/ABI/配置与隐式实体闭包验收完成。

Reviewed25/25余0；M01 Reviewed619/known647，E01 Reviewed100/known128，known不变。完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；支持父门、E01组及全局父门未勾。Stage3GlobalLocked：全部13模块二阶段完成前禁止修复，之后仍须另获授权。不创建空review，不新增行为结论。

[H]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/d3ddevicewrapper.h
