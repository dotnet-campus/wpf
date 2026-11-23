# R04/C06 / M01-F023-M080 / N80 静态补证

**原版**：`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/EvrPresenter.h:684–685` 显示 presenter 按值分别持有归一化源 `MFVideoNormalizedRect m_nrcSource` 和目标 `RECT m_rcDest`。`evrpresenter.cpp:3674–3702` 中，`pnrcSource` 非空复制到源字段、为空只清零源字段（3683–3690）；`prcDest` 非空复制到目标字段、为空只清零目标字段（3692–3699）。两支各自执行，双空则双清；空不是保留旧值，也不是恢复全幅归一化源；最后返回 `S_OK`。

**候选仅核一条邻近属性边**（相对 `WpfGfxShape/Code/WpfGfxShape`）：`Core/GeneratedProtocol.cs:472` 分派 `MilCommand.VideoDrawing`；`Core/GeneratedDrawingResources.cs:53–57,194–199` 的命令只有一个按值 `MilRectD Rect`、player 和矩形动画句柄，`GeneratedVideoDrawingResource.ProcessUpdate` 校验载荷和句柄后将矩形提交到绘制资源自身的 `Rect`。`Core/GeneratedDrawingInstructions.cs:54–59` 仅用于辨认其职责：把该值（有动画时取动画值）写入 `DrawVideo` 指令。这证明候选绘制目标矩形独立归绘制资源持有；不证明源矩形存在或持有在哪里，也不把 player/动画句柄当作源/目标矩形指针。此边无两个可空矩形输入，无按空指针分别重置的分支；这不是已定位的 `SetVideoPosition` 同职责边。

**搜索边界和配置**：在生产源码 `WpfGfxShape/Code` 搜索 `SetVideoPosition|GetVideoPosition|MFVideoNormalizedRect|NormalizedSource|VideoPosition|IMFVideoDisplayControl|pnrcSource|m_nrcSource` 无命中；在候选 `Core/Av` 搜索 `DrawVideo|DestinationRect|SourceRect|Crop|Viewport|VideoRect` 只命中 `IndependentMediaIdentity.cs:114` 的注释，未定位同职责入口。不排除异名、间接、生成或外部路径。原版 `core/av/av.vcxproj:42–64` 列出 PCH 与 presenter 编译项；候选 `WpfGfxShape.csproj:3–16` 声明 `net10.0`、NativeAOT 共享库及条件化托管验收命名，不证明实际生成或宿主接入。未扩格式协商、实际绘制、M081–M083 或 C07。

**处置与不变量**：N80 保持 `CandidateOnly / NeedsEvidence`、Confirmed0；待证为真实同职责入口、源/目标字段连边及分别重置的合同。不判等价、不等价或缺实现。保留既有 Reviewed；有限组、覆盖键、组外片及 known/Reviewed/Confirmed/NotImplemented 净增均为 0；M01 仍为 51/51 有限组、Reviewed1026/known1026、组外 0 片/0 键，完整分母 Unknown / MethodInventoryIncomplete。窄门和 C06/R04/M01/全 13 模块正式父门均不勾。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 `NotRun`，`Stage3GlobalLocked`。续接只见[唯一动态索引](index.md#stage2-evidence-blocker)。
