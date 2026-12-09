# M08 H76 普通显存纹理管理：生命周期与接口

<a id="h76-vidmem-texture-manager-review"></a>

承接[唯一串行登记](../../reviews/m01-av/index.md#m08-serial-after-h74-closeout)；保留 [H76／D／C1](../../plans/m08-device/queue-001.md#L76) 和 [H76a／H76b](../../inventory/m08-device/files-002.md#L76-L77) 原归属。只审 `CHwVidMemTextureManager` 的普通显式定义：借用设备，持有系统内存表面和显存纹理，把已写像素上传到显存。

## 逐签名证据（有限静态 Reviewed）

复选框只计实际定义；签名保留影响条件编译的参数，省略 SAL 标注。源目录为 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/`。

- [x] [H76a:27–30](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVidMemTextureManager.cpp#L27-L30) `CHwVidMemTextureManager()`：委托 `Initialize`，不分配资源。
- [x] [H76a:42–56](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVidMemTextureManager.cpp#L42-L56) `void Initialize()`：清空三个指针、描述和级数；`DBG` 清锁标志。
- [x] [H76a:67–70](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVidMemTextureManager.cpp#L67-L70) `~CHwVidMemTextureManager()`：委托 `Destroy`。
- [x] [H76a:82–90](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVidMemTextureManager.cpp#L82-L90) `void Destroy()`：归还两项持有引用，不释放借用的设备；`DBG` 断言没有未配对的锁，本体不代解锁，也不负责重置。
- [x] [H76a:102–106](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVidMemTextureManager.cpp#L102-L106) `bool HasRealizationParameters() const`：仅按借用设备指针是否非空判断，不验证资源有效性。
- [x] [H76a:117–138](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVidMemTextureManager.cpp#L117-L138) `void SetRealizationParameters(CD3DDeviceLevel1 *, D3DFORMAT, UINT, UINT, TextureMipMapLevel DBG_COMMA_PARAM(bool))`：断言尚未设参，存入借用设备并计算纹理描述；不分配表面或纹理。
- [x] [H76a:150–155](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVidMemTextureManager.cpp#L150-L155) `void PrepareForNewRealization()`：先归还资源再清状态，允许重新设参。
- [x] [H76a:166–230](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVidMemTextureManager.cpp#L166-L230) `HRESULT ReCreateAndLockSysMemSurface(D3DLOCKED_RECT *)`：仅在没有有效表面时释放旧引用、创建并包装新表面；按描述锁整面，采用 `D3DLOCK_NO_DIRTY_UPDATE`。锁成功才置 `DBG` 标志；失败转共同出口，归还临时原生表面引用，不撤销已保存的有效包装。
- [x] [H76a:243–261](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVidMemTextureManager.cpp#L243-L261) `HRESULT UnlockSysMemSurface()`：与成功锁定配对；`DBG` 在尝试解锁前清标志，失败传播，不要求调用方重试。
- [x] [H76a:275–341](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVidMemTextureManager.cpp#L275-L341) `HRESULT PushBitsToVidMemTexture()`：丢弃已失效纹理，缺失时创建可淘汰纹理；取第 0 级、整面上传，再请求更新 mipmap。共同出口归还临时层表面引用，传播失败，不回滚成员纹理或已完成的上传。只响应失效，不选淘汰对象；不能用 `IsValid` 代替该调用的 HRESULT。
- [x] [H76a:354–392](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVidMemTextureManager.cpp#L354-L392) `void ComputeTextureDesc(D3DFORMAT, UINT, UINT, TextureMipMapLevel DBG_COMMA_PARAM(bool))`：用输入格式和尺寸生成默认池、无多采样的纹理描述；使用标志和级数由 `DetermineUsageAndLevels` 给出。最小描述检查只在 `DBG`，不算发布版校验。
- [x] [H76b:43–46](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVidMemTextureManager.h#L43-L46) `bool IsSysMemSurfaceValid() const`：同时要求包装非空和 `IsValid()`。
- [x] [H76b:57–62](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVidMemTextureManager.h#L57-L62) `CD3DTexture *GetVidMemTextureNoRef()`：只借出有效纹理，失效或未建时返回空，不增引用；包装有效性不是最近一次上传结果。

### 对账边界

- 两文件读至 H76a:394／H76b:94。普通显式定义 11 + 2 = 13；头文件其余 11 条配对声明、隐式成员均不计。`DBG` 锁标志和调试参数不拆键。
- 仅回链：[线性色源](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwlineargradientcolorsource.cpp#L366-L429) 在所需纹理宽度变化时重置，并按有效性及内容更新标志决定补写／重传；[盒色源](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBoxColorSource.cpp#L151-L174) 缺有效显存纹理时重新实现。不重计消费边或外部设备、资源及淘汰实现。
- [聚合头](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.h#L51-L53) 与 [项目列项](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.vcxproj#L126) 仅为静态支持证据，不证明生产绑定。正式分母与托管行为映射仍待证；原生／托管 × x86／x64 四格 `NotRun`，`Stage3=GlobalLocked`。见 [H76 权威账](index.md#h76-vidmem-texture-manager-local)。
