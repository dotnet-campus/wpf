# M01 F07 av.h 支持/包含分类库存

[独立支持报告](../../reviews/m01-av/M01-F07-support.md) · [真实分类框](../../checklists/m01-av/support-f07.md)

唯一物理owner M01-F003；实际全文读取src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/av.h1–45 EOF。queue-f与真实remaining均指向av.h；F08/F048 precomp.cpp、F049 precomp.hpp不归本组，未因注释提及而展开。

| 支持ID | 行 | 原文包含项 | 分类/处置 |
|---|---|---|---|
| F07-S01 | 28–31 | `<strmif.h>`、`<Vmr9.h>`、`<nserror.h>`、`<oleauto.h>` | 4条尖括号外部包含；实际SDK版本/搜索路径/物理owner Unknown |
| F07-S02 | 33–37 | `"evr.h"`、`"mfidl.h"`、`"mftransform.h"`、`"mferror.h"`、`"dxva2api.h"` | 5条引号包含；实际解析路径及SDK/仓库owner NeedsEvidence，不凭拼写确定版本或实体 |
| F07-S03 | 39 | `"internal.h"` | 仓库对应F033/F06；10纯虚+4自由声明沿既有库存引用，不复制定义 |
| F07-S04 | 40 | `"util.h"` | 仓库对应F070/F11；既有帮助类/声明及关联F12 inline沿原owner，不新增known |
| F07-S05 | 41 | `"milav.h"` | 仓库对应F043/A05；声明及关联A06/F044 milav.inl沿原owner，不复制定义 |
| F07-S06 | 42 | `"eventproxy.h"` | 仓库对应F020/D02；既有声明/宏inline沿原owner，WPP生成配置仍Unknown |
| F07-S07 | 16–19、24 | 导出聚合说明，导入功能指向precomp.hpp | 原文设计说明，不当实际包含/消费者或PCH闭包证明 |

直接include共13条（4尖括号+9引号），原顺序保留；其中4条可对应M01现有文件owner，实际编译解析仍待配置证明。本地函数/方法声明0、显式函数体0、inline/模板体0、类型定义0、数据定义0、宏定义0、条件分支0；无#pragma once或显式include guard。仅据文本记录，不评价缺陷，不修改源码。被包含文件的宏、实体与保护机制不在此计0；传递依赖、重复包含语义、SDK/ABI、宏状态、架构、实际预处理/PCH及链接配置Unknown。

候选仅queue-f的WpfGfxShape/Code/WpfGfxShape/Core/Av/目录粗入口；未读取候选正文、未建立逐include对应，CandidateOnly / NeedsEvidence，Confirmed0。配置消费者与双向映射未验收。

新增可执行known0、定义Reviewed0；没有新body可登记NotReviewed或领取行为小批。M01 Reviewed1026/known1026不变，完整方法/类型分母Unknown / MethodInventoryIncomplete。F07有限文本分类完成而非支持/父验收。x86/x64/托管NotRun；revision/hash/dirty Unknown。Stage3GlobalLocked至全部13模块第二阶段结束且另获授权，不修复、不推等价、不等价或缺实现。下一仅F08两物理文件支持/宏/声明/配置分类；若发现真实body，先精确登记NotReviewed，再限定1–5方法小批，不自动无限审查。
