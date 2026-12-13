# C03-P17 节名前缀与原生映射检查

Owner `M10-S2-C03` · [领取](c03-p16-recolor-flag.md#next) · [原账](checklist-002.md#c03-task) · [权威账](index.md#c03-local) · [动态](../../reviews/m01-av/index.md#m10-c03-p17-next)。路径相对 `WpfGfx/`；只计支持。

- 创建：`core/uce/partitionmanager.cpp:219–247` 在控制启用时以当前进程 ID 格式化 `wpfgfx_v0400-` 名称并调用 `Create`。`core/control/util/control.cpp:226–252,101–160` 把该名字传给 `CreateFileMappingW`，成功初始化视图后写 `DEBUGCONTROL_VERSION`。
- 附着：`core/control/dll/exports.cs:131–144` 用同一前缀与不变区域进程 ID；`dll/exports.cpp:35–52` 转给原生 `Attach`，`util/control.cpp:261–288,173–217` 按传入名称打开并映射，版本不等返回失败，源码未验证预期映射大小。
- 探查：`exports.cs:160–165` 改用 `MilCore-`；`exports.cpp:17–32` 回写原生布尔，`control.cpp:425–481` 按原名打开并映射，按版本判定，清理视图及句柄。限定在 `WpfGfx` 树查找两段字面前缀：只见托管两处与上述原生创建处，未定位 `MilCore-` 创建端或改写边；不排除外部或非字面来源。

静态上名称不同，不能把探查布尔当作同一映射可附着的证明，也不判实际调用必失败。实际节名提供方、加载绑定、封送与映射兼容仍 `NeedsEvidence`；原生定义不复计。

支持 +1、方法 +0／+0；C03 **47／47**，M10 **415／415**。C03 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C03-P18：逐一对照 `exports.cs:98–117` 的四个导入与 `milctrl.def`、`exports.cpp` 的声明面及封送边，限支持、不复计方法；不把静态配对当作实际加载绑定。
