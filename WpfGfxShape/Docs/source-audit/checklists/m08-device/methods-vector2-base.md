# M08 X25 二维向量基类整类正常静态审查

<a id="x25-vector2-base-review"></a>

[原清单](checklist-006.md#x25-vector2-base-next) · [物理键 X25](../../inventory/m08-device/files-003.md#L71) · [权威账](index.md#vector2-base-local)。串行核读 [X25 全头 L1–148](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L1)。`B`＝`dxlayer::basetypes<dxapi::xmath>::vector2_base_t`。只计该类源码的 20 个显式定义（含类内定义的一个非成员友元），按物理 fileId＋限定类型/命名空间＋完整签名去重；类体内无条件分支。以各职责片顺序核对，每片不超过五定义，同形操作共享合同，以下逐签名记账并一次结转。字段共用：`SourceLocated / Reviewed`，候选 `NeedsEvidence`；下文判据为静态推导，未运行。

## 01 构造（4）

- [x] [`B::B()` L23](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L23)：显式初始化 `(0,0)`。
- [x] [`B::B(const FLOAT*)` L24–25](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L24)：**两个分量均从 `values[0]` 初始化**；例如可读输入 `(2,-4)` 静态推导为 `(2,2)`，不是 `(2,-4)`。不保留指针、不检查空值或长度。与 [X26 指针构造](methods-vector3-base.md#构造指针转换与复制赋值)逐项读取不同，不套用共享合同，也不推定 D3DXVECTOR2、候选或生产影响。
- [x] [`B::B(FLOAT,FLOAT)` L26–27](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L26)：按参数顺序写 `x/y`。
- [x] [`B::B(const B&)` L28–29](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L28)：以 `v.x/v.y` 委托双标量构造，得到独立值。

## 02 布局与指针转换（2）

`x`、`y` 是按此顺序声明的公开 `FLOAT` 成员，不是数组。两条转换借用自身首成员地址而非快照，受对象寿命约束；不能据此保证 `(&x)[1]` 读取 `y`、SDK 布局或跨架构 ABI。

- [x] [`B::operator FLOAT const*() const` L33–36](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L33)：返回只读 `&x`。
- [x] [`B::operator FLOAT*()` L38–41](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L38)：返回可写 `&x`，经有效借用写首分量只改 `x`。

## 03 回写（5）

下列操作只改左对象并返回其 `B&`。复合操作按分量直接回写；对普通有限值，自加倍增、自减为零，自赋值保持原值。直除不预求倒数或为零除设置守卫。

- [x] [`B& B::operator+=(const B&)` L45–51](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L45)：同名分量相加。
- [x] [`B& B::operator-=(const B&)` L53–59](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L53)：同名分量相减。
- [x] [`B& B::operator*=(float)` L61–67](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L61)：同一标量逐项乘。
- [x] [`B& B::operator/=(float)` L69–75](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L69)：同一标量逐项直除。
- [x] [`B& B::operator=(const B&)` L77–83](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L77)：复制同名分量。

## 04 一元值操作（2）

- [x] [`B B::operator+() const` L88–91](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L88)：按 `x/y` 构造独立值，不返回借用；与 X26 直接返回 `*this` 的写法不同。
- [x] [`B B::operator-() const` L93–96](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L93)：由逐项取负结果构造新值，不写回。

## 05 二元算术（5）

四个成员都复制 `*this`，在副本上调用对应的复合运算，按值返回 `B`，不改原操作数；不是 X26 直接以分量表达式构造结果的路径。左乘复用右乘，不另算。对 `a=(2,-4)`、`b=(1,3)`，静态参照：`+a=(2,-4)`、`-a=(-2,4)`、`a+b=(3,-1)`、`a-b=(1,-7)`，左右乘 `2` 均为 `(4,-8)`，`a/2=(1,-2)`。复合路径的对应结果写回原位、返回原左对象；有限分量乘零数值为零，不保证零的符号。`±0` 除数、NaN/Inf、非正规数、舍入和跨后端逐位一致性不由本片认证。

- [x] [`B B::operator+(const B&) const` L101–106](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L101)：复用 `+=`。
- [x] [`B B::operator-(const B&) const` L108–113](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L108)：复用 `-=`。
- [x] [`B B::operator*(float) const` L115–120](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L115)：复用 `*=`。
- [x] [`B B::operator/(float) const` L122–127](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L122)：复用 `/=`。
- [x] [`B dxlayer::operator*(float,const B&)` L129–132](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L129)：类内友元，经 `v * r` 转右乘；通过实参相关查找，不是成员。

## 06 比较（2）

- [x] [`bool B::operator==(const B&) const` L134–139](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L134)：按 `x` 后 `y` 短路合取 [X14 比较器](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/dxlcommon.hpp#L213)；普通有限值按绝对差与较小绝对值乘 `epsilon()` 比较，不是固定容差或逐位比较。等值 `(2,-4)` 对 `(2,-4)` 为真，只改 `y` 为 `-3` 则为假。
- [x] [`bool B::operator!=(const B&) const` L141–144](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L141)：取 `==` 的逻辑反，不重复定义判据。

## 直接边与实际缺证

- **同形共享，不合并归属。** [X26 值操作](methods-vector3-base.md)与[基类算术](methods-vector3-arithmetic.md#x26-definitions)提供相同的值／借用／回写／比较区分；上述指针取值、正号构造和二元实现路径分别留差异。X25 既有指针转换边证不算旧定义；X14 比较辅助、X36 前置声明、工厂、继承／转发、隐式成员、X07/X33 既审索引及数组快照均不重计。
- **生产选择与用法。** [X10 分支](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/Factories/factory.hpp#L12)及 [X12 包含/别名](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/Factories/xmfactory.hpp#L8)只证 `DIRECTXMATH` 分支的文本接线。[X33](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector2_xm.hpp#L15)公开继承 `B`；转发构造可接入基类，派生复制赋值显式调基类但返回派生引用，继承算术仍保留基类的返回类型。X07 经 [X02](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/dx9layercommon.hpp#L15)走 `D3DXVECTOR2` SDK 基类，不是 X25。
- **已定位表达式，未证实际绑定。** [网格](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/api_mesh3d.cpp#L619)有双标量构造、分量写入和零值赋值；[纹理目标](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.cpp#L559)有双标量构造和赋值；[顶点流打包](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw3dgeometrystreambuffer.cpp#L1045)有指针重释及向量赋值，不是 `B(const FLOAT*)`。这些点未定位到指针构造的生产调用；要判断重复读取首值的实际影响，仍需目标翻译单元有效宏/头版本、实际实例化/重载及传入调用链，也不能用这些边证认证 `sizeof`、对齐、偏移或 x86/x64 ABI。X33 [const 整数下标](methods-x19-x07-x33.md#x33-const-integer-evidence)仍留原组，不用相邻成员推断 `y` 合同。
- **候选与浮点证据。** `WpfGfxShape/Code` 定点查 `dxlayer`、`D3DXVECTOR2`、`vector2_base_t`、`vector2_t` 无命中；[C8](../../plans/m08-device/mapping.md)没有逐签名映射。下一次有明确授权的验收应按上述消费者追候选值与缓冲区交接，并核 SDK、布局及有效浮点设置；无同名入口不等于 `NotImplemented`，也不把源码差异记作已确认生产问题。

**结转边界。** X25 本地显式类体覆盖 20 条，不是正式组或模块分母。组仍 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`；物理账、Confirmed／NotImplemented 净增 0。组、X 子域、M08 及全局正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。[后续 X27](../../reviews/m01-av/index.md#m08-x27-next)另行结转；[X25–X27 共享普通合同与差异](methods-vector4-base.md#directxlayer-vector-base-common-contract)不重计本组。
