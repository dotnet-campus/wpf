# M08 H65 普通纯色纹理色源：上传、绑定与释放

<a id="h65-solid-color-texture-source-review"></a>

从[唯一串行入口](../../reviews/m01-av/index.md#m08-serial-after-h64)续接 [H65a／H65b](../../inventory/m08-device/files-002.md#L54-L55)（[B／C4](../../plans/m08-device/queue-001.md#L65)）。只审 `CHwSolidColorTextureSource` 的一个生命周期职责包。下列十键均为 `SourceLocated / Reviewed`（原生有限静态），按原文件键和定义行定位，不另造正式 methodId。

## H65a · 逐签名证据

- [x] [`CHwSolidColorTextureSource(CD3DDeviceLevel1 *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsolidcolortexturesource.cpp#L25-L60) · h35–37。转交设备给纹理色源基类；纹理为空，颜色为不透明白，未实现化。采样为线性、U/V 均钳位，UV 矩阵设单位阵；`DBG` 标记坐标空间无关。构造不分配纹理。
- [x] [`~CHwSolidColorTextureSource()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsolidcolortexturesource.cpp#L69-L72) · h39。通过 `ReleaseInterfaceNoNULL` 归还本类持有的可锁定纹理引用；未分配时无纹理可还。本层不解绑采样器，也不释放设备。
- [x] [`static HRESULT Create(CD3DDeviceLevel1 *, CHwSolidColorTextureSource **)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsolidcolortexturesource.cpp#L82-L108) · h27–30，保留 `__checkReturn`。先清输出，再分配色源；`IFCOOM` 在分配失败时退出，成功才 `AddRef` 并写出一个引用。失败清理归还局部非空引用；不实现化纹理。
- [x] [`CHwColorSource::TypeFlags GetSourceType() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsolidcolortexturesource.cpp#L118-L122) · h53。固定返回 `Texture | Constant`，不依赖纹理或有效位。
- [x] [`HRESULT SendDeviceStates(DWORD dwStage, DWORD dwSampler)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsolidcolortexturesource.cpp#L131-L150) · h66–69。断言已实现化；先向基类发送 stage／sampler 状态，再以 `dwSampler` 绑定本类纹理。基类失败不进入绑定，绑定失败经 `RRETURN` 返回；本层不回滚之前的状态、不重填纹理，也不改有效位。
- [x] [`HRESULT Realize()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsolidcolortexturesource.cpp#L159-L190) · h63–64。没有纹理才创建，创建成功后标记需填充；仅在无效时填充，两步均传播首错，成功才置有效。填充失败保留已创建的纹理和无效位；之后再次调用会尝试重填，而已有有效纹理时不重复上传。
- [x] [`HRESULT CreateLockableTexture()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsolidcolortexturesource.cpp#L199-L252) · h72，保留 `__checkReturn`。零初始化描述，请求设备选定池中无多重采样、`Usage=0` 的 1×1 `D3DFMT_A8R8G8B8`；`DBG` 检查的是描述副本，不改实际请求。设备创建成功才将输出引用存入成员，不额外 `AddRef`；失败不提交成员。
- [x] [`HRESULT FillTexture()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsolidcolortexturesource.cpp#L261-L288) · h73。以空矩形、标志 0 锁定整张纹理；锁失败不读 `pBits`、不解锁。成功后将 scRGB 颜色转换为预乘 sRGB 的单个 `DWORD`，写入唯一 texel 后解锁。不跨行、不留存锁指针；解锁失败在写入之后返回，无本地回滚，`Realize` 不提交有效位。

## H65b · 逐签名证据

- [x] [`void SetColor(const MilColorF &)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsolidcolortexturesource.h#L43-L46) 先清有效位再按值保存颜色，相同颜色也失效；不在此转换、上传或更换纹理引用。
- [x] [`bool IsOpaque() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsolidcolortexturesource.h#L55-L61) 直接对当前浮点 Alpha 作 `>= 1.0f` 比较，不读回 texel；低于 1 即使量化后可能不透明，也不在此判为不透明，NaN 比较为假。

## 普通图形直接边 · 不计键

- **借用与工厂转交：** [基类构析](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturedcolorsource.cpp#L27-L54)保存设备指针、不在构析中增减其引用。[池的直接创建边](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsolidcolortexturesourcepool.cpp#L115-L136)在入数组成功时接收工厂输出引用，入数组失败由局部清理归还；只作交接旁证，不展开 H66。
- **上传与绑定：** [设备创建](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.cpp#L2320-L2379)先清输出，创建单级纹理及包装，清理临时 D3D 引用；[可锁定包装](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dlockabletexture.cpp#L139-L173)将锁与解锁转发至第 0 级。[基类发送](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturedcolorsource.cpp#L301-L351)以 stage 作坐标索引并先发采样状态；[设备绑定](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.cpp#L3680-L3717)登记资源使用，借用底层纹理传给渲染状态层，不从 H65 转移成员引用。实际驱动上传时机和设备端保留期限未由此证明。

## 范围收口

读至 cpp292、h82 文件末。H65a **8**、H65b **2**，自有普通显式定义局部差集归零。配对声明、计量／分配宏、`DBG` 支持、继承与隐式成员、颜色转换及共享直接边不另计。有效宏与设备配置、C4 生产绑定、候选映射、设备失效寿命及验收仍 `NeedsEvidence`；不判等价或缺实现。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[局部权威账](index.md#h65-solid-color-texture-source-local)。
