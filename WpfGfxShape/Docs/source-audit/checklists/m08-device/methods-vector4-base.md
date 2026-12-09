# M08 X27 四维向量基类整类正常静态审查

<a id="x27-vector4-base-review"></a>

[原清单](checklist-006.md#x27-vector4-base-next) · [物理键 X27](../../inventory/m08-device/files-003.md#L73) · [原队列](../../plans/m08-device/queue-002.md#L54) · [权威账](index.md#vector4-base-local)。核读 [X27 L1–162][x27]。`B`＝`dxlayer::basetypes<dxapi::xmath>::vector4_base_t`，`V3`＝同一限定域的 `vector3_base_t`。按原 fileId X27＋限定类型／命名空间＋完整签名去重；共 20 个成员定义和 1 个类内定义的非成员友元。全头 `#pragma once`，类体无宏选路；工厂分支不等于该头自身的条件。整类一次交付，以下按职责逐键登记。各键 `SourceLocated / Reviewed`（静态），候选 `NeedsEvidence`；示例均为静态判据，未运行。

<a id="directxlayer-vector-base-common-contract"></a>

## DirectXLayer 向量基类普通合同（X25–X27）

复用 [X25 整类](methods-vector2-base.md#x25-vector2-base-review)、[X26 值操作](methods-vector3-base.md#x26-vector3-base-review)与[X26 算术](methods-vector3-arithmetic.md#x26-definitions)，只共用判据，不合并物理键或重计既审定义。

| 合同 | 共用判据 | 实际差异 |
|---|---|---|
| 构造与复制 | 默认分量为零；标量按声明顺序落位；复制形成独立值；指针输入只读并复制，不保存指针。 | X25 指针两项都读 `values[0]`；X26 读 `[0..2]`；X27 读 `[0..3]`，并独有 `V3` 加独立 `w` 的构造。[X36 前置声明注释][x36]仍写三维／`D3DXVECTOR3`，X27 实体写四维／`D3DXVECTOR4`，注释不证明 SDK 等价。 |
| 布局与借用 | 公开命名分量，不是数组；两条指针转换均返回首成员 `&x`，可写／只读由签名区分，借用受对象寿命约束。 | X25 `FLOAT x,y`、X26 三个独立 `float` 声明、X27 `FLOAT x,y,z,w`；X27 转换签名写 `float`。只证明首成员地址，不能当定长数组快照，也不保证从 `&x` 访问后续成员或认证大小、对齐、偏移和步长。 |
| 回写与按值算术 | `= / += / -= / *= / /=` 回写并返回左对象引用；一元、二元结果按值且不改原对象；左标量乘委托右乘。除法是逐项直除，源码没有零除分流。 | X25 和 X27 一元正直接按分量构造，X26 返回 `*this` 的值；X25 二元使用命名副本，X27 对临时副本复合回写后按值返回，X26 直接由分量运算式构造结果。 |
| 比较 | 同名分量依序短路合取 [X14 比较器][cmp]；有限值按 `abs(a-b) <= min(abs(a),abs(b))*epsilon` 判定，不是固定容差或逐位比较；`!=` 取反。 | X25 到 `y`，X26 到 `z`，X27 到 `w`；前三项相等而仅 `w` 不等的情况仍可判为不相等。 |

普通有限值判据：取 `a=(2,-4,6,-8)`、`b=(1,3,-2,4)`。`+a` 为独立同值，`-a=(-2,4,-6,8)`，`a+b=(3,-1,4,-4)`，`a-b=(1,-7,8,-12)`，`a*2` 与 `2*a` 均为 `(4,-8,12,-16)`，`a/2=(1,-2,3,-4)`。各复合路径把对应值写回左操作数；自赋值保持原值，用这组数自加倍增、自减为零。`a` 对同值复制相等，只把 `w` 改成 `-7` 则 `==` 假、`!=` 真。`±0` 除数、NaN/Inf、非正规数、有符号零、舍入和跨后端逐位一致性未验收。

## 01 构造（5）

- [x] [`B::B()` L23][l23]：显式置 `(0,0,0,0)`。
- [x] [`B::B(const B&)` L24–25][l24]：以 `v.x/v.y/v.z/v.w` 委托四标量构造，复制 `w`，不借用原对象。
- [x] [`B::B(const FLOAT*)` L26–27][l26]：从可读 `values[0..3]` 顺序复制到 `x/y/z/w`；没有空值或长度检查，不重复取首值。
- [x] [`B::B(const V3&, FLOAT)` L28–29][l28]：从 [V3][x26] 复制 `x/y/z`，第四项只取独立标量（如 `(2,-4,6)` 加 `-8`），不读第四个源成员，不保留引用。
- [x] [`B::B(FLOAT,FLOAT,FLOAT,FLOAT)` L30–31][l30]：四参数依次初始化对应成员。

## 02 指针转换（2）

- [x] [`B::operator float*()` L37–40][l37]：借用可写 `&x`；经有效借用写首分量只改 `x`。
- [x] [`B::operator float const*() const` L42–45][l42]：借用只读 `&x`；不是数组转换或副本。

## 03 回写（5）

- [x] [`B& B::operator+=(const B&)` L51–59][l51]：依次同名分量相加，含 `w`，返回 `*this`。
- [x] [`B& B::operator-=(const B&)` L61–69][l61]：依次同名分量相减，含 `w`，返回 `*this`。
- [x] [`B& B::operator*=(float)` L71–79][l71]：四项各乘同一标量并回写，返回 `*this`。
- [x] [`B& B::operator/=(float)` L81–89][l81]：四项各直除同一标量并回写，未预求倒数，返回 `*this`。
- [x] [`B& B::operator=(const B&)` L91–99][l91]：四项依次复制并返回 `*this`，自赋值不失值。

## 04 一元值操作（2）

- [x] [`B B::operator+() const` L105–108][l105]：以四个现有分量构造新值，不返回引用。
- [x] [`B B::operator-() const` L110–113][l110]：以四项各自取负的结果构造新值，不回写。

## 05 二元算术（5）

- [x] [`B B::operator+(const B&) const` L119–122][l119]：临时副本调用 `+=`，按值返回，不泄出临时引用。
- [x] [`B B::operator-(const B&) const` L124–127][l124]：临时副本调用 `-=`，按值返回。
- [x] [`B B::operator*(float) const` L129–132][l129]：临时副本调用 `*=`，按值返回。
- [x] [`B B::operator/(float) const` L134–137][l134]：临时副本调用 `/=`，按值返回。
- [x] [`B dxlayer::operator*(float,const B&)` L139–142][l139]：类内定义的非成员友元，由实参相关查找找到，转 `v * f`。

## 06 比较（2）

- [x] [`bool B::operator==(const B&) const` L144–151][l144]：按 `x/y/z/w` 顺序套用共同比较判据并短路，不写回。
- [x] [`bool B::operator!=(const B&) const` L153–156][l153]：取 `*this == v` 的逻辑反，不另设容差。

## 直接边与验收缺口

- **配置与定义归属。** X27 直接包含 X36 和 X26；X36 声明嵌套类型并带入 X14。 [X10 `DIRECTXMATH` 路由][x10]、[X12 头与别名][x12]仅证文本接线。[X35 源码继承与转发][x35]包含指针、三维加 `w` 和四标量构造；派生赋值转发基类后返回派生引用，X35 另有自身 `==`（L98–105），不能将派生表达式默认计作 X27 比较。X35 转发、比较、[既审索引与数组快照](methods-vector34-index-array.md#x35-definitions)、X21 声明、X26 及 X14／X36 支持、隐式成员均不计入本批。
- **消费者。** [点光源][lights]有 `vector4(vec3,1.0f)` 和四标量入口，经数组值转换将分量交给 `SetFloat4`，不是借用 `&x`；[像素常量状态][state]将 `prConstantData[4*i]` 重释为 `const vector4&` 交给状态表，不是 `B(const FLOAT*)`。这两处只是源码边，不证明翻译单元的有效宏／头解析、后端、重载或实例化；没有用它们认证指针构造的实际调用、X27 比较绑定、SDK 一致性或 ABI。后续须按真实翻译单元补绑定，再核目标 x86/x64 的大小、对齐、成员偏移及步长和浮点设置。
- **候选及问题处置。** `WpfGfxShape/Code` 定点搜索 `dxlayer`、`D3DXVECTOR4`、`vector4_base_t`、`vector4_t` 无命中；[C8](../../plans/m08-device/mapping.md#L20)只是文件级入口。候选仍 `NeedsEvidence`：后续从上述消费者追值／缓冲区交接及等价签名、调用关系，不用无同名结果推定缺实现。X25 取首值差异和 X36 注释差异均不升级为 X27 的生产确认问题；无新 Confirmed 或 NotImplemented。

**结转边界。** 仅 X27 的 21 个显式定义；先前分量来源旁证不重计。原组仍 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`，组子门、X 子域、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[后继](../../reviews/m01-av/index.md#m08-x22-next)只登记，未启动。

[x27]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L1
[x26]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L15
[x36]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/xmcommon.hpp#L44
[cmp]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/dxlcommon.hpp#L213
[x10]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/Factories/factory.hpp#L12
[x12]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/Factories/xmfactory.hpp#L8
[x35]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector4_xm.hpp#L15
[lights]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/api_lights.cpp#L243
[state]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L688
[l23]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L23
[l24]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L24
[l26]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L26
[l28]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L28
[l30]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L30
[l37]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L37
[l42]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L42
[l51]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L51
[l61]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L61
[l71]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L71
[l81]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L81
[l91]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L91
[l105]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L105
[l110]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L110
[l119]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L119
[l124]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L124
[l129]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L129
[l134]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L134
[l139]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L139
[l144]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L144
[l153]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L153
