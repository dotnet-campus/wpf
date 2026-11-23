# M01 E02 显式方法清单001

[类型/去重/支持](types-e02.md) · [宏页](methods-e02-002.md) · [完整签名框](../../checklists/m01-av/methods-e02.md)
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`，F017=dxvamanagerwrapper.cpp，F018=dxvamanagerwrapper.h，owner M01。以下完整签名均限定类型CDXVAManagerWrapper；STDMETHODIMP=HRESULT，保留调用约定宏。分支default（无文件内#if），架构配置未证。
当前登记：本页known12 / Reviewed12，M001–M012仅静态Reviewed。先将[M011既有报告](../../reviews/m01-av/M01-E02-M011.md)全文回读1–22并补齐签名框/inventory/index/I001至658节点，非本轮新审；再唯一新审[M012 HrFindInterface](../../reviews/m01-av/M01-E02-M012.md)，独立shortreport写后全文回读1–13、14–21后勾框，签名框已写后回读17–41。当前M01 Reviewed659/known668、E02 Reviewed12/known21余9，显式12/12、宏0/9；known不增，支持不另计。M011-N01服务/IID/输出引用及M012-N01 QI钩子/外层引用、错误和候选身份映射均NeedsEvidence，非Equivalent/Confirmed/NotImplemented，不修复。完整分母Unknown，支持/映射/本页及父门Unknown且未勾；x86/x64/托管NotRun，Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。后9宏另派，不扩。

以下为656历史节点，不覆盖当前登记：本页known12 / Reviewed9。当前M001–M009仅静态Reviewed；M007旧登记已核回读，本轮新增[M008 TestDevice](../../reviews/m01-av/M01-E02-M008.md)、[M009 LockDevice](../../reviews/m01-av/M01-E02-M009.md)独立报告均已写后全文回读再勾框；M008-N01句柄有效性/错误/并发、M009-N01入口竞争/底层锁序/输出引用均待证。E02 Reviewed9/known21余12，M01 Reviewed656/known668；宏页0/9，本轮新审2，known不增。M010在本轮授权内待交付，M011–M012及宏未审、不自动继续。mapping/finding=NeedsEvidence，关联[I001](../../issues/m01-av/M01-E02-I001.md)，不是Equivalent/Confirmed/NotImplemented。M006-N01为句柄owner、失败输出及候选取得合同待证；M001–M005历史结论不变，M004旧登记不重复计数。每行source=SourceLocated；有限候选/必要支持不另计Reviewed，不扩大为全部设备系统。完整分母Unknown，支持/映射/父验收未勾；x86/x64/托管NotRun，Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。

| methodId | 完整签名（均CDXVAManagerWrapper::） | 定义/声明 |
|---|---|---|
| M01-F017-M001 | `CDXVAManagerWrapper::CDXVAManagerWrapper(UINT uiID)` | cpp31–46 / h82 |
| M01-F017-M002 | `virtual CDXVAManagerWrapper::~CDXVAManagerWrapper()` | cpp53–68 / h83 |
| M01-F017-M003 | `HRESULT CDXVAManagerWrapper::Initialize()` | cpp75–83 / h85 |
| M01-F017-M004 | `static HRESULT CDXVAManagerWrapper::Create(UINT uiID, UINT* resetToken, __deref_out_ecount(1) CDXVAManagerWrapper **ppDXVAManagerWrapper)` | cpp90–129 / h36–40 |
| M01-F017-M005 | `STDMETHODIMP CDXVAManagerWrapper::ResetDevice(IDirect3DDevice9 *pDevice, UINT resetToken)` | cpp136–176 / h49–51(Reason) |
| M01-F017-M006 | `STDMETHODIMP CDXVAManagerWrapper::OpenDeviceHandle(HANDLE *phDevice)` | cpp178–188 / h53–54 |
| M01-F017-M007 | `STDMETHODIMP CDXVAManagerWrapper::CloseDeviceHandle(HANDLE hDevice)` | cpp190–200 / h56–57 |
| M01-F017-M008 | `STDMETHODIMP CDXVAManagerWrapper::TestDevice(HANDLE hDevice)` | cpp202–212 / h59–60 |
| M01-F017-M009 | `STDMETHODIMP CDXVAManagerWrapper::LockDevice(HANDLE hDevice, IDirect3DDevice9 **ppDevice, BOOL fBlock)` | cpp214–255 / h62–65 |
| M01-F017-M010 | `STDMETHODIMP CDXVAManagerWrapper::UnlockDevice(HANDLE hDevice, BOOL fSaveState)` | cpp257–272 / h67–69 |
| M01-F017-M011 | `STDMETHODIMP CDXVAManagerWrapper::GetVideoService(HANDLE hDevice, REFIID riid, void **ppAccelServices)` | cpp274–286 / h71–74 |
| M01-F017-M012 | `STDMETHODIMP CDXVAManagerWrapper::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` | cpp298–330 / h80(ppv) |

拆批：首M001单独；M002生命周期复杂独占；M003初始化另批；M004工厂失败清理独占；M005设备重置独占；M006–M008最多3；M009锁独占；M010–M012按合同复杂度1–3；宏页另分最多3。拆批不是自动授权。
- [ ] 本页12方法静态交付及映射验收。
- [ ] 类型页支持、配置/生成/外部owner及全部父门。
