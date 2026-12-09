# M08 H55 普通径向渐变色源

<a id="h55-radial-color-source-review"></a>

从[唯一串行入口](../../reviews/m01-av/index.md#m08-h55-radial-color-source-next)续接 [H55a／H55b](../../inventory/m08-device/files-002.md#L34-L35)（[B／C4](../../plans/m08-device/queue-001.md#L55)）。整类 `CHwRadialGradientColorSource`：核至 cpp260、h91 文件末。各框只表示 `SourceLocated / Reviewed`（原生有限静态）；用原文件键和定义行定位，不另造正式 methodId。

## H55a · 显式定义

- [x] [`HRESULT Create(CD3DDeviceLevel1 *, CHwRadialGradientColorSource **)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRadialGradientColorSource.cpp#L77-L95) · h38–41。直接写入分配结果；空结果经 `IFCOOM` 返回 `E_OUTOFMEMORY`，出参为空；成功才 `AddRef` 一次交付，设备指针转交构造。
- [x] [`CHwRadialGradientColorSource(CD3DDeviceLevel1 *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRadialGradientColorSource.cpp#L106-L111) · h47–49。只转发设备给线性色源基类，构造体不初始化本类四个径向句柄；创建成功不代表径向参数已绑定。
- [x] [`~CHwRadialGradientColorSource()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRadialGradientColorSource.cpp#L122-L124) · h50。空体，不释放借入画刷或单独归还句柄；继承资源按基类析构处理。
- [x] [`BOOL HasSeperateOriginFromCenter() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRadialGradientColorSource.cpp#L136-L144) · h54。借用继承槽，转换为径向画刷并断言非空，转问其分离标志；不自行比较坐标、不增持，无 HRESULT 回退。
- [x] [`HRESULT SendShaderData(CHwPipelineShader *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRadialGradientColorSource.cpp#L157-L256) · h79–81。先调用继承的 shader 数据发送，成功才借画刷并按当前分离标志分支。以期望纹素数 `N`、纹理空间跨度末端 `S` 记：同心只送 `0.5/N`；偏心将画刷原点经 `World2DToTexture` 得 `O`，依次送 `O`、`O × (1 − 0.5/ceil(S))`、`S/N`、`0.5/N`，类型为 `Float2, Float2, Float, Float`。首纹素区域中心用 `ceil(S)`，不是纹理总宽。句柄有效性是断言；本层没有针对 `N` 或 `ceil(S)` 的零值回退，也不以期望宽度证明纹理已实现。shader 与画刷均借用，无本地锁或引用变动；基类或任一常量发送失败即上返首个 HRESULT，跳过后续写入，不回滚较早写入。

## H55b · 显式内联定义

- [x] [`void SetNonCenteredRadialGradientParamData(MILSPHandle, MILSPHandle, MILSPHandle, MILSPHandle)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRadialGradientColorSource.h#L56-L67) · 依次复制原点、首纹素区域中心、跨度、半纹素的四个句柄；不分配、不验证、不发送，也不转移资源所有权。
- [x] [`void SetCenteredRadialGradientParamData(MILSPHandle)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRadialGradientColorSource.h#L69-L77) · 将前三个偏心句柄置为 `MILSP_INVALID_HANDLE`，保留本次传入的半纹素句柄；不处理基类纹理变换句柄。

## 直接边与留账 · 不计键

- **引用和状态：** [H54 既读交接边](methods-h59-radial-color.md#h59-radial-color-review)记录画刷接收创建引用、builder 借用与管线条目单独持有；[H50 共用实现](methods-h50-linear-color-source.md#h50-linear-color-source-review)负责纹理坐标矩阵、颜色填充、绑定与显存实现化。[继承发送](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturedcolorsource.cpp#L409-L427)仅在变换句柄有效时发送矩阵。[H59 已审组装](methods-h59-radial-color.md#h59-radial-color-review)成功提交后才回写径向句柄；继承复用重置不清这四个字段，不能把提交失败当成参数已就绪。
- **采样消费：** [同心片段](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwHLSLShaderFragments.cpp#L564-L582)按到原点的距离采样，最小 U 为半纹素，避免中心混入末色。[偏心片段](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwHLSLShaderFragments.cpp#L628-L704)在首纹素圆内选首纹素；圆外用原点及归一化跨度求 U，负判别量或负 U 选尾纹素，非负且小于半纹素则选首纹素；最终用一维纹理样本乘色。这里只核普通数值消费，不推定编译绑定或实际像素结果。
- **停止点：** 两个局部参数结构是字段载体，无显式方法；配对声明、分配宏／计量支持、隐式成员、H50／H54／H59 和片段直边不计。普通显式定义局部差集归零；宏展开与有效配置、C4 生产绑定、候选映射、设备寿命与验收仍 `NeedsEvidence`。不审漏洞、利用或着色器编码发射。四格 `NotRun`，`Stage3=GlobalLocked`。[局部权威账](index.md#h55-radial-color-source-local)不推进正式门。
