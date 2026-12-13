# M08 X08／X34 三维后端整组覆盖

<a id="vector3-backend-static-closure"></a>

分别对 [X08 172 行](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector3_dx9.hpp) 与 [X34 234 行](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector3_xm.hpp) 的类体分项反查；主模板 X20 和基类 X26 不迁入。

| 本地方法集合 | X08 | X34 | 旧证 |
| --- | ---: | ---: | --- |
| 四种索引及数组快照 | 5 | 5 | [读写分流](methods-vector34-index-array.md) |
| 指针、`std::array` 与 C 数组包围盒 | 3 | 3 | [包围盒](methods-vector3-bounding-box.md) |
| 归一化、长度平方、dot、cross | 4 | 4 | [归一化](methods-vector3-normalize.md)／[长度和积](index.md#vector3-length-products-local) |
| 构造、赋值、`create` 与 SDK 表示 | 3 | 12 | [值交接](methods-vector3-value-transfer.md) |
| 派生算术（含左乘非成员友元） | 0 | 6 | [算术](methods-vector3-arithmetic.md) |
| 合计 | 15 | 30 | 原有键，不重计 |

X08 包围盒将原指针、转成 `DWORD` 的计数与步长移交 SDK，非 `D3D_OK` 抛包装异常；X34 先复制连续范围到局部 `XMFLOAT3` 数组，再向 XM 传步长并用中心/半径形成端点，两条路径不作等价承诺。X34 派生算术的返回/回写类型与继承基类区分，无额外本地比较体。`#pragma region`、包含及隐式或继承成员都不加键；无本地条件尾体。两原组源码差集空，SDK 输入边界、有效布局/浮点及验收仍留待证。
