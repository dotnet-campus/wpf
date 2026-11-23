# E01 F014 可执行清单 003

## 第十六批当前登记（覆盖下方历史状态）
H491/H500/H507 source/candidate Reviewed/Reviewed，见[五独立段报告](../../reviews/m01-av/M01-E01-H491-H527.md)，报告已全文回读；对应checklist004首五Reviewed框已写后回读。连同inventory004 H518/H527，本批+5：M01 Reviewed599/known647，E01 Reviewed80/known128；本页28/28余0，checklist004 5/25余20。仅有限源宏/候选窗口，candidate NeedsEvidence / mapping Unknown，Confirmed/NotImplemented新增0。完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；验收/页组/E01/M01及13模块二阶段父门未勾，Stage3GlobalLocked，不修复。

## 第十五批历史登记

H377/H382/H387/H392/H395 source/candidate Reviewed/Reviewed，仅[第十一批报告](../../reviews/m01-av/M01-E01-H377-H395.md)完整源宏与直接render-state/state-block候选窗口；H399/H403/H407/H412/H417 source/candidate Reviewed/Reviewed，仅[第十二批报告](../../reviews/m01-av/M01-E01-H399-H417.md)窗口；H423/H429/H435/H441/H445 source/candidate Reviewed/Reviewed，仅[第十三批报告](../../reviews/m01-av/M01-E01-H423-H445.md)窗口；H450/H455/H459/H463/H467 source/candidate Reviewed/Reviewed，仅[第十四批报告](../../reviews/m01-av/M01-E01-H450-H467.md)窗口；H471/H475/H478/H482/H485 source/candidate Reviewed/Reviewed，仅[第十五批报告](../../reviews/m01-av/M01-E01-H471-H485.md)完整源体与必要候选局部；其余NotReviewed/NotReviewed。candidate NeedsEvidence；mapping Unknown。M01 Reviewed594/known647，E01 Reviewed75/known128，本页25/28余3。[001](methods-e01-001.md)规则；ID前缀M01-F014-，所有签名owner CD3DDeviceWrapper。

| ID | 完整签名 | H位置/体 |
|---|---|---|
|H377|`STDMETHOD(SetRenderState)(D3DRENDERSTATETYPE State, DWORD Value)`|377–380 N|
|H382|`STDMETHOD(GetRenderState)(D3DRENDERSTATETYPE State, DWORD* pValue)`|382–385 N|
|H387|`STDMETHOD(CreateStateBlock)(D3DSTATEBLOCKTYPE Type, IDirect3DStateBlock9** ppSB)`|387–390 N|
|H392|`STDMETHOD(BeginStateBlock)()`|392–393 N|
|H395|`STDMETHOD(EndStateBlock)(IDirect3DStateBlock9** ppSB)`|395–397 N|
|H399|`STDMETHOD(SetClipStatus)(CONST D3DCLIPSTATUS9* pClipStatus)`|399–401 N|
|H403|`STDMETHOD(GetClipStatus)(D3DCLIPSTATUS9* pClipStatus)`|403–405 N|
|H407|`STDMETHOD(GetTexture)(DWORD Stage, IDirect3DBaseTexture9** ppTexture)`|407–410 N|
|H412|`STDMETHOD(SetTexture)(DWORD Stage, IDirect3DBaseTexture9* pTexture)`|412–415 N|
|H417|`STDMETHOD(GetTextureStageState)(DWORD Stage, D3DTEXTURESTAGESTATETYPE Type, DWORD* pValue)`|417–421 N|
|H423|`STDMETHOD(SetTextureStageState)(DWORD Stage, D3DTEXTURESTAGESTATETYPE Type, DWORD Value)`|423–427 N|
|H429|`STDMETHOD(GetSamplerState)(DWORD Sampler, D3DSAMPLERSTATETYPE Type, DWORD* pValue)`|429–433 N|
|H435|`STDMETHOD(SetSamplerState)(DWORD Sampler, D3DSAMPLERSTATETYPE Type, DWORD Value)`|435–439 N|
|H441|`STDMETHOD(ValidateDevice)(DWORD* pNumPasses)`|441–443 N|
|H445|`STDMETHOD(SetPaletteEntries)(UINT PaletteNumber, CONST PALETTEENTRY* pEntries)`|445–448 N|
|H450|`STDMETHOD(GetPaletteEntries)(UINT PaletteNumber, PALETTEENTRY* pEntries)`|450–453 N|
|H455|`STDMETHOD(SetCurrentTexturePalette)(UINT PaletteNumber)`|455–457 N|
|H459|`STDMETHOD(GetCurrentTexturePalette)(UINT *PaletteNumber)`|459–461 N|
|H463|`STDMETHOD(SetScissorRect)(CONST RECT* pRect)`|463–465 N|
|H467|`STDMETHOD(GetScissorRect)(RECT* pRect)`|467–469 N|
|H471|`STDMETHOD(SetSoftwareVertexProcessing)(BOOL bSoftware)`|471–473 N|
|H475|`STDMETHOD_(BOOL, GetSoftwareVertexProcessing)()`|475–476 I|
|H478|`STDMETHOD(SetNPatchMode)(float nSegments)`|478–480 N|
|H482|`STDMETHOD_(float, GetNPatchMode)()`|482–483 I|
|H485|`STDMETHOD(DrawPrimitive)(D3DPRIMITIVETYPE PrimitiveType, UINT StartVertex, UINT PrimitiveCount)`|485–489 N|
|H491|`STDMETHOD(DrawIndexedPrimitive)(D3DPRIMITIVETYPE, INT BaseVertexIndex, UINT MinVertexIndex, UINT NumVertices, UINT startIndex, UINT primCount)`|491–498 N|
|H500|`STDMETHOD(DrawPrimitiveUP)(D3DPRIMITIVETYPE PrimitiveType, UINT PrimitiveCount, CONST void* pVertexStreamZeroData, UINT VertexStreamZeroStride)`|500–505 N|
|H507|`STDMETHOD(DrawIndexedPrimitiveUP)(D3DPRIMITIVETYPE PrimitiveType, UINT MinVertexIndex, UINT NumVertices, UINT PrimitiveCount, CONST void* pIndexData, D3DFORMAT IndexDataFormat, CONST void* pVertexStreamZeroData, UINT VertexStreamZeroStride)`|507–516 N|

28项；第十五批五完整签名与已写后全文回读报告及checklist003逐项核对，五Reviewed框已勾，checklist003已全文回读。既有体分类：H475/H482为2个显式体，其余26个N在precomp.hpp:65展开为体。SourceLocated；H377–485二十五项有限source/candidate Reviewed/Reviewed，其余3项未审。全部已按[分页表](types-e01.md)转录至checklist003/004，checklist003 Reviewed25/25余0、004仍0；支持/验收及页组、E01、M01和全局父门均不勾。完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；candidate NeedsEvidence，mapping Unknown；Confirmed/NotImplemented新增0，NeedsEvidence不等于等价或缺实现，不修复。Stage3GlobalLocked至全部13模块二阶段结束且另获授权。

下一真实五ID仅据本页剩余三项及[inventory004](methods-e01-004.md)前两项读取返回，均NotReviewed/NotReviewed；仅登记，不开展source/candidate审查：
- M01-F014-H491 · `STDMETHOD(CD3DDeviceWrapper::DrawIndexedPrimitive)(D3DPRIMITIVETYPE, INT BaseVertexIndex, UINT MinVertexIndex, UINT NumVertices, UINT startIndex, UINT primCount)` · H491–498 N。
- M01-F014-H500 · `STDMETHOD(CD3DDeviceWrapper::DrawPrimitiveUP)(D3DPRIMITIVETYPE PrimitiveType, UINT PrimitiveCount, CONST void* pVertexStreamZeroData, UINT VertexStreamZeroStride)` · H500–505 N。
- M01-F014-H507 · `STDMETHOD(CD3DDeviceWrapper::DrawIndexedPrimitiveUP)(D3DPRIMITIVETYPE PrimitiveType, UINT MinVertexIndex, UINT NumVertices, UINT PrimitiveCount, CONST void* pIndexData, D3DFORMAT IndexDataFormat, CONST void* pVertexStreamZeroData, UINT VertexStreamZeroStride)` · H507–516 N。
- M01-F014-H518 · `STDMETHOD(CD3DDeviceWrapper::ProcessVertices)(UINT SrcStartIndex, UINT DestIndex, UINT VertexCount, IDirect3DVertexBuffer9* pDestBuffer, IDirect3DVertexDeclaration9* pVertexDecl, DWORD Flags)` · H518–525 N。
- M01-F014-H527 · `STDMETHOD(CD3DDeviceWrapper::CreateVertexDeclaration)(CONST D3DVERTEXELEMENT9* pVertexElements, IDirect3DVertexDeclaration9** ppDecl)` · H527–530 N。
