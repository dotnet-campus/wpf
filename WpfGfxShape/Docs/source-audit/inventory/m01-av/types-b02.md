# B02 / F047：完整边界与声明定义去重

[queue B02](../../plans/m01-av/queue-b.md) · [方法1/2](methods-b02.md) · [方法2/2](methods-b02-002.md) · [签名框](../../checklists/m01-av/methods-b02.md)

原根S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；本次实际完整读取S+playerstate.inl:1–160；关联playerstate.h:1–178（截断尾部144–178另读补齐）。revision/hash Unknown。B02唯一物理owner=M01-F047；h为F046/B01，包含点h:177。

## 类型、枚举、数据与声明归属

| 来源 | 分类/处置 | 计数归属 |
|---|---|---|
| h:26–36 ActionState::Enum | Stop=0、Pause=1、Play=2、Buffer=3，枚举不是方法 | 沿用[B01类型](types-b01.md) M01-F046-T001，不新增类型或方法 |
| h:43–66 template<class T> struct Optional | bool m_isValid、T m_value；五成员声明，定义在inl | 沿用M01-F046-T002；B02新增七定义键，不重计声明 |
| h:76–95 OptionalString | 四成员声明对应F045-M001–M004 | B01 owner，不计B02 |
| h:115–159 PlayerState | 五公开成员声明对应F045-M005–M009；字段/常量非方法 | B01 owner，不计B02 |
| h:97–107 | 两个Optional比较自由函数模板声明 | 对应F047-M006/M007，仅计定义 |
| h:149–156 | private PlayerState::PlayerState(__in PlayerState&)；PlayerState& PlayerState::operator=(__in PlayerState&) | DeclarationOnly / NonCopyableSupport，禁止复制说明h:145–147；沿用B01记录，不造定义、不计可执行分母 |
| h:161–175 | PlayerState比较、AreStringsEqual声明 | 对应F045-M010–M012，不计B02 |

## F047完整可执行边界

七个唯一模板签名，八个物理函数体；M001默认构造有两配置体，余各一个。M001–M003显式inline；M004–M007为头包含的模板定义，不因缺inline关键字排除。无本地新类型/枚举/常量/嵌套函数/lambda/方法生成宏实例。仅有条件预处理，不是方法生成宏；SAL __in是参数标注，不造方法键。隐式特殊成员及模板实例不另造手写方法键。

M001分支：`((defined(_PREFIX_)) || (defined(_PREFAST_))) && (_MSC_VER < 1400)`，inl:26–33仅m_isValid(false)；else:35–42再初始化m_value()，endif:44。同签名不同配置，计一次；分支适用性、编译器/SDK/SAL支持闭包Unknown，不由现代候选反推旧分析器不适用。

七签名完整展开后known342→349，Reviewed仍342；完整M01分母Unknown。CandidateOnly仅已读IndependentMediaIdentity.cs:132–145构造/Create责任入口，不加入原分母；候选全量与双向闭包Unknown。

- [ ] 原支持/预处理/SAL/编译配置及模板实参调用闭包完整。
- [ ] 候选映射、CandidateOnly及待证验收完整。
- [ ] B02组/模块父验收完成。

执行x86/x64/托管NotRun。全部13模块第二阶段全审且另获授权前GlobalStage3Locked（Stage3GlobalLocked）；不修复，无源码/expected改动、委派、终端、脚本、运行、构建、测试或artifacts整理。
