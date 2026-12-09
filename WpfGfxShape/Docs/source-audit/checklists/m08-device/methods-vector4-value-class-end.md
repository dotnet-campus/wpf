# M08 X09／X35 四维向量普通值合同至类末

<a id="vector4-value-class-end-review"></a>

[权威结转](index.md#vector4-value-class-end-local) · [X09 原组](checklist-005.md#x09-vector34-index-array)／[物理键](../../inventory/m08-device/files-003.md#L55) · [X35 原组](checklist-006.md#x35-vector34-index-array)／[物理键](../../inventory/m08-device/files-003.md#L81)。本批只核 [X09 L1–104][dx9]、[X35 L1–118][xm] 两个显式特化到类末。键为原 fileId＋小节内限定类型＋完整签名；本地定义无条件编译变体，适用后端由特化实参标识，不能据此认定实际生产选路。`V` 代本小节的限定类。下列各键均 `source=SourceLocated`、`review=Reviewed`、`mapping=NeedsEvidence`、`finding=NoneRecorded`；静态判据未执行。

<a id="x09-value-definitions"></a>
## X09 · `dxlayer::vector4_t<dxapi::d3dx9>`（2）

- [x] [L24–28][d24] `template<typename... Args> V::vector4_t(Args&&...)`：构造模板被选中时，将参数按原顺序和值类别转发给 `base_t`，本地体不再操作分量。[X02 L20][x02] 将基类别名指向 `D3DXVECTOR4`；默认值、可接受实参、指针读取规则与 SDK 重载选择不在本地合同内。模板不另计为空参、分量、指针或复制特殊成员的显式定义。
- [x] [L30–34][d30] `V& V::operator=(const V&)`：调用 `base_t::operator=(v)`，忽略基类返回值，正常完成时返回左侧派生对象 `*this` 的引用；没有本地逐项写入、自赋值分支或其它回退，SDK 写入细节待证。

<a id="x35-value-definitions"></a>
## X35 · `dxlayer::vector4_t<dxapi::xmath>`（9）

- [x] [L23][m23] `V::vector4_t()`：委托 X27 无参构造，四项为 `(0,0,0,0)`。
- [x] [L24][m24] `V::vector4_t(const V&)`：以源的基类部分调用 X27 复制构造，复制 `x/y/z/w`，不保留对源的借用。
- [x] [L25][m25] `V::vector4_t(const FLOAT*)`：X27 依序读取可读输入的 `[0..3]` 并复制，不保存指针；本地不校验空指针或长度。
- [x] [L26][m26] `V::vector4_t(const vector3_t<dxapi::xmath>&, FLOAT)`：X27 从输入的三维基类部分复制 `x/y/z`，`w` 只取独立标量，不读取第四个源分量。
- [x] [L27–28][m27] `V::vector4_t(FLOAT, FLOAT, FLOAT, FLOAT)`：四个标量按 `x/y/z/w` 原序交给 X27。
- [x] [L29–30][m29] `V::vector4_t(const DirectX::XMFLOAT4&)`：取 SDK 对象的同名四字段，走 X27 四标量构造；不借用 SDK 存储，不按二进制重解释。
- [x] [L32–36][m32] `V& V::operator=(const V&)`：委托 [X27 L91–99][x27assign] 按同名分量写回，包括 `w`，并返回原左侧派生对象引用；普通有限值自赋保持同值。
- [x] [L98–105][m98] `bool V::operator==(const V&) const`：直接按 `x/y/z/w` 依序短路合取 [X14 `comparer<float>`][cmp] 的结果。有限普通值按 `abs(a-b) <= min(abs(a),abs(b))*epsilon`，不是逐位比较或固定绝对容差。该特化没有本地 `operator!=`；X27 基类比较不另计，也不推断具体调用点的重载选择。
- [x] [L113–116][m113] `V::operator const DirectX::XMFLOAT4() const`：以 `{x,y,z,w}` 构造独立 SDK 对象值；不是首地址借用，也不是前片的 `std::array<float, 4>` 快照。SDK 对象布局、对齐与跨边界 ABI 未验收。

<a id="vector4-value-common-contract"></a>
## 共性简表与真实例外

| 职责 | 共用的本地合同 | 真实差异／证据边界 |
|---|---|---|
| 构造 | 两边都以基类初始化承接值，不在派生构造体另做校验或写分量。 | X09 一个通用转发模板，实际规则取决于 SDK；X35 六个显式构造，由 [X27 L23–31][x27ctor] 支撑零值、复制、指针四读、三维加 `w`、四标量及 SDK 字段交接。不给 X09 套用这些已证结果。 |
| 赋值 | 都委托基类、返回原左派生引用，而非基类引用或值。 | X35 可见 `x/y/z/w` 四项写回；X09 不把 SDK 的复制细节视为已证。 |
| 比较／表示 | 共用已审的四分量索引及定长数组值快照；本批不重计。 | 只有 X35 本地显式提供四项比较及双向 `XMFLOAT4` 值交接（入向计构造）；X09 无对应本地显式体，不等于没有可继承的 SDK 能力。两边均无本地显式指针转换。 |

静态判据：以 `(2,-4,6,-8)` 区分四个位置。X35 从标量、四项可读指针、三维 `(2,-4,6)` 加 `-8` 或 `XMFLOAT4` 同名字段构造，应得该顺序；复制后修改源不改副本，赋值正常返回原左引用。转出 `XMFLOAT4` 后再改原向量不改变已转出的值。对同值副本比较为真，仅把第四项改为 `-7` 时为假。NaN、Inf、次正规数、有符号零、舍入与跨后端逐位一致性不在本批验收范围。

<a id="vector4-class-end-closeout"></a>
## 类末对账与待证

| 原组 | 前片（不重计） | 本批定义定位 | 类末静态分子 |
|---|---|---|---|
| X09 | [L37／60／83／90／97](methods-vector34-index-array.md#x09-definitions) | L24、30 | 5＋2＝7；L101 闭类 |
| X35 | [L39／62／85／92／108](methods-vector34-index-array.md#x35-definitions) | L23、24、25、26、27、29、32、98、113 | 5＋9＝14；L117 闭类 |

两份显式类体无剩余本地定义；DirectXLayer 内按限定特化名反查未见类外补定义。前片、[X21 主模板](index.md#public-math-templates-local)、[X27 基类](methods-vector4-base.md#x27-vector4-base-review)、X02／SDK、X14 公共比较器及[工厂](index.md#x10-factory-support-local)只作边证；隐式成员、继承定义、委托调用和实例化不重计。此处的类体分子不是正式分母。

[原生 shader 常量表 L746–747][shader] 只定位到 `dxlayer::vector4` 类型消费者；[前片](methods-vector34-index-array.md#共用静态合同及待证)的候选定位也不是逐键映射。后续需定位具体消费者表达式及重载、核有效宏／翻译单元和 SDK 版本、取得布局与 ABI 证据并对照 [C8 候选](../../plans/m08-device/mapping.md) 的值／引用合同。无证留在原组，不判 `Equivalent` 或 `NotImplemented`，不升级为生产影响结论。x86/x64 × Managed/Native 四格均 `NotRun`，`Stage3=GlobalLocked`。

[dx9]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector4_dx9.hpp#L1
[xm]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector4_xm.hpp#L1
[d24]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector4_dx9.hpp#L24
[d30]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/vector4_dx9.hpp#L30
[m23]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector4_xm.hpp#L23
[m24]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector4_xm.hpp#L24
[m25]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector4_xm.hpp#L25
[m26]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector4_xm.hpp#L26
[m27]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector4_xm.hpp#L27
[m29]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector4_xm.hpp#L29
[m32]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector4_xm.hpp#L32
[m98]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector4_xm.hpp#L98
[m113]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/vector4_xm.hpp#L113
[x02]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/dx9layercommon.hpp#L20
[x27ctor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L23
[x27assign]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/vector4_base_t.hpp#L91
[cmp]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/dxlcommon.hpp#L213
[shader]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L746
