# M09／D／M02 — 中间位图目标、对象接口与所有权

<a id="m02-bitmap-ownership-evidence"></a>

[物理归属](../../inventory/m09-targets/files-001.md#L28-L29) · [原组签名](checklist-001.md#m02-bitmap-ownership-reviewed) · [权威账](index.md#m02-local)。`a`、`b` 分别是 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/desktoprt.cpp`、`desktoprt.h`。本轮限普通图形原生静态合同。

## 本地显式定义差集

| 文件 | 显式定义签名行 | 原账已勾 |
|---|---|---|
| M02a (`1–1395`) | 58, 151, 193, 466, 487, 517, 552, 572, 585, 605, 793, 890, 982, 1009, 1040, 1074, 1095, 1125, 1190, 1239, 1259, 1293, 1313, 1341 | 793, 890, 1189, 1238, 1259, 1293, 1313, 1341 |
| M02b (`1–297`) | 92 | 92 |

`a:1190/1239` 对应旧键 `a:1189/1238`（返回类型行），保留旧键且不重计。按定义归一后，25 个本地显式定义减原账 9 键，余 16；本包取创建、选择槽、引用和接口交接闭合的七键 `a:{58,151,193,466,487,517,1125}`。余 `a:{552,572,585,605}` 属普通渲染／呈现派发，另 `a:{982,1009,1040,1074,1095}` 为 `#if DBG` 的绘制转发余项；仅作差集定位，均未 Reviewed。`b:70,292` 是纯虚声明；配对声明、隐式成员、数据和宏生成体不进入本地显式定义计数。

## 七键证据

- `M02a:1125` `CreateRenderTargetBitmap`（a:1124–1178 ↔ b:167–174）：任一无符号尺寸超过 `MAX_INT_TO_FLOAT` 返回 `WGXERR_UNSUPPORTEDTEXTURESIZE`，该路径未写输出；本层无零尺寸拒绝，`Ready` 是断言。逐槽查找首个启用槽；显式掩码非空时，只要存在槽就在首槽直接委托，不在此检查掩码内容；零槽即使有掩码也走 dummy。委托原样转交参数及 HRESULT，不因失败改用 dummy。未委托则以 `S_OK` 返回静态 dummy，本层不新增引用。
- `M02a:58` `Create`（a:58–138 ↔ b:102–108）：先清空输出；Null 类型直接返回同一个 dummy。非 dummy 路径拒绝无显示；在限制 RDP 硬件或无 D3D 时，可回落软件则加 `SoftwareOnly`，硬件专用则传播 D3D 初始化失败或返回 `WGXERR_NO_HARDWARE_DEVICE`。按显示数分配 HWND 派生对象，取得临时引用后调用 `Init`，再 QI 获取调用方的独立引用；成功或初始化／QI 失败均释放临时引用。非空 HWND、软硬独占条件在此为断言，不另立运行时拒绝。
- `M02a:151` `SetSingleSubRT`（a:151–173 ↔ b:73）：将槽 0 的虚拟设备范围扩至整个桌面并把逻辑槽数改为 1，不重新分配、增加引用或释放槽；其余槽为空的检查属 `DBG_ANALYSIS`。只在已有单个软件目标的初始化分支理解此缩减，不把它当作通用删槽。
- `M02a:193` `Init`（a:193–456 ↔ b:75–79）：保存 HWND 与入参标志并建立 DPI 作用域；按显示填槽范围，依标志先尝试硬件、允许且没有硬件结果时尝试软件。旧式分层窗口不支持局部更新时，默认路径先全硬件；若失败并允许一次重试，回收之前槽的硬件引用及独立 `pInternalRT` 引用，清空借用视图和范围，再从槽 0 走软件；成功单软件时调用 `SetSingleSubRT`。每个完成槽把创建结果保存在软／硬件字段，`pInternalRTHWND` 只是借用，`pInternalRT` 另 `AddRef`。末尾调用派生 `EditMetaData`，失败返回工厂，未在 `Init` 通用收尾中逐槽释放。
- `M02a:466` `CDesktopRenderTarget`（a:466–478 ↔ b:57–61）：把调用方槽表、容量和显示集合转交 M13 基类；派生层用基类已持有的显示集合取初始表面范围，HWND 置空、标志置默认、状态置 `Invalid`、当前位置置空。这里不创建子目标、不额外持有显示集合。
- `M02a:487` `~CDesktopRenderTarget`（a:487–504 ↔ b:65）：按逻辑槽数释放非空硬件和软件字段，不按启用态筛选；不释放非引用计数的 `pInternalRTHWND`。随后由 M13 基类释放各槽独立的 `pInternalRT` 引用及显示集合；同一目标的两个字段可对应两份引用，不是对同一份引用释放两次。
- `M02a:517` `HrFindInterface`（a:517–539 ↔ b:68）：输出地址为空则返回 `E_INVALIDARG`；识别 `IID_IMILRenderTargetHWND` 时写相应 `this` 视图并返回 `S_OK`，其他 IID 原样委托 M13。辅助层不增引用，不能与公开 QI 的成功增引用、失败清空输出混同。

## 直接支持与待证

- `M02b:112` 的 `DECLARE_COM_BASE` 文本实例转发 `AddRef`、`Release`、`QueryInterface` 至 `common/shared/milcom.h:53–57`／`milcom.cpp:29–102`：计数加减归共享实现，归零删除；外层 QI 单独处理 `IUnknown`，成功对返回接口增引用，失败清空有效输出。该实例按支持记录，不将三个生成体混入显式定义账，不推实际配置展开。
- [M13 生命周期](m13-meta-target-lifetime.md#m13-lifetime-evidence)及[接口尾包](m13-interface-device-tail.md#m13-interface-device-tail-evidence)只回链：基类位图工厂先清空输出，按需复制槽表应用掩码，成功转交工厂引用；这与桌面层尺寸提前拒绝时未写输出不同。M03 `dummyrt.cpp:30–36,57–74` 仅证实静态实例及不实际计数的 `AddRef`／`Release`；M01 `EditMetaData`、M11 位图工厂及软硬子目标只作交接，不重领定义。

<a id="m02-bitmap-ownership-ne"></a>

- [ ] **对象接口与所有权待证（owner=M09／D／M02）**：七键仅 `SourceLocated / Reviewed`（有限原生静态）。生产绑定、有效配置（含宏展开）及兼容验收仍 `NeedsEvidence`；尺寸拒绝／委托／dummy 输出、显式掩码与槽表对应、工厂临时引用及部分初始化收尾留作待验合同。属性、节奏、滚动和外组待证保留原归属。`Confirmed`／`NotImplemented` 净增 0，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
