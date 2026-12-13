# A15 API 渲染上下文有限证据账

Owner `M10-S2-A15` · [队列](../../plans/m10-abi/queue-001.md#L26) · [物理键](../../inventory/m10-abi/files-001.md#L39) · [签名账](checklist-001.md#a15-task) · [权威账](index.md#a15-local)。A15=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/api_rendercontext.h`。

<a id="p01"></a>
## P01 渲染上下文头首窗：仅盘点

[领取](a14-include.md#p02-next) · [动态](../../reviews/m01-av/index.md#m10-a15-p01-next)。实读 A15:1–80。:17–18 为类型前置声明；:20–21 开启 `CContextState` 结构体但未闭合。:31、:33、:43 是指针成员和默认初始化，不是显式方法；关于显示集保留引用、DPI 指针为弱引用的 :23–42 注释仅作后续寿命审查线索。:51–76 列单位、3D 变换、深度／剔除和裁剪状态；:78–80 是跨窗注释，不是签名起点。未见显式方法定义或跨窗方法起点，不从成员初始化推算隐式方法。+0／+0，A15 **0／0**、M10 **289／289**；不是整文件结论。

<a id="p01-next"></a>
唯一后继 A15-P02：仅盘点 `api_rendercontext.h:81–160`（遇 EOF 即止）；继续区别声明、内联定义及跨窗起点。

<a id="p02"></a>
## P02 渲染上下文头第二窗：仅盘点

[领取](#p01-next) · [动态](../../reviews/m01-av/index.md#m10-a15-p02-next)。实读 A15:81–160。:86–108 是状态成员；本窗闭合两个类内定义键：`:110` `CContextState::CContextState(BOOL)`（:110–147，默认实参不是独立签名），`:149` `CContextState::~CContextState()`（:149–154）。`:124` 的 2D-only 分支条件属于同一构造签名，不重计；`:156–160` 只引出后继方法注释，无跨窗定义起点。本包不做逐签名审查：+2／+0，A15 **2／0**、M10 **291／289**。

<a id="p02-next"></a>
唯一后继 A15-P03：仅盘点 `api_rendercontext.h:161–240`（遇 EOF 即止），记录闭合定义及跨窗起点；不提前勾审查。

<a id="p03"></a>
## P03 渲染上下文头第三窗：仅盘点

[领取](#p02-next) · [动态](../../reviews/m01-av/index.md#m10-a15-p03-next)。实读 A15:161–240，闭合四个 `CContextState` 类内定义：`:171–183` `GetSamplingSourceCoordSpace() const`，`:189–204` `GetCurrentOrDefaultDisplaySettings()`，`:211–224` `GetDisplaySettingsFromDisplaySet(CDisplaySet const*, UINT)`，`:229–232` `GetDpiProvider() const`。`:236` `SetDpiProvider(IDpiProvider*)` 已开始，但 `:240` 仍在体内，交尾窗闭合后只按 `:236` 入账一次。不勾逐签名审查。+4／+0，A15 **6／0**、M10 **295／289**。

<a id="p03-next"></a>
唯一后继 A15-P04：盘点 `api_rendercontext.h:241–320`（遇 EOF 即止），闭合 :236 并定位其他显式定义；不提前勾审。

<a id="p04"></a>
## P04 渲染上下文头尾窗：仅盘点

[领取](#p03-next) · [动态](../../reviews/m01-av/index.md#m10-a15-p04-next)。实读 A15:241–251（EOF）；:241 闭合 `CContextState::SetDpiProvider(IDpiProvider*)`，以 :236 起点唯一入账；:242 闭合结构体，余为注释和空行。四窗合计七个显式定义，不推定隐式成员或有效 ABI。+1／+0，A15 **7／0**、M10 **296／289**。

<a id="p04-next"></a>
唯一后继 A15-P05：逐签名审查构造、析构及采样坐标空间 `:110/:149/:171`，记录状态、寿命和配置边界。

<a id="p05"></a>
## P05 构析与采样坐标空间：有限静态审查

[领取](#p04-next) · [动态](../../reviews/m01-av/index.md#m10-a15-p05-next)。

- **`:110` `CContextState(BOOL)`**（:110–147）：默认 `FALSE`；两路径均初始化裁剪、像素单位、空渲染状态、`In3D=false`、单位变换、时间和空吸附栈。仅非 2D-only 路径显式写入三套 3D 矩阵、投影视口变换及剔除／深度默认值；不从本体推定其他成员构造行为，也不证明后续调用在 2D-only 路径跳过所有 3D 字段。
- **`:149` `~CContextState()`**（:149–154）：只对 `m_pDisplaySet` 调用 `ReleaseInterface`；`:31` 的默认空值使空路径语义依赖该辅助合同。没有对 DPI 弱指针做释放调用；`:33` 的缓存指针未单独释放。调用目标和寿命边界不能由析构体单独证明。
- **`:171` `GetSamplingSourceCoordSpace() const`**（:171–183）：唯一输入为 `In3D`；真返回 `BaseSampling`，假返回 `Device`，不更新状态。坐标转换、标志写入和读者选择属于调用方证据。

<a id="a15-ne01"></a>
**A15-NE01**：待用调用点核对 2D-only 构造后 3D 字段读写顺序及 `In3D` 的生产／消费；另核 `ReleaseInterface` 对空值和引用的合同，以及显示集／DPI 指针持有与释放时序。仅有限静态 Reviewed，+0／+3，A15 **7／3**、M10 **296／292**；不关闭正式门。

<a id="p05-next"></a>
唯一后继 A15-P06：逐签名审查两个显示设置访问器和两个 DPI 访问器 `:189/:211/:229/:236`，区分缓存、替换和弱借用。

<a id="p06"></a>
## P06 显示设置与 DPI 访问器：有限静态审查

[领取](#p05-next) · [动态](../../reviews/m01-av/index.md#m10-a15-p06-next)。

- **`:189` `GetCurrentOrDefaultDisplaySettings()`**（:189–204）：缓存非空直接返回；缓存为空且无显示集才调用 `GetCurrentDisplaySet` 填充显示集，随后读默认设置、缓存并返回。两个 `Assert` 不能证明其他配置中的非空保证；本体无显式失败回退。
- **`:211` `GetDisplaySettingsFromDisplaySet(CDisplaySet const*, UINT)`**（:211–224）：断言入参非空；仅非空入参触发 `ReplaceInterface`，随后无条件从当前显示集按 `index` 取设置并覆盖缓存。空入参跳过替换，不能据此承诺旧显示集必存在；索引校验及引用替换次序由被调方决定。
- **`:229` `GetDpiProvider() const`**（:229–232）：返回成员的 `const` 指针视图，不取引用、不申请默认实例；默认空值来自 :43。
- **`:236` `SetDpiProvider(IDpiProvider*)`**（:236–241）：直接替换弱指针，可写空；虽 :234–235 注释提及释放旧实例，本体无释放或 `AddRef`。不以注释证明调用者的对象仍存活。

<a id="a15-ne02"></a>
**A15-NE02**：待核 `GetCurrentDisplaySet`、`GetDisplaySettings`、`ReplaceInterface` 的非空、索引和引用合同，以及 DPI 生产者在置换、清空和销毁时的顺序；按配置区分断言与实际保护。A15-NE01 保留。+0／+4，A15 **7／7**、M10 **296／296**；仅有限静态 Reviewed，正式门不动。

<a id="p06-next"></a>
唯一后继 A15-P07：核对单一物理键、A14 包含边、七个定义／审查回链及两项待证，合为一个普通支持处置与有限双向对账包。

<a id="p07"></a>
## P07 头文件支持与有限双向对账

[领取](#p06-next) · [动态](../../reviews/m01-av/index.md#m10-a15-p07-next)。按 `api_rendercontext.h` 在 WpfGfx 子树反查，只命中 [A14](a14-include.md#p02) 的 `api_include.h:72` 直接包含；A12 等 PCH 是经 A14 接入的文本链，不能证明有效展开或布局。A15:15 头保护、:17–18 前置声明、:20–108 的状态与成员声明作为同一物理键的支持证据，不另计签名。队列 :26、清单 :39 与 A15 一键一处置，双向差集和重复均为零。

逐键回核：`:110/:149/:171` → P05，`:189/:211/:229/:236` → P06；与 P02–P04 的七个闭合定义及签名账逐一吻合，两个方向差集、重复和缺审查回链均为零。+0／+0，A15 **7／7**、M10 **296／296**。A15-NE01／02 留待证；A15 `PendingExpansion`、正式分母未知、正式门未勾、四格 `NotRun`、`Stage3=GlobalLocked`。

<a id="p07-next"></a>
唯一后继 A16-P01：按[原队列](../../plans/m10-abi/queue-001.md#L27)及[物理键](../../inventory/m10-abi/files-001.md#L40)，仅盘点 `exports.cpp:1–80`（遇 EOF 即止）；记录定义及跨窗起点，不推定 DLL 导出绑定。
