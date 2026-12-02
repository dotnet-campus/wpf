# Q07 声明支持与局部对账

[组账](q07-blur-effect.md) · [签名](../../checklists/m03-resources/methods-q07.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。本页承接长组账，owner M03/E/Q07。

<a id="q07-s02"></a>
## S02 — F014 声明与参数合同

F014:1–52,57–81,90–145,147,152–288 为声明、字段、常量与分隔；53–56、82–89、148–151 为三个内联定义，146 为六个堆包装调用点。`resources.h:143` 包含此头；F014:15 配对 F013 计量。参数结构和 `__stdcall` 指针在 29–45，软件 wrapper B14/B15 填参，B22 按字段偏移生成消费；27–33 行 F013 常量与 F014:268/271 分属 SIMD/边界容量，不是方法。`data_generated.h:251–257` 为状态字段，F097/Q51 提供 `ProcessUpdate` 和两通知定义。候选 C5 托管软件循环不共享原生成 ABI；实际字段布局、有效包含与绑定保留待证。

<a id="q07-reconciliation"></a>
## 组末局部双向对账

[物理登记 F013/F014](../../inventory/m03-resources/files-001.md#L24) ↔ [队列](../../plans/m03-resources/queue-001.md#L17) ↔ [任务](../../checklists/m03-resources/checklist-001.md#q07-expansion) ↔ [签名、支持、待证](../../checklists/m03-resources/methods-q07.md)。F013 的 [S01 双索引及命中核验](q07-blur-effect.md#q07-s01) 与头文件配对，得 29 个定义键；F014 的 3 内联＋6 宏键为 9 个，合计 38 个，按 B01–B33 均有独立勾证。S01/S02 覆盖支持合同，并将 F097 三外部定义、共享宏本体、Q30/M06 和候选边排除于本组分母。无重复、尚未分派的本地签名或支持路径；覆盖核定依据是物理分片索引、声明配对与命中核验，不是声称逐行读完 F013。正式映射、边界/失败行为、运行结果、设备、配置与 ABI 仍待证；只勾展开与局部对账，转队列 Q08。