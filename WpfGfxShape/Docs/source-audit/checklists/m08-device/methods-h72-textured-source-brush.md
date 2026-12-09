# M08 H72 普通纹理色源画刷：提交与引用归还

<a id="h72-textured-source-brush-review"></a>

从[唯一串行入口](../../reviews/m01-av/index.md#m08-serial-after-h71)领取 [H72／B／C4](../../plans/m08-device/queue-001.md#L72)。归属 [H72a／H72b](../../inventory/m08-device/files-002.md#L68-L69)；范围为 `CHwTexturedColorSourceBrush` 一类。队列的「实现化」在本类实际只是把已给定的纹理色源适配到管线，不创建、实现化或释放主纹理色源。以下以物理键和定义首行为局部键，不新造正式 methodId；勾选仅表示 `SourceLocated / Reviewed`（原生有限静态）。

## H72a · 定义逐键

- [x] H72a:24 · [`CHwTexturedColorSourceBrush(__in_ecount(1) CD3DDeviceLevel1 *, __in_ecount(1) CHwTexturedColorSource *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwTexturedColorSourceBrush.cpp#L24-L30) · h42–45。转发设备给 `CHwBrush`，直接保存主纹理色源指针，空函数体；不派生、创建或 `AddRef`。基类也只保存设备指针。
- [x] H72a:39 · [`~CHwTexturedColorSourceBrush()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwTexturedColorSourceBrush.cpp#L39-L41) · h46 为虚析构。函数体为空，本层不归还主纹理色源或解绑；与 `SendOperations` 的临时遮罩归还分开。
- [x] H72a:50 · [`STDMETHODIMP_(ULONG) AddRef()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwTexturedColorSourceBrush.cpp#L50-L55) · h48–49。声明标明不支持；发 `RIP` 诊断，若继续则返回 `1`，不增加计数、不延长对象或主色源寿命。
- [x] H72a:64 · [`STDMETHODIMP_(ULONG) Release()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwTexturedColorSourceBrush.cpp#L64-L69) · h48–50。发 `RIP` 诊断，若继续则返回 `0`；不删除自身、不归还主色源，不是正常清理入口。
- [x] H72a:78 · [`HRESULT SendOperations(__inout_ecount(1) CHwPipelineBuilder *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwTexturedColorSourceBrush.cpp#L78-L105) · h52–56 声明为 `override`。局部遮罩初始化为空；断言主色源，先 `Set_Texture`，再 `GetMaskColorSource`。成功且非空时重置遮罩 alpha scale，再 `Mul_AlphaMask`；空遮罩跳过这两步。三个 `IFC` 遇首个失败跳共同清理；`ReleaseInterfaceNoNULL` 仅归还非空局部遮罩引用，本方法不撤回已提交的条目，末尾 `RRETURN(hr)`。

## H72b · 声明与覆盖反查

- [头文件 1–66](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwTexturedColorSourceBrush.h)：h42–56 五条声明逐一配到上列定义；h36／37／38 分别为私有标量、数组和 placement 分配声明，文件注释说明故意不定义，登记为声明支持，不算 `NotImplemented`。h61 仅指针字段，无本地内联体。
- [实现 1–108](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwTexturedColorSourceBrush.cpp)：五个自有显式定义均对应唯一勾选键；反查无多勾、局部差集为空。头文件定义为零；继承、隐式成员、宏、包含和调用点不入账。此范围不替代正式方法／支持分母。

## 直接边与待证

- [H71 `GetMaskColorSource`](methods-h71-textured-color-source.md#h71a--逐签名证据)沿用原证：先清输出，无遮罩成功返空，有遮罩成功移交一引用，工厂失败留在 H71 自己的清理路径。H72 只归还收到的临时引用；H71 定义不重计。[释放宏](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/UtilMisc.h#L71)、[基类设备借用](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBrush.h#L38-L61)和固定功能／shader builder 调用也仅作边证。
- [原生消费点](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L2413-L2469)在 `EndLayerInternal` 的作用域中，以层的 `m_pSourceBitmap` 构建栈上画刷；无 alpha 时可选它作 fixup brush，[SourceUnder 提交](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L2738-L2756)传画刷地址，退出时结束其作用域。只核消费边，不把 H68 算入本包。
- [C4 邻近候选](../../plans/m08-device/mapping.md#L15)：[`Direct3D9BitmapBrush.SendOperationsCore`](../../../Code/WpfGfxShape/Core/Direct3D9BitmapBrush.cs#L65-L105)可见纹理优先、遮罩非空才重置和乘合、`finally` 归还非零遮罩；但[候选派生和释放](../../../Code/WpfGfxShape/Core/Direct3D9BitmapBrush.cs#L51-L63)是设上下文时派生并缓存，[释放时](../../../Code/WpfGfxShape/Core/Direct3D9BitmapBrush.cs#L107-L114)清字段并 `Dispose`，不是本类的借用和诊断合同。反向仅定位到候选层填充的 [`CreateBrush(frame.SourceBitmap, useOpaqueBlack, …)`](../../../Code/WpfGfxShape/Core/Direct3D9SurfaceRenderTarget.cs#L2979-L3030) 与 `using` 边；未证明实际工厂给出上述 C4 类型，也未闭合 sender／遮罩委托及所有权绑定，不判等价或缺实现。
- 有效配置、实际层画刷工厂与管线派发、引用配对和验收仍 `NeedsEvidence`；四格 `NotRun`，`Stage3=GlobalLocked`，正式门不动。[局部权威账](index.md#h72-textured-source-brush-local)。
