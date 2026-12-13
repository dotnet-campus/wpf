# I02-P02 模板块与外部文件分发

Owner `M10-S2-I02` · [领取](i02-p01-generator-entry.md#next) · [原账](checklist-003.md#i02-task) · [权威账](index.md#i02-local) · [动态](../../reviews/m01-av/index.md#m10-i02-p02-next)。原 `WpfGfx/include/gencode.pl:374–519`；Perl 形参以 `@_` 解包顺序记，静态核读，不执行。

- `I02:382` `sub WriteOnlySection($infile, $outfile)`：单流。文件指令优先，其次替换 WCP 或 MIL 后缀（同一行走第一个命中分支）；再丢首字符为 `;` 的行，其余透传。Header 调用传第三参 0；不调用常规 C++/C# 转换器处理普通行。
- `I02:428` `sub WriteCommonSection($infile, $cppfile, $csfile)`：头文件走两流；普通 include 分别打开并输出到 C#、C++；普通非注释行先 `ProcessCPPLine` 后 `TranslateCSLine`。两种块都以行内首次匹配 `;end` 为终点，不匹配具体块名，也无显式 EOF 防护；缺结束标记的终止性不予背书。
- `I02:464` `sub IncludeExternalFile($fileName, $outfile)`：打开失败 `die`，成功按行原样输出；不检查写入和关闭结果，不回滚已有输出。
- `I02:490` `sub IncludeHeaderFile($fileName, $cppfile, $csfile)`：跳过开头以 `//` 起始的行，首次不匹配的行也已被条件读取、不会再输出；后续按文本匹配过滤 `#pragma once`，直写第一流，第三参非零才调用 C# 转换；不同于普通公共块的 C++ 转换。

有效模板终止、头部形状、嵌入文件来源、部分输出和跨语言结果仍 `NeedsEvidence`；下一取证核原 schema 触发路径及最终消费者。无同形候选结论，本包只审脚本 producer，不计 I03／生成产物。有限定义 +4／+4，不增加独立支持包；I02 `PendingExpansion`，四格 `NotRun`，正式门不动，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I02-P03：先核 `gencode.pl` 的 `TranslateCSLine` 完整定义，按结构、枚举和类型替换分支记同一签名；不执行。
