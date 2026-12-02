# M02 唯一文件队列 001

[计划](index.md) · [后页](queue-002.md) · [候选键](mapping.md) · [风险键](dependencies.md)。
Fnnn均表示M02-Fnnn；每个fileId只在本页或后页一组出现。文件名以inventory为准，不复制第二套路径。
本队列保留阶段一基线：各组 mapping=NeedsEvidence、review=NotReviewed、GateClosed，x86/x64=NotRun；阶段二方法进度与正式状态以链接的清单为准，本队列不是领取入口。
候选C1–C9均为实际定位入口；C0为尚无直接入口，从实际项目/已定位文件继续追踪，不能推定NotImplemented。
每组共同动作：先读头/实现完整分类和签名枚举并去重，再按表内顺序拆1类或1–5方法；复杂方法单独。
表中风险是待验证线索，不是已确认缺陷；前置仅合同依赖，不授权审查其他组/模块。

| 组 | 子域 | 唯一fileId | 候选入口 | 拆分顺序 | 风险/前置 |
|---|---|---|---|---|---|
| Q01 | C | F001,F002 | C6 | 所有权→遮罩状态→合成；[阶段二展开](../../checklists/m02-composition/methods-q01.md) | R4/R5；Q14 |
| Q02 | A | F003 | C1 | 导出声明→参数→连接/通道转发；[阶段二展开](../../checklists/m02-composition/methods-q02.md) | R1；Q09/Q03，M10边界 |
| Q03 | A | F004,F005 | C1,C2 | 创建销毁→写命令→提交/flush；[阶段二展开](../../checklists/m02-composition/checklist-001.md#q03) | R1/R2/R3；Q06/Q04（依赖，不作本组扩审） |
| Q04 | A | F006,F007 | C4 | 表生命周期→插入查询→释放；[阶段二展开](../../checklists/m02-composition/checklist-001.md#q04) | R3；Q21/Q22 |
| Q05 | C | F008,F009 | C6 | 栈生命周期→push/pop→失败恢复；[阶段二展开](../../checklists/m02-composition/checklist-001.md#q05) | R4；Q25（仅依赖） |
| Q06 | A | F010,F011 | C2,C3 | 批分配→封装→交接/销毁；[阶段二展开](../../checklists/m02-composition/checklist-001.md#q06)；[支持对账及待证](../../checklists/m02-composition/methods-q06.md#support-evidence-reconciliation-next) | R1/R2/R3；Q03/Q42（仅依赖，不扩审） |
| Q07 | F | F012 | C0（C2 近邻见展开） | 配置/宏分类→分支适用性；[阶段二展开](../../checklists/m02-composition/checklist-001.md#q07) | R6；Q45（仅依赖，不扩审） |
| Q08 | B | F013,F014 | C2,C5 | 状态生命周期→命令入口→合成/失败通知；[阶段二展开](../../checklists/m02-composition/checklist-001.md#q08)；[静态对账与待证](../../reviews/m02-composition/q08-static-reconciliation.md) | R2/R3/R5；Q15/Q36/Q37（仅依赖，不扩审） |
| Q09 | A | F015,F016 | C1 | 连接生命周期→通道关联→断开；[阶段二展开](../../checklists/m02-composition/methods-q09.md)；[局部对账](../../reviews/m02-composition/q09-static-reconciliation.md) | R2/R3；Q10/Q27 |
| Q10 | A | F017,F018 | C1,C2 | 上下文建立→共享关联→释放；[阶段二展开](../../checklists/m02-composition/methods-q10.md)；[局部对账](../../reviews/m02-composition/q10-static-reconciliation.md) | R2/R3；Q09 |
| Q11 | B | F019,F020 | C3,C2 | 跨线程交接→唤醒→停机排空；[阶段二展开](../../checklists/m02-composition/methods-q11.md)；[局部对账](../../reviews/m02-composition/q11-static-reconciliation.md) | R2；Q08/Q28/Q41 |
| Q12 | C | F021,F022 | C6 | 区域表示→合并→退化边界；[阶段二展开](../../checklists/m02-composition/methods-q12.md)；[局部对账](../../reviews/m02-composition/q12-static-reconciliation.md) | R4；Q34/Q51 |
| Q13 | D | F023,F024 | C5 | DPI状态→坐标换算→变更传播；[阶段二展开](../../checklists/m02-composition/methods-q13.md)；[局部对账](../../reviews/m02-composition/q13-static-reconciliation.md) | R4/R5；Q24，M09 |
| Q14 | C | F025,F026 | C6 | 上下文生命周期→状态栈→绘制→失败恢复；[阶段二展开](../../checklists/m02-composition/methods-q14.md) | R3/R4/R5；Q25/Q30/Q35 |
| Q15 | E | F027 | C2,C4 | 包布局→命令case切片→错误/资源派发 | R1/R3；Q08/Q16，M12 |
| Q16 | E | F028,F029 | C4 | 类型枚举→工厂构造→分配失败/清理；[阶段二展开](../../checklists/m02-composition/methods-q16.md) | R1/R3；Q37，M03/M12 |
| Q17 | D | F030 | C7 | 自由函数枚举→参数/布局→几何桥；[阶段二展开](../../checklists/m02-composition/methods-q17.md) | R1/R4；M04/M10，不转owner |
| Q18 | F | F031,F032 | C0 | 全局定义→初始化→终止/失败；[阶段二展开](../../checklists/m02-composition/methods-q18.md) | R2/R3/R6；Q45 |
| Q19 | E | F033,F034 | C8 | 缓存生命周期→更新→失效；[阶段二展开](../../checklists/m02-composition/methods-q19.md) | R3/R5；M07/M08 |
| Q20 | C | F035,F036 | C6 | walker状态→遍历→异常/栈恢复；[阶段二展开](../../checklists/m02-composition/methods-q20.md) | R3/R4；M03图结构 |
| Q21 | A | F037,F038 | C4 | 布局/句柄→分配查询→失效回收；[阶段二展开](../../checklists/m02-composition/methods-q21.md) | R1/R3；Q46 |
| Q22 | A | F039,F040 | C4 | 主表生命周期→复制/引用→释放；[阶段二展开](../../checklists/m02-composition/methods-q22.md) | R3；Q21/Q04 |
| Q23 | A | F041,F042 | C4 | 从表生命周期→资源解析→销毁通知；[阶段二展开](../../checklists/m02-composition/methods-q23.md) | R1/R3；Q21/Q37 |
| Q24 | D | F043,F044 | C5 | HWND/DPI→目标配置→present→丢设备；[阶段二展开](../../checklists/m02-composition/methods-q24.md) | R4/R5；Q13/Q35，M09 |
| Q25 | C | F045 | C6 | 接口声明归并→本地内联→调用合同；[阶段二展开](../../checklists/m02-composition/methods-q25.md) | R1/R4；Q14，不预判零方法 |

## 本页对账与未决

Q01–Q25共25组：20对文件+5个单文件=45文件。
单文件组Q02/Q07/Q15/Q17/Q25；其余20组各2文件。F001–F045连续且无重复。
阶段一基线不含完整方法签名、原/候选调用链和条件分支证据；阶段二展开进度见相应组清单。Q06 方法账 16/16 静态 Reviewed，支持与映射验收仍待证。
Q08/Q14可能大类须继续按状态切片，不能据文件对规模推断可一次审完。
Q15为inl片段：后续确认实际包含位置，case归所属原方法的分支证据，不能为每个case伪造方法或与包含者重复计数。
Q16头部含可执行析构，需按物理定义位置追踪，不能把生成头认定全为纯声明。
