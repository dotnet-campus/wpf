# M13 support 第一阶段支持文件计划

状态：Stage1PlanReady / FileInventoryReconciled；[全根对账](../../inventory/root-reconciliation.md)已以Parts 01–04及独立外层范围闭包完成，1356文件/976组。MethodInventoryIncomplete，类型/方法分母Unknown；NeedsEvidence / NotReviewed，未开始审查；x86=NotRun、x64=NotRun，OverallOpen。

## 本次限定范围与完整物理分母

原根`src/Microsoft.DotNet.Wpf/src/WpfGfx`，revision/hash Unknown。仅DbgXHelper/**、exts/**递归，以及WpfGfx根、WpfGfx/core、WpfGfx/common各自直属文件；不展开这些直属目录的子目录。

| 物理范围 | 文件 | 内部子目录/枚举方式 | 唯一组 |
|---|---:|---|---|
| DbgXHelper/** | 17 | 0；递归完整 | G001–G017 |
| exts/** | 24 | 0；递归完整 | G018–G041 |
| WpfGfx根直属 | 3 | 仅直属文件；8个子目录不展开 | G042–G044 |
| WpfGfx/core直属 | 1 | 仅直属文件；15个子目录不展开 | G045 |
| WpfGfx/common直属 | 0 | 仅直属文件；5个子目录不展开 | 无，不伪建组 |
| 合计 | 45 | 五次枚举均无截断 | 45唯一单文件组 |

[清单001](../../inventory/m13-support/files-001.md)：F001–F045，每文件唯一M13 owner及同号G。Debug36、Build8、Generated1=45；0物理排除，生成标记仅排除手写比较、保留协议合同。Debug角色不确认手写/第三方来源。所有组方法页未建，方法枚举Incomplete，分母Unknown。
common直属严格指WpfGfx/common，不是core/common；core/common/**及其exts全部归M11。后续Part 04及root已完成独立外层范围闭包，未分派隔离集合为空；未来新增路径仍须NeedsAssignment隔离后补规则/清单再核，不默认为已覆盖。

## 已落地计划与有限后续入口

- [队列](queue-001.md)：Q01构建8组、Q02辅助16组、Q03扩展21组，45组恰好一次；未来正式小批先建方法分母，一类或1–5方法，复杂方法独立。
- [映射](mapping.md)：C1–C4覆盖45组；真实候选项目物理入口及GeneratedProtocol协议常量/枚举入口已定位；对等调试器工具仍Unmapped / NeedsEvidence，不判NotImplemented。
- [依赖](dependencies.md)：配置/导入、目标内存与接口寿命、符号/协议/布局、生成链、未列Compile源及M11/M12/M10跨owner边界；仅风险线索。

## M12回读收尾及证据边界

本次已逐一完整回读M12七页（三清单、index、queue、mapping、dependencies），核40+50+32=122文件/122唯一组、分类与八队列互斥覆盖；M10排除11+5接入，processed说明不误算生成输出。M12Ready的依据改为本次实际回读，而非失败调用或未经回读的自述。
M13仅必要静态结构/项目/标记/配置片段及候选入口；未深读实现、未枚举全方法、未审语义。读取边界见mapping。未执行任何构建/测试/运行；无源码修改、artifacts整理或子委派。

## 交付回读与唯一下一任务

本模块五份文档写后逐份回读，核45条物理行与45组、8+16+21队列、分类与链接，再更新总README/module-index。该回读仅为文档交付核对。
全根对账后续已完成，见[Part 04](../../inventory/reconciliation/part-04-m12-m13.md)及root；不是本模块45文件求和推定全根。下一唯一阶段二首批计划为**M01 CompositionNotifier 1–3方法**，正式审查前补该批详细签名/定义/分支与候选证据；复杂方法单独批。本轮只更新计划，不开始审查、不开空review；全局方法Unknown / NotReviewed，revision/dirty/hash Unknown，不称冻结快照。
