# M06 有限队列002：编译器、像素翻译与平台

[索引](index.md) · [001](queue-001.md) · [候选键](mapping.md) · [依赖](dependencies.md)
统一门GateClosed；方法Unknown / MethodInventoryIncomplete；NeedsEvidence / NotReviewed；x86/x64=NotRun。
每组先完整签名/条件分支清单及声明定义去重，随后一类或1–5方法，复杂方法单独、大类拆续批。
拆分方向仅未来规划；未核读实现、调用链或作缺陷判断。

| 唯一组 | fileId | 域 | 候选键 | 有限拆分方向 | 风险/前置 |
|---|---|---|---|---|---|
| C-build | F093/F101 | C | C0 | 项目→makefile | 编译项/平台条件；先J-build |
| C-pch | F108/F109 | C | C0 | 包含→宏/定义 | 聚合去重；先配置 |
| C-BitArray | F089 | C | C4 | 表示→位操作→边界 | 索引/容量/内联；先类型 |
| C-Register | F112 | C | C4 | 表示→架构枚举→使用方 | 寄存器宽度/保留集；先simd/types |
| C-Operator | F104/F105 | C | C4 | 表示→构析→读写 | IR所有权/变量引用；先operations/variable |
| C-OperatorFlags | F106 | C | C4 | 属性→消费者 | 操作副作用合同；先Operator |
| C-OperatorOpcodes | F107 | C | C4 | 编码表→消费者 | 操作码/架构；先Operator |
| C-Program | F110/F111 | C | C4 | 上下文→阶段入口→释放 | 分配失败/阶段不变量；先access/Operator/平台 |
| C-DependencyGraph | F094 | C | C4 | 图表示→建边→消费 | 边界/循环/寿命；先Program/BitArray |
| C-Bubbler | F090/F091 | C | C4 | 状态→重排→失败 | 依赖保持；先图/Operator |
| C-FlowControl | F096 | C | C4 | 块表示→分支→汇合 | 控制流完整性；先Branch/Program |
| C-Locator | F099/F100 | C | C4 | 位置表示→查找→更新 | 位置失效；先Register/Operator |
| C-Mapper | F102/F103 | C | C4 | 映射状态→分配→释放 | 寄存器/溢出；先Locator/Register |
| C-FlushMemory | F097/F098 | C | C4 | 内存状态→刷新→失败 | 别名/可见性；先Mapper/Program |
| C-Shuffle | F113 | C | C4 | 调度输入→重排→消费 | 顺序依赖；先DependencyGraph |
| C-ShuffleRegs | F114/F115 | C | C4 | 寄存器状态→交换→完成 | 环/临时寄存器；先Mapper/Register |
| C-Coder86 | F092 | C | C4 | 编码定义→架构分支→消费 | 位宽/立即数/跳转；先Register/配置 |
| C-Assemble | F087/F088 | C | C4 | 布局→发射→失败/收尾 | 可执行内存/越界/重定位；先Coder86/Program/平台 |
| C-Dump | F095 | C | C4 | 条件编译→格式→消费者 | 诊断不是当然排除；先Operator/Program |
| P-build | F120/F121 | P | C0 | 项目→makefile | 源纳入/配置；先J-build |
| P-pch | F122/F123 | P | C0 | 包含→宏/定义 | include/SDK边界；先配置 |
| P-caps | F116 | P | C0 | 来源→结构→消费者 | vendor/版本待证，不能先排除 |
| P-d3dtypes | F117 | P | C0 | 来源→枚举/布局→消费者 | token/位宽；先配置 |
| P-d3dhal | F118 | P | C0 | 来源→ABI→消费者 | 外部协议/结构；先d3dtypes |
| P-shim | F131 | P | C0 | 系统声明→条件→消费者 | ABI/平台适用性；先类型 |
| P-macros | F119 | P | C3 | 宏定义→展开→调用位置 | 宏执行定义去重；先token类型 |
| P-reg | F129/F130 | P | C3 | 寄存器表示→读写→消费 | 索引/掩码/常量；先params/d3dtypes |
| P-rdtrans | F127/F128 | P | C3 | 输入→转换切片→失败 | token边界/错误；先reg/macros |
| P-trans | F125/F126 | P | C3 | 输入/状态→逐指令小批→收尾 | 操作码、swizzle、边界、失败；先rdtrans/operations |
| P-shader | F062/F124 | P | C3 | 接口→创建→执行入口→释放 | COM/代码寿命/缓存/错误；先params/trans/Program/平台 |
| L-build | F132/F134 | L | C0 | 项目→makefile | 平台/链接配置；先J-build |
| L-pch | F135/F136 | L | C0 | 包含→宏/定义 | 系统声明/平台分支 |
| L-platform | F133 | L | C5 | 接口→分配/保护→释放 | 可执行页、缓存一致性、线程/错误；先warp/support |

<a id="serial-l-build-disposition"></a>

## 本批串行处置

- P-trans（F125/F126）与 P-shader（F062/F124）本批跳过，留原行、原归属及 PendingExpansion / NotReviewed，不移除、不展开。
- 唯一领取 L-build；紧邻 L-pch 仅以轻量聚合文本同批核对，仍分属原组，见[模块账](../../checklists/m06-effects/index.md#l-build-local)。L-platform（F133）不合批；项目项引用不计为核读 F133，唯一后继仅登记、未领取。

## 全队列有限性与对账

- 本页33组/51文件=C域19组29文件+P域11组17文件+L域3组5文件。
- 两页86组/136文件；001页53组85文件，本页33组51文件。
- 域E3组5文件、J48组78文件、C19组29文件、P13组19文件、L3组5文件，互斥且和为86/136。
- 每组最多2物理文件：50对+36单=136文件/86组；大文件依完整方法盘点再拆，不授权整文件一次审完。
- F001–F136逐行唯一归属；跨页F062只在P-shader组出现，其他文件沿清单归组。
- 第二阶段起点建议：配置/类型与平台接口证据→参数/列表→收集表示→IR/编译→翻译/程序→消费者链。
- 此顺序不是已证运行调用顺序；循环依赖先登记合同，再分别切片核读，不复制方法分母。
- 所有模块阶段一与M13根对账完成前不启动本队列；本轮无方法清单/审查页/问题单。
