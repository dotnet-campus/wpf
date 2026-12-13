# A16-P17 工厂媒体合同余差

Owner `M10-S2-A16` · [签名与包装](a16-p17-factory-media.md) · [原簇](module-issue-reconciliation-a16-d07.md#a16-issues) · [原工厂及候选工厂槽](a05-p16-media.md) · [媒体已有引用边](a16-p14-p15-com-object-delta.md#p14-lifetime)。仅 `A16:77` 的直接生产／消费边；原路径相对 `src/Microsoft.DotNet.Wpf/src/`，候选相对 `WpfGfxShape/Code/WpfGfxShape/`。

- **谁走哪条路径。** `PresentationCore/System/Windows/Media/UnsafeNativeMethodsMilCoreApi.cs:1093–1098` 是独立出口导入；同目录 `MediaPlayerState.cs:772–791` 借 `FactoryMaker.FactoryPtr` 并传 `true`，不是直接调用工厂槽。原出口经工厂分派，代理 QI 成功后进 `WpfGfx/core/av/milav.cpp:74–97`；真实播放器路由传原布尔值，`DBG && PRERELEASE` 另有注册表选择的假播放器（`:116–161,241–268`）。候选独立出口不使用候选工厂槽 7，而直接进 `Core/Av/SystemMediaSource.cs:12–29`：拒绝空代理或字节大于 1，设置 `RequireVideoOnly`，接代理成功即交付本地媒体身份；不是原播放器分派。这里不推断后续打开媒体的格式覆盖。
- **调用方如何使用失败槽。** 原代理 QI 失败时尚未进 `CreateMedia`，保留有效出参内容；进入 `CreateMedia` 才清零，实例或播放器创建失败不交付媒体。候选清槽位置与空工厂／空出参优先级沿用[原包装对照](a16-p17-factory-media.md)。`MediaPlayerState.CreateMedia` 用 `out _nativeMedia`，没有自设非零哨兵；HRESULT 失败后实际读取该字段，只在非 null 且非 invalid 时 Close，然后重抛。故不是“失败槽无人读”，也不能从源码推断封送一定保留旧句柄或导致误释放；成功才注册后续 helper。
- **直接引用。** 原工厂释放临时代理 QI；`WpfGfx/core/av/MediaInstance.cpp:35–57,94–102` 在创建失败释放临时实例，`mediaeventproxy.cpp:139–158` 持有并释放独立代理引用；`milav.cpp:153–161,241–268` 在成功时交付播放器引用、清理临时播放器。候选 `Core/Av/EventProxy.cs:53–83` 成功 QI 后由描述符接管返回引用、创建代理失败回收；`IndependentMediaIdentity.cs:57–75,859–861,921–948` 给注册代理独立持有引用，释放临时代理，末次媒体 Release 启动关闭，随后释放注册及身份；`SystemMediaSource.cs:20–28` 在未交付媒体时回收首引用。沿用既有跨通道证据，不在本批追事件投递或关闭调度内部。

- [x] **静态交付处置：** 本地分派、仓内直接调用方的失败读槽及媒体／代理所有权已取到可见边；原簇保留，不重计签名或问题。
- [ ] **正式验收待证：** 外部工厂/代理的有效身份、原条件分支与两架构封送不能从这几条文本判定。另行授权后核 x86/x64 导入绑定；分别观察空工厂、代理 QI 拒绝、媒体创建失败及成功时的 HRESULT、非法／非零哨兵槽、SafeHandle 清理和代理引用平衡。风险为错误保留或释放句柄、代理提前释放或泄漏。四格 `NotRun`，`Stage3=GlobalLocked`。
