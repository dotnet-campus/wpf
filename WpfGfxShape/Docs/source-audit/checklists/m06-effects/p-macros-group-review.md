# M06 P-macros：F119 宏体、支持与映射对账

<a id="p-macros-group"></a>

[原组、常量和 PCH 顺序](checklist-004.md#p-macros-task) · [原队列](../../plans/m06-effects/queue-002.md#L35) · [C3](../../plans/m06-effects/mapping.md#L14)。F119 全头形态为 8 个函数式宏、11 个对象式宏，0 个显式 C++ 函数定义。函数式宏各有相应名称的 `#ifndef`，以下只描述本地后备体，不断言调用处采用。

| F119 | 宏 | 静态合同 |
|---|---|---|
| 17–23 | `FAILED(hr)`、`SUCCEEDED(hr)` | 以 `S_OK` 为分界，分别按小于和大于等于判断，各只使用实参一次。 |
| 25–31 | `IFC(x)`、`IFCOOM(x)` | 前者保存表达式状态并在失败时转本函数 `Cleanup`；后者仅在结果为空时设置 OOM 并转同标签。宏本身不释放资源，并依赖调用处的状态局部量和标签。 |
| 44–46、82–84 | `UNREFERENCED_PARAMETER(x)`、`RRETURN(x)` | 前者保留括号表达式，不等于保证不求值；后者直接返回表达式，不自带诊断或清理。 |
| 74–80 | `MAX(a,b)`、`MIN(a,b)` | 比较后返回所选表达式，两输入都参与比较，所选者会再次求值；相等走第二项。 |

对象式宏的既有状态码、调用约定和容量只回链；余下 71–72 的 `XFLOAT_MIN`／`XFLOAT_MAX` 是正负对称的有限浮点界值，不是最小正数。均不增加方法键。

**消费与映射。** F127:80、94 分别有 `IFCOOM` 和 `RRETURN` 的直接用法，资源责任回 [P-rdtrans](p-rdtrans-buffer-review.md#p-rdtrans-buffer)；F129:35、41 的状态流回 [P-reg](p-reg-group-review.md#p-reg-group)；F125:564 前后的常量夹取使用 `MAX/MIN`，与候选 `Core/SoftwarePixelShaderProgram.cs:124–126` 的私有 `ClampDefinition`/`Min`/`Max` 是直接文本交点。候选按值调用，不复现宏的再次求值；不会因名字或夹取目的相同而确认 C3 或失败路径等价。实用宏绑定仍待证。

**差集。** 本地宏文本 19/19 核对，未展开支持为零；C++ 方法定义 0，已知／Reviewed 净增 0。有效头解析、实际选支、状态类型与 ABI、跨组消费者绑定及 C3 正式差集不变。
