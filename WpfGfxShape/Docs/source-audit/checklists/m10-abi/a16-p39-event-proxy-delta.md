# A16-P39 事件代理创建、保活与释放直接合同

Owner `M10-S2-A16` · [原键 `A16:895`](a16-p39-event-create.md) · [DEF 44](d05-p06-media-state.md) · [原问题簇](module-issue-reconciliation-a16-d07.md#a16-issues) · [M01 创建](../../reviews/m01-av/M01-B012.md)／[初始化](../../reviews/m01-av/M01-B018.md)／[析构](../../reviews/m01-av/M01-B011.md)。不重审 P28，也不把媒体播放器本身计进此键。

- **生产与封送文本。** `EventProxy.cs:12–49,65–98,102–149` 以静态字段保活两个委托，顺序描述符内保存 Dispose、RaiseEvent、Normal GCHandle；句柄强保活包装器，包装器对 `IInvokable` 是弱引用，事件目标不在时返回 `E_HANDLE`。回调 buffer 是带计数的 `LPArray`，导入是 `ref EventProxyDescriptor`／`out SafeMILHandle`；候选顺序字段是 Stdcall 函数指针和 `nuint`，不从字段形状推出实际封送。
- **失败写槽和接管分界。** 原空参 `E_INVALIDARG`、候选 `E_POINTER`，均不改有效输出哨兵。原 `Create` 初始引用 1，先复制描述符再初始化锁，锁初始化失败可删临时代理并触发 Dispose；候选 `EventProxyExports.cs:37–72` 先分配 native/root，再由内部 `EventProxy.Create` 校验回调、复制描述符；接管前失败不回调，接管后的未移交代理由清理路径 Release；只有成功绑定身份才发布。托管 `CreateEventProxyWrapper` 在 GCHandle 分配后仅检查 HRESULT，当前体未见失败时补 Free，不据此认定已发生泄漏或重复释放。
- **直接消费及引用。** `mediaeventshelper.cs:63–73` 返回代理给 `MediaPlayerState.cs:772–795`，传给媒体工厂；创建调用中未见显式 Dispose 此局部代理句柄。`SafeMILHandle.cs:61–65` 的最终释放与 [P17 工厂自己的代理引用](a16-p17-factory-media-delta.md) 不混算；原/候选通知借用和回调完结区别见 [P28](a16-p28-media-notification-delta.md)，关闭闸与末次 Release 分离。描述符 Dispose 释放托管根；候选另外有 native identity 的 root，与生产端描述符句柄不是同一引用。

**正式递延决定。** 保留 P39；另获授权后冻结两架构有效导入，观察空参哨兵、接管前与接管后失败各自 Dispose 次数、弱目标失效、通知/关闭与最后引用时序，分别记录两个句柄和 ABI 失败返回。当前不执行。仅一个原键的直接静态余差已处置，不重计、不关正式门；四格 `NotRun`，`Stage3=GlobalLocked`。
