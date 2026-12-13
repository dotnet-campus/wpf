# M07 D-perf：外层 CPerfAcc 合同

<a id="d-perf-acc"></a>

[原组](checklist-001.md#d-perf-task) · [原签名](methods-d-perf.md#f011-perf) · [物理账 F011](../../inventory/m07-text/files-001.md#L25)。实读原 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/glyph/perf.h:64–162,190–198`；只结转宏启用时的两个原键。`Update` 与登记器直接边分别回链[签名账](methods-d-perf.md#f011-perf)和[CDumper](d-perf-dumper-review.md#d-perf-dumper)；自由函数 M008 不属本责。

| 键 / 完整签名 | 本地静态合同 |
| --- | --- |
| F011:M001 `CPerfAcc::CPerfAcc(char const* pTitle)` | `perf.h:78–91`：借用标题指针，不复制、不检查；调用、项目和总 tick 归零，三类最小值置 `0xFFFFFFFF`，三类最大值置零。初始化统计后向静态 `m_dumper` 交出 `this`，由 `Add` 写入 `m_pNext`；本构造不自行清链或拥有登记器。宏的字符串化标题是已见正常形态，不保证所有调用都提供有效长寿标题。 |
| F011:M007 `void CPerfAcc::Dump(FILE* pFile)` | `perf.h:145–162`：调用数为零直接返回，不打印标题或极值，也不除法。非零时借用调用方已打开的流，依次打印标题、调用与项目数、汇总与极值，不关流、不改统计；不检查 `fprintf` 结果，无错误状态返回。总量以百万 tick、每调用以千 tick、总 tick/总项目以 tick 输出；最后一者不同于逐次截断的 tick/项极值。仅检查调用数，不防总项目数回绕到零；各 `UINT` 计数及极值使用 `%d`，不能保证超出有符号范围仍按无符号值显示。标题存活及流有效性由调用边保证，不认定并发快照一致。 |

候选根 `WpfGfxShape/Code/WpfGfxShape` 实查 `perfDump\.txt|DumpInstrumentationData|ENABLE_SIMPLE_PERF|ColorSource_Image_ScanOp|CPerfAcc` 无匹配：原登记、单节点输出边明确，候选异名/外部诊断仍未排除，不判等价或未实现。唯一 owner 保持 M07 D-perf；[P1–P3](methods-d-perf.md#待证唯一-ownerm07-d-perf)分别核有效配置/候选、标题与登记对象寿命及输出顺序、正项目数/回绕与串行化。可区分的未来验收点：首样前不打印节点、正常样本统计口径与超范围显示；不认定目标程序已运行。两个原键本地静态 Reviewed、定义体净增零；正式门不动，四格 NotRun，Stage3GlobalLocked。
