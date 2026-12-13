# I14-P01 · HRESULT 分类、转换与抛出

Owner `M10-S2-I14` · [原队列](../../plans/m10-abi/queue-001.md#L59) · [原账](checklist-003.md#i14-task) · [权威账](index.md#i14-local) · [动态](../../reviews/m01-av/index.md#m10-i14-p01-next)。本包只覆盖 I14a `WpfGfx/include/wgx_render.cs:762–1035` 的完整 HRESULT 职责；未关闭 I14 父项。路径相对 `src/Microsoft.DotNet.Wpf/src`。跨语言状态/码值只回链 [I12](i12-hresult-static-closure.md#i12-flow)，不重计 I12 支持包或 I13 调用者。

<a id="i14-p01-signatures"></a>
## 五个物理签名

| 原定义键与完整签名 | 效果、边界及生产对应 |
|---|---|
| `I14a:782` `internal static bool IsWindowsCodecError(int hr)` | 比较设施和组件掩码；忽略符号位，名称为分类而非失败判断。低位码本身不决定分类。`Common/Graphics/wgx_render.cs:763` 同式；候选相关 native HRESULT 常量见 I12，不存在从同位常量推出此分类器等价的边。 |
| `I14a:799` `internal static Exception ConvertHRToException(int hr)` | `Marshal.GetExceptionForHR(hr, (IntPtr)(-1))` 不用线程 IErrorInfo。若置 NT 位，仅去位后专判 NO_MEMORY，其余回原异常；未置 NT 位时按 NT 内存、WIC、MIL/AV、媒体播放器、几何及 D3DImage 等值表转换，其余回原异常。可直接调用，不先行校验负值；方法本身不显式 throw，未把默认回值宣称必非 null。生产 `Common:773–958` 对应；资源访问由历史 `SR.Get(SRID...)` 变为 `SR` 属性/`SR.Format`，历史 CAS 注解不在 Common，不由此判资源文本相同。I12 D3DImage 的两失败值会选不同 `ArgumentException` 资源文本。 |
| `I14a:992` `public static void Check(int hr)` | 非负（包括特殊成功码）立即返回；负值调用转换器并抛出，不把 `!=0` 当失败。`Common:966` 同语义；[I13](i13-import-static-closure.md#i13-imports) 的 `PreserveSig=false` 分支非此函数。 |
| `I14a:1009` `public static bool Succeeded(int hr)` | 仅按有符号 `int` 非负判成功；`0` 与其余非负均 true，最高位为 1 均 false。`Common:983` 同体。 |
| `I14a:1025` `public static bool Failed(int hr)` | 取 `HRESULT.Succeeded(hr)` 反值，不另作 facility 白名单。`Common:999` 同体。 |

本区没有配置专用方法、有效 struct 布局注解或本地 native 实现；字段均为常量。五方法无原生资源转持、设备锁、回调或句柄释放；异常转换可能分配对象，并保留部分包装异常链。`PresentationCore.csproj:19,35` 生产显式纳入 Common，不据同名纳入 I14a；候选 HRESULT 生产返回边与生产托管转换是两侧职责，不创建候选替身方法键。

## 停止点和保留证据

- [x] HRESULT 职责静态完成，新增五个原定义键；不重复登记已知 Common 消费或 I12 动态待证。
- [ ] 有效项目项、跨入口 HRESULT/异常资源、成功短路和异常身份仍 `NeedsEvidence`，沿 I12 正式相关合同后续取证；四格 `NotRun`。
- [ ] I14 其余静态职责仍开：I14a 前段数据、枚举及字段/类型投影，I14b 全部接口、GUID、原型、可能的本体及消费者与双向差集。不能由本包推断 I14 方法分母或关闭父项。
