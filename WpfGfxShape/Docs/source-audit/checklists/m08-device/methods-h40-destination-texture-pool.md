# M08 H40 普通目的纹理池：获取、复用与清理

<a id="h40-destination-texture-pool-review"></a>

承接[唯一串行入口](../../reviews/m01-av/index.md#m08-serial-after-h83-line-configuration)，只审 `CHwDestinationTexturePool` 整类普通显式定义；保留 [H40／D／C1](../../plans/m08-device/queue-001.md#L40)、[H40a／H40b](../../inventory/m08-device/files-001.md#L63-L64) 归属及[权威账](index.md#h40-destination-texture-pool-local)。签名省略 SAL；下列勾选均为 `SourceLocated / Reviewed`（原生有限静态），不另造 methodId。

## 逐签名证据

- [x] `CHwDestinationTexturePool(CD3DDeviceLevel1 *)` · [H40a L37–45][ctor]（h68–70）。只保存借用设备，不增引用；两计数置零，初始化空链表。
- [x] `~CHwDestinationTexturePool()` · [H40a L56–87][dtor]（h72）。断言在途计数为 −1；从尾逐项删除零外部引用的闲置包装并减闲置数，至哨兵退出；不归还借用设备。包装析构才归还其背景纹理引用。
- [x] `void Release()` · [H40a L99–104][release]（h63）。所有者交还池时调用一次 `DecOutstanding`，没有单独清表：无在途时立即析构，有在途则等最后一项归还。
- [x] `static HRESULT Create(CD3DDeviceLevel1 *, CHwDestinationTexturePool **)` · [H40a L115–134][create]（h42–45）。分配失败由 `IFCOOM` 返回，未写池输出；成功交付所有者指针并清局部，公共出口释放未交付局部。
- [x] `void UnusedNotification(CMILPoolResource *)` · [H40a L146–182][unused]（h53–55）。零外部引用通知先入头；超过每池 4 项时摘尾、减闲置数、删除最早归还项；最后减在途计数，可能在返回前销毁池。类型与设备断言不是 HRESULT 检查。
- [x] `void AddToUnused(CHwDestinationTexture *)` · [H40a L193–202][add]（h75–77）。断言零引用，插入头并递增闲置数，不增引用；配额由通知方执行。
- [x] `void RemoveFromUnused(CHwDestinationTexture **)` · [H40a L213–245][remove]（h79–81）。从非空链表摘头，给调用方 `AddRef`，递增在途、写出指针、递减闲置；不按尺寸匹配或验证内容。
- [x] `void UnusableNotification(CMILPoolResource *)` · [H40a L259–267][unusable]（h59–61）。源码标注不走此入口；本体只有断言／`RIP` 诊断，不摘链、不改计数，不当作失效恢复路径。
- [x] `HRESULT GetHwDestinationTexture(CHwDestinationTexture **)` · [H40a L279–303][get]（h47–49）。有闲置即取最近归还的包装；空池委托 H39 工厂，成功才增在途。包装分配失败传播 HRESULT，池计数、链表不变；与池工厂不同，该 H39 工厂失败前将纹理输出写为 null。取到包装不等于已有可用像素。
- [x] `void DecOutstanding()` · [H40b L87–95][dec]。预减在途，恰达 −1 则 `delete this`。所有者尚未释放时，所有借出项归还后归零，不析构；在途按包装计，不按每次外部 `AddRef` 计。

## 合同边界（只回链，不计键）

- **归还与清理。** [基类 `Release`][base] 仅在外部引用归零时通知池，池不持计数引用；[H39 析构][texture-dtor] 在淘汰或清池实际删除包装时归还背景纹理引用，普通归池并不删除。H40 没有内部锁，不从基类原子减引用推定池线程安全。设备失效与拥有者的实际清理顺序仍待证。
- **获取与填充是两步。** [共享数据初始化][shared-init] 按同一借用设备建两个池，[共享数据析构][shared-dtor] 各归还所有者份额。[共享数据取用][shared-get] 按 PBGRA／BGR 目标格式选池，取出后才调用 `SetContents`，成功才发布输出；填充失败传播首错并释放局部借出引用，可使包装重新入池，不能把这条边当成 H40 分配失败时的池状态不变。H39 的[包装工厂][texture-create]及内容有效性／复制仍留原组。
- **既有证据复用。** [H76][h76] 是显存纹理实现化与上传管理，不是目标包装复用；[H66][h66] 是按游标取纯色色源、`Clear` 不等待引用归零，不等于 H40 的零引用回池。两组既审定义、H39／共享数据及基类调用边均不重计。
- **支持与候选。** 核读 H40a L1–307、H40b L1–113：9 个类外定义、1 个内联；其余 9 条是配对声明。配额宏、计量／分配宏、隐式成员和诊断分支不另计；[聚合头][aggregate]与[项目列项][project]只证明静态接线。核对 [C1 候选入口][c1]，并在候选 `Core` 搜 `DestinationTexture`、`BackgroundTexture`、`SetContents`、`PopulateDestinationTexture`、纹理池类名及 `Stack/Queue<Direct3D9Texture`：[候选填充][candidate]只接收现成纹理并借设备复制到第 0 级，释放临时表面，不建立按格式获取、归还及清理的生产映射；不判等价或缺实现。
- **待证。** 下次获许可取证时，沿实际目标消费者确认设备作用域、有效配置与池生产绑定；比对空池包装分配失败、先后归还的复用／第 5 项淘汰、填充失败回池、所有者先释放后最后一项归还时的引用时序。正式分母仍 `Unknown / MethodInventoryIncomplete`；映射、生产绑定与验收 `NeedsEvidence`，`finding=NoneRecorded`。四格 `NotRun`，`Stage3=GlobalLocked`；组及三个子门不变。

[ctor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexturepool.cpp#L37-L45
[dtor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexturepool.cpp#L56-L87
[release]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexturepool.cpp#L99-L104
[create]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexturepool.cpp#L115-L134
[unused]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexturepool.cpp#L146-L182
[add]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexturepool.cpp#L193-L202
[remove]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexturepool.cpp#L213-L245
[unusable]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexturepool.cpp#L259-L267
[get]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexturepool.cpp#L279-L303
[dec]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexturepool.h#L87-L95
[base]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/common/ResourcePool.cpp#L42-L74
[texture-create]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.cpp#L37-L56
[texture-dtor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.cpp#L99-L102
[shared-init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L89-L119
[shared-dtor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L62-L77
[shared-get]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L711-L760
[h76]: methods-h76-vidmem-texture-manager.md#h76-vidmem-texture-manager-review
[h66]: methods-h66-solid-color-texture-source-pool.md#h66-solid-color-texture-source-pool-review
[aggregate]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.h#L57
[project]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.vcxproj#L92
[c1]: ../../plans/m08-device/mapping.md#L12
[candidate]: ../../../Code/WpfGfxShape/Core/Direct3D9SurfaceRenderTarget.cs#L4583-L4607
