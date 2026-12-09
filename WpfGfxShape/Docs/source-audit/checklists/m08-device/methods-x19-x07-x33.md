# M08 二维向量索引、const 取值与数组转换

<a id="vector2-index-array-review"></a>

[模块权威账](index.md#vector2-index-array-local) · [X19 原组](checklist-006.md#x19-vector2-index-array) · [X07 原组](checklist-005.md#x07-vector2-index-array) · [X33 原组](checklist-006.md#x33-vector2-index-array) · [原队列](../../plans/m08-device/queue-002.md#L46)

本首片范围只到 `dxlayer::vector2_t` 的四个索引签名和数组转换；两特化剩余定义见[类末续片](#vector2-value-transfer-review)。逐签名用原 fileId＋定义行定位，未发现既有 methodId，不预分配整文件编号。三头在本片内无后端选择守卫；两份是各自的类显式特化，不从主模板补入重载。生产配置沿用[工厂接线及待证](index.md#x10-factory-support-local)。构造、赋值、基类其他方法和其他维度不结转。

### X19：声明配对，不计定义

[主模板 L29–42](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/vector2_t.hpp#L29)：`float& operator[](axis_2d axis)`（L30）、`float operator[](axis_2d axis) const`（L33）、`float& operator[](int index)`（L36）、`float operator[](int index) const`（L39）、`operator const std::array<float, 2>() const`（L42）。前、二、三、五分别配两后端；第四只配 X07，X33 的表达式另见待证项。均为声明，不能把同头构造定义或任一特化的方法体计给 X19。

### X07：`dxlayer::vector2_t<dxapi::d3dx9>`

- [x] [X07 L36–49](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector2_dx9.hpp#L36) `float& operator[](axis_2d axis)`：`X`/`Y` 分别返回对象的 `x`/`y` 可写引用；其寿命依附对象，默认分支见共用边界。
- [x] [X07 L52–65](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector2_dx9.hpp#L52) `float operator[](axis_2d axis) const`：同分量映射，返回值而非引用；默认分支见共用边界。
- [x] [X07 L68–71](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector2_dx9.hpp#L68) `float& operator[](int index)`：转换为 `axis_2d`，再选非 const 轴重载，保留可写引用及默认分支。
- [x] [X07 L74–77](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector2_dx9.hpp#L74) `float operator[](int index) const`：本地定义；转换为 `axis_2d` 后选 const 轴重载，按值取分量及转接默认分支，不走 SDK 基类索引。
- [x] [X07 L80–83](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector2_dx9.hpp#L80) `operator const std::array<float, 2>() const`：以 `{x, y}` 按值生成数组，不借用对象存储。

### X33：`dxlayer::vector2_t<dxapi::xmath>`

- [x] [X33 L35–49](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector2_xm.hpp#L35) `float& operator[](axis_2d axis)`：`X`/`Y` 分别返回对象的 `x`/`y` 可写引用；其寿命依附对象，默认分支见共用边界。
- [x] [X33 L52–66](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector2_xm.hpp#L52) `float operator[](axis_2d axis) const`：同分量映射，按值返回；默认分支见共用边界。
- [x] [X33 L69–72](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector2_xm.hpp#L69) `float& operator[](int index)`：转为 `axis_2d`，再选非 const 轴重载，保留可写引用及默认分支。
- [x] [X33 L75–78](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector2_xm.hpp#L75) `operator const std::array<float, 2>() const`：以 `{x, y}` 按值生成数组，不借用对象存储。

### 共用判据与静态边界

[X14 `axis_2d`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/dxlcommon.hpp#L60) 是作用域枚举，`X=0`、`Y=1`，整数不隐式转轴。以已有分量 `x=2.0f, y=-3.0f` 判普通行为：从新鲜同值对象分别检验轴 `X/Y` 与整数 `0/1` 的非 const 读取及写回；每次只改单一分量，另一分量不变。const 轴读取应按值给出 `2/-3`；X07 const 整数有同样的按值合同，X33 不标等价。两后端数组转换应给 `[2,-3]`，后改原对象不改已转换的数组。上述是静态合同与验收判据，不是运行结果。

无效轴和转成未列举轴的整数，仅对上表的索引定义核分流：两后端轴 `default` 调 [X14 `invalid_index_assert::terminate`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/dxlcommon.hpp#L175)，整数成员经轴重载进入该分支；不返回默认值，不执行终止路径。该分流不外推到 X33 const 整数表达式。

### 待证与反查

原生 `WpfGfx` 文本搜索定位到 X11/X12 的 `dxlayer::vector2` 别名及网格／纹理流的类型边（`api_mesh3d.h`、`Hw3DGeometryStreamBuffer.h` 等），未由这些类型边证实任何本片重载的绑定。`WpfGfxShape/Code` 无 `dxlayer`／`D3DXVECTOR2`／`vector2_t`／`axis_2d`／`invalid_index_assert` 命中；`Direct3D9ExpandedVertexConverter.GetTextureCoordinate`／`SetTextureCoordinate` 的整数选择是纹理坐标通道，不是分量索引。候选映射仍 `NeedsEvidence`；后继应沿已定位的网格／纹理流消费者查具体表达式及有效后端，不按 `Vector2` 类型名声称等价。

<a id="x33-const-integer-evidence"></a>

- [ ] **X33：const 整数访问不等于 const 整数成员。** 核读 X19、X07、X33 类体及 [X25 基类](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L15) 全定义，并在 DirectXLayer 内查类外限定定义：X33 无本地 const 整数成员、无引入基类重载的 `using`；X25 无 `operator[]`。X33 非 const 成员对 const 对象不可用，const 轴成员不接收 `int`；但 X25 L33–36 的公开 const 指针转换返回 `&x`，为 `const` 对象的整数下标提供内建下标路径（不是基类重载，结果为 `const FLOAT` 左值）。`0` 可读 `x`；`x`、`y` 是两个独立成员，不是数组，`1` 不具备可移植的 `y` 读取保证。不能因同名定义缺失就判表达式不可用或判 `NotImplemented`，也不能把相邻布局当成保证。保留 X33 唯一归属；后继需核目标编译器的实际重载解析及是否有此形态的生产消费者，对 Y 的合同先静态确认，不读取无语言保证的下标。

<a id="vector2-value-transfer-review"></a>
## 类末续片：X07／X33 构造转发与复制赋值

[模块权威账](index.md#vector2-value-transfer-local) · [物理键 X07](../../inventory/m08-device/files-003.md#L53)／[X33](../../inventory/m08-device/files-003.md#L79)。核读 [X07 L1–86](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector2_dx9.hpp#L1)、[X33 L1–82](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector2_xm.hpp#L1) 至文件末尾，按物理 fileId＋限定类＋完整签名对照上面的首片。X07 首片覆盖 L36／52／68／74／80，X33 首片覆盖 L35／52／69／75；不重开。类体无条件编译分支；DirectXLayer 文本反查未见类外限定补定义。下列是全部剩余本地显式定义；无本地独立算术、比较、指针或 SDK 类型转换，数组快照已记首片，故不再派薄访问。X19 转发构造、X25 本地基类、X02 SDK 别名、隐式特殊成员及模板实例不重计。以下四键均 `SourceLocated / Reviewed`，候选 `NeedsEvidence`。

### X07 · `dxlayer::vector2_t<dxapi::d3dx9>`

- [x] [L22–27](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector2_dx9.hpp#L22) `template<typename... Args> vector2_t(Args&&... args)`：以 `std::forward<Args>(args)...` 直接初始化 `base_t`，构造体不再读写分量。`base_t` 经 [X02 L18](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/dx9layercommon.hpp#L18) 指向 `D3DXVECTOR2`；可接受形态、初始值和指针读法由实际 SDK 构造决定，不套用 X25。
- [x] [L29–33](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector2_dx9.hpp#L29) `vector2_t& operator=(const vector2_t& v)`：以右对象的基类部分调用 `base_t::operator=(v)`，不使用基类赋值的返回值，成功返回左派生对象 `*this` 的引用。`x/y` 的复制与自赋值细节由 SDK 实现决定，本包装无额外分量写入或自赋值分支。

### X33 · `dxlayer::vector2_t<dxapi::xmath>`

- [x] [L21–26](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector2_xm.hpp#L21) `template<typename... Args> vector2_t(Args&&... args)`：相同的参数包原序转发，实参形态由 X25 基类重载处理。[X25 L23–29](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L23) 给出静态判据：无参为 `(0,0)`，两个浮点实参 `2,-4` 得 `(2,-4)`，选中 `const FLOAT*` 构造时，对有效指针所指首值 `2` 得 `(2,2)`，不读取第二值，也无本地校验。该差异是 X25 的既有证据，不是 X33 新转换或生产影响结论。
- [x] [L28–32](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector2_xm.hpp#L28) `vector2_t& operator=(const vector2_t& v)`：调用 [X25 L77–83](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector2_base_t.hpp#L77) 按同名分量 `x/y` 写左对象，并返回左派生引用，不返回基类引用或副本。以右侧源对象的分量 `(2,-4)` 赋给独立左对象，预期左分量相同、右对象不变、返回引用指向原左对象；有限值自赋保持原值。引用随左对象寿命，不另持有存储。

两后端包装均不约束参数包或提供本地回退；只有构造模板被选中时才沿上述转发路径，不能把隐式复制、失败诊断或所有实参形态并入同一合同。普通值判据是静态推导，未运行。已审索引和数组转换仍从上面的原键回链；[X33 const 整数表达式](#x33-const-integer-evidence)仍待证，不是可另派的本地定义。

**消费者与待证。** [纹理参数交接 L559–567](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.cpp#L559) 有两次 `vector2` 双标量构造后赋值；沿 [X25 的网格／顶点流反查](methods-vector2-base.md#直接边与实际缺证) 未证实指针构造的生产消费。`WpfGfxShape/Code` 复查 `dxlayer`、`D3DXVECTOR2`、`vector2_t`、`vector2_base_t` 无命中；[C8](../../plans/m08-device/mapping.md) 不提供逐签名候选绑定。后续验收需沿已定位表达式核实际工厂宏与实例化、SDK 构造／赋值、ABI 及候选对应值与交接，不以无同名判缺实现。只到两份显式类体末尾，原组和正式门不动，四格 `NotRun`、`Stage3=GlobalLocked`。