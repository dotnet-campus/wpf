# M01 B01：playerstate 完整物理边界与去重

来源：[queue-b B01](../../plans/m01-av/queue-b.md)。原根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；F045 playerstate.cpp:1–309、F046 playerstate.h:1–178均已完整分段读取（截断尾部另读补齐）。revision/hash Unknown。

| typeId | 完整类型/来源 | 分类 |
|---|---|---|
| M01-F046-T001 | ActionState::Enum，h:26–36 | Stop=0、Pause=1、Play=2、Buffer=3；枚举不是方法；不可与候选IndependentMediaState逐名等同 |
| M01-F046-T002 | template<class T> struct Optional，h:43–66 | bool m_isValid、T m_value；五成员声明，定义归B02/F047 |
| M01-F046-T003 | struct OptionalString，h:76–95 | bool m_isValid、PWSTR m_value；四成员定义归F045-M001–M004；并非因旧注释BSTR就确认BSTR allocator |
| M01-F046-T004 | struct PlayerState，h:115–159 | isOcxCreated/url/actionState/volume/balance/rate/Optional<double> seekTo；五公开成员定义归F045-M005–M009 |

[方法1/2](methods-b01.md) · [方法2/2](methods-b01-002.md) · [完整签名框](../../checklists/m01-av/methods-b01.md)。F045显式定义12；F046本地函数体0、方法生成宏实例0；12个对应声明只计定义owner一次。初始全部NotReviewed；known330→342，Reviewed仍330。完整M01分母Unknown，不称全模块InventoryComplete。

## 跨组inline：只定位去重，不审B02

h:177包含playerstate.inl；已读F047:1–160仅为定义owner及配置去重，不计B01或Reviewed。
- h:49–50 → F047:28–44：`template<class T> inline Optional<T>::Optional()`；旧分析器条件 `((defined(_PREFIX_)) || (defined(_PREFAST_))) && (_MSC_VER < 1400)` 与else是同一签名两个配置体，不计两方法；具体配置适用性Unknown。
- h:52–55 → F047:48–55：`template<class T> inline Optional<T>::Optional(T value)`。
- h:57–61 → F047:59–71：`template<class T> inline Optional<T>& Optional<T>::operator=(__in T value)`。
- h:63 → F047:84–93：`template<class T> bool Optional<T>::DoesMatch(T value) const`。
- h:65 → F047:105–121：`template<class T> T Optional<T>::ApplyAsMask(T value) const`。
- h:97–101 → F047:132–140：`template<class T> bool operator==(__in Optional<T>& o1, __in Optional<T>& o2)`。
- h:103–107 → F047:151–158：`template<class T> bool operator!=(__in Optional<T>& o1, __in Optional<T>& o2)`。
这些七签名归后续B02，不在本次known增加。模板实参不重复造方法键。

## 仅声明与非方法

- h:149–151：`PlayerState::PlayerState(__in PlayerState&)`；h:153–156：`PlayerState& PlayerState::operator=(__in PlayerState&)`。private DeclarationOnly / NonCopyableSupport，h:145–147明确禁止复制/赋值并要求Copy；不虚构定义、不勾、不计可执行分母。
- h:158 `static const long PlayerState::msc_defaultWmpVolume = 100`是数据；枚举、字段、隐式特殊成员均不造手写方法键。无其他本地具名类型、lambda或手写函数体。
- F045/F046无本地#if函数分支；precomp.hpp、playerstate.tmh/WPP、SAL、IFC/RRETURN、LogAVDataX、CopyHeapString、wcscmp及delete[]支持/配置闭包Unknown；调用宏不是本地新增方法。F047分析器分支单列如上，不能据无本地分支认定全配置完整。

候选实际文件已定位 `WpfGfxShape/Code/WpfGfxShape/Core/Av/IndependentMediaIdentity.cs`；:6为另一状态枚举，:25/28/31–39为路径/可选控制字段，仅责任入口，不证明OptionalString或PlayerState类型等价。逐方法映射先NeedsEvidence，候选新增适配另列CandidateOnly（全量Unknown），不并入原分母。

父支持/配置/双向映射/验收Unknown，父项不勾；执行NotRun。全部13模块第二阶段全审且另获授权前GlobalStage3Locked（Stage3GlobalLocked），禁止修复。无委派、终端、脚本、运行、构建、测试、源码修改或artifacts整理。
