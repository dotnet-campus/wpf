# M08 X04/X30 求逆、行列式与分解（有限静态）

<a id="matrix-inverse-review"></a>

[X04 原组](checklist-005.md#x04-matrix-backends)／[物理键](../../inventory/m08-device/files-003.md#L50) · [X30 原组](checklist-006.md#x30-matrix-backends)／[物理键](../../inventory/m08-device/files-003.md#L76) · [权威账](index.md#matrix-inverse-local)。每个后端格对应一个 fileId＋`matrix_t` 特化＋签名键；四个成员均为 `inline`、`const`，无原地矩阵回写。状态 `SourceLocated / Reviewed`，`mapping=NeedsEvidence`。

| 普通图形合同 | X04 · D3DX9 | X30 · XMath |
|---|---|---|
| `decompose() const` → 按值 `(scale: V3, rotation: Q, translation: V3)` | [L86–99][d86] SDK 向三个包装局部量写入，只有 `S_OK` 才返回元组；其他 HRESULT 抛 `dxlayer_exception(hresult(hResult))`，不发布元组。 | [L134–143][m134] SDK 输出到三个未显式初始化的 `XMVECTOR`；不检查 `XMMatrixDecompose` 的布尔结果，无条件转换并构造元组。不能凭返回元组或未抛异常认定成功；失败时各输出是否已写入、能否使用待有效 SDK 证据。 |
| `float determinant() const` | [L102–105][d102] 直接返回 `D3DXMatrixDeterminant(this)`。 | [L146–150][m146] 取 `XMMatrixDeterminant(*this)` 的 X 通道。 |
| `inverse(__out float& determinant) const` → 按值 `M` | [L108–118][d108] 将局部矩阵和调用方标量的地址交给 `D3DXMatrixInverse`；返回空指针时抛 `dxlayer_exception(dxerror())`，不发布矩阵。包装不预置／回滚标量，失败前 SDK 是否写标量未证。 | [L155–168][m155] 先求逆至局部值、再将 SDK 行列式向量的 X 通道写到调用方标量；`determinant == 0` 时抛相同类型的通用 DX 层错误，标量已写回，矩阵不返回。无容差或矩阵无穷检查。 |
| `inverse() const` → 按值 `M` | [L121–131][d121] 给行列式参数传 `nullptr`；仍以 SDK 返回空指针为失败并抛通用 DX 层错误，不发布矩阵。 | [L170–180][m170] 给行列式参数传 `nullptr`；以 `XMMatrixIsInfinite(inv)` 为失败并抛通用 DX 层错误，不发布矩阵。没有显式行列式、NaN 或全有限检查；不能把两个重载的拒绝条件视为等价。 |

**表示与直接边（不计键）。** `M`／`V3`／`Q` 分别为各后端矩阵、三维向量、四元数特化。X04 通过指针传递矩阵与输出；X30 通过[矩阵加载／存储][mconv]交接 `XMMATRIX`，分解的 `V3`／`Q` 转换分别走 [X34][vconv]／[X31][qconv]，取三／四分量。[X16][i35] 仅四条声明。[GetDeterminant3D][det]转发完整矩阵行列式；[CBaseMatrix::Invert][base] 与 [CMILMatrix::Invert][mil] 用无参逆，正常返回才回写；捕获 `dxlayer_exception` 后返回 `FALSE`，该异常路径不执行回写。[网格光照调用][mesh]丢弃分解元组，以是否捕获该异常判定分解；其后的 `vec3Scale` 并非由该元组赋值，且无参逆不在该捕获范围内。以上均不证明生产后端绑定。

**未运行判据。** 对有限、良态的缩放／旋转／平移矩阵，核行列式（例如三轴缩放 2／3／4 时为 24）、两侧逆乘近似单位阵、带输出逆的标量与单独行列式一致；用分解结果按相同约定重组验证，`q` 与 `-q` 按同一旋转处理。另以普通零轴缩放核奇异逆的各自错误信号、调用方标量与目标矩阵的状态；分解另用 SDK 判为失败的非 SRT 输入核状态，不假定奇异与分解失败等价。失败时 SDK 写入范围、近奇异与非有限值行为、生产绑定、SDK／ABI 和候选等价均待证。

**候选待证（各键归原组）。** 在 `WpfGfxShape/Code` 限定搜索 `Invert`／`Inverse`／`Decompose`／`Determinant`／`GetDeterminant` 方法调用；[候选变换状态][candidate]只见 `worldView.GetDeterminant() < 0f` 用于法线伴随矩阵符号，不是完整标量合同等价证据；`Matrix3x2.Invert` 的三处命中不是 4×4 逆，未定位对应的 4×4 求逆或分解调用。不据此判缺实现。后续按实际绑定追踪 4×4 候选及其错误／输出约定，并取有效 SDK 的失败写入证据。

**逐签名静态交付（勾选不代表等价或通过）。**

- [x] X04 `decompose() const` → [L86–99][d86]
- [x] X04 `determinant() const` → [L102–105][d102]
- [x] X04 `inverse(float&) const` → [L108–118][d108]
- [x] X04 `inverse() const` → [L121–131][d121]
- [x] X30 `decompose() const` → [L134–143][m134]
- [x] X30 `determinant() const` → [L146–150][m146]
- [x] X30 `inverse(float&) const` → [L155–168][m155]
- [x] X30 `inverse() const` → [L170–180][m170]

**计数。** X04 4、X30 4（各 1 分解＋1 行列式＋2 求逆），合计 **8**；与矩阵复合／值操作 49 键、相机／投影 8 键不重叠。声明、SDK、分支、转换和调用边不另计；两组仍 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

[d86]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L86-L99
[d102]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L102-L105
[d108]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L108-L118
[d121]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L121-L131
[m134]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L134-L143
[m146]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L146-L150
[m155]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L155-L168
[m170]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L170-L180
[mconv]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L45-L92
[vconv]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L36-L38
[qconv]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/quaternion_xm.hpp#L33-L37
[i35]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/matrix_t.hpp#L35-L43
[det]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/common/BaseMatrix.h#L133-L136
[base]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/common/BaseMatrix.cpp#L478-L494
[mil]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/common/MILMatrix.cpp#L63-L77
[mesh]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/api_mesh3d.cpp#L349-L376
[candidate]: ../../../../Code/WpfGfxShape/Core/Direct3D9TransformState.cs#L177-L183
