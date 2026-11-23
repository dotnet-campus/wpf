# M05 依赖、风险与门禁

[索引](index.md) · [队列001](queue-001.md) · [002](queue-002.md) · [候选定位](mapping.md)。
这里只登记文件级证据需求，不作行为审查、问题定性或修复；所有组NotReviewed / GateClosed。

| 风险键 | 待核合同 | 第二阶段最小证据 |
|---|---|---|
| R1 | 尺寸/stride/偏移、定点/浮点、溢出及裁剪边界 | 原/候选完整签名、布局、运算范围及退化输入分支；先枚举再选小批 |
| R2 | 覆盖、AA、扫描事件、span连续性与填充规则 | M04输入合同、覆盖表示、扫描输出消费关系及条件变体 |
| R3 | 像素格式、预乘alpha、blend、取整、gamma、抖动及SIMD | 格式矩阵、标量/向量实现归属、对齐/尾部与颜色空间规则，不假定容差 |
| R4 | 位图锁/指针、引用/缓存/双缓冲、目标与失败清理 | 身份与所有权表、锁/解锁配对、错误传播及寿命边界 |
| R5 | 线程、初始化/终止、窗口/GDI与资源失效 | 调用线程约束、回调/呈现/重建顺序、并发及释放路径证据 |
| R6 | 项目/PCH/聚合头、.inc、来源与架构分支 | 实际include/宏展开定义、编译适用矩阵、来源和声明定义去重；不能推零方法 |

## 外模块边界（不是已证调用图）

| owner | 合同关联与读取边界 | 当前入口 |
|---|---|---|
| M03 | 刷子、bitmap/缓存/效果资源是原物理owner；M05只核软件消费切片 | [资源计划](../m03-resources/index.md) |
| M04 | 几何扫描/展平/形状输入，M05不重复枚举其方法 | [几何计划](../m04-geometry/index.md) |
| M06 | sw.h实际include fxjit/public/effectparams.h、pshader.h；软件像素效果/构建合同待交接 | 下一阶段一任务m06-effects，计划尚未创建 |
| M07 | glyph数据/缓存属于core/glyph；M05保留物理swglyphrun/painter | 待建m07-text，不提前建空文档 |
| M08 | 硬件scan/shader/glyph实现与候选Direct3D9前缀不改变原owner | 待建m08-device |
| M09 | target/meta调用和目标适配，只记录跨边界证据需求 | 待建m09-targets |
| M10 | ABI/接口布局、导出及初始化边界；候选Abi目录不重分原文件 | 待建m10-abi |
| M11 | shared数值/SIMD、平台及系统资源支持 | 待建m11-foundation |
| M12 | 生成源/协议/工具关联按物理路径归属，NE来源待核不擅判生成 | 待建m12-generation |
| M13 | 构建导入、直属支持与全根对账；不将未Include项静默删除 | 待建m13-support |

## 执行与分母

- 文件分母74已物理完整枚举；全部类型/方法/条件编译变体分母Unknown / MethodInventoryIncomplete / InventoryIncomplete。
- 文件级候选键均NeedsEvidence；finding=NoneRecorded非无缺陷；未建空方法页、空审查或空问题单。
- 头/cpp声明定义交叉引用；可执行内联归定义文件；自由函数、构析、运算符、模板、宏及.inc展开实际定义另核去重。
- 队列先S/I接口→P定义→A/B→T/G/O的有限小批；依赖循环先核声明，不一次扩大到全模块方法。
- 所有模块阶段一Ready且M13根对账后方可第二阶段；每小批先详细分母，1类或1–5方法，复杂方法单独；第三阶段另派修复。
- x86=NotRun、x64=NotRun；ARM64范围NA非Passed。项目有架构配置不代表运行验证。
- 本轮无终端、脚本、子委派、运行、构建、测试、发布、生产/测试源码修改或artifacts整理。
- 原/候选revision/hash及官方二进制绑定Unknown；不继承历史验收绿，不生成Equivalent/Passed结论。
