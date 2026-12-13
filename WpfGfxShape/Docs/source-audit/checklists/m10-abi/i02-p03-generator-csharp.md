# I02-P03 C# 行转换

Owner `M10-S2-I02` · [领取](i02-p02-generator-blocks.md#next) · [原账](checklist-003.md#i02-task) · [权威账](index.md#i02-local) · [动态](../../reviews/m01-av/index.md#m10-i02-p03-next)。原 `WpfGfx/include/gencode.pl:27–358`，仅 `I02:36` `sub TranslateCSLine($csfile, $line)`（按 `@_` 解包顺序），只读文本。

- `:44–98,278–329` 跳过行首 `#ifndef`/`#endif`；否则先输出缩进。普通 enum/struct 声明按 public 状态选择可见性；typedef 分支去掉前导下划线并置状态，结构输出 `Sequential, Pack=1`。结构内识别右括号清状态；行首注释透传，其他成员按顺序匹配，星号分支写 `IntPtr`。
- `:100–225` 先剥 `::Enum`、`::Flags`，再走有顺序的文本类型替换；包括定宽整数、句柄、`Guid`、指针、浮点和 BOOL，未知形形保留。`MilPixelFormat::Enum` 专门匹配在前述剥离之后，不能仅凭分支存在认定其用于普通单次后缀输入。
- `:228–272,330–357` 枚举宏开始可从注释取 `CSPrefix`；flags 宏加属性并改名。枚举结束宏写 `FORCE_DWORD`；数值匹配按 `hex` 与源码阈值 `0x8000000` 判断是否写 unchecked 转换，不能按注释当作 `INT_MAX` 阈值。非数值分支遇 `}` 清枚举与前缀状态，未知外部行透传。

P02 明确 `COMMON` 普通行与含 C# 流的 header 调用此函数。生产模板实际命中范围、宏/数值边界、共享状态跨片、输出有效 C# 和 ABI 仍 `NeedsEvidence`；后续对照原 schema 和 M12 静态产物，不执行或宣称编译成功。方法 +1／+1，支持净增 0；I02 `PendingExpansion`、四格 `NotRun`、正式门不动、`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I02-P04：核 C++ 行输出 `ProcessCPPLine`，并对 I02 脚本文本中的明确 sub、顶层入口和项目边去重对账。仅文本，不运行。
