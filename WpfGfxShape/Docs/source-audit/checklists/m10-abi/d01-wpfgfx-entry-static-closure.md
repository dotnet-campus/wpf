# M10 D01 — 主图形 DLL 入口静态收口

[原账](checklist-001.md#d01-task) · [物理键](../../inventory/m10-abi/files-001.md#L41) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-d01-closeout-next)。

唯一原键 `core/dll/dllentry.cpp:1–33` 与唯一 `D01:20` 通过 [P03](d01-p03-entry-support.md) 回链至 EOF。[P02](d01-p02-entry-forward.md) 的源码级转发不筛选 attach／detach 原因，原样委派并返回结果；下游分派不是本地方法，初始化和部分失败回滚不因本层没有实现而判缺失，更不与 control DLL 的 C01 合并。

支持边回链 [D04](d04-pch-static-closure.md) 的 PCH、[D07](d07-wpfgfx-project-static-closure.md) 的架构／配置入口桩；链接元数据与源码 `DllMain` 不是同一证据。候选原搜索只定位生成角色声明，不能证明生成入口或生命周期等价。

<a id="d01-disposition"></a>
静态父项可勾：1 原键、1 个既有方法，转发及上下游职责已处置。正式 `NeedsEvidence`：有效链接配置、原／候选实际入口、初始化、部分失败回滚及退出映射。方法 +0／+0，D01 **1／1**，M10 **562／562**，四格 `NotRun`，`Stage3=GlobalLocked`。
