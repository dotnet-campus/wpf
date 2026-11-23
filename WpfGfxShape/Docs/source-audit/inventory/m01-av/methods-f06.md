# M01 F06 internal.h 完整声明/定义分类库存

[类型/配置](types-f06.md) · [真实分类框](../../checklists/m01-av/methods-f06.md) · [独立支持review](../../reviews/m01-av/M01-F06-support.md)
S=src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/；唯一物理owner M01-F033。已实际全文读internal.h1–111 EOF。以下保留原宏签名及注解，D为声明支持ID，不是可执行methodId；PURE与显式=0分开登记，不生成方法Reviewed。

| 支持ID | 完整宏/自由函数签名 | 行 | 分类/定义owner |
|---|---|---|---|
| F06-D01 | `STDMETHOD_(void, IMediaDeviceConsumer::SetIDirect3DDevice9)(THIS_ IN IDirect3DDevice9 *pIDirect3DDevice9) PURE` | 29–32 | 纯虚；实现引用F11/F069 MediaDeviceConsumer，已有M006不重计 |
| F06-D02 | `STDMETHOD(IAVSurfaceRenderer::BeginComposition)(THIS_ IN CMilSlaveVideo *pCaller, IN BOOL displaySetChanged, IN BOOL syncChannel, IN OUT LONGLONG *pLastCompositionSampleTime, OUT BOOL *pbNewFrame) PURE` | 37–44 | 纯虚 |
| F06-D03 | `STDMETHOD(IAVSurfaceRenderer::BeginRender)(THIS_ IN CD3DDeviceLevel1 *pDeviceLevel1, OUT IWGXBitmapSource **ppWICBitmapSource) PURE` | 46–50 | 纯虚 |
| F06-D04 | `STDMETHOD(IAVSurfaceRenderer::EndRender)(THIS_) PURE` | 52–54 | 纯虚 |
| F06-D05 | `STDMETHOD(IAVSurfaceRenderer::EndComposition)(THIS_ IN CMilSlaveVideo *pCaller) PURE` | 56–59 | 纯虚 |
| F06-D06 | `STDMETHOD(IAVSurfaceRenderer::GetContentRectF)(THIS_ OUT MilPointAndSizeF *prcContent) = 0` | 61–64 | 显式纯虚 |
| F06-D07 | `STDMETHOD(IAVSurfaceRenderer::GetContentRect)(THIS_ OUT MilPointAndSizeL *prcContent) = 0` | 66–69 | 显式纯虚 |
| F06-D08 | `STDMETHOD(IMILSurfaceRendererProvider::GetSurfaceRenderer)(THIS_ OUT IAVSurfaceRenderer **ppSurfaceRenderer) PURE` | 74–77 | 纯虚 |
| F06-D09 | `STDMETHOD(IMILSurfaceRendererProvider::RegisterResource)(THIS_ IN CMilSlaveVideo *pSlaveVideo) PURE` | 79–82 | 纯虚 |
| F06-D10 | `STDMETHOD(IMILSurfaceRendererProvider::UnregisterResource)(THIS_ IN CMilSlaveVideo *pSlaveVideo) PURE` | 84–87 | 纯虚 |
| F06-D11 | `HRESULT AvDllInitialize(void)` | 90–93 | 仅声明；定义A05/F042 milav.cpp33–48，M01-F042-M001已有Reviewed |
| F06-D12 | `void AvDllShutdown(void)` | 95–98 | 仅声明；定义A05/F042 milav.cpp59–67，M01-F042-M002已有Reviewed |
| F06-D13 | `HRESULT AvDllCanUnloadNow(void)` | 100–103 | 仅声明；定义owner Unknown / NeedsEvidence |
| F06-D14 | `HRESULT AvDllGetClassObject(__in REFCLSID clsid, __in REFIID riid, __deref_out void **ppv)` | 105–110 | 仅声明；定义owner Unknown / NeedsEvidence |

D02–D07已有实现owner引用A09 DummySurfaceRenderer（F015 cpp/F016 h）、C03 CFakePP（F026 cpp/F027 h）、C06 EvrPresenter::AVSurfaceRenderer（F023 cpp/F024 h）；D08–D10引用A10 CWmpPlayer（F078 cpp/F079 h）、C03 CFakePP。这不是全实现集合或逐项ABI验收，不把派生方法归F033，不重复生成既有组known；C06另有C07/F025 inline owner，不能合并复制。
D13/D14限定src/Microsoft.DotNet.Wpf/src/WpfGfx文本检索仅命中本头声明；未证明所有配置、生成物或外部链接闭包，不等于缺实现。

本文件显式函数体0、inline定义0、本地宏定义0；10纯虚+4自由函数声明，不加可执行known或Reviewed。继承IUnknown的实体及SDK宏生成/配置数量Unknown，不据本地0推依赖0。候选仅queue-f的Core/Av/VideoComposition.cs、IndependentMediaIdentity.cs粗入口，未作逐项映射，全部CandidateOnly / NeedsEvidence。完整模块分母Unknown / MethodInventoryIncomplete；NotRun，父验收未勾，Stage3GlobalLocked保持。
