# M02-S2-Q07：兼容渲染策略静态分类与有限展开

[组复选框](checklist-001.md#q07) · [原队列](../../plans/m02-composition/queue-001.md#L18) · [物理清单](../../inventory/m02-composition/files-001.md#L24) · [规则](../rules.md) · [唯一动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)

唯一 owner：**M02 / F / Q07**。初次分类仅全文核读 F012 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/compatsettings.h:1–45`；下述外文件只作直接包含、配置或候选入口锚点。Q45 仅为队列依赖，Q08 仅为直接调用锚点，均未展开或审查。源码 revision/hash Unknown，不绑定二进制。

## 原定义：3 个，3 静态 Reviewed，0 未审

F012:17–44 是配置状态类，非纯支持头。20、33–36、38–41 是带体类内定义，声明与定义同条；按物理定义顺序分配键，无既有键冲突，不按包含点、调用点或架构重复计数。显式构造体虽为空，仍是定义，字段的默认成员初始化另记支持（不另编号）。全文件未见独立声明、显式析构/运算符、自由函数、模板、匿名可执行体、`#define` 或产生定义的宏调用；隐式特殊成员不建伪方法键。

<a id="initialization-next"></a>

**有限批 1（已交付）**：仅 F012:20,30 与直接生命周期边。原生管理器的值成员每次新建从 `false` 开始；候选同一类型的静态字段初始为 `false`，实例构造不重置。实际重建后的可见影响及映射仍待证。

- [x] **M02-F012-M001** `inline CCompatSettings::CCompatSettings()` — F012:20（初值 F012:30）；`condition=default / source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；适用 Win32/x64 源码文本，执行四格 NotRun。[静态报告](../../reviews/m02-composition/M02-F012-M001.md)。

<a id="policy-accessors-batch"></a>

**有限批 2（已交付）**：仅 F012:33–36、38–41 两个策略访问器及直接命令写入、显示状态消费边；未重审构造，未展开 Q08/Q45。[静态报告](../../reviews/m02-composition/M02-F012-M002-M003.md)已全文回读。

- [x] **M02-F012-M002** `inline void CCompatSettings::SetRenderPolicyForNonInteractiveMode(bool fForceRender)` — F012:33–36；`condition=default / source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；适用 Win32/x64 源码文本，执行四格 NotRun。[写入证据](../../reviews/m02-composition/M02-F012-M002-M003.md#m002)。
- [x] **M02-F012-M003** `inline bool CCompatSettings::ShouldRenderEvenWhenNoDisplayDevicesAreAvailable() const` — F012:38–41；`condition=default / source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence`；适用 Win32/x64 源码文本，执行四格 NotRun。[读取证据](../../reviews/m02-composition/M02-F012-M002-M003.md#m003)。

## 配置与支持入口（登记，未验收）

- **头内**：F012:15 `#pragma once` 管理重复包含，22/43 `#pragma region`/`endregion` 为折叠标记；没有条件编译，三定义均为 `default`。F012:30 私有 `bool` 默认 `false`，是数据/初值，不是第四方法。
- **包含和目标配置**：同目录 `uce.vcxproj:4–27` 列 Debug/Release Win32、x64、arm64；42–52 配 PCH，64 列 `composition.cpp`。文本链为 `composition.cpp:12` → `precomp.hpp:87` → `uce.h:49` → `partitionmanager.h:17` → F012。实际 Win32/x64 项目求值、预处理/PCH 与二进制绑定待证；arm64 范围 NA，非 Passed。
- **原生生产/消费近邻**：`partitionmanager.h:283,385` 的 getter/成员不是 F012 定义。`composition.cpp:1219–1231` 是策略命令写入锚点；638–653 是 `WGXERR_DISPLAYSTATEINVALID` 分支消费锚点。运行时配置上游 `PresentationCore/System/Windows/Media/MediaContext.cs:172–175,1189–1200` 根据 `Environment.UserInteractive` 选两个 AppContext 开关之一，并在建通道后通知；不是 F012 预处理分支。
- **候选（C0 起查，C2 实际近邻）**：候选生产根 `WpfGfxShape/Code/WpfGfxShape` 限定搜索策略符号及 `RenderWithoutDisplays`；`Core/GeneratedProtocol.cs:77` 有命令键，`Core/SameThreadChannel.cs:475,533–537` 的 `CommitBatches` 识别策略包并写 `SameThreadPartition.RenderWithoutDisplays`；20、23–27、40–43、64–68 分别是候选字段、构造、绘制及 present 通知条件锚点。`WpfGfxShape.csproj:3–11` 仅证项目默认目标及托管验收条件文本，不证实际双架构生效。附近候选不是独立对应方法的证明，本次不登记 CandidateOnly、不确认映射。

<a id="pending-evidence"></a>

## 组验收待证

- [x] 三个方法静态审查及报告均已交付；3/3 Reviewed，0 未审，无新增 Confirmed 问题单。此项不代表正式验收。
- [ ] 配置与支持最终处置：管理器值成员与候选静态槽的构造/重置差异已取证；实际重建、重发/清零及首次消费时序、锁和跨分区可见性、双架构实际包含与配置绑定仍待证。
- [ ] 候选映射验收：直接写入及绘制/通知门已静态取证；待核命令包与写入时序、`WGXERR_DISPLAYSTATEINVALID` 与候选显示集合谓词的对应、目标通知及缓存效果。候选静态槽与原管理器成员的作用域尚未绑定；不以无同名方法判缺实现。

Q07、F 子域、M02 及全局正式门未勾。x86 Managed / x64 Managed / x86 Native / x64 Native 四格均 NotRun；Stage3GlobalLocked。
