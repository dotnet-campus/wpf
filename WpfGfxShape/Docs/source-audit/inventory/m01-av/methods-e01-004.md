# E01 F014 可执行清单 004

## 当前第二十二批（覆盖下方历史）
[H660/H666/H672/H678/H684五独立段报告](../../reviews/m01-av/M01-E01-H660-H684.md)已全文写后回读1–47行，随后checklist005五个Reviewed框已勾并全文回读。本页H660 source/candidate Reviewed/Reviewed仅完整源宏及必要int4设置缓存旁证；本页28/28余0。inventory005新增四项Reviewed；M01 Reviewed629/known647、E01 Reviewed110/known128，checklist005 10/25余15。mapping Unknown / candidate NeedsEvidence，Confirmed/NotImplemented新增0；完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown。方法验收、支持闭包及全部父门未勾；Stage3GlobalLocked至全部13模块二阶段结束且另获授权。仅文档静态审查，不修复。下一真实ID仅据inventory005为H690 DeletePatch，未审。以下均为历史，不覆盖本节。

## 历史第二十一批
[H634/H638/H642/H648/H654五独立段报告](../../reviews/m01-av/M01-E01-H634-H654.md)已全文写后回读1–41行，source/candidate Reviewed/Reviewed限完整源宏及必要绑定/常量数组/查询旁证。checklist005首五Reviewed框已勾；本页27/28余1，仅H660仍NotReviewed/NotReviewed。M01 Reviewed624/known647、E01 Reviewed105/known128。mapping Unknown / candidate NeedsEvidence，Confirmed/NotImplemented新增0；完整分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown。验收与全部父门未勾；Stage3GlobalLocked至全部13模块二阶段结束且另获授权。以下进度与“下一”为历史，不覆盖本节。

H518/H527 source/candidate Reviewed/Reviewed，仅[第十六批五独立段报告](../../reviews/m01-av/M01-E01-H491-H527.md)完整源宏与必要候选数据/FVF局部；报告已全文回读，对应checklist004已勾并回读。本批H532/H536/H540/H544/H548亦为source/candidate Reviewed/Reviewed，仅[第十七批五独立段报告](../../reviews/m01-av/M01-E01-H532-H548.md)完整源宏及必要候选布局/FVF/shader局部；报告1–43行已全文回读，对应checklist004五框已勾并全文回读。本批H553/H557/H561/H567/H573亦为source/candidate Reviewed/Reviewed，仅[第十八批五独立段报告](../../reviews/m01-av/M01-E01-H553-H573.md)完整源宏及必要候选绑定/float4设置/查询旁证，报告1–38行已全文写后读；对应checklist004五框随后已勾并全文回读，末尾计数已修正回读。本轮H579/H585/H591/H597/H604亦为source/candidate Reviewed/Reviewed，仅[第十九批五独立段报告](../../reviews/m01-av/M01-E01-H579-H604.md)完整源宏及必要常量/stream候选局部，报告1–42行已全文写后回读；其后checklist004五框已勾且全文回读。第二十批H611/H616/H621/H625/H629亦为source/candidate Reviewed/Reviewed，仅[五独立短段报告](../../reviews/m01-av/M01-E01-H611-H629.md)完整源宏及必要buffer绑定/查询/索引/shader创建与错误局部，报告1–41行已全文写后回读；随后checklist004五框已勾且1–39行全文回读。本页22/28余6；其余NotReviewed/NotReviewed。本轮+5：M01 Reviewed619/known647，E01 Reviewed100/known128，checklist004 25/25余0。candidate NeedsEvidence，mapping Unknown；Confirmed/NotImplemented新增0；分母Unknown / MethodInventoryIncomplete，父支持SupportClosureUnknown；所有验收与父门未勾，Stage3GlobalLocked至全部13模块二阶段结束且另获授权，不修复。下方其余历史候选VideoComposition.cs、IndependentVideoFrameOwner.cs仍NeedsEvidence。[001](methods-e01-001.md)规则；ID前缀M01-F014-，所有签名owner CD3DDeviceWrapper。

| ID | 完整签名 | H位置/体 |
|---|---|---|
|H518|`STDMETHOD(ProcessVertices)(UINT SrcStartIndex, UINT DestIndex, UINT VertexCount, IDirect3DVertexBuffer9* pDestBuffer, IDirect3DVertexDeclaration9* pVertexDecl, DWORD Flags)`|518–525 N|
|H527|`STDMETHOD(CreateVertexDeclaration)(CONST D3DVERTEXELEMENT9* pVertexElements, IDirect3DVertexDeclaration9** ppDecl)`|527–530 N|
|H532|`STDMETHOD(SetVertexDeclaration)(IDirect3DVertexDeclaration9* pDecl)`|532–534 N|
|H536|`STDMETHOD(GetVertexDeclaration)(IDirect3DVertexDeclaration9** ppDecl)`|536–538 N|
|H540|`STDMETHOD(SetFVF)(DWORD FVF)`|540–542 N|
|H544|`STDMETHOD(GetFVF)(DWORD* pFVF)`|544–546 N|
|H548|`STDMETHOD(CreateVertexShader)(CONST DWORD* pFunction, IDirect3DVertexShader9** ppShader)`|548–551 N|
|H553|`STDMETHOD(SetVertexShader)(IDirect3DVertexShader9* pShader)`|553–555 N|
|H557|`STDMETHOD(GetVertexShader)(IDirect3DVertexShader9** ppShader)`|557–559 N|
|H561|`STDMETHOD(SetVertexShaderConstantF)(UINT StartRegister, CONST float* pConstantData, UINT Vector4fCount)`|561–565 N|
|H567|`STDMETHOD(GetVertexShaderConstantF)(UINT StartRegister, float* pConstantData, UINT Vector4fCount)`|567–571 N|
|H573|`STDMETHOD(SetVertexShaderConstantI)(UINT StartRegister, CONST int* pConstantData, UINT Vector4iCount)`|573–577 N|
|H579|`STDMETHOD(GetVertexShaderConstantI)(UINT StartRegister, int* pConstantData, UINT Vector4iCount)`|579–583 N|
|H585|`STDMETHOD(SetVertexShaderConstantB)(UINT StartRegister, CONST BOOL* pConstantData, UINT BoolCount)`|585–589 N|
|H591|`STDMETHOD(GetVertexShaderConstantB)(UINT StartRegister, BOOL* pConstantData, UINT BoolCount)`|591–595 N|
|H597|`STDMETHOD(SetStreamSource)(UINT StreamNumber, IDirect3DVertexBuffer9* pStreamData, UINT OffsetInBytes, UINT Stride)`|597–602 N|
|H604|`STDMETHOD(GetStreamSource)(UINT StreamNumber, IDirect3DVertexBuffer9** ppStreamData, UINT* OffsetInBytes, UINT* pStride)`|604–609 N|
|H611|`STDMETHOD(SetStreamSourceFreq)(UINT StreamNumber, UINT Divider)`|611–614 N|
|H616|`STDMETHOD(GetStreamSourceFreq)(UINT StreamNumber, UINT* Divider)`|616–619 N|
|H621|`STDMETHOD(SetIndices)(IDirect3DIndexBuffer9* pIndexData)`|621–623 N|
|H625|`STDMETHOD(GetIndices)(IDirect3DIndexBuffer9** ppIndexData)`|625–627 N|
|H629|`STDMETHOD(CreatePixelShader)(CONST DWORD* pFunction, IDirect3DPixelShader9** ppShader)`|629–632 N|
|H634|`STDMETHOD(SetPixelShader)(IDirect3DPixelShader9* pShader)`|634–636 N|
|H638|`STDMETHOD(GetPixelShader)(IDirect3DPixelShader9** ppShader)`|638–640 N|
|H642|`STDMETHOD(SetPixelShaderConstantF)(UINT StartRegister, CONST float* pConstantData, UINT Vector4fCount)`|642–646 N|
|H648|`STDMETHOD(GetPixelShaderConstantF)(UINT StartRegister, float* pConstantData, UINT Vector4fCount)`|648–652 N|
|H654|`STDMETHOD(SetPixelShaderConstantI)(UINT StartRegister, CONST int* pConstantData, UINT Vector4iCount)`|654–658 N|
|H660|`STDMETHOD(GetPixelShaderConstantI)(UINT StartRegister, int* pConstantData, UINT Vector4iCount)`|660–664 N|

28项；历史转录曾对照header H518–664全部签名及NOTIMPL_METHOD后缀，28个N在precomp.hpp:65展开为真实体。GetPixelShader结束于H640，H641空行。全部已按[分页表](types-e01.md)转录至checklist004/005。当前H518/H527、H532/H536/H540/H544/H548、H553/H557/H561/H567/H573、H579/H585/H591/H597/H604及H611/H616/H621/H625/H629为有限source-review/candidate-review Reviewed/Reviewed，本页Reviewed22/28；其余NotReviewed/NotReviewed。支持/验收不勾，Stage3GlobalLocked；第二十批仅新审H611–632五源宏体及报告所列必要候选局部；下一M01-F014-H634 SetPixelShader仍未审，不扩审其源体。
