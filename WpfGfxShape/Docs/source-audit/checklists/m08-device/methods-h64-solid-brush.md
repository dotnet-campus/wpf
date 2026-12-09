# M08 H64 普通纯色画刷与色源交接

<a id="h64-solid-brush-review"></a>

从[唯一串行入口](../../reviews/m01-av/index.md#m08-serial-after-h54)续接 [H64a／H64b](../../inventory/m08-device/files-002.md#L52-L53)（[B／C4](../../plans/m08-device/queue-001.md#L64)）。`CHwSolidBrush` 同时是硬件画刷和常量色源；下列六键均为 `SourceLocated / Reviewed`（原生有限静态），按原文件键和定义行定位，不另造正式 methodId。

## H64a · 逐签名证据

- [x] [`CHwSolidBrush(CD3DDeviceLevel1 *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwSolidBrush.cpp#L26-L31) · h37–39。把同一个设备传给画刷和常量色源两个基类，空体；不设置初始颜色，也不创建单独色源。
- [x] [`void SetColor(const MilColorF &)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwSolidBrush.cpp#L40-L46) · h63–65。将传入值复制到继承的 `m_color`；不转换、钳位或预乘，不保存输入引用，不消费 `CHwBrushContext`。
- [x] [`HRESULT SendOperations(CHwPipelineBuilder *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwSolidBrush.cpp#L55-L66) · h67–69。将自身的常量色源基类视图交给 `Set_Constant`，不复制色源、不在本层增减引用；`IFC` 捕获失败并经 `RRETURN` 上返，无本层重试、回退或回滚。成功表示向构建器提交条目，不等于已上传或绑定到设备。

## H64b · 逐签名证据

- [x] [`~CHwSolidBrush()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwSolidBrush.h#L42-L45) 仅在体内断言 `m_cRef == 0`，没有本地显式释放。
- [x] [`ULONG AddRef()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwSolidBrush.h#L47-L52) 把前置递增放在 `Assert` 表达式内，固定返回 `1`，不是实际计数。
- [x] [`ULONG Release()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwSolidBrush.h#L54-L61) 把后置递减放在 `Assert` 表达式内，固定返回 `0`，不据此销毁对象。不能从这两个返回值或源码断言推定生产配置的计数行为。

## 普通图形直接边 · 不计键

- **色值与上下文：** [池的纯色分支](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBrushPool.cpp#L687-L719)从 `CMILBrushSolid::m_SolidColor` 设置暂用画刷，调用 `AddRef` 后才写出画刷；这一分支不使用传入的 `hwBrushContext`。常量色源的[设备单参构造](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwConstantColorSource.h#L143-L161)不写 `m_color`，[继承 getter](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwConstantColorSource.cpp#L339-L345)按值复制当前颜色。画刷基类[只借用设备](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBrush.h#L36-L61)。
- **所有权：** 池[创建](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBrushPool.cpp#L650-L663)并在[析构](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBrushPool.cpp#L631-L639)直接删除暂用画刷；这不是 `Release` 自销毁。头注所述池用途并非唯一直接证据：[层合成](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L2439-L2469)另有栈上画刷，设置不透明黑色后在 `HasAlpha()` 分支借用其地址。
- **条目提交与首错：** [固定功能入口](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L1356-L1418)优先用可生成的 diffuse，否则使用 UV1／纹理参数，提交 `HBO_SelectSource`；[追加](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L1249-L1344)失败先退出，成功才保存并 `AddRef` 色源、重置管线复用状态。[H59 已审着色器提交](methods-h59-texture-source.md#h59-constant-color-review)走 diffuse 或像素常量条目；引用归还随既审管线清理合同，缓存推进失败不等于已追加条目被撤销。

## 范围收口

读至 cpp70、h74 文件末。H64a **3**、H64b **3**，自有普通显式定义局部差集归零。h37–39、63–69 是配对声明；计量／分配宏、继承、隐式成员及直接边不计。有效宏配置、C4 生产绑定、候选映射、设备寿命和验收仍 `NeedsEvidence`；不判等价或缺实现，不做漏洞或利用分析。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[局部权威账](index.md#h64-solid-brush-local)。
