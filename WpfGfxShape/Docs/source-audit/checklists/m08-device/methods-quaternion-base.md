# M08 X24 XM 四元数基类整类普通值合同

<a id="x24-quaternion-base-review"></a>

[组清单](checklist-006.md#x24-quaternion-base) · [物理键 X24](../../inventory/m08-device/files-003.md#L70) · [原队列](../../plans/m08-device/queue-002.md#L51) · [权威账](index.md#quaternion-base-local)。核读 [X24 L1–159][x24]；`B`＝`dxlayer::basetypes<dxapi::xmath>::quaternion_base_t`。按 X24＋限定类型／命名空间＋完整签名去重：18 个成员定义、1 个类内定义的非成员友元。头有 `#pragma once`，类体无条件编译分支。下列勾选仅表示 `SourceLocated / Reviewed`（静态），候选 `NeedsEvidence`。

## 共用判据与 X24 差异

复用 [X25–X27 向量基类判据](methods-vector4-base.md#directxlayer-vector-base-common-contract)的分量顺序、首成员借用、按值与回写、比较及普通有限值示例；[X05/X17/X31 四元数值合同](index.md#quaternion-value-local)只作边证，不回开或重计。X24 的表示是公开的 `float x, y, z, w` 命名成员，不是数组；与 X27 不同，X24 没有显式复制构造或 `V3 + w` 构造，临时副本使用隐式复制构造，并不调用复制赋值。默认是全零，不是单位四元数；`*`、`*=` 仅表示标量缩放，本体不提供四元数积、归一化、索引或 SDK 向量载入／存储。

复用四分量判据 `a=(2,-4,6,-8)`、`b=(1,3,-2,4)`：`a+b=(3,-1,4,-4)`、`a*2=2*a=(4,-8,12,-16)`、`a/2=(1,-2,3,-4)`；按值表达式保留原 `a`，复合路径把对应值写回左对象；同值相等，仅 `w` 换为 `-7` 时不等。这些是源码推导，不是运行结果。

## 构造（3）与表示（2）

- [x] [`B::B()` L21](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/quaternion_base_t.hpp#L21)：显式将 XYZW 置零。
- [x] [`B::B(const float*)` L22–23](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/quaternion_base_t.hpp#L22-L23)：从可读的四项 `[0..3]` 按序复制；不保存指针，不判空或检查长度。
- [x] [`B::B(float,float,float,float)` L24–25](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/quaternion_base_t.hpp#L24-L25)：四实参按 XYZW 原序入值。
- [x] [`B::operator float*()` L31–34](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/quaternion_base_t.hpp#L31-L34)：返回可写首成员 `&x`；有效借用写首分量即写本体 `x`。
- [x] [`B::operator float const*() const` L36–39](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/quaternion_base_t.hpp#L36-L39)：返回只读首成员 `&x`，不是副本；两种借用均不延长对象寿命，不据此保证跨成员指针索引。

## 回写（5）

- [x] [`B& B::operator=(const B&)` L45–53](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/quaternion_base_t.hpp#L45-L53)：复制四个同名成员，返 `*this`；自赋值保持原值。
- [x] [`B& B::operator+=(const B&)` L55–63](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/quaternion_base_t.hpp#L55-L63)：四项同名相加回写，返 `*this`。
- [x] [`B& B::operator-=(const B&)` L65–73](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/quaternion_base_t.hpp#L65-L73)：四项同名相减回写，返 `*this`。
- [x] [`B& B::operator*=(float)` L75–83](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/quaternion_base_t.hpp#L75-L83)：四项各乘同一标量回写，返 `*this`。
- [x] [`B& B::operator/=(float)` L85–93](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/quaternion_base_t.hpp#L85-L93)：四项逐项直除回写，返 `*this`；没有预求倒数或零除分流。

## 一元值操作（2）与二元算术（5）

- [x] [`B B::operator+() const` L99–102](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/quaternion_base_t.hpp#L99-L102)：按四个原分量构造独立值，不回写。
- [x] [`B B::operator-() const` L104–107](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/quaternion_base_t.hpp#L104-L107)：四项各自取负后构造值，不回写。
- [x] [`B B::operator+(const B&) const` L116–119](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/quaternion_base_t.hpp#L116-L119)：临时副本执行 `+=`，按值返回，不泄出临时引用。
- [x] [`B B::operator-(const B&) const` L121–124](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/quaternion_base_t.hpp#L121-L124)：临时副本执行 `-=`，按值返回。
- [x] [`B B::operator*(float) const` L126–129](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/quaternion_base_t.hpp#L126-L129)：临时副本执行 `*=`，按值返回。
- [x] [`B B::operator/(float) const` L131–134](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/quaternion_base_t.hpp#L131-L134)：临时副本执行 `/=`，保留逐项直除，按值返回。
- [x] [`B dxlayer::operator*(float,const B&)` L136–139](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/quaternion_base_t.hpp#L136-L139)：类内定义的非成员友元，委托 `q * f`，不另写算式。

## 比较（2）

- [x] [`bool B::operator==(const B&) const` L141–148](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/quaternion_base_t.hpp#L141-L148)：按 XYZW 顺序短路合取 [X14 比较器][cmp]；普通有限值沿用共用相对判据 `abs(a-b) <= min(abs(a),abs(b))*epsilon`，非逐位比较，也不按旋转语义把 `q` 与 `-q` 当成同值。
- [x] [`bool B::operator!=(const B&) const` L150–153](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/quaternion_base_t.hpp#L150-L153)：取 `*this == q` 的逻辑反，不另设比较规则。

<a id="x24-pending-evidence"></a>

## 直接边与验收待证

- **绑定与 ABI（归 X24）。** X24 直接含 [X36 前置声明及 SDK 引入][x36]，比较调用 X14；[X12 工厂][x12] 的 `DIRECTXMATH` 分支经 [X31][x31] 间接纳入 X24。X31 的继承、三种直接构造转发和复制赋值是源码边，不证明生产翻译单元中的宏、重载、调用或候选绑定。`D3DXQUATERNION` 大小及布局兼容是源码意图；后续需核实际 TU、SDK、目标 x86/x64 的大小、对齐、偏移和步长，不能从 `&x` 或派生包装推导 ABI。
- **浮点（归 X24）。** 零除、NaN/Inf、非正规数、有符号零、舍入、浮点环境及跨后端逐位一致性未验收；后续按有效编译浮点设置和目标架构补证，不用普通有限值判据外推。
- **候选（归 X24）。** 已在 `WpfGfxShape/Code` 搜索 `dxlayer`、`D3DXQUATERNION`、`quaternion_base_t`、`quaternion_t`、`System.Numerics.Quaternion`，无命中；广义 `Quaternion` 命中 [MilQuaternionF](../../../../Code/WpfGfxShape/Core/GeneratedValueResources.cs#L26) 与 [旋转资源接线](../../../../Code/WpfGfxShape/Core/Generated3DResources.cs#L257)，只定位到表示／资源候选，不证明借用、算术或比较等价。后续沿实际消费者核构造、值传递和运算路径；[C8](../../plans/m08-device/mapping.md#L19) 不作实现确认，无同名命中不判缺实现。

本批不纳入隐式成员、数据成员、声明、SDK、模板实例化或任何跨组调用；不新增 `Confirmed` 或 `NotImplemented`。整类静态证据不替代正式分母和验收门。

<a id="quaternion-backend-static-closure"></a>

**X05/X24/X31 整组复核。** 按[后端值合同](index.md#quaternion-value-local)反查 X05 到 70 行为 5 个体、X31 到 99 行为 13 个体；上文 X24 到 159 行为 18 个成员及 1 个非成员友元。后端文件末均为类关闭，无条件尾方法；包含、别名和继承不移组。两份后端的 const 索引原样再调用 const 虚重载，与可写索引选择分量/非法轴终止不同；源码自递归风险不记作已观测。X24 的逐分量算术及相对比较不等同旋转乘积或旋转等价。三原组本地余差为空，37 个既审源码键不重计；有效绑定、ABI、候选和验收留证。

[x24]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/quaternion_base_t.hpp#L1-L159
[cmp]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/dxlcommon.hpp#L213-L227
[x36]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/xmcommon.hpp#L8-L51
[x12]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/Factories/xmfactory.hpp#L8-L34
[x31]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/quaternion_xm.hpp#L12-L43
