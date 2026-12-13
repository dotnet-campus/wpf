# M08 X14/X36 DirectXLayer 公共表示：共同支持包

[模块权威账](index.md#x14-x36-common-support-local) · [原队列](../../plans/m08-device/queue-002.md#L65) · [X14 原组](checklist-005.md#x14-common-representation) · [X36 原组](checklist-006.md#x36-common-representation)

只核两个既有物理头中的类型声明、源码布局线索、预处理条件和直接依赖。引用行号取自工作区；下列布局描述不等于实测 ABI。

| 原键／读取位置 | 类型与布局证据 | 条件与直接依赖 |
|---|---|---|
| X14 `interfaces/dxlcommon.hpp`，[6–64](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/dxlcommon.hpp#L6) | `enum class dxapi { d3dx9, xmath }` 是后端模板参数的类型，不指定当前后端。前置声明 `vector2_t`、`vector3_t`、`vector4_t`、`quaternion_t`、`matrix_t`、`vector3pair_t`、`color_t`。`basetypes<apiset>` 主模板把六个 `*_base_t` 全部别名为无成员的 `dummy_t`；D3DX9 大小和布局兼容是注释所述的替代类型约定，不是主模板已提供的布局。`axis_2d`／`axis_3d`／`axis_4d` 依次声明 X/Y、X/Y/Z、X/Y/Z/W。 | `#pragma once`；无条件直接包含 `<memory>`、`<Windows.h>`；仅当 `TESTUSE_NOSTACKCAPTURE` **未定义**时包含 `AvalonDebugP.h`、`instrumentation.h`（15–18）。本头不按 `D3D9EXTENSIONS`／`DIRECTXMATH` 选路。 |
| X14 同头，[67–206](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/interfaces/dxlcommon.hpp#L67) | `vector3pair_t<apiset>` 公开继承 `std::pair<vector3_t<apiset>, vector3_t<apiset>>`，未声明自身数据成员；不据此推定两向量连续或特定偏移。`winerror` 有虚析构；`dxerror`、`hresult`、`errcode` 公开派生于它，后两者分别声明 `HRESULT hr`、`DWORD err_code`；`dxlayer_exception` 公开继承 `std::exception`，声明按值 `winerror error`，不是引用或指针。另有 `dxlayer_assert`、派生的 `invalid_index_assert`，以及用 `enable_if_t`／`is_floating_point` 约束默认模板参数的 `comparer`，后者无数据成员。 | 同一 `!defined(TESTUSE_NOSTACKCAPTURE)` 仅围住 `hresult` 和 `errcode` 构造体内的 `DoStackCapture` 调用（119–124、138–143），不围住类声明或字段；定义为 `0` 也会排除相应代码。`std::pair`、`std::exception` 等名字可见不代表相应标准头被直接列出；不展开传递提供者。 |
| X36 `XMath/xmcommon.hpp`，[6–62](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/XMath/xmcommon.hpp#L6) | 定义 `basetypes<dxapi::xmath>` 的类型显式特化，内部只有 `vector2_base_t`、`vector3_base_t`、`vector4_base_t`、`quaternion_base_t`、`matrix_base_t`、`color_base_t` 六个嵌套结构前置声明；没有这些结构的成员、尺寸断言或方法体。注释给出的兼容动机是 `BYTE*` 对象数组、重解释转换和指针步进；矩阵和颜色分别提到 `D3DMATRIX` 与 `D3DCOLORVALUE`／`D3DXCOLOR`。`vector4_base_t` 上方复述三分量／`D3DXVECTOR3`，这里只确认声明名，不把注释当布局证据。 | `#pragma once`；依次无条件直接包含 `"dxlcommon.hpp"`（X14）、`<d3d9types.h>`、`<DirectXMath.h>`；本头没有 `DIRECTXMATH` 宏守卫，也没有就这六种表示选择 SDK 类型的别名。 |

**接线回链。** [X10–X12 已交付证据](index.md#x10-factory-support-local)只说明首层条件和文本包含：X10 的 `DIRECTXMATH` 路由到 X12，X12 条件地直接列出 X36；X36 直接列出 X14。X10 另一分支到 X11，X11 首层列出的是 X02，不把 X14 记为 X11 的直接包含。工厂别名、目标头及重复边不扩大本包。X36 注释将六个定义指向 `base/`；具体定义保留 X22–X27，不以此回链证明头路径解析或实例化。

### 未证与后续取证

| 原归属 | 保留未证／未审 | 验收所需证据 |
|---|---|---|
| X14／X36，配置回链 H25/H78/H79 与 X10–X12 | 有效宏值与定义来源、包含搜索路径及大小写、PCH／传递包含、SDK 和工具链版本、实际消费者及后端绑定。 | 按目标、架构、翻译单元核有效配置和头解析，定位实际消费者；首层文本边或项目声明不能替代。 |
| X14／X36，具体定义留 X02、X22–X27 等原组 | 实例化／特化选择及实际大小、对齐、成员偏移、对象数组步长与兼容性；未把 `vector4_base_t` 的注释差异判为实现缺陷。 | 对照两后端实际定义及 SDK 类型；用适用消费者的读取顺序、偏移和步长核 ABI，再判注释和实现是否一致。 |
| X14 | 内联构析／赋值、异常及断言未按签名审查；队列中的分配辅助未建立独立签名归属。数值比较的两个定义已在 [`comparer` 续片](methods-x14-comparer.md#x14-comparer-review)另审，绑定及特殊浮点仍待证。 | 按原组分别盘点并审查；不从 `<memory>` 或类型声明推断分配行为，也不登记零方法。 |

本包不做消费者搜索、间接展开、有效绑定或运行验证；不开组、子域、模块或全局正式门。X36 的外层类型特化不是方法定义键；两个原组仍待完整展开。

<a id="backend-common-static-closure"></a>

## X02／X14／X36 整组覆盖补证

- **X02** [`dx9layercommon.hpp` 1–27](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/D3DX9/dx9layercommon.hpp)：原样 `#pragma once;`，包含公共头及 SDK math 头，六个基类名是 SDK typedef，无本地方法或条件体。**X36** 到 62，直接引公共头、D3D 类型和 XM SDK；六个嵌套前置声明不是定义，零方法。两者不是相同的基类实现。
- **X14** `dxlcommon.hpp` 1–230。保留[比较两键原证](methods-x14-comparer.md#x14-comparer-review)，另核下列 20 个手写体；不把条件调用拆复制键，也不把 SDK/标准库内部行为计入。

| 定义窗 | 完整方法集合与合同 |
| --- | --- |
| 67–98 | `vector3pair_t(const V&, const V&)` 转两参数给 `std::pair`；`vector3pair_t(Args&&...)` 转发参数包；`vector3pair_t(vector3pair_t&&)` 把具名 `source` 作左值传基类，并非显式 `std::move`；`operator=(const vector3pair_t&)` 顺序赋 first/second 并返自身。 |
| 101–145 | `~winerror()`、`~dxerror()` 空虚析构；`hresult(HRESULT)` 保存 hr、`hresult()` 委托 E_FAIL、`get_hr() const` 读值、`~hresult()` 空；`errcode(DWORD)` 保存错误码、`errcode()` 委托 DWORD(-1)、非 const `get_err()` 读值、`~errcode()` 空。两带值构造在 `TESTUSE_NOSTACKCAPTURE` 未定义时分别用 HRESULT 原值/Win32 转换值捕获栈；不改变存入值。 |
| 147–170 | `dxlayer_exception(const winerror&)` 按值初始化基类类型字段，可能切掉派生数据；无参及 `const char*` 重载以 `dxerror()` 初始化同字段，后者将消息传给 `std::exception`；`get_error() const` 借出成员，不还原派生类型。 |
| 175–202 | `dxlayer_assert::check<Args...>(bool)` 真时无操作，假时 `std::terminate`；`invalid_index_assert::terminate()` 以 `check(false)` 走同一终止链，无替代索引。 |

源内无独立分配助手；`<memory>` 仅为包含，不能凭队列标签补造定义。X14 静态 Reviewed 2→22，X02/X36 各零本地方法；三原组出差，实际栈捕获配置、布局、库与运行留证。
