# A03-P40 着色器 placement delete 与既有键对账

<a id="a03-p40-evidence"></a>

Owner `M10-S2-A03` · [范围](a03-p39-shader-alloc.md#a03-p40-scope) · [原签名账](checklist-001.md#a03-p40-signatures) · [权威账](index.md#a03-p40-local) · [动态](../../reviews/m01-av/index.md#m10-a03-p40-next)。本包只有 `core/api/api_brush.h:521`（A03b）一个已定位签名：`void __cdecl CMILBrushShaderEffect::operator delete(void *pv, void *)`。回读 `A03b:517–525` 的私有宏调用与 `shared/util/UtilLib/MemUtils.h:221–227`。`:227` 体无局部条件，忽略第二参数，将首地址传给 `WPFFree(ProcessHeap, pv)`；不是空操作，不析构、不处理弱引用、不返回状态。有效堆下空值边回链 [P04](a03-p04-ordinary-allocation.md#a03-p04-evidence)。实际是否选择此回滚重载取决于 new 表达式和有效编译语义；只有首地址满足堆合同才可推及有效释放，不能把任意借用地址当作此堆分配块。[P39](a03-p39-shader-alloc.md#a03-p39-evidence) 的五个重载不重计。

候选限 [P05](a03-p05-placement.md#a03-p05-evidence) 的 K3 owner 销毁与借用视图边界，不能绑定着色器类的 placement 存储来源或失败释放。后续沿实际 new 表达式、存储提供者和释放调用核对有效配置及双架构 ABI；保留 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，不判缺实现或等价。此键为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）；+0 定位／+1 有限静态 Reviewed。

<a id="a03-finite-key-reconciliation"></a>

## 既有定位 ↔ 有限已审：双向差集

以[首片与十窗定位对账](a03-remainder-tenth-window.md#a03-located-reconciliation)为定位集合，逐窗对照[原签名账](checklist-001.md#a03-task) P01–P39 的独立签名勾及本包唯一签名。键为原物理路径、完整限定签名、局部条件；下表用定义起始行简记显式键。类内宏按调用点和各签名查，不按行合并；宏拼写与展开签名按既有宏链配对，不据此认证有效 SDK 或 ABI。

| 定位来源 | CPP 起始行 → 包 | 头内显式起始行 → 包 | 宏调用点 → 包 | 键数 |
|---|---|---|---|---:|
| Solid | 35/40/44→01；95/103/111→02；131→03 | 40→01；67/72→02 | 59→04/05（4+2）；63→03（3） | 19 |
| 第一窗 | 155/171/176→06 | 102→19；126/139→18；156→25 | 118→34/35（4+2）；122→20（3） | 16 |
| 第二窗 | 234→07；260/274→08；313→09 | 181/193/198/202→24 | 173→36/37（4+2）；177→26（3） | 17 |
| 第三窗 | 361/400→09；421→10 | 231→33（仅 DBG）；254/288/295→27 | 275→37/38（2+4）；279→28（3） | 16 |
| 第四窗 | 458→33（仅 DBG）；489/527→07 | 345/352/358→10 | — | 6 |
| 第五窗 | 557→10；604→11 | 372/378→11；385→07；391/396/401→12 | — | 8 |
| 第六窗 | 617/659→13；669→14；694/706/717→15 | 463→13 | — | 7 |
| 第七窗 | 761→16；786→17；819/832→21 | 542/547→29 | 521→39/40（5+1）；525→33（3） | 15 |
| 第八窗 | 843→21；887/905→22；930→23 | — | — | 4 |
| 第九窗 | 958/972/982→30；1011/1029→31 | — | — | 5 |
| 第十窗 | 1043/1069→32 | — | — | 2 |
| 合计 | 43 | 27 | 45（30 分配＋15 COM） | **115** |

P39 结转后的唯一定位未审键是 `A03b:521` 的双参 placement delete；纳入本包后，定位和有限已审各 **115** 个互异键，**重复 0、定位未审 0、已审无定位 0**。两条独立 `DBG` 定义包含在显式体内；条件参数／体内分支、声明、跨窗回接、共享宏模板及被调体不另计。该结果只覆盖既有 A03 本地键，不是支持、映射、有效配置、执行或正式验收闭包。

A03 **115／114 → 115／115**；M10 **150／149 → 150／150**（A01 **12／12**，A02 **23／23**）。物理分母仍 **51 组／70 文件**，完整方法分母 `Unknown / MethodInventoryIncomplete`。A03 保留 `PendingExpansion` 和原待证 owner；无新增静态验收处置决定，正式父门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a04-first-location-scope"></a>

## 唯一后继（仅登记，未启动）

依[队列 A04](../../plans/m10-abi/queue-001.md#L15)与[原文件清单](../../inventory/m10-abi/files-001.md#L19)，[M10-S2-A04 codec factory 首窗](../../reviews/m01-av/index.md#m10-a04-first-location-next)仅登记 `core/api/api_codecfactory.h`（A04b）`:1–80` 与 `core/api/api_codecfactory.cpp`（A04a）`:1–80`（若不足至物理末行）的静态定位。区分闭合定义、配对声明、共享宏和切断体；K2 仅为候选键。本轮不读 A04 源、不定位、不审、不结转；A03 待证留原组，不挪归属。
