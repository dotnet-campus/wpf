# M08 X29／X03／X15 扩展数学普通图形合同

<a id="math-extensions-review"></a>

[权威结转](index.md#math-extensions-local) · [X29](checklist-006.md#x29-math-extensions) · [X03](checklist-005.md#x03-math-extensions) · [X15](checklist-005.md#x15-math-extensions)

整类有限静态批。先全文核实三个物理头：[X29][xm] 和 [X03][dx] 是同一工具类的两个显式特化，各有 6 个本地方法体；[X15][primary] 是主类模板，类体内有 6 条方法声明、无方法体。它们处理变换及角度辅助，不是矩阵或向量类的实现归属，也不是生成文件或 SDK 源码。按[清单003](../../inventory/m08-device/files-003.md#L47)保留原 fileId＝组键，三个 owner 均为 M08。定义键为物理 fileId＋`dxlayer::math_extensions_t` 的具体特化＋签名；下文 `M`、`Q`、`V3`、`V4` 为同一条目后端的 `matrix_t`、`quaternion_t`、`vector3_t`、`vector4_t`。方法体无独立预处理分支；接线条件另记。

### 单值操作

- [x] X29 L37–40 `inline static Q make_quaternion_from_rotation_matrix(const M& matrix)`：将输入矩阵转为 `XMMATRIX`，调用 `XMQuaternionRotationMatrix`，结果转为 `Q` 按值交付。本地不验证旋转矩阵，也不追加归一化。
- [x] X03 L36–42 `inline static Q make_quaternion_from_rotation_matrix(const M& matrix)`：以局部 `Q` 为输出，传两对象地址给 `D3DXQuaternionRotationMatrix`，忽略 SDK 返回值，交付局部值；同样无本地校验或归一化。
- [x] X29 L43–46 `inline static V3 transform_coord(const V3& vector, const M& matrix)`：返回 `XMVector3TransformCoord` 经 XM 向量回转所得的 `V3`。点坐标合同含平移及齐次除法，由 SDK 实施，本地不另做除法或失败转换。
- [x] X03 L45–51 `inline static V3 transform_coord(const V3& vector, const M& matrix)`：向局部 `V3` 写 `D3DXVec3TransformCoord` 结果，忽略 SDK 返回值；同为点坐标操作。
- [x] X29 L49–52 `inline static V3 transform_normal(const V3& vector, const M& matrix)`：返回 `XMVector3TransformNormal` 经 XM 向量回转所得的 `V3`。方向合同不施加平移；本地不求逆转置、不归一化。
- [x] X03 L54–60 `inline static V3 transform_normal(const V3& vector, const M& matrix)`：向局部 `V3` 写 `D3DXVec3TransformNormal` 结果，忽略 SDK 返回值；不额外求逆转置或归一化。

### 四维序列操作

- [x] X29 L55–75 `inline static std::vector<V4> transform_array(unsigned int out_stride, const std::vector<V4>& in, unsigned int in_stride, const M& transformation, unsigned int n)`：先核 `in.size() == n`，逐元素按 XYZW 转入连续 `XMFLOAT4` 输入缓冲，构造 `n` 个 `XMFLOAT4` 输出槽；把调用者的两个步长和 `n` 原样传给 `XMVector4TransformStream`，再按顺序构造独立的 `std::vector<V4>`。步长作用于中间 SDK 表示，而不是原包装向量。
- [x] X03 L63–76 `inline static std::vector<V4> transform_array(unsigned int out_stride, const std::vector<V4>& in, unsigned int in_stride, const M& transformation, unsigned int n)`：先核同一计数条件，直接将输入包装向量与新建的 `n` 槽结果向量交给 `D3DXVec4TransformArray`，传原步长及矩阵地址，随后按值返回结果；无 XM 式逐元素中转。

两者均为四维齐次变换，不在包装层做透视除法。计数不等走 [X14 `check`][check] 的 `std::terminate()`，不是状态返回；没有本地空序列特判、步长换算或分配失败恢复，不把 SDK 返回值当错误码。普通合同中，[包围盒投影][bounds] 和[模型深度][depth] 均传包装元素的 `sizeof` 作两侧步长、传数组计数并接收独立结果；模型深度随后自行求 `-z/w`。XM 上包装元素大小与 `XMFLOAT4` 步长是否相符须以有效配置及 ABI 核证，不能由源码注释或 D3DX9 直接缓冲路径推出。`n == 0` 的实际 SDK 行为仍待证。

### 角度与常量

- [x] X29 L78–81 `static float to_radian(float degrees)`：固定 `float` 输入与输出，委托 `XMConvertToRadians`，不归约到某个角度区间。
- [x] X03 L79–84 `template<typename T> static T to_radian(T degrees)`：本地方法模板体，`std::is_arithmetic<T>` 是编译期约束，委托 `D3DXToRadian` 并按 `T` 返回；整数调用不能当作 `float` 返回，具体转换、舍入与边界不由 XM 路径证明。只计这个模板体一键，不计实例。
- [x] X29 L84–87 `inline static float get_pi()`：返回 `DirectX::XM_PI`，没有本地常量重算。
- [x] X03 L87–90 `inline static float get_pi()`：返回 `D3DX_PI`，不凭 SDK 常量名认定两后端逐位等价。

### X15 声明及接线

- [x] X15 L25–41 零方法体支持片：`make_quaternion_from_rotaion_matrix`（源码拼写）与两特化的 `make_quaternion_from_rotation_matrix` 不是同名；`transform_coord`、`transform_normal`、`transform_array`、`template<typename T> static T to_radian(T degree)`、`get_pi` 均为声明。不能用显式特化反填主模板定义，也不能把 XM 的固定 `float` 重载当作主模板的实例。
- X15 由两个显式特化头包含以提供主模板声明。[X10][factory] 在 `D3D9EXTENSIONS` 与 `DIRECTXMATH` 中择一；[X11][factory9]／[X12][factoryxm] 各包含自己的特化头并以 `dx_apiset` 建立 `math_extensions` 别名。`api_lights.cpp`、`api_mesh3d.cpp` 的坐标/方向变换和 `3dutils.cpp`、`perspectivecamera.cpp` 的弧度/π 使用均是别名调用边，不是定义，也不能证明生产构建实际选路。原生 WpfGfx 文本中查得的矩阵转四元数两种拼写只命中声明/定义，无消费者命中；不扩大为全仓未使用结论。
- X04/X05/X08/X09、X30/X31/X34/X35 的类型与转换、X14 断言、工厂、SDK 接口、消费者均为直接依赖；不重计方法。正常路径在本地只使用借用输入、局部值/缓冲，不转移设备所有权或持有锁。

### 待证边界

[C8 映射](../../plans/m08-device/mapping.md)仍待证。在 `WpfGfxShape/Code` 以工具类名、正确拼写的矩阵转四元数入口及两条 SDK 序列 API 名做文本定位，未命中；不据此记 `NotImplemented`。后续须从灯光/网格、包围盒/深度、角度消费者的候选调用链反查等价实现。生产宏与 SDK 版本、x86/x64 ABI、普通旋转的四元数符号等价、坐标齐次边界、方向与点差异、紧密步长下的序列顺序、弧度和 π 数值等价均未验收。无运行验证，四格 `NotRun`；正式父门不动。

[xm]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/extensions_xm.hpp#L20-L90
[dx]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/extensions_dx9.hpp#L20-L92
[primary]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/extensions.hpp#L16-L43
[check]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/dxlcommon.hpp#L175-L191
[bounds]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/common/3dutils.cpp#L552-L576
[depth]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/geometrymodel3d.cpp#L70-L84
[factory]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/Factories/factory.hpp#L12-L20
[factory9]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/Factories/factory9.hpp#L8-L28
[factoryxm]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/Factories/xmfactory.hpp#L8-L35
