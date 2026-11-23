# M01 F06 声明分类真实子框

[14项精确签名及声明处置](../../inventory/m01-av/methods-f06.md) · [类型库存](../../inventory/m01-av/types-f06.md) · [支持报告](../../reviews/m01-av/M01-F06-support.md)

以下勾选仅为原文声明分类/处置登记，不是Reviewed方法定义，也不是支持验收。

- [x] F06-D01 IMediaDeviceConsumer::SetIDirect3DDevice9：STDMETHOD_ PURE，声明处置转引F11既有定义。
- [x] F06-D02 IAVSurfaceRenderer::BeginComposition：STDMETHOD PURE。
- [x] F06-D03 IAVSurfaceRenderer::BeginRender：STDMETHOD PURE。
- [x] F06-D04 IAVSurfaceRenderer::EndRender：STDMETHOD PURE。
- [x] F06-D05 IAVSurfaceRenderer::EndComposition：STDMETHOD PURE。
- [x] F06-D06 IAVSurfaceRenderer::GetContentRectF：显式=0。
- [x] F06-D07 IAVSurfaceRenderer::GetContentRect：显式=0。
- [x] F06-D08 IMILSurfaceRendererProvider::GetSurfaceRenderer：STDMETHOD PURE。
- [x] F06-D09 IMILSurfaceRendererProvider::RegisterResource：STDMETHOD PURE。
- [x] F06-D10 IMILSurfaceRendererProvider::UnregisterResource：STDMETHOD PURE。
- [x] F06-D11 HRESULT AvDllInitialize(void)：仅声明，定义A05/F042/M001，不重计。
- [x] F06-D12 void AvDllShutdown(void)：仅声明，定义A05/F042/M002，不重计。
- [x] F06-D13 HRESULT AvDllCanUnloadNow(void)：仅声明，定义owner Unknown / NeedsEvidence，不判缺实现。
- [x] F06-D14 HRESULT AvDllGetClassObject(__in REFCLSID clsid, __in REFIID riid, __deref_out void **ppv)：仅声明，定义owner Unknown / NeedsEvidence。
- [x] 3接口、2前向声明、10纯虚、4自由声明、0本地显式函数体及SDK宏边界已据types/库存/支持报告分类登记。
- [ ] SDK/PCH/宏模式/ABI/生成及实际编译链接配置闭包：Unknown。
- [ ] 全实现/消费者/未定位定义及候选逐项双向映射验收：NeedsEvidence，Confirmed0。
- [ ] F06/M01/全部13模块第二阶段父验收：Unknown。

精确宏签名、参数注解及行范围以链接的唯一库存为准；D02–D10实现owner沿既有组引用，不复制为F033定义。有限文本分类完成，新增可执行known0、定义Reviewed0；M01 Reviewed1026/known1026不变，完整分母Unknown / MethodInventoryIncomplete。NotRun；Stage3GlobalLocked至全部13模块第二阶段结束且另获授权，不修复、不推等价、不等价或缺实现。
