# M10 有限文件级队列001

[索引](index.md) · [清单001](../../inventory/m10-abi/files-001.md) / [002](../../inventory/m10-abi/files-002.md) · [候选键](mapping.md) · [风险键](dependencies.md)
每组含同前缀fileId全部行；owner=M10，每文件唯一组，候选键不是已确认方法对应。
域A=api，D=主DLL，C=control，I=include，按物理根互斥；风险键含其前置。
全部NeedsEvidence / NotReviewed / GateClosed；类型/方法Unknown / MethodInventoryIncomplete，x86/x64=NotRun。
每行只是有限定位/拆分方向；正式小批先补完整签名/实际定义/条件/调用者及宏模板内联去重。
之后一类或1–5方法，复杂方法单独，大类续拆，不是整文件无限授权。

| 唯一组 | 文件数 | 域 | 候选 | 风险/前置 | 有限拆分方向（待取证） |
|---|---|---|---|---|---|
| A01 | 2 | A | K0 | O/L | 身份→引用→失败/销毁 |
| A02 | 2 | A | K3 | R/O | 基础brush表示→属性族→寿命 |
| A03 | 2 | A | K3 | R/L | brush对象→实现/状态→失败回滚 |
| A04 | 2 | A | K2 | O/L | codec factory接口→创建→释放 |
| A05 | 2 | A | K1/K2 | O/X | factory接口→各创建族→失败out与寿命 |
| A06 | 2 | A | K4 | R/L | light data表示→转换→边界 |
| A07 | 2 | A | K4 | R/O | light对象→属性/状态→释放 |
| A08 | 2 | A | K4 | R/L | mesh表示→缓冲/索引→退化/溢出 |
| A09 | 2 | A | K1/K3 | R/O | render state→状态族→恢复/失效 |
| A10 | 2 | A | K3 | R/L | shader接口→参数/引用→失败 |
| A11 | 2 | A | K4/K5 | L/O | utils实际定义→按操作族续拆 |
| A12 | 2 | A | K9 | P | PCH宏/包含→消费者，不推零方法 |
| A13 | 1 | A | K9 | P | 配置→项目项→架构条件/导入，只读 |
| A14 | 1 | A | K9 | P/L | 聚合包含→可见性→消费者 |
| A15 | 1 | A | K1 | R/L | render context声明/内联→状态→寿命 |
| A16 | 1 | A | K0/K1/K2/K5 | X/O/L | 导出族逐项→签名→转发/失败与调用者 |
| D01 | 1 | D | K5 | X/O | attach→初始化→部分失败→detach，各族拆开 |
| D02 | 1 | D | K9 | P | sources导入→配置项→producer-consumer |
| D03 | 1 | D | K9 | P/G | 资源/版本→条件→DLL消费者 |
| D04 | 2 | D | K9 | P | PCH宏/包含→定义可见性 |
| D05 | 1 | D | K0/K1/K2/K4/K5/K6/K7 | X/L | .def分族→原定义owner→候选出口矩阵，不审其他owner方法 |
| D06 | 1 | D | K9 | P | solution配置→项目关联，不执行 |
| D07 | 1 | D | K9 | P/X | 项目配置→def/资源/库引用→架构条件 |
| C01 | 1 | C | K8 | C/X | control DLL初始化→失败→卸载 |
| C02 | 1 | C | K8 | C/L | 四导出逐个→参数/out→释放配对 |
| C03 | 1 | C | K8 | C/L | 托管导入→结构→映射/句柄寿命，各族拆开 |
| C04 | 1 | C | K8 | C/X | milctrl.def四符号→定义/消费者 |
| C05 | 1 | C | K9 | P/C | 控制资源/版本→条件/消费者 |
| C06 | 1 | C | K9 | P/C | control DLL项目→def/资源/导入 |
| C07 | 1 | C | K9 | P/C | DLL PCH→包含/宏条件 |
| C08 | 1 | C | K8 | C/L | util公共定义→布局/条件→消费者 |
| C09 | 2 | C | K8 | C/O | control对象→attach/共享区→释放/失效 |
| C10 | 2 | C | K9 | P/C | util PCH→包含/宏条件 |
| C11 | 1 | C | K9 | P/C | util项目→配置项→DLL链接合同 |
| I01 | 1 | I | K0/K1/K6/K7 | X/L | 托管前端按接口族→导入→句柄/失败 |
| I02 | 1 | I | K9 | G/P | gencode输入解析→输出模板→条件，仅只读拆分 |
| I03 | 1 | I | K9 | P/G | SchemaFile→输入输出→Copy/消费者，只读 |
| I04 | 1 | I | K0 | L/G | GUID定义→接口消费者→身份关系 |
| I05 | 1 | I | K9 | L/P | 注解宏/来源→适用条件→声明消费者 |
| I06 | 1 | I | K9 | P/L | std聚合/宏→配置→类型可见性 |
| I07 | 1 | I | K7 | G/L | AV schema→字段/enum→M12输出/AV消费者 |
| I08 | 2 | I | K9 | P/X | cs/h DLL名字→架构/配置→导入者 |
| I09 | 1 | I | K1/K3/K4/K6 | G/L | core schema按类型族→布局→M12输出 |
| I10 | 1 | I | K9 | G/L | compat定义→版本条件→消费者 |
| I11 | 1 | I | K3 | G/L | effect类型→值/布局→M06消费者 |
| I12 | 2 | I | K0/K5 | L/G | cs/h错误码→HRESULT传播→消费者 |
| I13 | 1 | I | K1/K2/K7 | X/L | DllImport按族→签名→句柄/out/错误 |
| I14 | 2 | I | K1/K3 | L/R | render cs/h接口→vtable/结构→调用者 |
| I15 | 1 | I | K1/K4 | L/G | render types→布局/enum→生成引用/消费者 |
| I16 | 2 | I | K0 | G/X | sdk版本常量→检查入口→兼容消费者 |
| I17 | 1 | I | K2 | L/G | WIC private声明→生成引用→COM寿命 |

## 顺序及对账

先P配置与I03生成合同→L布局/版本/错误/GUID→O对象基础→R状态/资源→X导出/启动及C控制。
依赖环先写合同，不扩大批次；M11/M12未完成不冒充已满足前置。
A01–A16=28文件/16组；D01–D07=8文件/7组；C01–C11=13文件/11组；I01–I17=21文件/17组。
合计28+8+13+21=70文件，16+7+11+17=51组；19双文件组+32单文件组=70。
M12排除16文件不入队列；未知候选及生成/第三方角色不作缺实现或已审判断。
方法批次数Unknown；不预建空方法页、审查页、问题单。
