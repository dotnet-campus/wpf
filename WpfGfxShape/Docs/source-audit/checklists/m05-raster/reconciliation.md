# M05 模块级有限文档对账

[模块门](index.md) · [权威类进度](class-progress.md) · [唯一调度入口](../../reviews/m01-av/index.md#stage2-evidence-blocker)。本账不新增审查定义，不重审已交付原体，不替代正式双向验收。四格 NotRun，Stage3GlobalLocked。

<a id="m05-partition-reconciliation"></a>
## R01 · 分区、回链及计数

物理归组沿用[既有模块清单对账](index.md)及原 [inventory 001](../../inventory/m05-raster/files-001.md)/[002](../../inventory/m05-raster/files-002.md) ↔ [queue 001](../../plans/m05-raster/queue-001.md)/[002](../../plans/m05-raster/queue-002.md) ↔ [任务 001](checklist-001.md)/[002](checklist-002.md)：Q01–Q23 为 23 组/43 文件，Q24–Q44 为 21 组/31 文件，F001–F074 共 44 组/74 文件（30 对＋14 单）。这是已登记路径基线，未重新枚举文件系统或独立证明逐签名覆盖。经本账可从任务回到组末证据及待证；Q09 组末本已存在，本轮只补任务侧回链，不重复领取。

| 分区 | 独立签名 | 方法类 | 支持片 | 布局／标记 |
|---|---:|---:|---:|---:|
| Q01–Q26（沿用 Q26 已回读基线，不另行推导逐组分母） | 806 | 61 | 48 | 17／2 |
| Q27–Q35（依序 9＋8＋16＋22＋6＋10＋3＋20＋9） | 103 | 5 | 13 | 4／0 |
| Q36–Q44（依序 8＋6＋14＋0＋44＋15＋0＋0＋0） | 87 | 4 | 13 | 0／0 |
| 合计，与类账一致 | **996** | **70** | **74** | **21／2** |

后两区交叉核对：Q28、Q29、Q30 分别贡献 2、2、1 方法类；Q40、Q41 分别贡献 3、1。Q27–Q30 各两支持、Q31–Q35 各一；Q36–Q44 支持依序 2、1、1、1、2、2、2、1、1。支持片总数恰好等于文件数不代表一一对应（如 [Q21](methods-q21.md#q21-closeout) 两文件一支持片）；支持片、纯布局和标记类均不进入方法类计数。Q36 [F063 两个模板体](methods-q36.md#q36-closeout) 由 F062 两个包含点各生成两个签名，四个实例各计一次；Q29/Q30 同签名互斥体不重复计；Q40/Q41 仅计本地宏展开，不迁共享宏体或继承成员。Q39、Q42–Q44 有零本地定义的文本证据；F005 项目未列仍归 Q03，不因项目差集排除。

**有限边界：** 队尾局部账已交付；正式完整方法/类分母仍 **Unknown / MethodInventoryIncomplete**，Q01–Q44 正式项保持 PendingExpansion。未独立复算 Q01–Q26 全部组末签名数，未核每条定义键/真实构建归属，也未逐条复核 review/issues 反边；不声称全量零差或 Verified/Equivalent。未新增定义、支持或类计数（Q44 的一支持片已在前一批登记）。

<a id="m05-acceptance-blockers"></a>
## R02 · 阻碍分簇（原 owner 不迁移）

| 分簇及证据入口 | 未闭合边／下一取证 |
|---|---|
| **资料、项目及配置** · [原映射 C0](../../plans/m05-raster/mapping.md)、[Q23](support-q23.md#q23-closeout)、[Q42](support-q42.md#q42-closeout)、[Q44](support-q44.md#q44-closeout) | 项目文本/PCH 包含不证明实际导入求值、F005 与生产编译关系、有效 DBG/分析宏、库链接和入口 ABI。先把两原项目源项与物理归组、消费项目、条件及支援片逐项双向配对，另留运行格待证。 |
| **几何、采样、缓存及跨模块消费** · C1–C4/C7，[Q01](methods-q01.md#q01-complement)、[Q03](methods-q03-002.md#q03-closeout)、[Q09](methods-q09.md#q09-closeout)、[Q18](methods-q18.md#q18-closeout) | 候选切片有覆盖/像素或缓存入口，不证同一轮廓、边界、失效、借用寿命或 M04/M07 交接；沿实际调用者对照正常 clip、重复键、滤波与文字消费者。不以名称缺失判缺实现。 |
| **呈现、位图身份和资源寿命** · C5/C8–C10，[Q06](methods-q06.md#q06-closeout)、[Q17](methods-q17.md#q17-closeout)、[Q25](methods-q25.md#q25-closeout)、[Q40](methods-q40.md#q40-closeout)、[Q41](methods-q41.md#q41-closeout) | 待核实际锁/步幅、WIC/WGX 双向、交换与恢复、owned/borrowed 释放。Q41 的 DBG 计数和最后一次恢复留原组；不从托管 VirtualProtect 调用推守卫页或失败恢复等价。 |
| **扫描派发、透明写回和数值输出** · C6/C11/C12，[Q30](methods-q30.md#q30-closeout)、[Q33](methods-q33.md#q33-closeout)、[Q36](methods-q36.md#q36-closeout)、[Q37](methods-q37.md#q37-closeout)、[Q38](methods-q38.md#q38-closeout) | 先定位实际格式/CPU 派发与 M06 效果交接，再比端点重绑、逐段节点顺序、分组/尾部跳写、抖动相位、Gamma/alpha 及 CMYK 写推进。WIC 委托、能力字段或同名 SIMD 不能证明分支一致；保留各原组待证。 |

分簇只汇总入口与补证方向，不重编号或关闭既有 NE。M05 正式组、子域、模块与全局门均未勾。上述局部待证保留归属，不冒充 M06 的已证依赖；后继以动态索引为准。
