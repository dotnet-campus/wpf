# M08 三维向量逐分量算术与复合回写

<a id="vector3-arithmetic-review"></a>

仅审唯一串行入口登记的范围：[X34 组](checklist-006.md#x34-vector3-arithmetic)／[X26 组](checklist-006.md#x26-vector3-arithmetic) · [权威账](index.md#vector3-arithmetic-local)。沿用[物理键 X34／X26](../../inventory/m08-device/files-003.md#L72)，以物理 fileId＋限定类型＋完整签名去重，不另造 methodId。以下 `V`＝`dxlayer::vector3_t<dxapi::xmath>`，`B`＝`dxlayer::basetypes<dxapi::xmath>::vector3_base_t`；友元是 `dxlayer` 命名空间非成员，不是类成员。两个头中的这些定义均无各自条件预处理分支；有效选择仍待证。

<a id="x34-definitions"></a>

## X34（L108–138）

- [x] [`V V::operator+(const V&) const` L108–111](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L108)：逐分量相加，构造独立 `V`。
- [x] [`V V::operator-(const V&) const` L113–116](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L113)：逐分量相减，构造独立 `V`。
- [x] [`V& V::operator+=(const V&)` L118–122](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L118)：先求 `V` 和，再赋给自身，返 `V&`。
- [x] [`V V::operator*(float) const` L124–127](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L124)：三分量乘同一标量，构造独立 `V`。
- [x] [`V& V::operator*=(float)` L129–133](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L129)：先求 `V` 积，再赋给自身，返 `V&`。
- [x] [`V dxlayer::operator*(float, const V&)` L135–138](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L135)：类内友元经 `v*d` 转右乘，返 `V`。

<a id="x26-definitions"></a>

## X26（L49–83、L99–137）

- [x] [`B& B::operator+=(const B&)` L49–56](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L49)：同名分量逐项加回写，返 `B&`。
- [x] [`B& B::operator-=(const B&)` L58–65](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L58)：同名分量逐项减回写，返 `B&`。
- [x] [`B& B::operator*=(float)` L67–74](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L67)：按同一标量逐项乘回写，返 `B&`。
- [x] [`B& B::operator/=(float)` L76–83](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L76)：按同一除数逐项直除回写，返 `B&`，无零除守卫。
- [x] [`B B::operator+() const` L99–102](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L99)：按值复制 `*this`，不是借用。
- [x] [`B B::operator-() const` L104–107](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L104)：构造逐分量取负的新 `B`。
- [x] [`B B::operator+(const B&) const` L113–116](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L113)：同名分量相加，返新 `B`。
- [x] [`B B::operator-(const B&) const` L118–121](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L118)：同名分量相减，返新 `B`。
- [x] [`B B::operator*(float) const` L123–126](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L123)：三分量乘同一标量，返新 `B`。
- [x] [`B B::operator/(float) const` L128–131](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L128)：三分量直除，返新 `B`，无零除守卫，不预求倒数。
- [x] [`B dxlayer::operator*(float, const B&)` L134–137](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L134)：类内友元经 `v*f` 转右乘，返 `B`。

## 共享合同与例外

- **值与回写。** 全部按 `x/y/z` 的对应分量处理，不调用 SDK 算术，无外部资源、锁、回调或 HRESULT。按值路径不改操作数；复合运算只写左对象并返其引用，引用不延长对象寿命。X34 `+=/*=` 经既有 [`V::operator=`](methods-vector3-value-transfer.md#vector3-value-transfer-review) 转 X26 L85–92 写回；X26 四个复合运算直接就地写回。分量／复制构造、两层赋值仅为直接边，不重计。
- **查找与返回类型。** [X34 公有继承 X26](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L19)。X34 同名成员 `+/-` 隐藏 X26 同名成员族（包括一元），`+=`、`*`、`*=` 也各隐藏基类同名成员；单看本地成员不能把 `+V`／`-V` 当成继承的一元向量运算。无派生同名成员的 `-=`, `/=`, `/` 可沿基类成员查找，所选基类成员仍返 `B&` 或 `B`，不自动升格为 `V`；显式基类视图可查基类算术。左乘是非成员：相应类型的友元可经 ADL 被找到，`V` 精确匹配优于向 `B` 转换，不按成员遮蔽解释。这里只核直接边，不推混合 SDK 表达式或消费者实际绑定。
- **静态判据，非运行结果。** 对 `a=(2,-4,6)`、`b=(1,3,-2)`，和／差为 `(3,-1,4)`／`(1,-7,8)`，左右乘 `2` 均得 `(4,-8,12)`，X26 除 `2` 得 `(1,-2,3)`，一元 `+/-` 得副本／`(-2,4,-6)`。复合运算对相同输入应得相应分量且返回原左对象；`a+=a` 应倍增，X26 `a-=a` 对普通有限值应为零。零向量可参与普通加减、有限标量乘及非零标量除；有限分量乘零在数值上为零，不承诺符号位。两条除法共同要求用非零除数验证普通合同；源码不拦截 `+0/-0`，也不承诺异常、无穷、NaN、溢出、舍入或跨后端逐位一致。

## 去重与验收待证

本批只计上列 17 个物理定义；继承/包含、X02 别名、X08/SDK 接口、构造/赋值、索引/快照及数学包装均不计，比较未纳入。候选定位仅限 `WpfGfxShape/Code` 中的 `vector3_t`、`vector3_base_t`、`System.Numerics.Vector3` 字面搜索，以及 [Direct3D9GeometryRenderer.cs L329–339](../../../Code/WpfGfxShape/Core/Direct3D9GeometryRenderer.cs#L329) 的 `Vector3` 位置写入旁证；没有建立这 17 条的逐签名对应，不据此判缺实现。X34/X26 原组持有待证：后续按有效配置核头版本、消费者实际重载/返回类型、候选调用边及浮点配置和 ABI，再决定等价性。组和正式门不动；本批只交付静态 Reviewed，四格 `NotRun`，`Stage3=GlobalLocked`。
