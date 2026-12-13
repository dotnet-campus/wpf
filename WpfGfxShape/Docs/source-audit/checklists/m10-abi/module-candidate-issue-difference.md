# M10 模块候选与问题差集收尾（进行中）

[规则](../rules.md#模块与全局完成门) · [模块账](module-static-verification.md) · [唯一动态](../../reviews/m01-av/index.md#m10-module-static-verification-next)。组级物理和已登记签名覆盖不替代候选／问题双向对账。本页不登记新的原方法或正式通过。

<a id="candidateonly两条-k9-线索的文本归属"></a>
## CandidateOnly：两条 K9 线索的文本归属

| 候选声明（相对 `WpfGfxShape/Code/WpfGfxShape`） | 文本边界／归属 |
|---|---|
| `Abi/NativeAotAbiProbe.cs:19–22`，`WpfGfxShape_NativeAotAbiProbe_v1` | 明示 `WPFGFX_DIAGNOSTIC_ABI`、Stdcall；归 M10 模块级 K9 诊断候选，不归原工程/PCH 或原方法。项目角色仅回 [D05 P11](d05-p11-support-reconciliation.md)。 |
| `Abi/RuntimeHeapDiagnostic.cs:1,17–18`，`WpfGfxShape_RuntimeHeapDiagnostic_v1` | 文件受 `WPFGFX_RUNTIME_HEAP_DIAGNOSTIC` 控制，声明 Stdcall；归 M10 模块级 K9 堆诊断候选，不归原堆/释放方法。 |

两条 [K9 已登记线索](../../plans/m10-abi/mapping.md#L20)都已确认条件声明和账面归属；此两条内链接差集 **0／0**。未证明实际启用、PE 导出、运行或候选全集；完整候选反向差集仍 `Unknown`。K8 四名未定位为原到候选映射缺口，不得列为 CandidateOnly 或缺实现。这两条诊断不入 652 个原有限签名。

**最小剩余静态工作（独立于问题对账）：** 现有 K0–K9 从已显示、可能截断的命中取样，D05 的 106 条是原侧正向对照。要补候选侧分母，先冻结候选文本范围与项目纳入声明，按文件分片无截断枚举生产根所有实际入口声明（含 Abi 之外、条件及生成接线），记录文件／签名／调用约定／入口名／条件，生产与诊断分账。逐条反配 A16、D05、C02/C04 及跨模块 owner，再从原清单正查未配；别名、条件分支、未知生成项、单纯声明和无对应分别保留。若只有生成输入而缺文本产物，登记输入、预期输出和未能枚举的范围，仍不以 `Unknown` 当零。

**正式递延（另行授权）：** 有效项目求值、预处理与生成、冻结的两架构原／候选 PE、符号修饰、运行时加载／托管导入、ABI 及调用观察；静态全集即使收齐也不替代这些产物与行为证据。

## 问题／待证：已有回链与剩余核验

| 范围 | 已核／差集 |
|---|---|
| A01–A12 | [模块账](module-static-verification.md#已结转与剩余核验范围)原有的 56 个编号待证已核双向回链，全部开放。 |
| A13–A15 | [组合缺口](module-verification-a13-d07.md#缺口与正式待证沿原组回链不销项)四个编号已双向核，全部开放。 |
| A16、D01–D07 | [逐包闭合集](module-issue-reconciliation-a16-d07.md#a16-issues)已全文回读：8 组／53 包，42 个开放追踪簇（A16 32、D 域 10）。同责复用去重，P47／P11 不代逐包计数；不并入编号账。 |
| C01–C11 | [逐包闭合集](module-issue-reconciliation-c01-c11.md)：11 组／35 包／24 个开放追踪簇，原 owner 不变。 |
| I01–I05 | [逐包闭合集](module-issue-reconciliation-i01-i05.md)：5 组／40 包／17 个开放追踪簇，不并入既有编号账。 |
| I06–I17 | [末段及整体对账](module-issue-reconciliation-i06-i17.md)：12 组、35 个静态处置键和 24 个正式未证键；历史快照与重复分支不复计。 |

[整体问题账](module-issue-reconciliation-i06-i17.md#module-issue-reconciliation)已覆盖 51 组，双向 **0／0 组**，待反查 **0 组**，只对已登记集合成立。84 个编号开放键（60＋24）与 83 个无编号开放簇（42＋24＋17）口径不同，不作全量问题分母。[静态枚举](module-candidate-named-exports.md)全文回读后已结转[限定命名差集](index.md#m10-candidate-named-local)。上文最小剩余工作中，树内命名检索和 DEF 逐名反配已完成；[Core 参考版本与 control 异名反查](module-candidate-residual-contracts.md)已全文回读并结转；[同名项签名余差](module-candidate-signature-delta.md)已补齐并全文回读；实际待办见[六项门复核](module-static-gate-residual.md)。有效候选全集和未登记问题分母仍 `Unknown`。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
