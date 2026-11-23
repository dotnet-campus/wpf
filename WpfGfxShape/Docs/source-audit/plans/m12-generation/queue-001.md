# M12 有限队列与唯一文件分派

[索引](index.md) · [映射](mapping.md) · [依赖](dependencies.md)；fileId与组G编号见清单。以下区间是文件子域待办，不是整批方法审查授权。每个F恰好一个G，同一文件仅出现在一行区间；无跨页重复。全部NeedsEvidence / NotReviewed / GateClosed，x86/x64=NotRun。

| 顺序/子域 | 唯一组（同号fileId） | 文件数 | 拆分/入口与风险 | 前置 |
|---|---|---:|---|---|
| Q01 配置/响应清单 | G065–G067、G090–G091、G100–G101 | 7 | 先只读各项目/响应输入，核显式源、工作目录、工具路径、目标配置；CSP net48/x86不外推产物ABI | ownership；dependencies B |
| Q02 输入/说明 | G071、G080–G087、G089、G098、G118 | 12 | 先说明后Elements/Resource/Version XML-XSD逐对；枚举默认值、ID排序、版本策略；文档示例不算实现 | Q01；B/I |
| Q03 工具/脚本 | G072–G079、G088、G092–G097、G099、G102–G106 | 21 | 先MainClass→Project→parser/runtime→临时目录；测试源与asmmeta单列；脚本逐文件只读命令链，不执行 | Q01；T |
| Q04 入口/命令行 | G063–G064、G068–G070 | 5 | ResourceGenerator.Main:74、SimpleGenerator.Main:76；命令行解析与反射调度分别小批，避免把全部Go当已实例化 | Q01–Q03；I/T |
| Q05 模型 | G041–G054 | 14 | ResourceModel与Elements入口分开，Generated/Elements先核xsd来源；字段/数组/类型/序列化默认分支 | Q02/Q04；I/L |
| Q06 输出运行库 | G032–G040、G055–G062 | 17 | FileCodeSink、CodeSink及style/helper分开；路径、编码、覆盖、异常/释放、布局padding各自拆类 | Q04/Q05；T/L |
| Q07 生成器 | G001–G031 | 31 | 先CommandStructure/CommandType/ResourceType/MiscDef，再RenderData/WIC/类型，再资源/动画/Element模板；ProtocolFingerprint适用性待证；一类后继续拆1–5方法 | Q05/Q06；L/V |
| Q08 ABI/协议输出 | G107–G117、G119–G122 | 15 | 命令/命令ID/资源ID/misc/renderdata/render-types/WIC/AV/core子域逐对核schema→生成器→输出→消费者；不是15个实现方法 | Q07；M10/M01/M02/M03/M08 |

区间合计7+12+21+5+14+17+31+15=122；覆盖G001–G122一次，122单文件组。Generated/Elements(G054)在模型域，不与Q08重计；processed说明G118在Q02，不算第16个ABI输出。八个逻辑子域不等于四个物理范围。

第二阶段前必须完成所有模块阶段一及M13全根对账。本表仅为排程：正式每批先建立完整methodId（类型/签名/位置/条件变体），声明/定义交叉引用；自由函数、构析、运算符、模板与可执行内联不遗漏。无详细方法清单前分母Unknown；一任务一类或1–5方法，复杂方法单独、大类续拆。支持配置/数据按实际可执行内容判断，禁止机械置零。

下一唯一串行阶段一为M13全根枚举与归属对账；本模块不存在并行或自动运行续接。
