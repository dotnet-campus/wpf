# A16-P38 创建描述符流与公开写出口

Owner `M10-S2-A16` · [领取](a16-p37-stream-capabilities.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p38-next)。仅 `:873`、`:917`。

原 `core/api/exports.cpp:872–890,916–929`、`core/dll/wpfgfx.def:52–53`：创建先验输出再验描述符，空为 `E_INVALIDARG`；分配失败走 OOM，不预清槽；成功 AddRef 后发布。公开写只验流对象，空为 `E_INVALIDARG`；缓冲、计数、写量指针原样交给虚 `Write`，与 `:777` 的局部槽不同。

限深候选 `WpfGfxShape/Code/WpfGfxShape/Abi/ManagedStreamExports.cs:64–81,111–117`：同名 Stdcall，创建检查空指针后分配、复制并以引用 1 发布；公开写经槽 4 转发，未替换写量指针。候选判空返回 `PointerError`，并有额外异常转换。

两键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。错误常量与调用兼容性、回调布局及真实导出绑定留原组；另领从实际导入、调用对象和失败出参核取。+0／+2，A16 **57／52**、M10 **353／348**；正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P39：仅 `:895` 事件代理创建出口，核输入验证、出参与创建委派。
