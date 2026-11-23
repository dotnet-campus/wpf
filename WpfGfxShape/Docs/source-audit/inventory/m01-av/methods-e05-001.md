# M01 E05 方法清单 001：cpp九定义

[类型/去重/支持](types-e05.md) · [宏六体](methods-e05-002.md) · [独立签名框](../../checklists/m01-av/methods-e05.md)

S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；唯一owner M01-F031=`core/av/hwmediabuffer.cpp`；类型CHWMFMediaBuffer。沿用前轮完整原体读取，本轮必要窗口核对真实签名与行，不重读全原。无本地条件分支；外部配置Unknown。
E05 known15、Reviewed15；M01 known700、Reviewed700。M004/M005仅补既有登记、不重复新审；M006–M008三份新报告已分别写入并全文回读后勾框登记。known不是完整分母；完整M01分母Unknown / MethodInventoryIncomplete。

| 稳定方法ID | 完整限定签名（SAL按原声明/定义） | cpp定义行 | 状态 |
|---|---|---|---|
| M01-F031-M001 | `CHWMFMediaBuffer::CHWMFMediaBuffer(__in UINT uiID, __in LONG continuity, __in UINT uiWidth, __in UINT uiHeight, __in D3DFORMAT format, __in CD3DDeviceLevel1 *pRenderDevice, __in CD3DDeviceLevel1 *pMixerDevice)` | 30–56 | Reviewed；[报告已全文回读](../../reviews/m01-av/M01-E05-M001.md) |
| M01-F031-M002 | `CHWMFMediaBuffer::~CHWMFMediaBuffer(void)`（__override） | 58–82 | Reviewed；[报告已全文回读](../../reviews/m01-av/M01-E05-M002.md) |
| M01-F031-M003 | `HRESULT CHWMFMediaBuffer::GetBitmapSource(__in bool syncChannel, __in_opt CD3DDeviceLevel1 *pDisplayDevice, __deref_out IWGXBitmapSource **ppIBitmapSource)`（__override） | 95–142 | Reviewed；[报告已全文回读](../../reviews/m01-av/M01-E05-M003.md)，M003-N01 NeedsEvidence |
| M01-F031-M004 | `HRESULT CHWMFMediaBuffer::DoneWithBitmap(void)`（__override） | 157–165 | Reviewed；[报告已全文回读](../../reviews/m01-av/M01-E05-M004.md)，M004-N01 NeedsEvidence |
| M01-F031-M005 | `HRESULT CHWMFMediaBuffer::Init(void)`（__override） | 181–255 | Reviewed；[报告已全文回读](../../reviews/m01-av/M01-E05-M005.md)，M005-N01 NeedsEvidence |
| M01-F031-M006 | `HRESULT CHWMFMediaBuffer::CreateMixerTexture(void)`（h virtual） | 268–299 | Reviewed；[报告已全文回读](../../reviews/m01-av/M01-E05-M006.md)，M006-N01 NeedsEvidence |
| M01-F031-M007 | `HRESULT CHWMFMediaBuffer::CacheTextureOnBitmap(void)` | 316–354 | Reviewed；[报告已全文回读](../../reviews/m01-av/M01-E05-M007.md)，M007-N01 NeedsEvidence |
| M01-F031-M008 | `HRESULT CHWMFMediaBuffer::GetSurfaceDescription(__in D3DPOOL d3dPool, __out D3DSURFACE_DESC *pD3DSurfaceDesc)` | 365–405 | Reviewed；[报告已全文回读](../../reviews/m01-av/M01-E05-M008.md)，M008-N01 NeedsEvidence |
| M01-F031-M009 | `HRESULT CHWMFMediaBuffer::CopyBitmap(__in bool fetchData)` | 419–519 | Reviewed；[报告已全文回读](../../reviews/m01-av/M01-E05-M009.md)，M009-N01 NeedsEvidence |

h的相同声明不另计；CopyBitmap默认true不是新重载；private复制构造/赋值仅声明不计可执行体；继承方法仍归基类。当前cpp九体及宏六体均已报告全文回读并登记，M01 Reviewed700/known700、E05 15/15；本批仅新增后三宏3，不重复审查cpp九体或前三宏。下一真实queue组仅名字：E06 — swmediabuffer.cpp / swmediabuffer.h；仅读队列不展开不领取。支持/映射/验收与全部父门Unknown未勾；NotRun；Stage3GlobalLocked至全部13模块二阶段结束且另获授权。不推Equivalent或NotImplemented，不修复。
