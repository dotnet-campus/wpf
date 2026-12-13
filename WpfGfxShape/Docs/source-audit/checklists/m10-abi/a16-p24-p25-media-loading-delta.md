# A16-P24–P25 媒体交互与加载状态直接合同

Owner `M10-S2-A16` · [原问题簇](module-issue-reconciliation-a16-d07.md#a16-issues) · [对象生产](a16-p17-factory-media-delta.md) · [P24 原包装](a16-p24-media-bool.md)／[P25 原包装](a16-p25-media-progress.md) · [DEF 控制](d05-p05-media-control.md)／[DEF 状态](d05-p06-media-state.md)。原路径限真实 `CWmpPlayer`，候选限已有本地身份，入口槽 11–15 回链既有证据。两边入口均短路空媒体且不写出参。

**托管直接边。** `Common/Graphics/wgx_exports.cs:71–99` 与 `WpfGfx/include/wgx_exports.cs:94–122` 两处文本均按同名 `EntryPoint` 导入：`SafeMediaHandle` 加 `bool`、`ref bool` 或 `ref double`，布尔未标 `MarshalAs`。不能把原 C++ `bool`／候选 `byte` 声明当成实际封送宽度证据。`MediaPlayerState.cs:96–146` 四个 getter 先验证 API、初始化为 false/0，再检查 HRESULT；失败不走属性返回，成功原样返回值，不换算、钳位或区分未知与零。

<a id="p24"></a>

| 原键 | 已处置的直接静态差异 |
|---|---|
| `A16:284` 拖动开关 | 托管 `MediaPlayerState.cs:318–334` 仅在变化时提交，HRESULT 成功才改自身缓存。[M01 M013](../../reviews/m01-av/M01-A10-M011-M015.md#m01-f078-m013--setisscrubbingenabledbool) 原先改目标再排队，排队失败不回滚；候选 slot11 对非零置真，Failed/Seeking 拒绝并不改值；接纳不保证下一次 seek 产生拖动帧。 |
| `A16:295` 正在缓冲 | [M01 M020](../../reviews/m01-av/M01-A10-M020.md) 原读锁内共享缓存，不刷新、无出口空槽保护。候选 slot12 拒空槽，先写 false，再判身份及本地状态；成功仍为 false，失败也不能当成“未缓冲”。 |
| `A16:306` 可暂停 | [M01 M021](../../reviews/m01-av/M01-A10-M021-M025.md#m01-f078-m021--canpausebool) 原拒空槽后读独立能力缓存；候选 slot13 对空槽返回 `E_POINTER`，有效槽先清零，按视频可用性和 owner 能力位 4 写真，关闭可返回错误；不据此认定纯音频能力等价。 |

<a id="p25"></a>

| 原键 | 已处置的直接静态差异 |
|---|---|
| `A16:317` 下载进度 | [M01 M022](../../reviews/m01-av/M01-A10-M021-M025.md#m01-f078-m022--getdownloadprogressdouble) 原请求 10ms 刷新，再读下载专属普通/超时缓存，刷新失败不写槽；候选 slot14 走共用 `Progress`，拒空槽、有效槽先清零，Closed/Opening 成功为 0，其他状态仅本地判定成功后为 1。 |
| `A16:328` 缓冲进度 | [M01 M023](../../reviews/m01-av/M01-A10-M021-M025.md#m01-f078-m023--getbufferingprogressdouble) 原读另一套缓冲普通/超时缓存，刷新失败不写槽；候选 slot15 复用 slot14 同体，不提供独立连续读数；候选成功 0 不表示已确认真实缓冲为零。 |

**正式递延决定（保留原两簇）。** [P24] 待授权冻结配置并确认 x86/x64 有效导入及布尔宽度、用哨兵比对失败写回，观察正常与 Seeking 切换开关、纯音频/视频暂停能力和缓冲事件；防止把接纳、缓存或错误当实际状态。[P25] 另核有效 double 槽及绑定，观察打开中、刷新超时/失败、本地就绪和渐进源，分开记录两个原键的 HRESULT、写槽和 UI 读数；防止把 0/1 当连续进度。当前权限不执行这些动作。5 个既有键的直接静态余差已处置（2 段），不新增签名、候选或问题，不勾正式门，不纳入 P26；四格 `NotRun`，`Stage3=GlobalLocked`。
