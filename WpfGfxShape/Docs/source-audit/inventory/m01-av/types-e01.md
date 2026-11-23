# M01 E01 / F014 完整header类型与声明边界

唯一queue：[E01](../../plans/m01-av/queue-e.md)。唯一物理源 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/d3ddevicewrapper.h`，1–839已分窗读至EOF（截断窗口另补读）。只有一个定义类型：H29–837 `class CD3DDeviceWrapper : public IDirect3DDevice9, public IDirect3DVideoDevice9`。无嵌套类型、模板、自由函数或文件内条件编译分支。H25 pragma once；H313–329 warning push/disable4995/pop不产生方法或配置变体。

H833–836字段：`long m_ulRef; IDirect3DDevice9 *m_pD3DDevice; CD3DWrapper *m_pD3DWrapper; UINT m_uiID;`。字段不足以推断设备绑定、COM identity及释放行为。H27 MtExtern为外部meter声明，非可执行定义。H38 `DECLARE_METERHEAP_CLEAR(ProcessHeap, Mt(CD3DDeviceWrapper))`实例产生6方法；唯一owner F014，不把MemUtils宏支持再计M11，也不复制B07的其他类实例。

## 仅声明（20项，不计可执行known，不勾Reviewed）
下列均属于CD3DDeviceWrapper；COM声明使用STDMETHOD/STDMETHOD_保留ABI宏。定义owner **Unknown/Unlocated / NeedsEvidence**：本轮仅核原头全结构及必要宏，不重做前位全workspace搜索，不将历史“无命中”追认为本轮证据。下列20项均以分号结束、无本地体；不计可执行known，不能据此判缺实现。待后续定位实际定义owner及构建/SDK来源；此处只保留NeedsEvidence文字，不引用或创建空问题单。

| H行 | 完整声明签名 | 状态 |
|---|---|---|
|34|`CD3DDeviceWrapper::CD3DDeviceWrapper()`（protected）|DeclarationOnly / owner Unknown|
|35|`virtual CD3DDeviceWrapper::~CD3DDeviceWrapper()`（protected）|DeclarationOnly / owner Unknown|
|40–44|`static HRESULT CD3DDeviceWrapper::Create(__in_ecount(1) IDirect3DDevice9 *pD3DDevice, __in_ecount(1) IDirect3D9 *pD3DWrapper, __deref_out_ecount(1) CD3DDeviceWrapper **ppD3DeviceWrapper)`|DeclarationOnly / owner Unknown|
|50–53|`STDMETHOD(CD3DDeviceWrapper::QueryInterface)(REFIID riid, __deref_out_ecount(1) LPVOID* ppvObject)`|DeclarationOnly / owner Unknown|
|55–56|`STDMETHOD_(ULONG, CD3DDeviceWrapper::AddRef)()`|DeclarationOnly / owner Unknown|
|58–59|`STDMETHOD_(ULONG, CD3DDeviceWrapper::Release)()`|DeclarationOnly / owner Unknown|
|74–76|`STDMETHOD(CD3DDeviceWrapper::GetDirect3D)(__deref_out_ecount(1) IDirect3D9** ppD3D9)`|DeclarationOnly / owner Unknown|
|78–80|`STDMETHOD(CD3DDeviceWrapper::GetDeviceCaps)(__out_ecount(1) D3DCAPS9* pCaps)`|DeclarationOnly / owner Unknown|
|82–85|`STDMETHOD(CD3DDeviceWrapper::GetDisplayMode)(UINT iSwapChain, D3DDISPLAYMODE* pMode)`|DeclarationOnly / owner Unknown|
|87–89|`STDMETHOD(CD3DDeviceWrapper::GetCreationParameters)(__out_ecount(1) D3DDEVICE_CREATION_PARAMETERS *pParameters)`|DeclarationOnly / owner Unknown|
|158–167|`STDMETHOD(CD3DDeviceWrapper::CreateTexture)(UINT Width, UINT Height, UINT Levels, DWORD Usage, D3DFORMAT Format, D3DPOOL Pool, __deref_out_ecount(1) IDirect3DTexture9** ppTexture, __out_ecount(1) HANDLE* pSharedHandle)`|DeclarationOnly / owner Unknown|
|253–259|`STDMETHOD(CD3DDeviceWrapper::StretchRect)(IDirect3DSurface9* pSourceSurface, CONST RECT* pSourceRect, IDirect3DSurface9* pDestSurface, CONST RECT* pDestRect, D3DTEXTUREFILTERTYPE Filter)`|DeclarationOnly / owner Unknown|
|261–265|`STDMETHOD(CD3DDeviceWrapper::ColorFill)(__inout_ecount(1) IDirect3DSurface9* pSurface, __in_ecount(1) CONST RECT* pRect, D3DCOLOR color)`|DeclarationOnly / owner Unknown|
|267–274|`STDMETHOD(CD3DDeviceWrapper::CreateOffscreenPlainSurface)(UINT Width, UINT Height, D3DFORMAT Format, D3DPOOL Pool, __deref_out_ecount(1) IDirect3DSurface9** ppSurface, __out_ecount(1) HANDLE* pSharedHandle)`|DeclarationOnly / owner Unknown|
|276–279|`STDMETHOD(CD3DDeviceWrapper::SetRenderTarget)(DWORD RenderTargetIndex, IDirect3DSurface9* pRenderTarget)`|DeclarationOnly / owner Unknown|
|281–284|`STDMETHOD(CD3DDeviceWrapper::GetRenderTarget)(DWORD RenderTargetIndex, IDirect3DSurface9** ppRenderTarget)`|DeclarationOnly / owner Unknown|
|776–785|`STDMETHOD(CD3DDeviceWrapper::CreateSurface)(THIS_ UINT Width, UINT Height, UINT BackBuffers, D3DFORMAT Format, D3DPOOL Pool, DWORD Usage, IDirect3DSurface9** ppSurface, HANDLE* pSharedHandle)`|DeclarationOnly / owner Unknown|
|800–803|`STDMETHOD(CD3DDeviceWrapper::GetDXVAGuids)(THIS_ DWORD* pNumGuids, GUID* pGuids)`|DeclarationOnly / owner Unknown|
|817–823|`STDMETHOD(CD3DDeviceWrapper::CreateDXVADevice)(THIS_ GUID* pGuid, DXVAUncompDataInfo* pUncompData, LPVOID pData, DWORD DataSize, IDirect3DDXVADevice9** ppDXVADevice)`|DeclarationOnly / owner Unknown|
|828–830|`STDMETHOD(CD3DDeviceWrapper::GetInternalDevice)(__deref_out_ecount(1) IDirect3DDevice9 **ppD3DDevice)`|DeclarationOnly / owner Unknown|

## 执行清单与配置去重
[001](methods-e01-001.md)至[005](methods-e01-005.md)按完整签名登记128可执行实例：H38六个allocation overload + 122个显式/NOTIMPL方法；另20声明，合148签名。方法ID采用F014加物理起始行（Hnnn）；宏实例M001–M006。每行owner均M01/E01/F014。STDMETHOD(X)表示HRESULT COM调用约定方法，STDMETHOD_(T,X)保留T返回；表内类名限定是清单表示，不改源。
NOTIMPL_METHOD真实支持 `core/av/precomp.hpp:65`：`{ RIP("METHOD NOT IMPLEMENTED"); RRETURN(E_NOTIMPL); }`；它是执行体，不因header/宏排除。RIP/Assert在具体配置中的行为、头可达性和SDK接口展开Unknown。PERFMETER双分支仅支持配置，不重复实例计数。无本文件模板实例。SDK隐式生成/ABI支持分母Unknown，不擅加推测方法。

候选入口（均NeedsEvidence）：`WpfGfxShape/Code/WpfGfxShape/Core/Av/VideoComposition.cs`、`IndependentVideoFrameOwner.cs`；资源/设备候选另见`Abi/Direct3D9Factory.cs`（仅链接M08设备职责，不将其计作E01定义）。全部映射Unknown，非Equivalent或NotImplemented。
## 本轮目录核验与分页（非行为审查）
本轮完整回读types及methods-e01-001..005六页；原header逐窗H1–136、H131–168、H159–282、H281–400、H401–520、H521–640、H641–750、H751–839核至EOF，截断均由重叠窗口补齐。核MemUtils.h:200–250（宏229–235）与precomp.hpp:45–80（宏65）；原树宏定义文本检索两宏各仅此定义。未作预处理、编译或SDK全闭包验证。

| inventory页 | allocation / 显式 / NOTIMPL | 已核定义数 |
|---|---|---|
|001|6 / 6 / 10|22|
|002|0 / 0 / 28|28|
|003|0 / 2 / 26|28|
|004|0 / 0 / 28|28|
|005|0 / 0 / 22|22|
|合计|6 / 8 / 114|128|

20仅声明逐项与原header分号/无体边界核对；128+20=148签名。可见本地定义目录核验完整，支持/包含/实际配置/SDK隐式成员及外部声明定义闭包仍Partial / NeedsEvidence，不能称E01完整分母已闭合。方法计数单位为F014类内真实定义或宏实例；NOTIMPL宏支持不另复制114次支持方法，MemUtils支持不复制M11；M08设备职责仅交叉引用，不搬迁或重计F014物理体。未来若声明在M08定位到定义，按实际定义physical owner归属，不在E01补一份相同体。

按真实inventory顺序连续切页；以下六页方法框已齐全，新增002–006逐页写入后全文回读再创建下一页。本次仅文档转录，未重新调查header或读取实现行为：

| checklist页 | inventory顺序 / ID（均M01-F014-） | 项数 | 状态 |
|---|---|---|---|
|[methods-e01-001.md](../../checklists/m01-av/methods-e01-001.md)|1–25：001全部22项＋002 H169/H181/H191|25|已创建，全部未勾NotReviewed|
|[methods-e01-002.md](../../checklists/m01-av/methods-e01-002.md)|26–50：002 H200–H372|25|已创建，全部未勾NotReviewed|
|[methods-e01-003.md](../../checklists/m01-av/methods-e01-003.md)|51–75：003 H377–H485|25|已创建，全部未勾NotReviewed|
|[methods-e01-004.md](../../checklists/m01-av/methods-e01-004.md)|76–100：003 H491/H500/H507＋004 H518–H629|25|已创建，全部未勾NotReviewed|
|[methods-e01-005.md](../../checklists/m01-av/methods-e01-005.md)|101–125：004 H634–H660＋005 H666–H790|25|已创建，全部未勾NotReviewed|
|[methods-e01-006.md](../../checklists/m01-av/methods-e01-006.md)|126–128：005 H793/H805/H811|3|已创建，全部未勾NotReviewed|

核验后登记：E01 known128 / Reviewed0；M01 known647 / Reviewed519（既有519＋本轮完整核验inventory128），新增Reviewed0。已建checklist128/128（25+25+25+25+25+3），无剩余PendingChecklist；6个allocation、8个显式及114个源方法宏有体均各有独立未勾框，20仅声明不混入方法框。新增103项均保留完整参数、稳定ID和source链接，各页验收gate未勾。下一首审方法仅读签名：M01-F014-M001 `__allocator inline __bcount(cb) void * __cdecl CD3DDeviceWrapper::operator new(size_t cb)`（H38/A230）；本轮未审，不创建空review，不新增行为结论。全模块方法分母Unknown / MethodInventoryIncomplete；13模块二阶段父门未全完成前Stage3GlobalLocked，之后修复仍须另获授权。支持/验收门未勾；x86/x64/托管NotRun。无委派、终端脚本、运行、源码修改或artifacts整理。
