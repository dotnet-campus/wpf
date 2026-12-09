# M08 X04/X30 相机与投影（有限静态）

<a id="matrix-camera-projection-review"></a>

[X04 原组](checklist-005.md#x04-matrix-backends)／[物理键](../../inventory/m08-device/files-003.md#L50) · [X30 原组](checklist-006.md#x30-matrix-backends)／[物理键](../../inventory/m08-device/files-003.md#L76) · [权威账](index.md#matrix-camera-projection-local)。每格为一个 fileId＋特化＋签名键；`M`、`V3` 分别为该列后端的 `matrix_t`、`vector3_t` 特化。均为 `inline static M`，按值返回。状态 `SourceLocated / Reviewed`，`mapping=NeedsEvidence`。

| 普通图形合同 | X04 · D3DX9 | X30 · XMath |
|---|---|---|
| 右手正交投影 | [L233–239][d233] `get_ortho_rh(float w, float h, float zn, float zf)` → `D3DXMatrixOrthoRH(&result, w, h, zn, zf)`。 | [L240–243][m240] `get_ortho_rh(float viewWidth, float viewHeight, float nearZ, float farZ)` → `XMMatrixOrthographicRH(viewWidth, viewHeight, nearZ, farZ)`。 |
| 右手视图 | [L242–251][d242] `get_lookat_rh(const V3& eye, const V3& at, const V3& up)` → `D3DXMatrixLookAtRH(&result, &eye, &at, &up)`。 | [L246–252][m246] 同签名 → `XMMatrixLookAtRH(eye, at, up)`。 |
| 左手视图 | [L254–263][d254] `get_lookat_lh(const V3& eye, const V3& at, const V3& up)` → `D3DXMatrixLookAtLH(&result, &eye, &at, &up)`。 | [L255–261][m255] 同签名 → `XMMatrixLookAtLH(eye, at, up)`。 |
| 左手垂直视场透视投影 | [L266–272][d266] `get_perspective_fov_lh(float fov_y, float aspect, float zn, float zf)` → `D3DXMatrixPerspectiveFovLH(&result, fov_y, aspect, zn, zf)`。 | [L264–267][m264] 同签名 → `XMMatrixPerspectiveFovLH(fov_y, aspect, zn, zf)`。 |

**共同点与差异。** 参数原序透传；`at` 是目标点，包装不把它当方向向量另加 `eye`。包装不做归一化、投影单位换算、近远面交换或显式转置，也无本地输入分流。X04 把 SDK 输出写入局部 `result`，不消费 SDK 返回指针；视图输入走地址。X30 视图输入经 [X34 `XMVECTOR` 转换][v211]（`XMFLOAT3` 后 `XMLoadFloat3`），SDK 返回矩阵经[既有构造][m45]（`XMStoreFloat4x4` 后逐项存储）转成包装值。这些转换不产生新键。

**直接边与判据。** [X16 接口 L74–90][i74] 是四条通用声明，不是本体。[正交相机][ortho]由宽度和宽高比得高度后调用 RH 正交；它和[透视相机视图][persp]都在调用层以位置加观察方向得到目标点，随后另接相机逆变换。[透视相机投影][persp-project]按水平 FoV 自行写矩阵，不调用这里的 LH 垂直 FoV 包装；不得用视图调用证明该投影入口已绑定。普通输入的未运行判据：取非轴对齐 `eye/at`、非平行 `up`，核眼点映至视图原点及 RH/LH 前向符号；取非方形正交尺寸或非 1 的透视宽高比，分别核宽高无对调、近远面深度与透视除法，LH 垂直 FoV 不同于水平 FoV。实际 SDK、生产绑定、布局／ABI、相机组合约定、浮点与退化输入（重合眼点与目标、共线 up、零跨度或同近远面）和候选等价仍待证。

**计数。** X04 4（2 视图＋2 投影），X30 4（2＋2），共 **8** 个本地显式定义，与前包 49 键不重叠。声明、SDK、调用方和表示转换均净增 0；逆／行列式／分解不计本包。两组仍 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

[d233]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L233-L239
[d242]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L242-L251
[d254]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L254-L263
[d266]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp#L266-L272
[m240]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L240-L243
[m246]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L246-L252
[m255]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L255-L261
[m264]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L264-L267
[m45]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp#L45
[v211]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp#L211-L216
[i74]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/matrix_t.hpp#L74-L90
[ortho]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/orthographiccamera.cpp#L60-L105
[persp]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/perspectivecamera.cpp#L111-L124
[persp-project]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/perspectivecamera.cpp#L49-L89
