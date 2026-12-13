# M10 C08 — control util 公共头静态收口

[原账](checklist-002.md#c08-task) · [物理键](../../inventory/m10-abi/files-002.md#L20) · [权威差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-c08-closeout-next) · [既有 P01](c08-p01-control-common.md)。

单原键 `core/control/util/common.h:1–21` 已核至 EOF。宏语义和非方法处置回链 P01，不重计。静态对账：`:15` 是单次包含指示，`:17–18` 成对撤销同名定义后才在 `:19–20` 定义；没有架构／配置条件、数据类型或布局字段。宏依赖调用方的 `hr`／`Cleanup`；不将用户控制共享区的物理布局计入本头。

直接消费顺序：`dll/precomp.hpp:14–17` 在 `wpfsdl.h`、`windows.h` 后、`control.h` 前包含它；`util/precomp.hpp:20–26` 在 `wpfsdl.h`、`std.h`、`shared\\basetypes.h` 后同样先包含它再包含 `control.h`。`core/control` 文本反查仅此两条头包含边和本头的两对撤销／定义。消费反查：`dll/exports.cpp:25,44,47,68` 仅 `IFC`；`util/control.cpp:112,144,183,192` 用 `IFCW32`，`:136,236,242,245,271,278,281,434,448,464,473` 用 `IFC`。这些是源码引用位置，不重审消费方法，也不证明实际宏展开。

<a id="c08-disposition"></a>
静态父项可勾：1 原键、零本地方法，宏、次序及直接消费已对账。正式 `NeedsEvidence` 保留实际头解析、配置／宏覆盖和展开、相应产物绑定。方法 +0／+0，M10 有限账 **562／562**；正式组门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。
