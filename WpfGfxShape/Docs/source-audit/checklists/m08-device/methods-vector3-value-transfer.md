# M08 三维向量值的构造、复制与表示交接

<a id="vector3-value-transfer-review"></a>

[权威结转](index.md#vector3-value-transfer-local) · [X20](checklist-006.md#x20-vector3-value-transfer) · [X08](checklist-005.md#x08-vector3-value-transfer) · [X34](checklist-006.md#x34-vector3-value-transfer)

## 本包定义键

键为原物理 fileId＋所在限定类型＋签名；下列 `V` 按小节替换，`Base` 为该行所属类型的 `base_t`。同一模板体按定义计一次，不按实参、调用、委托路径或架构拆键；定义体无本地条件编译分支，特化不证明生产绑定。

### X20：`dxlayer::vector3_t<apiset>`（2）

- [x] [`template<typename... Args> V::vector3_t(Args&&...)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/vector3_t.hpp#L22)，L22–27：将实参转发给依赖基类；默认、分量及指针能力取决于匹配的基类构造，不是各自显式包装定义。
- [x] [`template<typename T> static V V::create(const T&)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/vector3_t.hpp#L31)，L31–35：按 `X/Y/Z` 次序构造值。

### X08：`dxlayer::vector3_t<dxapi::d3dx9>`（3）

- [x] [`template<typename... Args> V::vector3_t(Args&&...)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector3_dx9.hpp#L25)，L25–29：转发给 `D3DXVECTOR3`；本地未加初值、输入检查或指针保存逻辑。
- [x] [`V& V::operator=(const V&)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector3_dx9.hpp#L31)，L31–35：调用基类赋值，返回目标 `*this` 的引用。
- [x] [`template<typename T> static V V::create(const T&)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector3_dx9.hpp#L39)，L39–43：取大写 `X/Y/Z` 构造独立值。

X20 没有显式复制构造或赋值体；X08 没有显式复制构造体，也没有单列的 SDK 值构造／转换体。不要把转发模板当成复制特殊成员，或假定所有 cv／值类别都选同一重载。X08 的 SDK 基类引用或指针交接来自公开继承与 [X02 L15–20](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/dx9layercommon.hpp#L15) 的类型别名，非新定义。X08 默认值、指针/分量构造、自赋值细节与实际重载绑定须由有效 SDK 证实；不套用 X26 的零初始化。

### X34：`dxlayer::vector3_t<dxapi::xmath>`（12）

- [x] [`V::vector3_t()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L26)：调用基类默认构造，三分量为零。
- [x] [`V::vector3_t(const Base&)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L27)：调用基类复制构造。
- [x] [`V::vector3_t(const V&)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L28)：显式按 `v.x/v.y/v.z` 调基类三分量构造；与 `const Base&` 是不同签名。
- [x] [`V::vector3_t(FLOAT*)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L29)：传给基类的 `const FLOAT*` 构造；上层参数指向非 const `FLOAT`，但这条路径只读。
- [x] [`V::vector3_t(FLOAT, FLOAT, FLOAT)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L30)：按顺序初始化 `x/y/z`。
- [x] [`V::vector3_t(const DirectX::XMFLOAT3&)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L32)，L32–34：取 `x/y/z`，委托三分量构造。
- [x] [`V::vector3_t(const DirectX::XMVECTOR&)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L36)，L36–38：经 `make_xmfloat3` 委托上一构造；第四 lane 不进入包装值。
- [x] [`V& V::operator=(const V&)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L40)，L40–44：调用基类赋值，回写目标三分量并返目标引用。
- [x] [`template<typename T> static V V::create(const T&)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L48)，L48–52：取 `source.X/Y/Z` 并委托三分量构造，不要求或读取小写字段。
- [x] [`V::operator DirectX::XMVECTOR() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L211)，L211–216：先构造局部 `XMFLOAT3`，再 `XMLoadFloat3`，返回 SDK 值而非局部对象地址。
- [x] [`static DirectX::XMFLOAT3 V::make_xmfloat3(const DirectX::XMVECTOR&)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L220)，L220–226：私有辅助，`XMStoreFloat3` 写局部对象后按值返回；不是额外的公开构造重载。
- [x] [`V::operator const DirectX::XMFLOAT3() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L229)，L229–232：用当前三分量构造 SDK 值；既不借出存储也不写回。

## 直接边与静态判据

- **X26 仅边证，定义键仍属原组。** [`dxlayer::basetypes<dxapi::xmath>::vector3_base_t` L18–30](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L18) 含 `float x/y/z`；默认构造置零，`const FLOAT*` 构造读取三项并不保留指针，另有三标量构造及按三分量委托的复制构造。[赋值 L85–92](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L85) 逐分量写目标、返回目标；常规自赋值对该本地实现不改变分量。[两种指针转换 L35–43](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L35) 返回 `&x`，可写性随重载；这是随对象寿命的借用而非快照，可写版本写入所指成员会改对象。仅凭 `&x` 不证明三成员可作为数组遍历或与 SDK ABI 相同。
- **输入前提与独立值。** X34 指针构造要求输入指向至少三个连续且可读的 `FLOAT` 元素，包装和基类均不检查空、长度或有效性；指针仅在构造时读取，不回写。三层 `create` 都要求 const 源可读取大写 `X/Y/Z` 且能匹配目标构造。以普通有限 `(2,-3,6)` 为静态参照：X34 从分量、有效指针、源字段、基类值或 SDK 值构造应保留顺序；复制后改源不应影响副本，赋值应替换目标三分量、不修改独立源。SDK 装载和存储只据本地代码核三分量及方向；不承诺装载出的第四 lane 取值、逐位往返、特殊浮点一致性或寄存器／调用 ABI。以上不是运行结果。
- **去重。** [归一化边证](methods-vector3-normalize.md#vector3-normalize-review)曾披露 X34 两个 SDK 参数构造、两个 SDK 输出转换及私有辅助，明确不另计；本包把这五个物理定义各登记一次。[包围盒](methods-vector3-bounding-box.md#vector3-bounding-box-review)和[长度与积](index.md#vector3-length-products-local)的适配引用不再计。已结转的索引、`std::array` 快照、包围盒、归一化、长度与积均不重开；X02 别名、X26 直接边、SDK 定义、隐式特殊成员、使用点、未核算术／比较均不计。

## 未决

有效后端、SDK 头版本、ABI、实例化与候选映射，以及 D3DX 默认值与 SDK 复制细节待证。局部静态交付不是组关闭；原组仍 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
