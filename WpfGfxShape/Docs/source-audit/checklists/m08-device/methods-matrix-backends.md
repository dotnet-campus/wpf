# M08 X04/X30 矩阵复合与值操作（有限静态）

<a id="matrix-backends-review"></a>

[X04 原组](checklist-005.md#x04-matrix-backends)／[原队列](../../plans/m08-device/queue-002.md#L31) · [X30 原组](checklist-006.md#x30-matrix-backends)／[原队列](../../plans/m08-device/queue-002.md#L57) · [权威账](index.md#matrix-backends-local)。物理定义键为 fileId＋特化域＋签名；各表格以定义起始行定位，同格分号分隔不同键。`M` 为所在列表的 `dxlayer::matrix_t<dxapi::d3dx9>` 或 `dxlayer::matrix_t<dxapi::xmath>`，`B` 为其 `base_t`，`V3`、`Q` 为同后端的 `vector3_t`、`quaternion_t`；省略 `inline`。下列仅为 `SourceLocated / Reviewed` 静态记录，`mapping=NeedsEvidence`，非正式方法分母。

| 合同 | X04 · D3DX9（22） | X30 · XMath（27） |
|---|---|---|
| 构造与表示 | [L28][d28] `M(Args&&...)`（模板一键，完美转发基类）；[L34][d34] `M(const M&)`（复制 16 项）。 | [L27][m27] `M()`；[L28][m28] `M(const B&)`；[L29][m29] `M(const D3DMATRIX&)`；[L30][m30] `M(const FLOAT*)`；[L31][m31] `M(FLOAT × 16)`；[L42][m42] `M(const M&)`；[L43][m43] `M(const M*)`（解引用后转发，本层无空指针检查）；[L45][m45] `M(const DirectX::XMMATRIX&)`（`XMStoreFloat4x4` 后逐项入值）；[L76][m76] `operator DirectX::XMMATRIX() const`（经 `XMFLOAT4X4` 调 `XMLoadFloat4x4`）；[L83][m83] `operator const DirectX::XMFLOAT4X4() const`（四行 16 项独立值）。往返源码无显式转置。 |
| 值交接与访问 | [L58][d58] `M operator=(const M&)`（调用 `set`，按值返回）；[L64][d64] `const vector4_t<dxapi::d3dx9> operator[](int) const`（0–3 返回行值，其他转诊断）；[L308][d308] `M& set(M)`（按值接收、交换后返左值引用）；[L315][d315] `static void swap(M&, M&)`（交换 16 项）。 | 无本地显式复制赋值、行访问或 `set` 定义；为继承／隐式边，不计新键。 |
| 矩阵乘法 | [L134][d134] `M multiply_by(const M&) const`（`D3DXMatrixMultiply(&out, this, &rhs)`，独立输出按值返回）；[L143][d143] `M operator*(const M&) const`（转到 `multiply_by`）。未定义本地矩阵 `operator*=`。 | [L98][m98] `M& operator*=(const B&)`（先求 `*this * mat`，赋回并返左值引用）；[L108][m108] `M operator*(const B&) const`（转到 `multiply_by`，由右操作数的 `const B&` 隐式构造特化临时值）；[L185][m185] `M multiply_by(const M&) const`（`XMMatrixMultiply(*this, rhs)`，按值转回特化）。 |
| 标量乘法 | [L149][d149] `M operator*(float) const`（限定调用基类版本）；[L154][d154] `friend M operator*(float, const M&)`（转右乘）。 | [L117][m117] `M operator*(FLOAT) const`（复制后限定调用基类逐项 `*=`，按值转回）；[L123][m123] `friend M operator*(FLOAT, const M&)`（转右乘）。 |
| 乘积转置与转置 | [L161][d161] `M multiply_transpose(const M&) const` → `D3DXMatrixMultiplyTranspose(&out, this, &rhs)`；[L170][d170] `M transpose() const` → `D3DXMatrixTranspose(&out, this)`。 | [L192][m192] `M multiply_transpose(const M&) const` → `XMMatrixMultiplyTranspose(*this, rhs)`；[L198][m198] `M transpose() const` → `XMMatrixTranspose(*this)`。 |
| 基本变换构造 | 均为 `static M`： [L179][d179] `rotation_axis(const V3&, float)` → `D3DXMatrixRotationAxis`；[L188][d188] `get_rotation_x(float)` → `D3DXMatrixRotationX`；[L197][d197] `get_rotation_y(float)` → `D3DXMatrixRotationY`；[L206][d206] `get_rotation_z(float)` → `D3DXMatrixRotationZ`；[L215][d215] `get_scaling(float,float,float)` → `D3DXMatrixScaling`；[L224][d224] `get_translation(float,float,float)` → `D3DXMatrixTranslation`；[L296][d296] `make_rotation(const Q&)` → `D3DXMatrixRotationQuaternion`。SDK 写局部矩阵，包装按值返回。 | 均为 `static M`： [L204][m204] `rotation_axis(const V3&, float)` → `XMMatrixRotationAxis`；[L210][m210] `get_rotation_x(float)` → `XMMatrixRotationX`；[L216][m216] `get_rotation_y(float)` → `XMMatrixRotationY`；[L222][m222] `get_rotation_z(float)` → `XMMatrixRotationZ`；[L228][m228] `get_scaling(float,float,float)` → `XMMatrixScaling`；[L234][m234] `get_translation(float,float,float)` → `XMMatrixTranslation`；[L293][m293] `make_rotation(const Q&)` → `XMMatrixRotationQuaternion`。SDK 矩阵结果转换成特化值。 |
| 单位矩阵 | [L275][d275] `static M get_identity()` → `D3DXMatrixIdentity`；[L284][d284] `void reset_to_identity()` → 本地 `set(get_identity())`；[L290][d290] `bool is_identity() const` → `D3DXMatrixIsIdentity` 的布尔化。 | [L272][m272] `static M get_identity()` → `XMMatrixIdentity`；[L278][m278] `void reset_to_identity()` → X23 `set(get_identity())`；[L285][m285] `bool is_identity() const` → `XMMatrixIsIdentity`。 |

**共享判据与实证边界。** 两边按 `this` 在左、`rhs` 在右向 SDK 传参；普通乘法不调转置入口，乘积转置也没有交换传参。按值路径不在包装内回写输入；X30 矩阵 `*=` 先取得乘积再赋回，`m *= m` 的包装表达式不先覆盖左值。X30 定义同名矩阵 `*=`，遮蔽 X23 基类标量 `*=` 的普通成员查找；本地标量 `operator*` 显式限定调用基类，不把这两路视为同一键。X04 原地乘法留 [X02 的 D3DXMATRIX 别名][x02]到实际 SDK 的证据，不登记本地定义或推断 SDK 别名行为。`A*B` 与 `B*A` 用非交换矩阵区分、`multiply_transpose` 与乘积后转置对照，均仅为未运行判据；存储顺序与 SDK 参数顺序不单独证明生产的向量约定或变换应用顺序。

[X16 接口][x16] 仅作声明对照：其矩阵 `operator*` 右参是 `const M&`，不同于 X30 本地的 `const B&`，泛型构造不纳入本包。[X23](methods-matrix-base.md#x23-matrix-base-review) 的行访问、赋值、`set`、标量回写与构造不重计。两特化所列本体无本地条件分支；实际翻译单元、有效 SDK 和重载绑定、布局／ABI、浮点和退化输入、候选等价均待证。SDK 调用、隐式成员、模板实例、声明与直接边计 0。逆／行列式／分解及相机／投影均留原组，不计本包。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

[d28]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L28
[d34]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L34
[d58]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L58
[d64]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L64
[d134]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L134
[d143]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L143
[d149]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L149
[d154]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L154
[d161]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L161
[d170]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L170
[d179]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L179
[d188]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L188
[d197]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L197
[d206]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L206
[d215]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L215
[d224]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L224
[d275]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L275
[d284]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L284
[d290]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L290
[d296]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L296
[d308]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L308
[d315]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L315
[m27]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L27
[m28]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L28
[m29]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L29
[m30]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L30
[m31]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L31
[m42]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L42
[m43]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L43
[m45]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L45
[m76]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L76
[m83]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L83
[m98]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L98
[m108]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L108
[m117]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L117
[m123]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L123
[m185]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L185
[m192]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L192
[m198]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L198
[m204]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L204
[m210]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L210
[m216]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L216
[m222]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L222
[m228]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L228
[m234]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L234
[m272]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L272
[m278]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L278
[m285]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L285
[m293]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L293
[x02]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/dx9layercommon.hpp#L22
[x16]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/matrix_t.hpp#L45
