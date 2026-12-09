# M08 X14 公共浮点比较与 X 区余包

<a id="x14-comparer-review"></a>

[X14 原组](checklist-005.md#x14-common-representation) · [物理键](../../inventory/m08-device/files-003.md#L60) · [权威账](index.md#x14-comparer-local)

| 本地定义键（归 `dxlayer::comparer<Floating, …>`） | 源码 | 静态合同 |
|---|---|---|
| X14-C01 `bool operator()(const Floating& a, const Floating& b) const` | [L208–211][call] | 直接返回 C02 结果，不另作精确相等判断。 |
| X14-C02 `static bool is_essentially_equal_to(const Floating& a, const Floating& b)` | [L213–227][compare] | 计算 `abs(a)`、`abs(b)` 和 `abs(a-b)`；`abs(a)>abs(b)` 时以 B 的绝对值作尺度，否则用 A。普通有限值的判据是 `abs(a-b) <= min(abs(a),abs(b))*epsilon`，`epsilon` 取 `std::numeric_limits<Floating>::epsilon()`。 |

[模板头 L205–207][template]用 `enable_if_t<is_floating_point<Floating>::value>` 作为第二模板参数的默认值；不是对显式提供第二参数的无条件约束。两定义只读输入、按值返回 `bool`，无本地后端分流。两个源码定义各计一次；模板头、实例、既有调用边不计。颜色、矩阵、四元数及向量消费者只沿[既有权威账](index.md#m08-scheduling-inventory)回链，不重审。

| 普通有限值边界（静态推导，非实测） | 结果 |
|---|---|
| 相同有限值；`+0` 与 `-0` | 差为零，比较通过；不区分零的符号。 |
| 零与非零，差仍保留为非零 | 尺度及阈值为零，不通过。没有绝对容差下限；若尺度乘 epsilon 舍入为零，亦只接受算得的零差。 |
| IEEE binary32 常规舍入，令 `e=2^-23`：`1` 与 `1+e`；`1` 与 `1+2e` | 前者恰等于阈值，通过；后者超过阈值，不通过。`1+e` 与 `1+2e` 仍通过，故不能用作传递等价关系。 |

NaN／无穷、有限运算溢出、次正规数与 FTZ/DAZ、目标编译器浮点选项、实际实例化／消费者绑定及候选等价留待证；不把表达式推导当成任何目标的运行保证。

<a id="x-partition-remainder"></a>

## X 分区轻核及剩余职责大包

按 [C14 逐组反查](../coverage-008-m08.md#L137)、[物理清单 003](../../inventory/m08-device/files-003.md#L47)、[队列 002](../../plans/m08-device/queue-002.md#L28)对照权威账。下表归属互斥，合计 **36 组／36 唯一物理键；全部部分，整组有证、待核、未审各 0**。只核账和剩余职责，不重开既有定义，不以局部分子倒推方法余数。

| 职责／组数 | 原组归属 | 既有证据与余包 |
|---|---|---|
| 公共支持和接线（6） | X02、X10–X12、X14、X36 | [工厂接线](index.md#x10-factory-support-local)、[后端类型归属及公共表示](index.md#x14-x36-common-support-local)及本比较片；余 X14 向量对构造／赋值、错误封装／诊断、断言及队列分配辅助归属核查；工厂有效宏／头搜索／实际绑定与公共 ABI 留原组。 |
| 编译与设备资源（3） | X06、X18、X32 | [普通缓冲／主模板归属](index.md#shader-compiler-ownership-local)及[普通编译与诊断](index.md#shader-compile-local)；另有[设备 profile、创建与局部引用归还](index.md#device-shader-profile-resource-local)；常量元数据及包装持有仍留原职责，X18 主模板只回链。 |
| 数学操作与表示（27） | 颜色 X01/X13/X22/X28；扩展 X03/X15/X29；矩阵 X04/X16/X23/X30；四元数 X05/X17/X24/X31；向量 X07–X09/X19–X21/X25–X27/X33–X35 | 沿[已有局部结转](index.md#m08-scheduling-inventory)复用证据；余未覆盖的操作或边界核实、跨后端 SDK／ABI 与浮点差异、实际消费者绑定及候选映射。不给整个分区推定零方法或等价。 |

下一批的唯一登记见[串行入口](../../reviews/m01-av/index.md#m08-pipeline-shader-ownership-next)；余包列表不另开队列。

[template]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/dxlcommon.hpp#L205
[call]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/dxlcommon.hpp#L208
[compare]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/dxlcommon.hpp#L213
