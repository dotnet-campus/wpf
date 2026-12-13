# A16-P21 媒体打开、停止、关闭

Owner `M10-S2-A16` · [领取](a16-p20-clear.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p21-next)。仅 `A16:201`、`:212`、`:221`。

- 原 `core/api/exports.cpp:200–227`、`core/dll/wpfgfx.def:24–26`：三个出口只判媒体对象空（`E_INVALIDARG`），否则各调一次 `Open(src)`、`Stop()`、`Close()` 经 `RRETURN` 返回；`Open` 不检验、不复制字符串，三者均无直接引用调整或本地会话状态改变，不把 Close 等同于 Release。
- 限深候选 `WpfGfxShape/Code/WpfGfxShape/Abi/MediaExports.cs:9,25–32,88`：同名 Stdcall，按槽 3／4／5 单次转发；Open 原样传 `char*`；空对象短路，Stop 与 Close 共用 helper，不另计原键。

三键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。实际对象的会话转换、字符串消费时序、停止和关闭的资源/事件语义与两架构绑定留原组；影响客户端生命周期判断。另领沿实际媒体对象生产及调用路径取证。+0／+3，A16 **57／12**、M10 **353／308**；正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P22：仅 `:230`、`:241` 媒体位置读写出口。
