# M08 X28／X01／X13：颜色特化与公共模板

<a id="color-specializations-review"></a>

本批从 X28 起，合并同一普通颜色合同下此前未审的 X01 和 X13：三份头文件全文均为短小空类体，分别留原物理组及 owner，不扩大到 SDK 实现、扩展操作或已审基类。只审普通图形颜色、分量和表示转换。

| 原物理组 | 全文与类体证据 | 本地显式方法定义 |
|---|---|---:|
| [X28](../../inventory/m08-device/files-003.md#L74) | [color_xm.hpp L1–21][x28]：L8 纳入 XM 公共头，L15–19 是 `color_t<dxapi::xmath>` 对 `basetypes<dxapi::xmath>::color_base_t` 的公有空派生特化。 | 0 |
| [X01](../../inventory/m08-device/files-003.md#L47) | [color_dx9.hpp L1–21][x01]：L8 纳入 D3DX9 公共头，L15–19 是 `color_t<dxapi::d3dx9>` 对该后端 `color_base_t` 的公有空派生特化。 | 0 |
| [X13](../../inventory/m08-device/files-003.md#L59) | [color_t.hpp L1–18][x13]：L8–9 纳入公共头和 `<d3dx9.h>`，L13–17 是主类模板定义（不是方法声明），`struct` 对依赖的 `basetypes<apiset>::color_base_t` 默认公有继承。 | 0 |

## 表示、分量与转换归属

- 三个类体均无自有分量、显式构造／赋值、索引或转换成员，也没有 `using` 继承基类构造函数；不能把基类的四分量或 packed ARGB 构造签名抄作特化构造。隐式特殊成员、模板实例、继承成员以及语言的派生到基类转换均不产生本地显式方法键。公有继承给出源码层基类交接，不证明大小、对齐、偏移或数组步长等同。
- XM：X36 提供颜色基类声明；[X22 L15–81][x22] 才提供 `D3DCOLORVALUE` 基础表示、RGBA 构造、ARGB 解包／量化打包及指针／引用交接。X28 没有额外的分量重排、打包或 `XMVECTOR` 转换；这些 X22 定义留[既有账](methods-color-base.md#x22-pending-evidence)，不重审或重计。
- D3DX9：[X02 L8–24][x02] 将基类别名接到 SDK `D3DXCOLOR`。X01 未增加分量或转换逻辑；不能以同一别名或空派生推出 SDK 默认值、打包、舍入或浮点行为与 XM 相同。X13 的基类取决于模板参数；[X14 L24–57][x14] 的前置声明和占位基类不是生产实例化证明。

## 提供方、消费者与待证

- [X10 L12–20][x10] 源码分别路由 `DIRECTXMATH` 和 `D3D9EXTENSIONS`；[X12 L8–37][x12] 先纳入 X22 后纳入 X28 并给出 `dxlayer::color` 别名，[X11 L8–30][x11] 纳入 X02、X01 并给出同名别名。两条工厂路径都未直接纳入 X13；限定在 WpfGfx 的 `color_t.hpp` 包含名搜索未见引用，不能据此判定 X13 无间接消费者或从未实例化。
- [AddColorRGB L511–519][rgb] 的出参静态写为 `dxlayer::color*`，只累加 `r/g/b`，不写 `a`，不调用打包或转换；是别名的源码消费者边，不证明有效后端或运行行为。
- 有效宏／包含解析、X13 的实际消费与实例化、SDK 版本、生产重载绑定、两架构 ABI、正常颜色转换的数值等价及 [C8 候选映射](../../plans/m08-device/mapping.md#L19)仍为 `NeedsEvidence`。静态头文件证据不作 `Confirmed` 或 `NotImplemented` 判定。

**结转范围。** 三个物理文件的本地显式方法均为零；支持处置见 [M08 权威账](index.md#color-specializations-local)。不将零推及展开后的基类、SDK 或模块方法分母。

<a id="color-specializations-static-closure"></a>

**整组复核：** 本轮重读 X01 1–21、X13 1–18、X28 1–21 至末尾。两个后端头各仅有 `#pragma once`、一条本地公共头包含及一个明确后端的空特化；主模板另显式包含 SDK `<d3dx9.h>`，其空体继承依赖 `apiset`，不能认作固定 D3DX9 实现。三文件皆无 `#if` 局部分支、字段或自有构造/转换体；X11/X12 发布的是别名而非这三文件里的额外定义。原组各自本地源码差集闭合，定义净增 0；基类实现、实际布局/绑定与验收留原账。

[x28]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/color_xm.hpp#L1-L21
[x01]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/color_dx9.hpp#L1-L21
[x13]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/color_t.hpp#L1-L18
[x22]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/base/color_base_t.hpp#L15-L81
[x02]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/dx9layercommon.hpp#L8-L24
[x14]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/dxlcommon.hpp#L24-L57
[x10]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/Factories/factory.hpp#L12-L20
[x12]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/Factories/xmfactory.hpp#L8-L37
[x11]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/Factories/factory9.hpp#L8-L30
[rgb]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/api_lightdata.cpp#L511-L519
