# M08 X22 颜色基类整类普通图形合同

<a id="x22-color-base-review"></a>

[原组](checklist-006.md#x22-color-base-next) · [物理键 X22](../../inventory/m08-device/files-003.md#L68) · [原队列](../../plans/m08-device/queue-002.md#L49) · [权威账](index.md#color-base-local)。核读 [X22 L1–224][x22]；`B`＝`dxlayer::basetypes<dxapi::xmath>::color_base_t`。沿用 X22＋限定域＋完整签名为定义键：25 个成员定义（含 1 个私有成员模板）和 1 个类内定义的非成员友元。每行勾选只表示 `SourceLocated / Reviewed`（静态）；候选 `NeedsEvidence`，见[待证处置](#x22-pending-evidence)。头有 `#pragma once`，各行签名本身无条件选路；只有 `clamp` 体内有诊断分支，该分支不另计键。

<a id="x22-common-contract"></a>

## 同形共用简表

沿用 [X25–X27 的普通判据](methods-vector4-base.md#directxlayer-vector-base-common-contract)，不复用其勾选或计数。以下为源码语义与未运行的静态判据。

| 合同 | 共用判据 | X22 的具体口径 |
|---|---|---|
| C1 构造／表示 | 标量按名落位；显式零值与独立复制分别核对。 | 公有继承 `D3DCOLORVALUE`，以 `r/g/b/a` 初始化基类，未声明额外分量。默认 alpha 为 0；无浮点指针构造，另有 ARGB 字节解包。兼容性注释不证明 ABI。 |
| C2 借用 | 首分量借用不是数组或快照，须服从源对象寿命与 const 限制。 | `&r` 只证明首分量地址；基类指针／引用借用的是同一 `D3DCOLORVALUE` 子对象，不延长寿命。普通派生到基类转换可直接绑定，不能据此认定转换函数被调用。 |
| C3 回写／值运算 | 回写返回左对象引用；正常按值路径应保留原对象。 | `= / += / -= / *= / /=` 覆盖 RGBA，均不夹限；`/=` 逐项直除，未特判零。一元及二元加减按值；标量二元乘除不满足预期的独立值合同，见 L166/L171。 |
| C4 比较 | [X14 比较器][cmp]对有限值使用 `abs(x-y) <= min(abs(x),abs(y))*epsilon`；不是固定容差或按位比较。 | 按 `a/r/g/b` 顺序短路，包括 alpha；`!=` 取反。 |
| C5 打包 | 以明确通道、边界和量化顺序判定，不从相似 API 推断等价。 | 解包是字节乘 `1/255`；打包每项先夹限到 `[0,1]`，再 `*255+0.5` 后截整，按 `A:R:G:B` 位组装。没有 gamma 或预乘步骤；只此打包路径夹限。 |

静态判据：`0xFF0080FF` 解包为 `(0, 128*(1/255), 1, 1)`（RGBA），按同一打包公式回到原字；`(-0.25,0.5,1.25,0.25)` 打包为 `0x400080FF`。`p=(2,-4,6,-8)`、`q=(1,3,-2,4)` 时，`p+q=(3,-1,4,-4)`、`p-q=(1,-7,8,-12)`，不改原值；分别从 `p` 的副本做 `*=2` 和 `/=2`，得到 `(4,-8,12,-16)` 和 `(1,-2,3,-4)`，不可把这两个结果套给按值乘除。仅将 `p.a` 改为 `-7`，`==` 假、`!=` 真。非有限值、零除、有符号零、非正规数及跨后端浮点行为不是已验收判据。

## X22 定义键（签名及定义范围）

### 构造与转换

- [x] `B::B(FLOAT,FLOAT,FLOAT,FLOAT)` [L21–22][l21]：C1，按 `r/g/b/a` 初始化基类，不夹限。
- [x] `B::B()` [L24–25][l24]：C1，委托四标量构造，每项为 `0.0f`。
- [x] `B::B(const B&)` [L27–28][l27]：C1，复制四个分量，不保留来源别名。
- [x] `B::B(uint32_t)` [L30–38][l30]：C5，按位移 `0/8/16/24` 后窄化到 `uint8_t`，依次得到 B/G/R/A，再归一化。
- [x] `B::operator uint32_t() const` [L44–52][l44]：C5，四项各用 `clamp` 后量化成无符号值，再移位合并；不是内存字节序转换。
- [x] `B::operator float*()` [L54–57][l54]：C2，返回可写 `&r`。
- [x] `B::operator float const*() const` [L59–62][l59]：C2，返回只读 `&r`。
- [x] `B::operator D3DCOLORVALUE*()` [L64–67][l64]：C2，返回 `this` 转得的可写基类指针。
- [x] `B::operator D3DCOLORVALUE const*() const` [L69–72][l69]：C2，返回 `this` 转得的只读基类指针。
- [x] `B::operator D3DCOLORVALUE&()` [L74–77][l74]：C2，返回 `*this` 的可写基类引用。
- [x] `B::operator D3DCOLORVALUE const&() const` [L79–82][l79]：C2，返回 `*this` 的只读基类引用。

### 回写、一元、二元与比较

- [x] `B& B::operator=(const B&)` [L88–96][l88]：C3，逐项复制，返回 `*this`；自赋值保持值。
- [x] `B& B::operator+=(const B&)` [L98–106][l98]：C3，逐项同名相加回写，返回 `*this`。
- [x] `B& B::operator-=(const B&)` [L108–116][l108]：C3，逐项同名相减回写，返回 `*this`。
- [x] `B& B::operator*=(float)` [L118–126][l118]：C3，逐项乘同一标量回写，返回 `*this`。
- [x] `B& B::operator/=(float)` [L128–136][l128]：C3，逐项直除回写，不预求倒数或分流，返回 `*this`。
- [x] `B B::operator+() const` [L142–145][l142]：C3，按四项构造独立同值。
- [x] `B B::operator-() const` [L147–150][l147]：C3，按四项各自取负构造，不回写。
- [x] `B B::operator+(const B&) const` [L156–159][l156]：C3，临时副本调用 `+=`，结果按值返回。
- [x] `B B::operator-(const B&) const` [L161–164][l161]：C3，临时副本调用 `-=`，结果按值返回。
- [x] `B B::operator*(float) const` [L166–169][l166]：C3 例外，表达式 `B(*this) * f` 对 `B` 和 `float` 重选同签名成员，不是 `*=`；源码没有终止分流，不具备正常按值返回路径。
- [x] `B B::operator/(float) const` [L171–174][l171]：C3 同类例外，`B(*this) / f` 重选自身而非 `/=`；即使用普通非零标量，也没有正常按值返回路径。
- [x] `B dxlayer::operator*(float,const B&)` [L176–179][l176]：C3，类内定义的非成员友元，`c * f` 转入右标量乘，同样不能视为已有正常按值结果。
- [x] `bool B::operator==(const B&) const` [L181–188][l181]：C4，alpha 先比较，再 `r/g/b` 短路合取，不回写。
- [x] `bool B::operator!=(const B&) const` [L190–193][l190]：C4，取 `*this == c` 的逻辑反，无第二套容差。

### 私有模板

- [x] `template<typename T, typename LessThan = std::less<T>> static const T& B::clamp(const T&,const T&,const T&)` [L200–220][l200]：C5，按实例化复用静态比较器；`DEBUG || _DEBUG` 时反序区间抛 `dxlayer_exception`，其余配置无此检查。返回传入的上界、下界或原值引用，不复制；本地打包调用用有序的 `0.0f/1.0f`，引用当表达式内立即消费，不保存。不重计 `float` 实例。

<a id="x22-pending-evidence"></a>

## 直接边与待证处置（归属 X22）

- **表示与绑定。** [X36][x36] 给出前置声明及 SDK 头边，X14 仅为比较／异常支持。[X12][x12] 在 `DIRECTXMATH` 条件下纳入 X22、X28 并提供 `color` 别名；[X28][x28] 只见空派生特化，没有显式构造转发或操作体，本批计零。[照明 `AddColorRGB`][light] 只写 RGB 字段，不证明基类算术重载被调用；[光照打包][pack] 经独立颜色辅助函数，也不是 X22 的打包绑定证据。下一步按实际翻译单元确认头解析、宏、SDK 版本和类型／重载选择，再核双架构大小、对齐、偏移及步长。位打包与借用均不能以注释替代布局或互操作证据。
- **按值乘除差异。** L166、L171 和 L176 是静态可定位的普通图形语义差异；对确实绑定到这三个键的表达式，正常有限值合同应分别与四分量复合乘除的值一致且不改原值。源码重选关系已记，实际生产可达性、目标构建的可观察结果及候选对应仍 `NeedsEvidence`；不记为生产 `Confirmed`，不运行，不修复。
- **候选映射。** 限 `WpfGfxShape/Code` 搜索 `color_base_t`、`D3DCOLORVALUE`、`dxlayer::color`，读到的 [Direct3D9MaterialState.cs L8–19][candidate] 是 `Material9` 默认值和 `setMaterial` 交接，不是 X22 的打包、借用或算术等价证明。[C8](../../plans/m08-device/mapping.md#L19) 仅为入口。下一步从实际光照／材质及颜色交接追非同名候选调用，分别核 RGBA/ARGB、精度、借用 ABI 与算术签名；有限搜索不作 `NotImplemented` 结论。

**结转边界。** 只计 X22 显式定义，声明、隐式成员、模板实例、继承、派生和消费者边均不计。原组 `PendingExpansion`，完整分母 `Unknown / MethodInventoryIncomplete`，正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。[后继 X23](../../reviews/m01-av/index.md#m08-x23-next)仅登记，不启动。

[x22]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L1
[x36]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/xmcommon.hpp#L8
[cmp]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/dxlcommon.hpp#L213
[x12]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/Factories/xmfactory.hpp#L8
[x28]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/color_xm.hpp#L15
[light]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/api_lightdata.cpp#L512
[pack]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/api_lightdata.cpp#L720
[candidate]: ../../../Code/WpfGfxShape/Core/Direct3D9MaterialState.cs#L8
[l21]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L21
[l24]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L24
[l27]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L27
[l30]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L30
[l44]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L44
[l54]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L54
[l59]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L59
[l64]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L64
[l69]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L69
[l74]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L74
[l79]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L79
[l88]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L88
[l98]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L98
[l108]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L108
[l118]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L118
[l128]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L128
[l142]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L142
[l147]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L147
[l156]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L156
[l161]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L161
[l166]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L166
[l171]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L171
[l176]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L176
[l181]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L181
[l190]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L190
[l200]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L200
