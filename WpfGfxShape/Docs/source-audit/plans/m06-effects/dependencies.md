# M06 风险、依赖与证据门

[索引](index.md) · [候选](mapping.md) · [队列001](queue-001.md) · [002](queue-002.md)
仅文件级规划；风险是待核线索，不是已确认缺陷或方法语义结论。

## 原始归属边界

| owner | 与M06的合同边界 | 后续所需证据 |
|---|---|---|
| M03 core/resources | BlurEffect、ShaderEffect、PixelShader等效果资源仍归M03 | 参数生产/更新、shader版本/缓存失效、引用转移到M06；不重复审资源方法 |
| M05 core/sw、common/scanop | 软件管线、span、采样与输出消费者 | 像素布局、缓冲/stride、alpha、采样边界及失败传播；借用其最终mapping，不继承结论 |
| M07 core/glyph | 后继文字任务；M06不扩入glyph | 如发现效果消费文字，仅登记跨模块调用合同，原方法留M07 |
| M08 core/hw、common/DirectXLayer | 硬件shader/设备与候选共享效果入口 | CPU JIT和GPU编译区分；设备寿命/常量/采样/代码缓存合同不合并 |
| M09 core/targets、core/meta | 效果输入/输出目标及层/表面消费者 | 尺寸、clip、中间缓冲、目标寿命与错误传播 |
| M10 include等、core/api/dll/control | IMILEffectList接口、ABI与公开边界 | QI/vtable、pack、调用约定、HRESULT、引用和位宽；不由C#类名推ABI相符 |
| M11 基础与共享支持 | 内存、数组、锁、错误和系统适配 | 分配失败、容量溢出、所有权/线程与系统API直接来源 |
| M12 生成源与工具 | 如后续确认生成操作码/协议/布局的producer | 真实生成链/版本/消费者，不凭名称把NE改Generated |
| ExternalReference | Windows/D3D协议、系统内存/执行支持及候选runtime | 来源/版本/官方runtime与源码绑定、平台API合同；仓库外不进物理分母 |

## 风险与有限证据动作

| 风险域 | 影响/缺口 | 后续证据动作 |
|---|---|---|
| 列表/参数/资源 | 参数偏移/大小、资源索引、无AddRef读取及替换寿命 | E-list先按构析/QI、添加、读取、资源操作各独立小批；关联P-params与M10接口 |
| 值、指针与内联 | lane、符号、截断、移位、浮点NaN、对齐/别名/地址 | J组逐类型/运算小批，先枚举所有可执行内联/运算符；不把h作为纯声明排除 |
| 收集上下文与控制流 | 变量绑定、分支闭合、状态/线程所有权 | J-access/Branch/variable先接口与完整定义定位，再补调用链 |
| 编译IR/调度 | 依赖/副作用、位置失效、寄存器映射/溢出 | C域表示→阶段小批；每阶段边界与消费者证据先齐，再讨论行为 |
| 编码/可执行内存 | 指令长度、跳转重定位、页保护/释放、缓存一致性 | C-Coder86/Assemble与L-platform分别按架构核；不可由候选托管运行时推已满足 |
| shader token/翻译 | 非法输入、版本、常量/寄存器边界、swizzle/采样 | P组布局→逐指令小批→程序创建/释放，补HRESULT/异常转换与失败路径 |
| 来源/构建/条件 | SDK样式头、Dump/PCH/宏中执行定义未知 | 保留NE，核文件头/许可证/项目关系，再分类；B保留导入和编译项证据 |
| 共享候选 | 一候选入口用于M03/M05/M06/M08多个合同 | 原methodId owner唯一；共享问题仅主单，其他交叉引用，不复制分母 |

## 条件与去重

- 实读SIMDJit.h显示WPFGFX_FXJIT_X86条件，_X86_/_ARM_及else包含不同值/指针集合；所有物理文件仍保留。
- 不能据上述条件推断其余文件的适用架构，须逐批枚举条件定义及完整签名。
- cpp与Public/Compiler头跨目录配对；声明/定义共享methodId，实际可执行内联归定义物理文件。
- 构析、自由函数、运算符、模板、宏展开及条件编译变体均需盘点；无法确定时方法分母Unknown。
- 原始revision/hash、候选revision/dirty及官方DLL对应Unknown，不伪造冻结身份。

## 门与本轮未运行项

136/136文件规划覆盖不是方法覆盖率；类型/方法Unknown / MethodInventoryIncomplete / InventoryIncomplete。
所有组NeedsEvidence / NotReviewed；finding=NoneRecorded不等于无缺陷；第二阶段GateClosed。
x86=NotRun、x64=NotRun；ARM64范围NA，非Passed，不继承历史绿。
只读结构/接口/配置和候选文本定位；无语义审查、源码改动、子委派、终端、脚本、构建、测试、发布、运行或artifacts整理。
所有模块阶段一完成并通过M13根对账，才另派方法盘点及第二阶段小批；问题修复留第三阶段独立授权。
