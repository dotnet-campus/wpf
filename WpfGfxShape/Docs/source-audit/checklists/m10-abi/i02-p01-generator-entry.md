# I02-P01 生成脚本参数与输入契约（只读）

Owner `M10-S2-I02` · [领取](i01-p31-source-reconciliation.md#next) · [物理账](../../inventory/m10-abi/files-002.md#L27) · [原账](checklist-003.md#i02-task) · [权威账](index.md#i02-local) · [动态](../../reviews/m01-av/index.md#m10-i02-p01-next)。原 `WpfGfx/include/gencode.pl:1–25,521–598`；只读 Perl 文本，未执行，不审本轮调用到的 helper 本体。

- `:6–25` 启用 strict/warnings，载入 FileHandle；WCP/MIL 版本后缀分别由同名环境变量覆盖空默认值，转换状态初值与后缀消费者另窗。
- `:531–558` 从参数中辨认模板、C# 与 C++ 路径，按第一个等号切分，重复匹配会覆盖，未知参数没有显式拒绝；仅检查三值已定义，不等同于非空或路径分隔。先开模板，再依序打开两个写文件；后一次打开失败时，前一个输出可能已经被截断，不见回滚。
- `:560–597` 顶层按 CSHARP_ONLY、CPP_ONLY、COMMON 派发给 helper，PUBLIC 标记切换状态；循环末逐个关闭并打结束提示，未见检查 close 返回值。块结束标识、嵌套与外部输入由 helper 后续核证，不从入口推断。
- 直接项目边 `GraphicsInclude.nativeproj:15–29`：目标列 schema 和脚本输入、声明中间 h/cs 及发布 cs 输出，并把每项 schema 宏传给生成器。该边保留 I03 归属，不执行、不结转 I03。

入口有限支持 +1，显式 helper 方法计数在本批不结转，不能据此认定 I02 零方法；有效工具链、环境来源、部分输出处置和最终消费者仍 `NeedsEvidence`。I02 `PendingExpansion`，M10 正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I02-P02：沿 `gencode.pl` 的 `WriteOnlySection`／`WriteCommonSection` 与外部文件分发查块边界、单边和双边输出；只读脚本文本，不执行，转换函数体另按职责审。
