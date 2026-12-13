# M10 I14-NE04／NE05 · 接口、数据与行为整责移交

原归口 `M10-S2-I14`：[I14 正式待证](i14-p03-interface-consumption.md#i14-p03-disposition)、[软件目标槽补差](i14b-software-bitmap-target-slots-delta.md)、[P02 数据](i14-p02-data-layout.md#结转判据)、[P01 HRESULT](i14-p01-hresult-contract.md#i14-p01-signatures)。只消费既有静态证据，不重开槽 9／4，不变更原待证或正式门。以下工作均待阶段三另行授权。

## NE04 · 有效 ABI 和生产绑定

- **原合同、候选与风险。** 以有效原生接口的 IID、继承/槽序和调用约定，以及生产托管封送为准。候选已回配若干显式表项，但 11 个原 IID 在有限搜索中未建立直接候选边；同名行为、内部视图和绕行导出均不证明 QI 或 ABI。MIL/WIC 格式出参 `int*`/`Guid*` 有别；`MILRect` 为 `WICRect`，不能与 `RECT`、`MilRectU` 或候选 `MilRectL` 直接互换。条件分支、错槽、错宽或错符号会破坏解释及所有权。
- **取证与实施入口。** 冻结原/候选版本、SDK 和配置，在 x86/x64 分别保留实际预处理、编译/链接输入与有效导出、IID 发布和 QI 消费、槽序及调用约定记录；用同配置原生与托管布局收据逐字段比较 `WICBitmapPattern`、`MILBitmapItem`、`BitmapTransformCaps`、`HWND`、`MILAVInstruction`（含 union）、矩形、bool/BOOL 和别名指针。对未回配 IID，用实际生产调用方和发布对象证明可达并定位，或记录非消费边界。若发现差异，入口为对应 ABI 表/封送声明和真实 producer/consumer，不以别名或内部视图补表示上的缺口。
- **判据。** 两架构同一有效入口的参数/返回、布局、被调槽和真实绑定均可逐条回配，才可按证据处置该条；真实不符修复后重取两架构 ABI 和行为记录；有效输入、绑定或必要消费者仍缺则维持 `NeedsEvidence`，不得以源码顺序或单架构成功替代。

## NE05 · 生产运行行为和静态差异

以下均在[严格双进程合同](../../../current/current-comparison-contract.md)下取相同输入、架构和配置；交付加载身份、调用路径、HRESULT/出参前后、引用与锁归属/释放及适用像素或事件记录。每条先验证实际调用到了目标入口。

| 原合同 → 候选现状及影响 | 实施入口与验证判据 |
|---|---|
| [软件目标槽 7/8/10](i14b-software-bitmap-target-slots-delta.md)：7 交出内部源并加引用，可选染色；8 在该软件实现转发 7，但有独立缓存消费者；10 有效出参写零并成功。候选 `GetMilBitmap` 经 QI/适配，8/9 地址复用，`Queued` 对空指针额外拒绝。缓存路径、源身份/所有权及诊断副作用未由表项回配证明。 | 由 `Abi/BitmapRenderTargetExports.cs`、`.Internal.cs` 及实际 VisualCache/中间缓存对应消费入口验证：创建新位图与包装已有位图，各取普通/可缓存源、写位图、有效队列出参；覆盖染色开关、适配命中/失败和缓存重用，比较身份、局部引用平衡、错误/出参及像素。空指针只在有效合同允许时验证，不把原版无防护当成可调用合同。 |
| [位图脏历史](i14-p03-interface-consumption.md#i14-p03-consumption)：原保留有界历史；候选 token 改变后给空列表触发全量回退。静态已见策略差异，可能改变可观察区域列表、借用寿命和上传量；不据此断言像素错误。 | 入口 `SoftwareBitmap.Mil.cs`、`WicBitmapAdapter.cs` 和 `Direct3D9BitmapColorSource.cs` 槽 14；比较未改动、连续局部更新、历史溢出、全量回退、锁中/释放后、对象销毁，记录 token/矩形及有效期、局部/全量上传与像素。若生产合同要求历史，补生产者历史及消费者借用/退化语义并复验，不只比较最终帧。 |
| [Factory、目标分路、AV 和效果](i14-p03-interface-consumption.md#i14-p03-consumption)：原公开媒体创建转发 factory 槽 7；候选公开导出直入媒体创建而槽 7 返回 `NotImplemented`，且候选软件表另有范围限定的未实现槽。AV 14/15 共用进度体；效果槽位相同不证明借用。调用方从槽进入时不能用公开入口绿代替。 | 从 `BitmapRenderTargetExports.cs` 的 Factory/Target、`MediaExports.cs`、`IndependentMediaIdentity.cs`、`EventProxyExports.cs`、`MilEffectList.cs` 分头核公开导出与实际接口调用：软件/硬件目标创建与 3D 能力、媒体属性两槽和事件载荷/关闭前后、效果清除和 NoAddRef 读取。逐路对照成功、失败、输出及寿命；若槽确为生产可达且不符，修该槽与行为绑定，不以绕行掩盖，不外推到其他目标或开放 Balance/Rate。 |
| [像素域](i14-p02-data-layout.md#i14-p02-format)及 [HRESULT](i14-p01-hresult-contract.md#i14-p01-signatures)：枚举名字、GUID 接受域和实际渲染能力不是同一集合；候选含额外格式分支，失败折为 0。原 `Check` 对非负短路，负值分类和包装不能由候选返回常量推定；历史资源访问与 Common 投影不同。 | 入口 `SoftwareBitmap.cs`、`Direct3D9TextureFormatSupport.cs`、`BitmapFormatConverter.cs`、生产 Common 转换及 [I12](i12-hresult-static-closure.md#i12-flow)。验证同/异前缀、界内未具名 `12/13/18`、界外扩展，逐一记录接受/拒绝与像素、调色板、抖动、锁、变换；分别取非零成功、WIC、NT 内存、D3DImage 两失败及默认异常分支，比较返回值、异常身份/资源和 `PreserveSig` 分路。 |

**结果分支。** 生产可达差异证实：在表内对应入口修复并以同输入、同基线双架构复验。实际行为及可达边界满足原合同：保留静态实现差异记录，按证据处置对应项，不宣称全模块等价。身份、实际路径、ABI 或某分支材料不足：该条继续 `NeedsEvidence`。本次四格 `NotRun`，`Stage3=GlobalLocked`，未实施修改。
