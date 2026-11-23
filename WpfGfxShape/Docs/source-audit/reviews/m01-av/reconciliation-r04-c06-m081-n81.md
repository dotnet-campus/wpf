# R04/C06 / M01-F023-M081 / N81 静态补证

**原版双输出与字段来源**（`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av`）：`EvrPresenter.h:181–184,684–685` 将源标为可选 `__inout_opt MFVideoNormalizedRect *`，将目标标为必需 `__out LPRECT`；两者分别来自 presenter 按值持有的 `m_nrcSource` 和 `m_rcDest`。`evrpresenter.cpp:1496–1497` 初始化两字段为零，`3683–3699` 分别写入或清零同一字段（仅追字段来源，不重开 N80）。`3704–3721` 在源非空时先复制归一化源，源为空只跳过该写入，仍无条件复制目标，随后 `S_OK`。目标为空或双空超出调用前置条件；实现没有目标空检查、跳过分支或可据此断言的失败 HRESULT。不把 getter 空输出与 setter 空输入清零混同。

**候选搜索边界**：在生产源码 `WpfGfxShape/Code` 搜索 `GetVideoPosition|SetVideoPosition|MFVideoNormalizedRect|NormalizedSource|VideoPosition|IMFVideoDisplayControl|pnrcSource|m_nrcSource` 无命中；`Get.*Video.*(Rect|Position)|Get.*(Rect|Position).*Video` 仅命中取视频内存表面的调用；候选 `Core/Av` 的 `Get.*Rect|Get.*Position|Normalized|DestinationRect|SourceRect|VideoRect|Crop|Viewport|DrawVideo` 命中播放时钟位置与绘制注释，非位置矩形读回。仅为辨别职责，`Core/GeneratedDrawingResources.cs:194–199` 的 `Rect` 属于绘制资源；`Core/GeneratedDrawingInstructions.cs:54–60` 取动画值或该 `Rect`，只生成单矩形 `DrawVideo` 指令，不将 presenter 的源/目标状态写回调用者。未定位同职责入口、双字段连边或空输出合同；不排除异名、间接、生成或外部路径。

**配置边界**：原版 `core/av/av.vcxproj:42–64` 列出 PCH 与 presenter 编译项；候选 `WpfGfxShape/Code/WpfGfxShape/WpfGfxShape.csproj:3–16` 声明 `net10.0`、NativeAOT 共享库及条件化托管验收命名。不证明实际生成、入口绑定或可达配置；未扩绘制、格式协商、M082–M083 或 C07。

**处置**：N81 保持 `CandidateOnly / NeedsEvidence`、Confirmed0；不判等价、不等价、缺实现或缺陷。既有 Reviewed 保留；有限组、覆盖键、组外片及 known/Reviewed/Confirmed/NotImplemented 净增均为 0。M01 为 51/51 有限组、Reviewed1026/known1026、组外 0 片/0 键，完整分母 Unknown / MethodInventoryIncomplete。N81 窄门与 C06/R04/M01/全 13 模块正式父门不勾。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 `NotRun`，`Stage3GlobalLocked`。续接只见[唯一动态索引](index.md#stage2-evidence-blocker)。
