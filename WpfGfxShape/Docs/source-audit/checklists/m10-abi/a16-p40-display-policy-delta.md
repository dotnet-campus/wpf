# A16-P40 系统参数更新与显示策略直接合同

Owner `M10-S2-A16` · [原键 `A16:932`](a16-p40-system-update.md) · [DEF 55](d05-p07-buffer-stream-version.md) · [原问题簇](module-issue-reconciliation-a16-d07.md#a16-issues)。单键无参数、无出参，成功只承诺调度信号的源码路径，不承诺设置已生效。

- **直接触发。** `HwndTarget.cs:1101,1506–1523` 的 `OnSettingChange` 只选字体平滑、像素结构、gamma、ClearType、文字对比度等列举项；命中才检查 `MILUpdateSystemParametersInfo.Update()` 的 HRESULT 并返回 true。`Common/Graphics/wgx_exports.cs:191–195` 为无参显式入口，不能由命名推其他系统设置都走此路。
- **原信号到显示集。** `display.cpp:681–691,1089–1095` 原子递增外部计数，显示集新鲜性同时比对该计数和 D3D loader uniqueness。`:399–533` 锁内先借加引用的当前集、锁外构造并核两计数，变更中有限重试；发布边重新核新旧集，可在 D3D9Ex 且等价时复用旧集并刷新标记。`api_factory.cpp:405–451` 在检测旧集变化时取最新集，成功才在锁内替换工厂的显示集，失败沿旧集；并非每个通知产生一个新集合或设备。
- **候选信号到渲染目标。** `SystemPolicyExports.cs:20–21` 仅调 `ProcessRenderPolicy.cs:8–31` 的锁内代际递增，不载入新显示集。`HardwareRenderTargetExports.cs:38–49,83–110,217` 在 Resize / 另一个显式消费者点才按代际比较，并在变化时先处置旧后端再初始化。新建结合强制软件、远程会话与适配器启用策略；读代际和读策略是分开的锁进入，不是整次重建的原子快照。既不认定在所有目标都已重建，也不以策略增代作为已证字体、gamma 或显示集一致性。

**正式递延决定。** 保留 P40；另获授权后固定 x86/x64 绑定与环境，观察同值和连续设置消息、更新与目标访问交错、发布失败和旧状态保留，分别记录原显示集、候选后端代际及实际字体/显示效果。当前不执行。仅一个原键直接静态余差已处置，不重计、不勾正式门；四格 `NotRun`，`Stage3=GlobalLocked`。
