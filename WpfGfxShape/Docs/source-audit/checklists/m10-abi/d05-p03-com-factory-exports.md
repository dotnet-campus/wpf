# D05-P03 引用、查询与工厂出口对照

Owner `M10-S2-D05` · [领取](d05-p02-def-tail.md#next) · [原账](checklist-002.md#d05-task) · [权威账](index.md#d05-local) · [动态](../../reviews/m01-av/index.md#m10-d05-p03-next)。只核原文本出口 → 已审原定义键 → 候选命名入口声明。

| `wpfgfx.def` | 原定义 owner 与证据 | 候选 `WpfGfxShape/Code/WpfGfxShape/Abi` 可见声明 |
|---|---|---|
| :10 `MILAddRef` | `A16:16`，[P14](a16-p14-refcount.md) | `ComIdentityExports.cs:11–12`，`uint(nint)` |
| :11 `MILRelease` | `A16:24`，[P14](a16-p14-refcount.md) | `ComIdentityExports.cs:14–15`，`uint(nint)` |
| :12 `MILQueryInterface` | `A16:32`，[P15](a16-p15-query.md) | `ComIdentityExports.cs:17–18`，`int(nint, Guid*, nint*)` |
| :14 `MILCreateFactory` | `A05a:29`，[P11](a05-p11-create-factory.md) | `BitmapRenderTargetExports.cs:62–63`，`int(nint*, uint)` |

候选限深在 `WpfGfxShape/Code` 搜四个名称并回读表列行；四个精确大小写的 `UnmanagedCallersOnly.EntryPoint` 均声明 `CallConvStdcall`，软件位图 vtable 辅助命中不计为命名出口。只确认源码声明匹配，原 owner 的映射、行为及失败待证不覆盖。D05 仍须取得有效 x86/x64 `.i`、原和候选实际 PE 出口及绑定，特别是 x86 名称修饰和调用约定；未证不判等价。

4 条出口声明已静态对照，方法 +0／+0；正式门不动，D05 `PendingExpansion`，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 D05-P04：只核 `wpfgfx.def:16–22` 六条工厂、资源与位图目标出口的原 owner 和候选声明；无命中者保留有边界的待证，不重复审方法。
