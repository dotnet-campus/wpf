# A11 API 工具有限证据账

Owner `M10-S2-A11` · [原队列](../../plans/m10-abi/queue-001.md#L22) · [物理清单](../../inventory/m10-abi/files-001.md#L33-L34) · [原签名账](checklist-001.md#a11-task) · [权威账](index.md#a11-local)。源码前缀 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/`；A11a=`api_utils.cpp`，A11b=`api_utils.h`。

<a id="p01"></a>
## P01 工具源／头首窗：仅盘点

[领取](a10-shader.md#p15-next) · [动态](../../reviews/m01-av/index.md#m10-a11-p01-next)。实读 A11a:1–80、A11b:1–31（EOF）。A11a:36–80 是跨窗定义的已读部分，原签名 `HRESULT HrValidateInitializeCall(__in_opt HWND hwnd, MilWindowLayerType::Enum eWindowLayerType, MilRTInitialization::Flags dwFlags)`；A11b:25–29 是同一签名的声明，不重复计数。闭合前不登记显式键。A11a:22 的 PCH 与 A11b:23 的 pragma 只作支持线索，注释中的版本转换不作为额外定义证据。+0／+0；未做方法审查。

<a id="p01-next"></a>
唯一后继 A11-P02：仅盘点 A11a:81–160（遇 EOF 即止），闭合 :36 后计一次；A11b 已 EOF 不重复读窗。

<a id="p02"></a>
## P02 工具源尾窗：仅盘点

[领取](#p01-next) · [动态](../../reviews/m01-av/index.md#m10-a11-p02-next)。实读 A11a:81–88（EOF）；:82–84 闭合定义，:85–88 空白。唯一显式键 A11a:36（36–84）`HRESULT HrValidateInitializeCall(__in_opt HWND hwnd, MilWindowLayerType::Enum eWindowLayerType, MilRTInitialization::Flags dwFlags)`，配 A11b:25–29；头无定义。+1／+0，`SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`，不以物理 EOF 推知正式分母。

<a id="p02-next"></a>
唯一后继 A11-P03：只静态审查 A11a:36 的 HWND、互斥掩码、允许掩码和错误返回，核直接调用／K4-K5 布局及模式映射线索；不将支持或调用方计作 A11 方法。

<a id="p03"></a>
## P03 初始化参数校验：有限静态审查

[领取](#p02-next) · [动态](../../reviews/m01-av/index.md#m10-a11-p03-next)。核 A11a:36–84／A11b:25–29。以 `S_OK` 开始，不写输出或转移引用。

1. `hwnd && !IsWindow(hwnd)` 时经 `IFC` 进入 Cleanup，错误为 `HRESULT_FROM_WIN32(ERROR_INVALID_WINDOW_HANDLE)`；NULL 跳过句柄校验，`eWindowLayerType` 形参未读，不据注释推导全屏判断。
2. `SoftwareOnly | UseRefRast | UseRgbRast` 提取的三位中超过一位为 `E_INVALIDARG`；随后补集检查只允 :64–76 的掩码。`SoftwareOnly` 未单列在补集的允许表达式中，不能脱离 `TypeMask` 值把它断定为被拒；类型／呈现掩码内部的组合不在此层逐一校验。
3. 成功或失败汇合 :82–84 `RRETURN(hr)`，入口无显式锁。不把返回包装当新方法。

WpfGfx 查 `HrValidateInitializeCall(`，所见调用 `core/api/api_factory.cpp:674–696` 先取 display set、再校验、后 Create，失败走同一 Cleanup。K4 `ProjectedBoundsExports.cs:9–23` 是几何指针与数值校验；K5 `SystemPolicyExports.cs:11–28` 是进程策略开关／查询；都不能替代 HWND 与 flags 的联合合同。

<a id="a11-ne01"></a>
**A11-NE01**：Abi 根查 `HrValidateInitializeCall|UseRefRast|UseRgbRast|DisableMultimonDisplayClipping|PresentUsingMask|MilRTInitialization` 零命中，有界候选未验收，不断言缺实现。留 A11：有效掩码、窗口状态、调用策略及 HRESULT 对应；先核生成枚举与消费者，再沿候选创建路径做合同对照。+0／+1。

<a id="p03-next"></a>
唯一后继 A11-P04：仅处置 A11 的 PCH、旗标类型与诊断支持并核两个物理键、一个显式签名的双向账目；正式门与原待证不动。

<a id="p04"></a>
## P04 支持处置与有限双向对账

[领取](#p03-next) · [动态](../../reviews/m01-av/index.md#m10-a11-p04-next)。A11a:22 消费 `precomp.hpp`；后者 :46/67 分别包含 API 汇总头和类型头，`api_include.h:65` 回连 A11b:25–29 声明；A11b:23 pragma 只作头文件支持。保留 A12/A14 自身 owner，不计入 A11 方法。

已读 `include/Generated/wgx_misc.h:670–696/779–813`：在该文本的定义中，`TypeMask=0x3` 包含 `SoftwareOnly=0x1`，而 `UseRefRast=0x01000000`、`UseRgbRast=0x02000000` 是独立位；`Null=0x3` 与软件位重叠。因此对这份常量定义，`Null` 单独不触发三位互斥，但与任一参考光栅位组合会触发；不由此推断有效生产头或下游接受 Null。`PresentUsingMask=0xC0000000` 包含四种取值。窗口层类型是签名依赖，不改变 [P03](#p03) 所见未读形参。`instrumentationapi.h:242–243/694–707` 为 `RRETURN`／`IFC` 的包装线索，生产绑定仍留 [A11-NE01](#a11-ne01)。

原队列 :22 和物理清单 :33–34 各核一次：A11a/A11b 均属域 A、owner A11，两窗至 EOF；[P02](#p02) 1 个源定义和 0 个头内联，与原签名框 [P03](#p03) 回链一致，头声明不重复计。双向差集、重复键和缺审查回链均为 0。+0／+0，A11 **1／1**，M10 **289／289**；正式分母、待证和父门不变。

<a id="p04-next"></a>
唯一后继 A12-P01：按[原队列](../../plans/m10-abi/queue-001.md#L23)与[物理键](../../inventory/m10-abi/files-001.md#L35-L36)，仅盘点 `precomp.cpp`／`precomp.hpp` 各 :1–80（遇 EOF 即止），区分 PCH 包含与显式定义，不从首窗推全组零方法。