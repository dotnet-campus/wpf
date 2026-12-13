# M08 X04／X30 矩阵后端整组覆盖

<a id="matrix-backends-static-closure"></a>

[原矩阵后端逐签名](methods-matrix-backends.md#matrix-backends-review)、[相机/投影](methods-matrix-camera-projection.md#matrix-camera-projection-review)、[求逆/行列式/分解](methods-matrix-inverse.md#matrix-inverse-review)按各自物理键反查两个类的全文件边界。X16 声明与 X23 基类不补作后端定义。

| 原组 | 已审正文并集与差异 |
| --- | --- |
| X04 | [340 行](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/matrix_dx9.hpp)，22＋4＋4＝30。保留本地按值 `set` 与顺序交换 16 项的 `swap`；SDK 行列式、求逆及失败检查的出参约定留原键。默认值走 SDK，不套另一后端构造。 |
| X30 | [300 行](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/matrix_xm.hpp)，27＋4＋4＝35。表示转换及构造走 XM，尾部 `reset_to_identity` 所用 `set` 是基类，不虚列本地 swap。矩阵乘法接后端基类右参、与 X16 主模板声明不同；求逆行列式写回与失败门槛按既审 XM 合同。 |

逐类覆盖含条件/pragma、静态支持和各 API 接线，无未审尾体；65 个普通旧键不重计。保留视图/投影布局、奇异判定和实际 SDK 绑定待证，不作数值等价或正式通过结论。
