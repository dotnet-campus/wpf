# M08 三维／四维向量分量访问与定长数组转换

<a id="vector34-index-array-review"></a>

[权威结转](index.md#vector34-index-array-local) · [X20](checklist-006.md#x20-vector34-index-array) · [X21](checklist-006.md#x21-vector34-index-array) · [X08](checklist-005.md#x08-vector34-index-array) · [X09](checklist-005.md#x09-vector34-index-array) · [X34](checklist-006.md#x34-vector34-index-array) · [X35](checklist-006.md#x35-vector34-index-array)

单一同形职责片。键为原 fileId＋限定特化＋下列完整签名；行号用于定位。四个类显式特化内的这些定义没有各自的条件编译分支，适用后端见类型实参；[工厂宏与有效配置待证](index.md#x10-factory-support-local)。未复看二维本体；构造、赋值、算术、其他转换及完整基类均未结转。

<a id="interface-pairings"></a>
## 接口配对（不计定义）

- [X20 `dxlayer::vector3_t<apiset>`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/vector3_t.hpp#L38)：L39 `float& operator[](axis_3d axis)`、L42 `float operator[](axis_3d axis) const`、L45 `float& operator[](int index)`、L48 `float operator[](int index) const`、L80 `operator const std::array<float, 3>() const`，逐项配 X08/X34。
- [X21 `dxlayer::vector4_t<apiset>`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/vector4_t.hpp#L26)：L27 `float& operator[](axis_4d axis)`、L30 `float operator[](axis_4d axis) const`、L33 `float& operator[](int index)`、L36 `float operator[](int index) const`、L39 `operator const std::array<float, 4>() const`，逐项配 X09/X35。两组主模板声明均不提供这些方法体。

<a id="x08-definitions"></a>
## X08 · `dxlayer::vector3_t<dxapi::d3dx9>`

- [x] [L47–63](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector3_dx9.hpp#L47) `float& operator[](axis_3d axis)`：`X/Y/Z` 分别引用原 `x/y/z`。
- [x] [L66–82](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector3_dx9.hpp#L66) `float operator[](axis_3d axis) const`：同分量，按值。
- [x] [L85–88](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector3_dx9.hpp#L85) `float& operator[](int index)`：转轴，直接返回非 const 轴重载的引用。
- [x] [L91–96](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector3_dx9.hpp#L91) `float operator[](int index) const`：转轴，调用本类 const 轴重载，返回 `auto` 值。
- [x] [L167–170](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector3_dx9.hpp#L167) `operator const std::array<float, 3>() const`：按 `{x,y,z}` 返回数组值。

<a id="x09-definitions"></a>
## X09 · `dxlayer::vector4_t<dxapi::d3dx9>`

- [x] [L37–57](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector4_dx9.hpp#L37) `float& operator[](axis_4d axis)`：`X/Y/Z/W` 分别引用原 `x/y/z/w`。
- [x] [L60–80](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector4_dx9.hpp#L60) `float operator[](axis_4d axis) const`：同分量，按值。
- [x] [L83–87](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector4_dx9.hpp#L83) `float& operator[](int index)`：转轴，经 `auto&` 保留非 const 轴重载的引用。
- [x] [L90–94](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector4_dx9.hpp#L90) `float operator[](int index) const`：转轴，调用本类 const 轴重载，返回 `auto` 值。
- [x] [L97–100](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector4_dx9.hpp#L97) `operator const std::array<float, 4>() const`：按 `{x,y,z,w}` 返回数组值。

<a id="x34-definitions"></a>
## X34 · `dxlayer::vector3_t<dxapi::xmath>`

- [x] [L55–72](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L55) `float& operator[](axis_3d axis)`：`X/Y/Z` 分别引用原 `x/y/z`。
- [x] [L75–91](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L75) `float operator[](axis_3d axis) const`：同分量，按值。
- [x] [L95–98](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L95) `float& operator[](int index)`：转轴，直接返回非 const 轴重载的引用。
- [x] [L101–106](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L101) `float operator[](int index) const`：有本地成员定义，转轴后返回 const 轴重载的 `auto` 值；不走基类指针转换。
- [x] [L206–209](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L206) `operator const std::array<float, 3>() const`：按 `{x,y,z}` 返回数组值；不是 XMVECTOR 转换。

<a id="x35-definitions"></a>
## X35 · `dxlayer::vector4_t<dxapi::xmath>`

- [x] [L39–59](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector4_xm.hpp#L39) `float& operator[](axis_4d axis)`：`X/Y/Z/W` 分别引用原 `x/y/z/w`。
- [x] [L62–82](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector4_xm.hpp#L62) `float operator[](axis_4d axis) const`：同分量，按值。
- [x] [L85–89](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector4_xm.hpp#L85) `float& operator[](int index)`：转轴，经 `auto&` 保留非 const 轴重载的引用。
- [x] [L92–96](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector4_xm.hpp#L92) `float operator[](int index) const`：有本地成员定义，转轴后返回 const 轴重载的 `auto` 值；不走基类指针转换。
- [x] [L108–111](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector4_xm.hpp#L108) `operator const std::array<float, 4>() const`：按 `{x,y,z,w}` 返回数组值；不是 XMFLOAT4 转换。

## 共用静态合同及待证

- **分量和值类别：** [X14 作用域枚举](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/dxlcommon.hpp#L62)依次为 `0/1/2[/3]`。以互异的 `(2,-3,5)`／`(2,-3,5,-7)` 判读：各轴和整数读取同一对应值；分别从同值对象向每个可写引用赋 `11`，只改该分量，其余不动。引用依附原对象存储；const 两种索引均为 `float` 纯右值，不是引用。四个特化的整数成员都显式转轴，不通过指针或基类的索引。未列举轴及整数转到未列举轴时，只记静态默认分流：[X14 `terminate()` → `check(false)` → `std::terminate()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/dxlcommon.hpp#L175)，无默认分量返回；不执行。
- **快照与布局：** 转换返回 `const std::array<float,N>` 对象值，顺序 `[2,-3,5]`／`[2,-3,5,-7]`；后改源分量不改已返回数组。此为元素顺序，不是对象的二进制重解释。D3DX9 继承 [X02 的 `D3DXVECTOR3/4` 基类别名](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/dx9layercommon.hpp#L19)；DirectXMath 继承 [X26 `float x,y,z`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector3_base_t.hpp#L15)／[X27 `FLOAT x,y,z,w`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L16)。这些只作成员来源边证，不结转基类定义，不能证明 SDK 布局、偏移、对齐、大小或实际 ABI。上述均为静态事实及判据，不是运行结果。
- **消费者／候选：** 原生 `core` 文本定位到 `api_mesh3d.h` 的 `dxlayer::vector3` 顶点／法线及 `HwRenderStateManager.h` 的 `dxlayer::vector4` shader 常量表，仅为类型边；未证实本片重载被绑定。`WpfGfxShape/Code` 搜索 `dxlayer`、`D3DXVECTOR3/4`、`vector3_t/4_t`、`axis_3d/4d`、`invalid_index_assert` 无命中；`Vector3/4` 搜索定位 `Direct3D9GeometryRenderer` 的顶点流和 `Direct3D9Device` 的 shader 常量，不证明逐分量索引或数组转换等价。所有签名候选映射保持 `NeedsEvidence`；后续沿这些消费者核对具体表达式、有效后端与 SDK 布局证据，再决定映射。不判 `NotImplemented`。

四格 `NotRun`；`Stage3=GlobalLocked`。只交付本职责片，原组仍 `PendingExpansion`，正式门不动。
