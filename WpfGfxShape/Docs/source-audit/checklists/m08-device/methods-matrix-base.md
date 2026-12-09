# M08 X23 矩阵基类整类普通图形合同

<a id="x23-matrix-base-review"></a>

[原组](checklist-006.md#x23-matrix-base-next) · [物理键 X23](../../inventory/m08-device/files-003.md#L69) · [原队列](../../plans/m08-device/queue-002.md#L50) · [权威账](index.md#matrix-base-local)。核读 [X23 L1–333][x23]；`B`＝`dxlayer::basetypes<dxapi::xmath>::matrix_base_t`。定义键为 X23＋限定域＋完整签名。每框只表示 `SourceLocated / Reviewed`（静态）；候选 `NeedsEvidence`。头有 `#pragma once`，这些显式定义没有本地条件编译分支；是否纳入生产翻译单元另待证。

## 共用合同与静态判据

| 合同 | X23 源码结论 |
|---|---|
| C1 表示与值构造 | 公有继承 `D3DMATRIX`，无新增分量。标量、浮点序列和同类复制按 `_11…_14` 到 `_41…_44` 的四行顺序落位，不转置；默认走 `D3DMATRIX()`，不是显式单位阵构造。指针输入按有效来源核读，只复制值、不保存指针。布局顺序不证明 SDK ABI 或向量乘法约定。 |
| C2 访问与借用 | `()` 直接使用零基 `m[row][col]`，const 读值、非 const 返回可写引用；本体没有单独的行列检查。`[]` 按行构造四分量值，不是行引用，非 0–3 转交共享诊断。两个浮点指针转换均借用 `_11`，不生成数组快照，不延长源对象寿命。 |
| C3 回写与值运算 | 五个赋值/复合运算覆盖全部 16 项并返回左对象引用。二元加减和右标量乘除在副本上调用复合成员再按值返回；与 X22 的按值乘除不同，此处没有重选自身。左标量乘转入右标量路径。除法是逐项直除，不先求倒数，也无零标量分流。X23 不定义矩阵乘矩阵、逆、转置或投影。 |
| C4 比较 | 依四行顺序，对所有同位元素用 [X14 比较器][cmp] 短路合取；有限值判据为 `abs(a-b) <= min(abs(a),abs(b))*epsilon`，不是固定绝对容差或按位比较。`!=` 取反。 |

未运行的普通数值判据：按行以 `1…16` 构造 `A`，`A(2,1)` 应读出 `10`，`A[2]` 应是 `(9,10,11,12)` 的独立值；浮点指针构造与 16 标量构造应得到相同各项。单独计算 `A+A`、`A-A`、`2*A`、`A/2`，分别得到各项两倍、全零、各项两倍、各项减半，且 `A` 不改；在副本上 `*=2` 应同 `2*A` 的值，且返回该副本的引用。只改副本 `_44` 从 `16` 到 `17`，相等为假、不等为真。非有限值、有符号零、零除和浮点模式未验收。

## 定义键（签名及定义范围）

### 构造、访问与转换

- [x] `B::B()` [L21][l21]：C1，值初始化基类；不把默认值用作单位阵。
- [x] `B::B(const D3DMATRIX&)` [L22–23][l22]：C1，以源基类值复制初始化。
- [x] `B::B(const FLOAT*)` [L24–31][l24]：C1，顺序取索引 `0…15`，每四项构成一行。
- [x] `B::B(FLOAT,FLOAT,FLOAT,FLOAT,FLOAT,FLOAT,FLOAT,FLOAT,FLOAT,FLOAT,FLOAT,FLOAT,FLOAT,FLOAT,FLOAT,FLOAT)` [L33–44][l33]：C1，参数按行原序初始化基类。
- [x] `B::B(const B&)` [L46–52][l46]：C1，按名读全 16 项，委托标量构造。
- [x] `B::B(const B*)` [L54–55][l54]：C1，解引用有效来源并委托同类复制。
- [x] `FLOAT B::operator()(UINT,UINT) const` [L61–64][l61]：C2，读取指定元素并按值返回。
- [x] `FLOAT& B::operator()(UINT,UINT)` [L66–69][l66]：C2，返回同一元素的可写引用。
- [x] `const vector4_base_t B::operator[](int) const` [L71–90][l71]：C2，构造对应行的四分量值；默认分支转交 `invalid_index_assert::terminate`，不把分支或辅助定义另计。
- [x] `B::operator FLOAT*()` [L96–99][l96]：C2，可写首元素借用。
- [x] `B::operator FLOAT const*() const` [L101–104][l101]：C2，只读首元素借用。

### 回写、算术与比较

- [x] `B& B::operator=(B)` [L111–134][l111]：C3，形参按值，依次抄回全部分量，返回 `*this`；自赋值保持数值。
- [x] `B& B::operator+=(const B&)` [L136–159][l136]：C3，同位加并回写，返回 `*this`。
- [x] `B& B::operator-=(const B&)` [L161–184][l161]：C3，同位减并回写，返回 `*this`。
- [x] `B& B::operator*=(FLOAT)` [L187–210][l187]：C3，全部元素乘同一标量并回写，返回 `*this`。
- [x] `B& B::operator/=(FLOAT)` [L212–235][l212]：C3，全部元素直接除以标量并回写，返回 `*this`。
- [x] `B B::operator+() const` [L241–250][l241]：C3，从原分量构造同值矩阵。
- [x] `B B::operator-() const` [L253–262][l253]：C3，对全部分量取负后构造值，不交换行列。
- [x] `B B::operator+(const B&) const` [L271–274][l271]：C3，副本 `+= rhs` 后按值返回。
- [x] `B B::operator-(const B&) const` [L276–279][l276]：C3，副本 `-= rhs` 后按值返回。
- [x] `B B::operator*(FLOAT) const` [L281–284][l281]：C3，副本 `*= f` 后按值返回，不是矩阵复合。
- [x] `B B::operator/(FLOAT) const` [L286–289][l286]：C3，副本 `/= f` 后按值返回。
- [x] `B dxlayer::operator*(FLOAT,B)` [L291–294][l291]：C3，类内定义的非成员友元，矩阵形参按值，转 `mat * f`。
- [x] `bool B::operator==(const B&) const` [L296–315][l296]：C4，16 项同位比较，含第四行和第四列。
- [x] `bool B::operator!=(const B&) const` [L317–320][l317]：C4，仅取相等结果的反。
- [x] `B& B::set(const B&)` [L326–330][l326]：C3，受保护成员，调用本类赋值后返回 `*this`。

<a id="x23-pending-evidence"></a>

## 直接边与待证处置（归属 X23）

- **原生绑定与表示（C1–C3）。** 本头直接纳入 X36 和 X27；X27 仅作为行值类型，X14 仅为共享比较/诊断边。[X30 L19–30][x30] 可见 XMath 特化的继承及构造转发；不能据此选定生产后端、派生重载或 SDK 行为。若后续获授权，先核实际翻译单元、有效宏及 SDK 头，再核默认基类表示、双架构大小/对齐/偏移/步长及与消费者的借用边界。
- **候选（C1–C4）。** 在 `WpfGfxShape/Code/WpfGfxShape/Core` 文本搜索 `matrix_base_t|D3DMATRIX|Matrix4x4`，只核读候选 [Direct3D9TransformState L89–113][candidate]：世界和视图按值交给回调，投影路径先算 `viewportProjectionModifier * surfaceToClip`，再用 `projection * projectionModifier`；这证明候选有矩阵值与变换组合，不证明 X23 的逐项算术、比较、行值访问或借用等价。由 [C8 入口](../../plans/m08-device/mapping.md#L19) 后续先追实际原生消费者，再核候选的默认值、分量顺序、复制与回写、比较容差及边界互操作；未证明映射或缺实现。
- **边界（C2–C4）。** 索引诊断由共享定义负责，不推断目标构建的处理结果；零除与特殊浮点结果留有效浮点配置待证。仅普通静态判据，不执行验证。

**结转边界。** 仅本类显式成员及类内友元，声明、隐式成员、继承、分支及直接边不重计。原组 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[相邻后端矩阵包](../../reviews/m01-av/index.md#m08-matrix-backends-next)仅登记，不启动。

[x23]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L1
[cmp]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/dxlcommon.hpp#L213
[x30]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L19
[candidate]: ../../../Code/WpfGfxShape/Core/Direct3D9TransformState.cs#L89
[l21]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L21
[l22]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L22
[l24]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L24
[l33]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L33
[l46]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L46
[l54]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L54
[l61]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L61
[l66]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L66
[l71]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L71
[l96]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L96
[l101]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L101
[l111]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L111
[l136]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L136
[l161]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L161
[l187]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L187
[l212]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L212
[l241]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L241
[l253]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L253
[l271]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L271
[l276]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L276
[l281]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L281
[l286]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L286
[l291]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L291
[l296]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L296
[l317]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L317
[l326]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/matrix_base_t.hpp#L326
