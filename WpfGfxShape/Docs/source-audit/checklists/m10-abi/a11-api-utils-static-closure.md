# M10 A11 — API 工具静态收口

[原账](checklist-001.md#a11-task) · [权威账](index.md#a11-local) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-a11-closeout-next)。

复用 [P02](a11-utils.md#p02)、[P03](a11-utils.md#p03)、[P04](a11-utils.md#p04)：`api_utils.cpp`／`api_utils.h` 两原键均至 EOF，唯一已有定义配头声明，签名双向差集、重复和缺审查回链均为零。生成枚举归 M12，PCH 与聚合头归 A12/A14，诊断宏只作支持。`core/api/api.vcxproj:64` 将工具源列为编译项，仅证文本。

**补证：校验上下游。** `core/api/api_factory.cpp:639–694` 在取 display set 和调用校验前先判空出参，并可按注册表请求把 `UseRefRast | HardwareOnly` 并入旗标；校验通过才把该旗标传给 Desktop Create。`core/meta/desktoprt.cpp:67–99` 先以类型掩码判 Null 并返回 dummy，随后才断言 HWND、查显示数；因此不能把工具对空 HWND 跳过校验解读成一般窗口创建合同。这两段只作调用边，不重审调用方签名。

**候选静态差异。** 在候选 `Code/WpfGfxShape/Abi/HardwareRenderTargetExports.cs:173–179` 找到创建入口的窗口校验：先清零出参，空 HWND 或尺寸不合法先拒绝，再对非空 HWND 调用 `IsWindow`；入口没有窗口层及旗标形参。这个入口不是原工具的同签名替身；K4 投影边界与 K5 进程策略也不替代联合校验。只记录该入口的参数、优先级和旗标差异，不推全候选缺实现。

<a id="a11-disposition"></a>
静态父项可结转：两原键、1／1 既有评审及支持职责有处置，方法 +0／+0。有效宏／配置、实际路径绑定、系统窗口状态、选路及 HRESULT 等价仍归 [A11-NE01](a11-utils.md#a11-ne01)，留待另行授权验证；不算当前静态差集。M10 有限账 562／562；正式分母 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`。
