# M08 三维向量归一化

<a id="vector3-normalize-review"></a>

[权威结转](index.md#vector3-normalize-local) · [X08](checklist-005.md#x08-vector3-normalize) · [X20](checklist-006.md#x20-vector3-normalize) · [X34](checklist-006.md#x34-vector3-normalize)

## 定义与归属

仅审同形的零参数 `const` 成员 `normalize()`。键为原 fileId＋限定特化＋完整签名；两定义体均无本地条件编译分支，特化适用性由类型实参区分，不代表生产后端已绑定。

- [x] X08 [`dxlayer::vector3_t<dxapi::d3dx9> dxlayer::vector3_t<dxapi::d3dx9>::normalize() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector3_dx9.hpp#L99)，L99–105。
- [x] X34 [`dxlayer::vector3_t<dxapi::xmath> dxlayer::vector3_t<dxapi::xmath>::normalize() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L142)，L142–147。
- X20 [L50–51](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/vector3_t.hpp#L50) 的 `vector3_t<apiset> normalize() const` 只配对主模板声明，计 0。一个职责、两个特化定义；不再按调用点、共享边或目标架构计数。

## 输入、输出及共享边证

- **X08：** 建立局部向量 `out`，将 `&out` 和 `this` 传给 `D3DXVec3Normalize`，忽略 SDK 的返回指针，按值返回 `out`。其基类经 [X02 L15–20](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/dx9layercommon.hpp#L15) 别名为 `D3DXVECTOR3`。[D3DX SDK 合同](https://learn.microsoft.com/en-us/windows/win32/direct3d9/d3dxvec3normalize) 将源指针列为 const 输入，结果写入 `pOut`，并返回同一结果指针；该指针不穿出包装，不是 HRESULT。
- **X34：** `XMVector3Normalize(*this)` 按值返回 `XMVECTOR`，无 SDK 出参。输入转换由 [L211–216、L229–232](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L211) 从当前 `x/y/z` 构造 `XMFLOAT3` 再 `XMLoadFloat3`；返回经 [L32–38、L220–226](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L32) 用 `XMStoreFloat3` 取回三分量并构造返回向量，第四 lane 不进入包装值。X02、X34 的转换和 [X26 基类三分量](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L15) 只作边证，不另计。
- **调用侧：** 两成员均为 const，包装不写回源对象、不暴露调用者出参。[网格法线 L188–201](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/api_mesh3d.cpp#L188) 只是直接消费边：将归一化返回值赋给调用侧 `*pvec3Normal`，不等于归一化成员自身有出参；不审其相邻算术或消费者闭包。

## 静态判据与未决

- **普通有限非零向量：** 在长度计算不过流、不下溢为零的范围内，数学参照为 `u = v / ‖v‖₂`；结果三分量顺序不变、方向同向、长度约为 1，源分量不变。例如 `(2,-3,6)` 的参照为 `(2/7,-3/7,6/7)`，`(0,-5,0)` 为 `(0,-1,0)`。这是静态比较判据，不是观测值、逐位等价或正式容差。
- **零向量：** 两层包装都不测长度、不分流、无本地回退。[DirectXMath SDK 合同](https://learn.microsoft.com/en-us/windows/win32/api/directxmath/nf-directxmath-xmvector3normalize) 记载零长度返回零向量；上引 D3DX 文档未规定零长度结果。仅能确认包装向各自 SDK 转交，不能断言两个后端的零结果相同或不同。
- **留证：** 实际 SDK 版本／有效后端、ABI 和候选映射未闭；D3DX 零输入行为、特殊浮点输入的跨后端一致性及任何运行结果均 `NeedsEvidence`。不扩大到长度、点积、叉积或其他定义；组仍 `PendingExpansion`，方法分母 `Unknown / MethodInventoryIncomplete`，正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。
