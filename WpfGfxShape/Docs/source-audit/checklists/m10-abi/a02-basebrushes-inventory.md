# M10／A02 基础画刷：启动盘点与有限分批

<a id="a02-inventory"></a>

[原组](checklist-001.md#a02-task) · [权威账](index.md#a02-local) · [原队列 A02](../../plans/m10-abi/queue-001.md#L13) · [物理归属](../../inventory/m10-abi/files-001.md#L15-L16) · [唯一动态续接](../../reviews/m01-av/index.md#m10-a02-basebrushes-next)

唯一 owner `M10-S2-A02`；原队列候选 K3、前置 R/O，仅为定位标签。已全文静态核读原根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/` 下 `A02a api_basebrushes.cpp:1–446` 与 `A02b api_basebrushes.h:1–223`。原账没有既有 A02 方法编号；沿用物理文件键，以 `fileId:限定名所在行 + 完整签名` 定位；多行签名的起始范围另列。启动盘点时未审实现或候选，所有方法当时均为 `NotReviewed`；后续有限审查见本页签名证据与权威账。

## 本地显式定义：A02a

以下为文本定义；A02a 未见显式预处理分支包围方法定义，不等于有效配置已证。头文件配对列均指 A02b，不另立定义键。SAL 按原签名保留。

| 定义键（签名行） | 原签名 | 配对声明起始行 |
|---|---|---|
| `A02a:33`（33–38） | `HRESULT CGradientColorData::SetColors(__in_ecount(nCount) MilColorF const *pColors, UINT nCount)` | 70 |
| `A02a:111`（110–116） | `HRESULT CGradientColorData::AddColorWithPosition(__in_ecount(1) MilColorF const *pColor, FLOAT rPosition)` | 75 |
| `A02a:152`（151–155） | `HRESULT CGradientColorData::CopyFrom(__in_ecount(1) CGradientColorData const *pColorData)` | 80 |
| `A02a:190`（190–192） | `HRESULT CGradientColorData::ApplyOpacity(FLOAT rOpacity)` | 84 |
| `A02a:225`（225–227） | `CMILBrushGradient::CMILBrushGradient(__in_ecount_opt(1) CMILFactory *pFactory)` | 123 |
| `A02a:245` | `CMILBrushGradient::~CMILBrushGradient()`；头声明为 `virtual` | 127 |
| `A02a:257`（256–259） | `HRESULT CMILBrushGradient::SetColorInterpolationMode(MilColorInterpolationMode::Enum colorInterpolationMode)` | 161 |
| `A02a:278`（277–280） | `HRESULT CMILBrushGradient::SetWrapMode(MilGradientWrapMode::Enum wrapMode)` | 168 |
| `A02a:340`（340–344） | `void CMILBrushGradient::SetEndPoints(__in_ecount(1) MilPoint2F const *pptStartPointOrCenter, __in_ecount(1) MilPoint2F const *pptEndPoint, __in_ecount(1) MilPoint2F const *pptDirPointOrEndPoint2)` | 176 |
| `A02a:360`（359–364） | `void CMILBrushGradient::GetEndPoints(__out_ecount(1) MilPoint2F *pptStartPointOrCenter, __out_ecount(1) MilPoint2F *pptEndPoint, __out_ecount(1) MilPoint2F *pptDirPointOrEndPoint2) const` | 194；首参名 `pptCenter`，同一签名 |
| `A02a:379`（378–382） | `HRESULT CMILBrushGradient::SetColors(__in_ecount(nCount) MilColorF const *pColors, UINT nCount)` | 187 |
| `A02a:411`（411–414） | `HRESULT CMILBrushGradient::AddColorWithPosition(__in_ecount(1) MilColorF const *pColor, FLOAT rPosition)` | 182 |
| `A02a:439`（438–441） | `STDMETHODIMP_(void) CMILBrushGradient::GetUniquenessToken(__out_ecount(1) UINT *puToken) const` | 172；`STDMETHOD_(void, GetUniquenessToken)(...) const override` |

## 本地显式定义：A02b

| 定义键 | 原签名 | 条件 |
|---|---|---|
| `A02b:33` | `virtual bool CMILBrush::MayNeedNonPow2Tiling() const` | 无局部显式条件 |
| `A02b:38` | `virtual BOOL CMILBrush::ObviouslyHasZeroAlpha() const` | 同上 |
| `A02b:86` | `UINT CGradientColorData::GetCount() const` | 同上 |
| `A02b:91` | `__out_ecount(1) MilColorF *CGradientColorData::GetColorsPtr() const` | 同上 |
| `A02b:96` | `__out_ecount(1) FLOAT *CGradientColorData::GetPositionsPtr() const` | 同上 |
| `A02b:101` | `VOID CGradientColorData::Clear()` | 同上 |
| `A02b:147` | `override bool CMILBrushGradient::MayNeedNonPow2Tiling() const`（保留源文本写法） | `#if DBG`（131–159）；体引用 `A02b:33`。非 DBG 无此显式覆盖体，不为继承路径另造定义键 |
| `A02b:165` | `MilColorInterpolationMode::Enum CMILBrushGradient::GetColorInterpolationMode() const` | 无局部显式条件 |
| `A02b:200` | `MilGradientWrapMode::Enum CMILBrushGradient::GetWrapMode() const` | 同上 |
| `A02b:203` | `__out_ecount(1) CGradientColorData *CMILBrushGradient::GetColorData()` | 同上 |

`A02b:31` `virtual BrushTypes CMILBrush::GetType() const = 0` 与 `A02b:206` `virtual BOOL CMILBrushGradient::IsRadial() PURE` 为声明，无本地方法体；不当作缺实现。`A02b:17` 的 `BrushTypes` 是枚举，`A02b:27/55/67/116` 为四个类定义；`CMILBrushWithCache` 无本地显式成员体。隐式特殊成员、继承体及模板实例不计进该显式分母。

<a id="a02-support-boundary"></a>

## 直接支持与未闭合范围

以下路径相对 WpfGfx 原根。只定位本组的直接边，不转领文件或计入本组定义。

- **文本可见性：** `A02a:15` → `core/api/precomp.hpp:22/28/46/67`；`core/api/api_include.h:74–75` 先包含 A02b 再包含 A03 头。`core/api/api.vcxproj:57` 有 A02a 编译项；头包含和项目项都不是有效构建或生产绑定证据。`core/api/api_brush.h:96/150` 的派生关系仅定位，不审 A03。
- **共享体：** `common/shared/ResourceCache.h:80` 是 token 合同的纯虚声明，`:125–150` 为缓存基类及构析声明（含 `RESOURCE_CACHE_INITIAL_SIZE` 条件）；同目录 `ResourceCache.cpp:316/330` 定位构析共享体。`common/shared/milcom.h:68/73/78` 是 uniqueness 初始化、读取和更新的共享体。A02 梯度构造的 `CMILObject` 基类边回链 [A01 既有寿命证据](a01-com-lifetime.md#a01-com-lifetime-evidence)，不重审或改 A01。
- **模板体：** `common/shared/dynarray.h:30/38/47/108/122/143/152/531` 定位 `DynArray`、构造、缓冲指针、计数、重置、追加、批量追加、复制。A02b:108–109 使用颜色与位置两个实例；共享模板体不按元素类型或调用点重计。扩容、释放及实例的有效闭包仍待证。
- **生成类型及枚举宏：** `include/std.h:369–374` 文本先引入 `wincodec_private.h`，其 `:34–47` 给出有守卫的命名空间枚举宏；`std.h` 再引入 `wgx_core_types.h`。`include/wgx_core_types.w:329` 指向 `include/Generated/wgx_misc.h:24/892`；对应盘上 `include/processed/wgx_core_types.h:112/980`（颜色插值、环绕模式），其 `:80–100` 有带守卫的内核枚举宏，类型片受 `MILCORE_KERNEL_COMPONENT` 条件影响。`MilColorF`／`MilPoint2F` 定位到 processed 头 `:33/1063`；`std.h:372` → `wgx_render.h:24` → `wgx_render_types.h:27` 给出 `MIL_FORCE_DWORD` 文本。生成输入与输出只作支持边，Generated／processed 文件留 M12；不据此证明生成器实际执行、输出等价或生产选择。
- **签名与控制流宏：** `A02a:438` 与 `A02b:172/206` 保留 `STDMETHODIMP_`、`STDMETHOD_`、`PURE` 源拼写；本轮未闭合 SDK 宏及调用约定。`std.h:374` → `shared/inc/AvalonUtilP.h:17` → `shared/util/UtilLib/Public.h:20` 定位 `instrumentationapi.h`；`:32–45` 给出 `MIL_THR` 到赋值/检查宏，`:707` 给出 `IFC` 到 `IFGOTO`（`:507`），`:242/304–313` 给出 `RRETURN` 到返回检查。`Assert`、SAL、`ZeroMemory` 等不新增 A02 方法；未穷尽宏的有效展开、插桩或编译配置，也不把函数体运行分支拆成定义。

**A02 待证边界：** 局部分母为 **2 个物理文件、4 个类和 1 枚举、23 个显式方法定义（13 CPP＋10 头，含 1 个 DBG 条件体）**；另有 **13 条配对声明＋2 条纯虚声明**，增定义 0。启动盘点时逐实现 Reviewed **0**。正式类型/方法覆盖仍 `Unknown / MethodInventoryIncomplete`；隐式成员、有效宏/生成和构建选择、SDK 调用约定、生产调用/寿命闭包、候选映射/ABI 留待对应有限包或验收取证。启动盘点不含候选搜索或候选签名结论，不判缺实现。

<a id="a02-first-package"></a>

## 有界串行批次：基础表示 → 属性族 → 寿命

**A02-P01 基础表示**：原文窗仅 `A02b:17–59`，独占 `A02b:33,38`，见[有限静态证据](#a02-p01-evidence)。枚举、纯虚声明与缓存基类只作支持；排除全部 A02a、A02b:67 起的渐变数据及 A02b:147 的 DBG 覆盖体。

下表只记录各包的顺序与边界，不作调度；当前领取点只见[唯一动态续接](../../reviews/m01-av/index.md#m10-a02-basebrushes-next)。表内数字均为定义键的行号；同一键在其他包只可回链。

| 包 | 责任及独占定义键 |
|---|---|
| P01 | 基础表示：`A02b:33,38`。 |
| <a id="a02-p02-scope"></a>P02 | 渐变数据表示、读视图与清空（普通存取/重置合批）：`A02b:86,91,96,101`。 |
| <a id="a02-p03-scope"></a>P03 | 等距停靠点数据设置与失败清空：`A02a:33`。 |
| P04 | 单停靠点数据追加与失败清空：`A02a:111`。 |
| P05 | 渐变数据复制与失败清空：`A02a:152`。 |
| P06 | 渐变数据透明度：`A02a:190`。 |
| P07 | 渐变画刷插值、环绕及唯一性属性族：`A02a:257,278,439`，`A02b:165,200`。 |
| P08 | 渐变几何端点与平铺查询：`A02a:340,360`，`A02b:147`（仅 DBG，回链 P01）。 |
| P09 | 画刷颜色数据访问：`A02b:203`。 |
| P10 | 画刷设置颜色入口（参数、转发、token 与失败边界）：`A02a:379`；回链 P03，不重审被调体。 |
| P11 | 画刷追加颜色入口（参数、转发、token 与失败边界）：`A02a:411`；回链 P04，不重审被调体。 |
| P12 | 基础梯度画刷构造/析构同责合批：`A02a:225,245`；基类与成员寿命只作支持边。 |

分批覆盖算式：2＋4＋1＋1＋1＋1＋5＋3＋1＋1＋1＋2＝23；无批次共享定义计数。不勾正式子门；四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a02-p01-evidence"></a>

## A02-P01 基础表示（有限静态证据）

[原范围](#a02-first-package) · [原组逐签名账](checklist-001.md#a02-p01-reviewed) · [M10 权威账](index.md#a02-local) · [K3 定位](../../plans/m10-abi/mapping.md)。本包 owner `M10-S2-A02`。实际核读 `A02b api_basebrushes.h:17–59`，原路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，候选路径相对 `WpfGfxShape/Code/WpfGfxShape/`。其他原/候选窗口只定位直接支持或消费边，不转领定义。

**共同合同与直接支持：** 两个查询都是 `public` 类内虚定义、`const`、无显式参数或出参；所读两体无运行分支或局部预处理条件。以下结论以有效接收者且调用落在该基类体为限；不推定派生虚派发结果或无效 `this` 合同。两体均不读写对象字段、不转移引用或触碰缓存、锁、回调、设备；没有 HRESULT 或体内失败路径。

- `A02b:17–25`：`BrushTypes` 顺次为 `BrushSolid=1`、`BrushGradientLinear=2`、`BrushGradientRadial=3`、`BrushBitmap=4`、`BrushShaderEffect=5`，另有 `BRUSHTYPES_FORCE_DWORD = MIL_FORCE_DWORD`（宏边见[盘点](#a02-support-boundary)）。`:27–31` 中 `CMILBrush` 公开继承 `IUnknown`，纯虚 `virtual BrushTypes CMILBrush::GetType() const = 0` 消费该枚举；无本地体，不是缺实现。候选固色和位图表的 `[3]` 分别接返回 `1`、`4` 的 `GetType`、`GetBitmapType`（`Abi/NativeImmediateSolidRealization.cs:182/194/200–201/257–258`），只定位两类候选标签，不证明枚举宽度和完整对象布局。
- `A02b:45–59`：注释说明缓存用途；空类 `CMILBrushWithCache` 公开继承 `CMILBrush` 与 `CMILResourceCache`，不声明显式方法。直接共享支持 `common/shared/ResourceCache.h:125–150`：缓存基类公开继承 `IMILResourceCache`，受 `RESOURCE_CACHE_INITIAL_SIZE` 条件控制的是受保护的 `DynArrayIA`/`DynArray` 基类；缓存构析只有声明落在该窗。本包不选有效分支，不审缓存构析、对象偏移或隐式成员。候选 `Abi/NativeBitmapBrushLayout.cs:6–28` 仅见相对次级画刷基类的注释与顺序布局字段（表、缓存、opacity 等），不是原多继承对象的 ABI 证据。以上支持均增定义 0。

<a id="a02-p01-npot"></a>

### A02b:33 — `virtual bool CMILBrush::MayNeedNonPow2Tiling() const`

- **原定义 `A02b:33–36`：** 无条件返回 C++ `bool` 的 `false`。默认不给出可能需要非二次幂平铺的提示；不判断画刷类型、环绕方式或设备能力，不能推出所有派生画刷不需要此平铺。直接消费 `core/resources/BrushRealizer.cpp:887–903`：立即实现器借用画刷；空画刷返回 `false`，非空则虚调用，基类体是否执行取决于实际对象。调用者的空值分支不是本签名分支。
- **候选限深：** `Abi/NativeImmediateSolidRealization.cs:176–198/259–260` 的固色/位图画刷表 `[4]` 都装入 `delegate* unmanaged<nint, byte>` 的 `BrushNoTiling(nint self)`（`[UnmanagedCallersOnly]`），无条件返回 `0`，只在这些局部槽位上与基类默认值相符。该文件 `:158–166/221–222` 另有实现器表的 `NoTiling(Instance* self, nint context)`，显式 `Thiscall`，不是同一签名；`Abi/NativeResourceBrushRealization.cs:87–88` 同样只见带 context 的实现器侧查询线索。
- **候选消费边：** `Core/Direct3D9ImmediateBrushRealizer.cs:29/46–51/66/81/143–147` 构造注入 `Func<nint, bool>`，释放后抛出异常，零句柄返回 `false`，否则调用委托。核读 `Core/Direct3D9SurfaceRenderTarget.cs:1044–1061` 与 `Core/GeneratedHardwareBitmapOperations.cs:29–37` 的两个构造点，都给该参数传入 `static _ => false`；这不是委托绑定到上述画刷槽位的证据，也不是全生产路径证明。

<a id="a02-p01-alpha"></a>

### A02b:38 — `virtual BOOL CMILBrush::ObviouslyHasZeroAlpha() const`

- **原定义 `A02b:38–41`：** 无条件 `return false;`，转换成 `BOOL` 的零；并非 C++ `bool` 返回签名。默认是不确认 alpha 显然为零，并不保证像素或画刷不透明；不读取 alpha。直接消费 `core/resources/brush.cpp:104–124`：无当前 realization 时输出空；有对象时仅在 `SourceOver` 且虚查询为真时优化成空，否则保留借用的 realization。基类默认本身不触发该零 alpha 优化；合成模式是消费侧分支。
- **候选限深：** `Abi/NativeImmediateSolidRealization.cs:176–203/261–262` 画刷表 `[5]` 用 `delegate* unmanaged<nint, int>`，固色接 `ZeroAlpha(nint self)`（表指针后的第四个 `float` 等于零才返回 `1`），位图接 `BitmapZeroAlpha(nint self)`（`Native.Opacity == 0` 才返回 `1`）；否则返回 `0`。两者均标注 `[UnmanagedCallersOnly]`，依赖有效对应对象布局，区别于基类常量。只定位具体画刷的候选，不把非零返回的差异判作基类回归，也未定位与原 `SourceOver` 优化等价的绑定。
- **共用候选生产/交付边（仅到对象）：** 同文件 `:10–34/36–50/78–82/136–149/230–236` 表明 `Create` 设固色内嵌表，`CreateBitmap` 设位图表及 opacity 并挂在实现器上，`GetBrush`/`GetBrushCore` 依据位图、空状态与透明替代参数交出对应指针或零。只证实候选表的局部装接，不证实原调用者消费该候选对象，不展开寿命闭包。

<a id="a02-p01-ne01"></a>

### A02-P01 候选搜索边界与验收待证

本轮在 `WpfGfxShape/Code` 递归按 `MayNeedNonPow2Tiling|ObviouslyHasZeroAlpha|BrushTypes|CMILBrushWithCache` 查原拼名，按 `Direct3D9ImmediateBrushRealizer|ObviouslyZeroAlpha|HasZeroAlpha|ZeroAlpha|NonPowerOfTwoTiling` 查消费/替代形态，并在 `WpfGfxShape/Code/WpfGfxShape` 以 `Opacity\s*==\s*0|Alpha\s*==\s*0|BrushNoTiling|BitmapZeroAlpha|ObviouslyHasZeroAlpha` 复定位。原树只沿两个同名引用定位并核读上述直接消费窗口；原覆盖体只识别为界外，不展开。只使用列出的候选窗口，不穷尽间接虚调用、别名、生成绑定或其他画刷。

**A02-P01 待证（owner `M10-S2-A02`，映射 `NeedsEvidence`）：** `:33` 有同默认值的局部槽位，不能证实设备平铺选择实际走该槽；`:38` 有具体画刷槽位，未证默认体对应与 `SourceOver` 剪枝链。两个签名均未证实际生产对象、次级基类布局/调整、有效构建选择及 x86/x64 槽位、返回表示和调用约定。影响分别是平铺选择与零 alpha 绘制跳过，不能认定等价或缺实现。后续须另行授权，分别从实际平铺消费者与 `SourceOver` realization 消费者逆追对象工厂和调用点，再核对两架构有效布局、虚表、返回/调用合同；本包不关闭待证，不启动该取证。原定义可作有限静态 `Reviewed`，不等于 ABI 或运行通过。x86 Native / x64 Native / x86 Managed / x64 Managed 均 `NotRun`，`Stage3=GlobalLocked`。

<a id="a02-p02-evidence"></a>

## A02-P02 渐变数据表示、读视图与清空（有限静态证据）

[原范围](#a02-p02-scope) · [原组签名](checklist-001.md#a02-p02-reviewed) · [权威账](index.md#a02-local)。owner `M10-S2-A02`；仅审 `A02b api_basebrushes.h:86–105` 四个定义；`:59–85/106–109` 为上下文，`:203–204/214` 仅定位成员借用边，后者不作 P09 签名审查。原路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，候选路径相对 `WpfGfxShape/Code/WpfGfxShape/`。A02a 数据写入、失败清理、复制、透明度及画刷寿命均界外；共享模板/消费者/候选只作支持，增定义 0。

**共同表示与借用合同。** `A02b:108–109` 为两个独立的私有连续缓冲：`DynArray<MilColorF>` 和 `DynArray<FLOAT>`；没有交错 stop 结构。`common/shared/dynarray.h:30–50` 默认 `fZeroMemory=false`，无初始分配构造传 `NULL, 0, 0, sizeof(T)`；`dynarrayimpl.cpp:63–94` 据此初始化各自指针、容量、计数。因此初始两个视图均可为 NULL、计数为 0；相反，逻辑为空不保证指针为 NULL。`dynarrayimpl.cpp:111–120/271–316` 显示析构释放非初始分配的缓冲，增长可分配/重分配并更新地址。两个指针是借用的可写别名，不是快照、不转移所有权、不延长对象寿命；有效读取须有活对象及当前有效范围，不跨可能重分配或覆写的修改保留，不把清空后仍保留的地址当作有效元素。颜色与位置按索引配对是直接消费者的用法，不是这四体检查或强制的全局不变量。无并发快照或同步承诺。

**原消费边（限直接窗口）。** `core/hw/hwlineargradientcolorsource.cpp:267–277` 把两指针和共同计数交给纹理生成；`:298–320` 只在计数为正时逐项读颜色。`core/resources/gradientbrush.cpp:36–54` 断言单 stop 并把借用颜色交给 `SetColor`；`core/sw/swlib/swrast.cpp:785–799/826–852` 把三元组传给线性、径向或焦点颜色源入口。不从这些调用证明被调端是否留存指针。`core/resources/gradientbrush.h:178–197` 在取 opacity 前调用 `Clear`，只证调用顺序。设备锁、HRESULT、断言均在消费侧，不是四签名的本地行为。

<a id="a02-p02-count"></a>

- `A02b:86–89` — `UINT CGradientColorData::GetCount() const`：无局部预处理条件或运行分支；`dynarray.h:107–111` 直接读颜色数组 `Count`，初始或清空后为 0；不读位置计数、不校验两数组、不暴露容量、不修改状态，无出参、HRESULT 或本地失败分支。候选仅见 `Stops` 托管数组可用 `Length` 表示成对 stop 数（推断），未定位此独立计数签名或绘制侧计数绑定，见[下文](#a02-p02-ne01)。
- <a id="a02-p02-colors"></a>`A02b:91–94` — `__out_ecount(1) MilColorF *CGradientColorData::GetColorsPtr() const`：无局部预处理条件或运行分支；`dynarray.h:46–50` 将颜色 `m_pData` 转作 `MilColorF *`，不复制、不分配、不做空值/边界检查、无错误返回。`const` 约束接收者而非返回元素，SAL 不把空视图变成一个可解引用元素。候选的 `Stops` 引用可访问记录中的颜色值，未证独立连续颜色缓冲或同寿命的裸指针。
- <a id="a02-p02-positions"></a>`A02b:96–99` — `__out_ecount(1) FLOAT *CGradientColorData::GetPositionsPtr() const`：无局部预处理条件或运行分支；同一共享模板在位置数组上返回 `FLOAT *`，与颜色缓冲独立。无复制、分配、边界/空检查或错误返回；借用和 SAL 限制同上，唯一公开查询的计数仍来自颜色数组。候选位置为同记录内的 `double Position`，不是连续独立 `FLOAT` 视图，不据此判定绘制差异或 ABI 不兼容。
- <a id="a02-p02-clear"></a>`A02b:101–105` — `VOID CGradientColorData::Clear()`：无局部预处理条件或运行分支；先颜色后位置，均传 `FALSE` 给 `dynarray.h:119–129` 的 `Reset`；仅置两个 `Count=0`，`shrink` 分支不取，保留容量和缓冲地址，不分配、不释放、不抹字节，无 HRESULT、异常处理、同步或回调。重复清空仍为零；旧元素的逻辑范围消失，不因地址未变而可继续作为有效 stop。候选可提交空记录数组，但这是替换数组引用的更新路径，带依赖提交/通知；不是原地双计数归零的证据。

<a id="a02-p02-ne01"></a>

**限深候选与验收待证（owner `M10-S2-A02`）。** 在 `WpfGfxShape/Code` 递归查 `CGradientColorData|GetColorsPtr|GetPositionsPtr|GradientColorData` 未命中，按 `\.Stops\b|ReadOnlySpan<MilGradientStop>|class .*GradientBrush` 及线性/径向资源名定位下列窗口；`Abi` 下查 `Gradient|GetColorsPtr|GetPositionsPtr` 未命中。只据已读窗口，不穷尽别名、间接消费者、生成绑定或有效构建。K3 是原组候选定位标签，不是本包映射。

- `Core/GeneratedBrushResources.cs:14–15/89–101/149–158/161–173/183–195`：包记录是 `Pack=1` 的 `MilGradientStop(double Position, MilColorF Color)`；线性/径向 writer 把输入 span 复制到包。两更新入口通过头长、枚举、字节数及依赖检查后才进 `CommitGradient`；payload 不是记录宽度的整数倍则返回 malformed，不替换 `Stops`；否则转成托管数组后在提交回调中替换 `Stops`，有效零长度 payload 也走此路径。`Stops` getter 返回当前数组引用，不复制；从局部代码推断已有持有者仍可引用旧数组，而不会因替换被清空；没有原生裸指针稳定性或固定地址承诺。
- `Core/GeneratedTransformResources.cs:146–168`：依赖提交添加监听、替换依赖、执行数据提交、移除旧监听并通知；未取证异常回滚或数据/监听的原子性。`Core/GeneratedProtocol.cs:460–461/524–540` 仅证命令分派至可空的资源更新 handler，`Core/GeneratedValueResources.cs:295–296` 仅证同类型资源的工厂分支，未证生产 handler／绘制链实际装接，也未定位独立 clear 入口。
- 四键均为 `source=SourceLocated / review=Reviewed`（只指本包文字与分支）及 `mapping=NeedsEvidence / finding=NeedsEvidence`。待证影响：实际绘制的 stop 数、颜色/位置配对与精度、修改/清空后旧视图能否被消费，以及两架构边界表示。后续仅在另行授权时，从实际绘制消费者逆追资源创建、handler 和数据投影，核空/单/多 stop、修改与重置前后视图及所有权；若确有原生边，再取有效配置、x86/x64 布局与调用约定。当前不推定 ABI、生产绑定、等价、缺实现或缺陷，不关闭待证。x86 Native / x64 Native / x86 Managed / x64 Managed 均 `NotRun`；`Stage3=GlobalLocked`。
