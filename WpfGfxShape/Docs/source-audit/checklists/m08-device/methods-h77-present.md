# M08 H77 普通 Present：资源交接与 HRESULT

<a id="h77-present-review"></a>

承接[唯一串行入口](../../reviews/m01-av/index.md#m08-serial-after-h77-lifetime)。只核普通接口状态与静态返回职责，不分析漏洞利用，不复现、不推断运行行为。

- [x] H77a:634 · [`HRESULT CInteropDeviceBitmap::Present()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.cpp#L633-L694)（[H77b:43 声明](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/InteropDeviceBitmap.h#L43)不计）：持实例锁，初始 `S_OK`；脏区非空是断言，不是 HRESULT 参数检查。先调用 `CleanupInvalidSource`，仅在硬件未禁用且用户表面存在时进入硬件路径；没有设备位图信息时先创建前缓冲，再更新，二者首错进共同出口。更新成功后若硬件仍未禁用，才归还并清空上次的软件位图。本体不转移 COM 输出。
- **共同出口：** [H74 分类](methods-h74-texture-transfer.md#h74-d3d-failure-review)命中时先调用诊断，诊断返回后将 `hr` 改为 `S_OK`；未命中保留 `hr`。软件快照另由用户表面仍在、硬件已禁用、允许软件回退共同决定；快照 HRESULT 不覆盖 `Present` 返回值。空表面不启动硬件或软件复制。渲染线程与 UI 同步只在调用约定中陈述，本片不据注释判生产绑定。
- **候选（不计）：** [`Present`](../../../Code/WpfGfxShape/Abi/InteropDeviceBitmapExports.cs#L507-L531)持临时对象引用，锁内调用 `PresentLocked` 并按掩码转 `0`（该体没有原生对应的诊断调用），锁外通知在 `finally` 中完成，再归还临时引用。[`PresentLocked`](../../../Code/WpfGfxShape/Abi/InteropDeviceBitmapExports.cs#L564-L638)空表面直接返回 `0`；有表面时先取设备并检查状态，再处理恢复、空脏区及前缓冲。前缓冲初始化清色失败撤回新硬件资源；复制或读回失败在交换 `Front` 前返回，不执行成功尾部的 `Dirty.Clear()` 和版本递增。成功时交换快照、归还旧 `Front` 和 `Software`，设备引用在 `finally` 归还。设备检查与恢复时点、候选快照发布不能据此认定与原生等价。

`CleanupInvalidSource` 沿用 [H01 既审键](methods-h01.md)；分类沿用 H74，快照沿用[生命周期直接边](methods-h77-interop-bitmap-lifetime.md#h77-interop-bitmap-lifetime-review)。`CreateFrontBuffer`／`UpdateFrontBuffer` 只作为本体调用边，不展开不计键。有效诊断配置、设备路径与消费者可见状态的对应仍 `NeedsEvidence`；四格 `NotRun`。
