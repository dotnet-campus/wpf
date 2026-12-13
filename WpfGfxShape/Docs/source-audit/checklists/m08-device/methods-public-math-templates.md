# M08 矩阵与向量公共模板：声明／定义归属

<a id="public-math-templates-review"></a>

[权威账](index.md#public-math-templates-local) · [X16](checklist-006.md#x16-matrix-template) · [X19](checklist-006.md#x19-vector2-index-array) · [X20](checklist-006.md#x20-vector3-value-transfer) · [X21](checklist-006.md#x21-vector34-index-array) · [物理表](../../inventory/m08-device/files-003.md#L62)

唯一串行包：先核 X16，合入同形公共向量头中尚未登记的 X19／X21 转发定义；X20 是直接包含的同类头，既有签名只回链。本包不合并物理组、类型键或正式门。实读 [X16 L1–113][m]、[X19 L1–45][v2]、[X20 L1–84][v3]、[X21 L1–44][v4]；四头均有 .NET Foundation／MIT 源头声明，`#pragma once`，未见方法体内本地条件分支或生成标记。仅据本次核读，不改变来源分类或推断实际实例化。

## 实际定义与共同合同

- [x] X16 · `dxlayer::matrix_t<apiset>` · [`template<typename... Args> inline matrix_t(Args&&... args)` L26–30][mctor]：原序转发给 `basetypes<apiset>::matrix_base_t` 的基类构造；没有独立的单位矩阵初始化、行列重排或元素检查。
- [x] X19 · `dxlayer::vector2_t<apiset>` · [`template<typename... Args> vector2_t(Args&&... args)` L22–27][v2ctor]：原序转发给 `basetypes<apiset>::vector2_base_t`；没有本地分量读取、复制约束或索引判定。
- [x] X21 · `dxlayer::vector4_t<apiset>` · [`template<typename... Args> vector4_t(Args&&... args)` L20–24][v4ctor]：原序转发给 `basetypes<apiset>::vector4_base_t`；没有本地默认分量、数组复制或归一化。

三个主模板各有一项可执行定义，键为原 fileId＋限定主模板＋构造签名。`std::forward` 保留各实参值类别，包装本身不选择具体基类重载、不处理失败；空参数包是否可构造、指针实参契约、默认值与异常性质均取决于实例化后的基类，不从空函数体推出。无本地出参、显式锁或资源交接。静态判据是对照具体实例化前后的基类重载和值序，不以构造成功或产出单位矩阵／零向量为默认结果。X20 的转发构造和 `create` [已有逐签名记录](methods-vector3-value-transfer.md#vector3-value-transfer-review)，本包不另勾或重计。

<a id="public-math-static-closure"></a>

## X16／X19／X21 静态整组结论

本轮对矩阵 113 行、二维向量 45 行、四维向量 44 行各读到末尾。三份文件各仅一个上列转发构造体；X16 其余 25 条为无体声明，X19／X21 各五条为索引及定长数组转换声明。不把 `inline` 字样或特化实现算作主模板正文，包含与 `base_t` 是各自的接线支持。三原组分别移出源码静态差集，旧三键不重复计数；X20 及各后端另留原组，构造是否被实例化、有效库绑定及验收不推定。

<a id="quaternion-vector3-template-static-closure"></a>

## X17／X20 静态整组结论

X17 [`quaternion_t.hpp` 1–34](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/quaternion_t.hpp) 全文为一个完美转发构造体与两个 `axis_4d` 无体声明；[原值证据](index.md#quaternion-value-local)中的后端 const 重载自递归只属特化，不迁入主模板。X20 [1–84][v3] 全文为转发构造及 `create(const T&)` 两体，后者按 `X/Y/Z` 组建值，不做归一化；其余十二条（四索引、归一化、长度平方、三包围盒、dot/cross、数组转换）仅声明。两首层包含、模板基类别名和守卫无额外函数或条件体。既审 1+2 键不重计，两个原组各自闭合；实例、有效后端与正式验收不据此关闭。

## X16 声明边界

以下 `M`、`V3`、`V4`、`Q` 分别为同一 `apiset` 的矩阵、三维／四维向量、四元数类型；表内 **25 条均无方法体**，包括写了 `inline` 的 `decompose`。

| 声明行 | 主模板签名 | 实现回链及差异 |
|---|---|---|
| L33、106、109 | `const V4 operator[](int) const`；受保护的 `M& set(M)`、`static void swap(M&, M&)` | [后端值访问／交接](methods-matrix-backends.md#matrix-backends-review)记录 X04 本地实现；X30 行访问与 `set` 看 [X23 基类](methods-matrix-base.md#x23-matrix-base-review)，不是补定义 X16 声明。 |
| L36、39、42–43 | `inline std::tuple<V3,Q,V3> decompose() const`；`float determinant() const`；`M inverse(__out float&) const`；`M inverse() const` | [X04／X30 求逆、行列式及分解](methods-matrix-inverse.md#matrix-inverse-review)。 |
| L46–47、50、53 | `M multiply_by(const M&) const`；`M operator*(const M&) const`；`M multiply_transpose(const M&) const`；`M transpose() const` | [后端复合](methods-matrix-backends.md#matrix-backends-review)；X30 矩阵 `operator*` 的右参为 `const B&`（后端基类），非这里的 `const M&`。 |
| L56、59、62、65、68、71、96 | `static M rotation_axis(const V3&, float)`；`static M get_rotation_x(float)`、`get_rotation_y(float)`、`get_rotation_z(float)`；`static M get_scaling(float,float,float)`、`get_translation(float,float,float)`；`static M make_rotation(const Q&)` | [后端基本变换](methods-matrix-backends.md#matrix-backends-review)。 |
| L74、77–80、83–87、90 | `static M get_ortho_rh(float,float,float,float)`；`static M get_lookat_rh(const V3&,const V3&,const V3&)`、`get_lookat_lh(const V3&,const V3&,const V3&)`；`static M get_perspective_fov_lh(float,float,float,float)` | [X04／X30 相机及投影](methods-matrix-camera-projection.md#matrix-camera-projection-review)。 |
| L93、99、102 | `static M get_identity()`；`void reset_to_identity()`；`bool is_identity() const` | [后端单位矩阵](methods-matrix-backends.md#matrix-backends-review)。 |

## 向量声明、接线及验收待证

- X19 L30、33、36、39、42 与 X21 L27、30、33、36、39 各是五条声明：`float& operator[](axis_Nd)`、`float operator[](axis_Nd) const`、`float& operator[](int)`、`float operator[](int) const`、`operator const std::array<float,N>() const`，分别取 N=2、4。回链[二维配对](methods-x19-x07-x33.md#vector2-index-array-review)和[四维配对](methods-vector34-index-array.md#interface-pairings)；其显式特化及数组转换方法体不归公共模板。
- X16 直接包含 X20／X21 及四元数接口；X19 与同组向量头采用相同转发合同。按 `WpfGfx` 树定点检索 `matrix_t|vector2_t|vector4_t` 的带模板实参限定成员写法，只见 X04 L310 的特化 `swap` 调用，未定位额外类外通用定义；不是有效翻译单元或宏展开的穷尽证明。X11／X12 的后端头包含与 `matrix`／`vector2`／`vector3`／`vector4` 别名是源码接线，不证明主模板在生产中被调用。见[工厂路由](index.md#x10-factory-support-local)；显式类特化不会从主模板取得方法体。
- 候选按 [C8](../../plans/m08-device/mapping.md#证据限制及下一动作) 补作有限文本定位：在 `WpfGfxShape/Code/WpfGfxShape/Core` 查 `matrix_t|vector2_t|vector4_t|Matrix4x4|Vector2|Vector4`（最多 12 个命中文件，非穷尽）。`Direct3D9BitmapColorSourceDeviceState.cs` L66/L448 是候选值类型使用线索；`Direct3D9ExpandedVertexConverter.cs` L30–39 是二维坐标使用线索；均非模板构造适配的等价证据。待按每个原组追生产翻译单元的宏／模板选择、显式实例与基类构造绑定，再沿实际候选构造／表示及调用边核 SDK／ABI、行序或分量序和边界值。保留 `NeedsEvidence`，不判等价或缺实现。
- X04／X30／X23、其他向量特化及基类、SDK、声明、隐式成员、模板实例及调用边不新增定义键。本地静态交付不完成正式组盘点；组子门仍未勾，四格 `NotRun`，`Stage3=GlobalLocked`。

[m]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/matrix_t.hpp#L1-L113
[mctor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/matrix_t.hpp#L26-L30
[v2]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/vector2_t.hpp#L1-L45
[v2ctor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/vector2_t.hpp#L22-L27
[v3]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/vector3_t.hpp#L1-L84
[v4]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/vector4_t.hpp#L1-L44
[v4ctor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/vector4_t.hpp#L20-L24
