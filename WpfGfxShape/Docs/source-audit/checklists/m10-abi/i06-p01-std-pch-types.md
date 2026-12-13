# I06-P01 标准头聚合与条件宏

Owner `M10-S2-I06` · [领取](i05-p03-string-fallback.md#next) · [物理账](../../inventory/m10-abi/files-002.md#L31) · [原账](checklist-003.md#i06-task) · [权威账](index.md#i06-local) · [动态](../../reviews/m01-av/index.md#m10-i06-p01-next)。原 `WpfGfx/include/std.h:1–172` 全窗；本片只审早期宏、包含与类型声明，不延伸 `extern "C"` 后的 API。

- `:11–43` 仅未定义时置 `WIN32_LEAN_AND_MEAN`；托管路径通常去掉 `override` 宏，但保留旧 `_PREFAST_` 条件例外。无条件提出 `INLINE_HRESULT_FROM_WIN32`；`DECLSPEC_NOTHROW` 未定义时按编译器与 MIDL 场景设属性或空。`PFLS_CALLBACK_FUNCTION` 是 `__stdcall` 函数指针 typedef，不是定义。
- `:45–104` 未定义 DUMMY* 时按 `NONAMELESSUNION` 或 MS 扩展开关选择显式匿名成员别名或空替换；依次包含 windef、dwmapi，置 `_MilMatrix3x2D_DEFINED` 后再包含 windows/wtypes/标准头。不推断 SDK 来自哪个实际路径。
- `:106–171` 声明 RTL splay 节点、比较结果枚举、带 NTAPI 与 SAL 的比较／分配／释放回调类型和通用表字段，C++ 下开始 `extern "C"`；回调声明不是实现，布局及调用约定以有效 SDK 和编译配置待证。
- 包含的文本消费者示例是 `common/effects/precomp.hpp:21`、`core/api/precomp.hpp:22`、`core/av/precomp.hpp:21` 与 `core/hw/precomp.hpp:18`，有角括号与引号写法，未证明同一编译路径或重审各 PCH。

支持 +1、方法 +0／+0；有效宏、包含顺序、RTL ABI 及消费者配置仍 `NeedsEvidence`。I06 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I06-P02：从 `std.h:173` 核原生 API 声明、分析宏及后续聚合窗口；按职责拆窗，不计 SDK 或原生外部实现。
