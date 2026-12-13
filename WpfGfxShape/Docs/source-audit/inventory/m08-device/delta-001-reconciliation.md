# M08 当前增量 001：源级对账、差集与阶段二续接

<a id="delta-closeout"></a>

[当前物理库存](files-delta-001.md#m08-delta-inventory) · [原物理差集](../reconciliation/m08-h-physical-baseline-delta.md) · [原组静态账](../../checklists/m08-device/index.md#m08-static-group-difference) · [原规范键账](../../checklists/m08-device/index.md#m08-method-keys-local)。以已逐文件读到 EOF 的 HD 证据表按文件名、fileId、组及物理名行反查。当前直属目录仍见这 21 条路径；原账 197 文件／126 组／1,849 键未发放、迁移或重算。沿用已核的三个原始实物范围，不以一次目录读取充当全根重扫。

| 证据 | fileId 后缀 | 各文件显式体 | 规范键 | 已确立候选映射 |
|---|---|---:|---:|---:|
| [HD01](methods-hd01.md) | 001/002 | 6+15 | 21 | 0 |
| [HD02](methods-hd02.md) | 003/004 | 14+3 | 17 | 0 |
| [HD03](methods-hd03.md) | 005/006 | 4+3 | 7 | 0 |
| [HD04](methods-hd04.md) | 007/008 | 8+0 | 8 | 0 |
| [HD05](methods-hd05.md) | 009/010 | 36+43 | 76 | 0 |
| [HD06](methods-hd06.md) | 011/012 | 38+7 | 45 | 0 |
| [HD07](methods-hd07.md) | 013/014 | 7+0 | 7 | 0 |
| [HD08](methods-hd08.md) | 015/016 | 8+7 | 15 | 0 |
| [HD09](methods-hd09.md) | 017/018 | 2+9 | 11 | 0 |
| [HD10](methods-hd10.md) | 019/020 | 17+7 | 24 | 0 |
| [HD11](methods-delta-001.md#hd11-methods) | 021 | 4 | 4 | 0 |
| 合计 | 21 个唯一文件 | **238** | **235** | **0** |

## 归零与未归零分别登记

- **物理差集。** 当前实物相对原账仍是 +21 路径；相对原账与增量并集的双向缺列为空（依上链范围），原账与本增量无交集。历史 revision/dirty/hash 及差集出现时间不明。本轮 HD08–HD10 新结转 6 文件、50 规范键。
- **显式源体差集。** 11/11 组、21/21 文件，物理体 238/238、静态规范键 235/235；双向差集为空。HD05 三对 DBG/非 DBG 体保留物理定位、以同签名各归一键；HD08 条件参数是同体的不同配置投影。原 126 组亦无本地静态组余差，两个账不合并成正式分母。
- **支持与其他静态边。** 已点名的具名宏函数展开位置另列 52（HD01/02/04/07/08/10 分别 12/8/6/6/6/14）；HD06 另有两体的共享宏模板，不把模板和实例重计。外部消费边、隐式实例、纯虚和刻意禁止的私有声明不计显式键。待绑定示例：HD05 的 DBG `AssertPixelShader` 声明及 `sc_abmDestCopy` 数据声明、HD06 的 `TryReleaseNonResidentVideoMemoryResourcesInList` 声明；限定范围文本未见配对，不认定生产缺符号。有效条件/SDK、实际生成和链接资源、运行绑定、正式验收均未闭合。
- **候选余差。** 235 原键均没有确立的逐键映射；逐组已记录相邻行为、输入和反例，不能算已映射。反向 CandidateOnly 完整集合未知；不报零，不将 Unmapped 判为 NotImplemented。HD04 已见托管委托接线、HD05 已见资源选择邻接路径，均不证明有效构建或运行等价。候选静态余差不是缺产物的同义词。

## 阶段二续接判据

M08 原账和增量的源级整组余差均已清空；[H80/H81](../../checklists/m08-device/support-h80-h81-text-shader-resource.md) 的文本 ID 已对齐，实际资源/有效包含、链接清单或生产绑定证据仍缺，保持原 owner，不执行或生成以补证。M08 候选闭包单独保留，不能宣称只剩缺产物或正式完成。为不在当前队列重复登记缺件，按[模块导航](../../module-index.md)只读对照 M09 [原队列](../../plans/m09-targets/queue-001.md)、[模块对账](../../checklists/m09-targets/module-reconciliation.md)及[原签名框](../../checklists/m09-targets/checklist-001.md#m03-dummy-contract-reviewed)：M09／I／M03 `M03a:387` `UINT CDummyRenderTarget::GetRealizationCacheIndex()` 是明确定位但未审的一项独立职责（44/43 的唯一已知差额），不依赖 M08 产物。只登记为[唯一动态](../../reviews/m01-av/index.md#stage2-evidence-blocker)续接；后续仅审该诊断和无效 token 的源码分支，不提前勾键或推有效宏与候选绑定。

正式完整分母 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`；本页不关正式门。
