# M02 唯一文件队列 002

[计划](index.md) · [前页](queue-001.md) · [候选键](mapping.md) · [风险键](dependencies.md)。
Fnnn=M02-Fnnn，完整文件名见inventory；所有组NeedsEvidence / NotReviewed / GateClosed，x86/x64=NotRun。
共同前置：第二阶段先完整签名枚举、分类及声明/定义去重，再拆1类或1–5方法；复杂方法单独。当前不是方法审查授权。
C0无直接候选，需从实际工程入口补证；表内全部风险仅待验证线索。

| 组 | 子域 | 唯一fileId | 候选入口 | 拆分顺序 | 风险/前置 |
|---|---|---|---|---|---|
| Q26 | B | F046,F047 | C2 | 分区生命周期→批处理→失败状态；[阶段二展开](../../checklists/m02-composition/methods-q26.md) | R2/R3；Q08/Q42 |
| Q27 | B | F048,F049 | C3 | 初始化→注册引用→终止；[阶段二展开](../../checklists/m02-composition/methods-q27.md) | R2/R3；Q26/Q28 |
| Q28 | B | F050,F051 | C3 | 线程启动→等待/唤醒→排空退出；[阶段二展开](../../checklists/m02-composition/methods-q28.md) | R2；Q27/Q41 |
| Q29 | F | F052,F053 | C0 | 包含图→宏/本地定义→配置分支；[阶段二展开](../../checklists/m02-composition/methods-q29.md) | R1/R6；Q45；跨模块只引用 |
| Q30 | C | F054,F055 | C6 | 上下文→预遍历→边界/清理；[阶段二展开](../../checklists/m02-composition/methods-q30.md) | R3/R4；Q20/Q34 |
| Q31 | C | F056,F057 | C9 | 3D状态→预遍历→边界/失败；[阶段二展开](../../checklists/m02-composition/methods-q31.md) | R4/R5；Q33，M03/M08 |
| Q32 | D | F058,F059 | C5 | 打印生命周期→目标配置→输出/释放；[阶段二展开](../../checklists/m02-composition/methods-q32.md) | R3/R5；Q35，M09 |
| Q33 | C | F060,F061 | C9 | 状态生命周期→3D绘制→设备失败；[阶段二展开](../../checklists/m02-composition/methods-q33.md) | R3/R4/R5；Q31/Q35 |
| Q34 | C | F062,F063 | C6,C7 | bounds状态→指令切片→特殊数值；[阶段二展开](../../checklists/m02-composition/methods-q34.md) | R4；Q14/Q30，M04 |
| Q35 | D | F064,F065 | C5 | 目标生命周期→失效→渲染/错误；[阶段二展开](../../checklists/m02-composition/methods-q35.md) | R3/R5；M09 |
| Q36 | D | F066,F067 | C5 | 注册移除→遍历渲染→失败聚合；[阶段二展开](../../checklists/m02-composition/methods-q36.md) | R2/R3/R5；Q35/Q08 |
| Q37 | E | F068,F069 | C4 | 资源生命周期→依赖通知→回收；[阶段二展开](../../checklists/m02-composition/methods-q37.md) | R3；M03，Q16/Q23 |
| Q38 | A | F070,F071 | C1,C4 | API签名→句柄/资源操作→错误；[阶段二展开](../../checklists/m02-composition/methods-q38.md) | R1/R3；Q21/Q37 |
| Q39 | B | F072,F073 | C2 | 同线程入口→批执行→合成状态；[阶段二展开](../../checklists/m02-composition/methods-q39.md) | R2/R3；Q08/Q26 |
| Q40 | F | F074 | C0 | ETW数据分类→事件布局→消费依赖；[阶段二展开](../../checklists/m02-composition/methods-q40.md) | R6；Q41；非方法支持项 |
| Q41 | B | F075,F076 | C3 | 时间源→调度状态→唤醒/停止；[阶段二展开](../../checklists/m02-composition/methods-q41.md) | R2/R5；Q28/Q40 |
| Q42 | A | F077,F078 | C2,C4 | 服务端生命周期→批接收→flush/销毁；[阶段二展开](../../checklists/m02-composition/methods-q42.md) | R1/R2/R3；Q06/Q43 |
| Q43 | A | F079,F080 | C4 | 表关联→查找→断链清理；[阶段二展开](../../checklists/m02-composition/methods-q43.md) | R3；Q23/Q42 |
| Q44 | F | F081 | C0 | 聚合声明→宏/内联→外部定义去重；[阶段二展开](../../checklists/m02-composition/methods-q44.md) | R1/R6；Q46 |
| Q45 | F | F082 | C0 | 编译项→架构配置→预编译依赖；[阶段二展开](../../checklists/m02-composition/methods-q45.md) | R6；配置支持，不运行 |
| Q46 | F | F083 | C4 | 类型/布局→架构分支→执行定义分类；[阶段二展开](../../checklists/m02-composition/methods-q46.md) | R1/R6；M10/M12 |
| Q47 | E | F084,F085 | C6 | 缓存生命周期→内容变更→失效/回收；[阶段二展开](../../checklists/m02-composition/methods-q47.md) | R3/R4/R5；Q48，M03 |
| Q48 | E | F086,F087 | C6 | 注册→刷新→设备失效清理；[阶段二展开](../../checklists/m02-composition/methods-q48.md) | R3/R5；Q47/Q49 |
| Q49 | E | F088,F089 | C6 | 集合管理→更新→资源释放；[阶段二展开](../../checklists/m02-composition/methods-q49.md) | R3/R5；Q47/Q48 |
| Q50 | D | F090 | C5 | API签名→目标关联→错误/销毁；[阶段二展开](../../checklists/m02-composition/methods-q50.md) | R1/R3/R5；Q35，M10 |
| Q51 | C | F091 | C7 | 模板/内联枚举→排序→矩形边界；[阶段二展开](../../checklists/m02-composition/methods-q51.md) | R4；Q12/Q34 |

## 对账与共同缺证

本页Q26–Q51共26组，20对文件+6单文件=46；单文件Q40/Q44/Q45/Q46/Q50/Q51。
F046–F091连续、无重复，与前页45合计91文件/51组。Build/Data均有唯一组，不是清单外附件。
支持项头文件、预编译源也保留签名核验义务；没有读完整文件不得把方法数写0。
所有组缺详细方法/分支和跨架构证据，影响方法分母与映射完整性；下一动作是门打开后逐小批建签名清单。
候选共享实现与多对一映射只引用同一候选键，不复制原方法分母；M03等依赖不在本任务语义审查范围。
第二阶段GateClosed直到所有模块阶段一Ready且M13根对账；下一任务只为M03阶段一，不在本页挑方法先审。
