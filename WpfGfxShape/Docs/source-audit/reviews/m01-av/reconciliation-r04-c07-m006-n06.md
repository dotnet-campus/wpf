# R04/C07 / M01-F025-M006 / N06 静态补证

范围仅本合同的分类→软件设备选择→HRESULT；支持调用只作证据，不计方法。下列行号为实际核读范围或其中关键行。

**原版（`src/Microsoft.DotNet.Wpf/src/WpfGfx`）**：`core/av/EvrPresenter.inl:25–52,92–105` 按枚举集合命中（包括强制项 `DDERR_SURFACELOST`，非泛 `FAILED`）即直接 `FallbackToSoftware()`，返回其结果而非触发错误；未命中原样返回。`core/av/evrpresenter.cpp:3340–3364,3455–3540`：软件设备未缓存则请求 manager，当前设备不同时替换，并通知 mixer 类型为 `D3DDEVTYPE_SW`；取得设备或 mixer 通知失败可成为回退结果，已是同一软件设备则返回 `S_OK`。`core/hw/d3ddevicemanager.cpp:257–334`：注册光栅器后，必要时以默认适配器、窗口化 1×1、软件顶点处理创建 `D3DDEVTYPE_SW`。`core/common/display.cpp:2203–2228`、`d3dloader.cpp:564–630,713–742`：显示状态与注册结果参与决策，Vista+ 选择 `RGB9Rast.dll`，较早系统选择 `RGB9Rast_2.dll`（另有条件编译分支），注册失败不等于回退成功。`core/av/av.vcxproj:42–64` 的 presenter 编译项无单独条件；不推定实际二进制或光栅器已装载。

**原版返回边界**：`evrpresenter.cpp:2688–2707` 初始化以 `IFC` 接收回退结果；`:2816–2880` 合成取样前消费 mixer 错误，失败可出接口，但 cleanup 的瞬态分支可改为 `S_OK`；`:2944–2971` 渲染 cleanup 消费结果、对外仍返回 `S_OK`；`:3063–3114` 合成结束在换设备条件下调用该 helper，但忽略这一调用的结果。helper 结果与各调用方对外结果不可混同。

**候选（`WpfGfxShape/Code/WpfGfxShape`）**：`Core/GeneratedMediaPlayerResource.cs:87–110,165–203`：本地 source/帧与调用方提供的 COM provider 分支分开；`Core/Av/IndependentVideoFrameOwner.cs:35–81` 直接从帧建位图，不靠错误触发。`Core/Av/SystemVideoSample.cs:22–64` 在 provider/renderer 槽位（renderer 3/4 为合成/渲染）收到负值即返回；`Core/GeneratedHardwareVisualRenderer.cs:187–206`、`Core/GeneratedVisualRenderer.cs:866–889` 传播取帧负值。另一视频 surface 调用边上，`Core/Direct3D9SurfaceRenderTarget.cs:3609–3679`、`Core/Direct3D9Device.cs:1411–1420,3511–3518` 显示 driver internal error 被改为 `DisplayStateInvalid` 并记录设备不可用原因，仍不选择软件设备；`RequiresDeviceRecreation` 的定义检索未找到同名消费者，不把重建标记当回退。`GetSoftwareFallback` 命中为 glyph 回调（`Direct3D9SurfaceRenderTarget.cs:3512–3551`），非本视频边。

**候选配置与反证边界**：`Abi/HardwareRenderTargetExports.cs:38–44,83–109,212–244` 在绘制前按策略选择软件目标，硬件视频绘制负值直接返回。`Core/ProcessRenderPolicy.cs:12–32`、`Abi/SystemPolicyExports.cs:11–21`、`Core/Direct3D9RegistryDatabase.cs:10–42,74–94` 给出适用条件：强制软件、未允许硬件的 RDP、或由 `HKCU\Software\Microsoft\Avalon.Graphics\DisableHWAcceleration` 禁用适配器；不是按这个视频 HRESULT 进入。`Core/Direct3D9DeviceManager.cs:305–330,527–552` 确有 `Devtype.SW` 创建/复用，`DeviceLost` 在此可转换为 `DisplayStateInvalid` 异常；候选生产目录中 `GetSoftwareDevice` 调用命中 `Core/Direct3D9Software3DSurface.cs:77–118` 的软件 3D surface 创建，那里将 COM 异常转回 HRESULT，未找到视频分类到该入口的调用边。候选 `.csproj:3–22` 声明默认 NativeAOT shared lib 和非 AOT acceptance 命名条件，不固定外部 provider 或进程策略值。

**处置**：本地已读路径不能把负值传播、错误转换、重建标记、策略预选或独立软件 3D 路径当作 N06 的错误触发回退。对目标合同仍缺调用方注入的 provider/renderer 具体实现与目标配置中的绑定证据（生产者/注册或注入点、槽 3/4 实现），以及该目标配置的生效策略；只有确认目标确走外部槽位时才需用户提供对应源码/绑定资料，若目标仅本地路径则需明确适用分支及配置约束。不要用户提供运行结果作为静态前提。风险是无法认定该配置下的设备模式转移与触发错误/回退结果的最终返回责任。N06 / 映射验收仍 `NeedsEvidence`，Confirmed0，不推等价、通过或全候选缺实现；原 Reviewed 不重计，窄门及父门不勾。

独立的下一阶段二小批建议：R04/C07 M007-N07，单独补证瞬态分类与调用方返回责任，待监督者另行分派，未启动。四格（x86/x64 Managed、x86/x64 Native）`NotRun`；`Stage3GlobalLocked`。只读必要源码/配置与审查文档，无生产/测试修改、执行或 artifacts 操作。
