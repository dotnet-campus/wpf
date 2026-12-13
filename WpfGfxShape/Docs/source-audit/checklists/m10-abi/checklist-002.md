# M10 组页002

[模块索引](index.md) · [规则](../rules.md) · [原queue](../../plans/m10-abi/queue-001.md) · [物理路径001](../../inventory/m10-abi/files-001.md) / [002](../../inventory/m10-abi/files-002.md) · [上一页](checklist-001.md) · [下一页](checklist-003.md)

17组/20文件；正式验收按各组状态，D04、C07、C10 已静态闭合，不改变本页的方法分母 Unknown / MethodInventoryIncomplete。三个子门依规则包括完整签名/定义行/条件/原methodId及共享去重、逐签名有限审查和支持/映射处置、证据状态同步回读。零方法须证据，无法解析保持NeedsEvidence；Unmapped不跳审，不凭同名缺失判缺实现。不预造空review。

<a id="d02-task"></a>

- [ ] M10-S2-D02 — D02；[queue D02](../../plans/m10-abi/queue-001.md#L29)；[权威账](index.md#d02-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] [静态父项](d02-wpfgfx-sources-static-closure.md#d02-disposition)：单原键、零本地方法，配置声明及消费边界已处置；[P01](d02-p01-dll-sources.md) 不重计。
  - [ ] 正式验收：实际导入、变量求值和链接消费待证。
  - [x] 整包结转；[动态](../../reviews/m01-av/index.md#m10-d02-closeout-next)。[组合模块核验](module-verification-a13-d07.md)。
<a id="d03-task"></a>

- [ ] M10-S2-D03 — D03；[queue D03](../../plans/m10-abi/queue-001.md#L30)；[权威账](index.md#d03-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] [静态父项](d03-wpfgfx-resource-static-closure.md#d03-disposition)：单原键、零本地方法；版本及 ETW 来源／条件／消费边已处置；[P01](d03-p01-dll-resource.md) 不重计。
  - [版本生产调用与资源消费](d03-native-version-producer-delta.md)已补静态接线，不重计。
  - [ ] 正式验收：有效资源输入、宏和实际产物资源待证。
  - [x] 整包结转；[动态](../../reviews/m01-av/index.md#m10-d03-closeout-next)。[组合模块核验](module-verification-a13-d07.md)。
<a id="d04-task"></a>

- [ ] M10-S2-D04 — D04a/D04b；[queue D04](../../plans/m10-abi/queue-001.md#L31)；[权威账](index.md#d04-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] [静态父项](d04-pch-static-closure.md#d04-disposition)：两原键、零本地方法、PCH 生产／消费；[P01](d04-p01-dll-pch.md) 不重计。
  - [ ] [正式验收](d04-pch-static-closure.md#d04-disposition)：实际宏集、头解析、PCH 生效配置及产物待证。
  - [x] 整包同步三账；[唯一续接](../../reviews/m01-av/index.md#m10-d04-closeout-next)。[组合模块核验](module-verification-a13-d07.md)。
<a id="d05-task"></a>

- [ ] M10-S2-D05 — D05；[queue D05](../../plans/m10-abi/queue-001.md#L32)；[权威账](index.md#d05-local)；静态闭合，正式 `NeedsEvidence`。
  - [P01 导出定义首窗](d05-p01-def-first.md)：文本声明登记，未达 EOF；有效 `.i`、定义绑定与候选出口待证。
  - [P02 余窗与生成边](d05-p02-def-tail.md)：文本至 EOF，生成声明已串接；实际产物与出口待证。
  - [P03 引用、查询与工厂](d05-p03-com-factory-exports.md)：原定义和候选命名声明已回链，实际导出待证。
  - [P04 工厂、资源与位图目标](d05-p04-factory-resource-target.md)：原定义和命名声明已回链，ABI 与实际绑定待证。
  - [P05 媒体生命周期、控制与位置](d05-p05-media-control.md)：命名声明已回链，实际 ABI、行为和绑定待证。
  - [P06 媒体状态、进度、元数据与通知](d05-p06-media-state.md)：命名声明已回链，描述符、回调及实际绑定待证。
  - [P07 双缓冲、流、系统参数与版本](d05-p07-buffer-stream-version.md)：候选声明已定位，UCE 版本定义只回连路径，有效配置与实际绑定待证。
  - [P08 合成、连接与通道](d05-p08-composition-connection.md)：14 条原 Q02 定义与候选声明已定位，累计 54／106；实际绑定待证。
  - [P09 播放器、工具与消息／命令](d05-p09-player-messages-commands.md)：新增 21 条，累计 75／106；播放器条件分支不增方法键，有效分支待证。
  - [P10 几何及剩余出口](d05-p10-geometry-tail.md)：新增 31 条，累计 106／106 文本命名对照；有效配置、实际绑定及 ABI 待证。
  - [P11 有限支持对账](d05-p11-support-reconciliation.md)：文本生产／消费与候选声明链已对账；有效 `.i`、PE、实际绑定与 ABI 仍待证，D05 不关正式门。
  - [x] [静态父项](d05-wpfgfx-def-static-closure.md#d05-disposition)：单原键、零本地方法；106 条既有文本映射及生成边已对账。
  - [ ] 正式验收：生效宏、`.i`、实际 PE、绑定与 ABI 待证。
  - [x] 整包结转；[动态](../../reviews/m01-av/index.md#m10-d05-closeout-next)。[组合模块核验](module-verification-a13-d07.md)：106 条为原文本，不是 PE 或方法分母。[候选反配](module-candidate-named-exports.md)已回读；[Core 参考归属](module-candidate-residual-contracts.md#core-reference)已作仓内静态处置；不变更 DEF 或正式绑定待证。[候选声明余差](module-candidate-signature-delta.md)回读结转，复用已有签名，不新增原键。
<a id="d06-task"></a>

- [ ] M10-S2-D06 — D06；[queue D06](../../plans/m10-abi/queue-001.md#L33)；[权威账](index.md#d06-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] [静态父项](d06-wpfgfx-solution-static-closure.md#d06-disposition)：单原键、零本地方法；四格映射、登记及归组已对账；[P01](d06-p01-dll-solution.md) 不重计。
  - [ ] 正式验收：实际 solution 解析、有效映射和产物待证。
  - [x] 整包结转；[动态](../../reviews/m01-av/index.md#m10-d06-closeout-next)。[组合模块核验](module-verification-a13-d07.md)。
<a id="d07-task"></a>

- [ ] M10-S2-D07 — D07；[queue D07](../../plans/m10-abi/queue-001.md#L34)；[权威账](index.md#d07-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] [静态父项](d07-wpfgfx-project-static-closure.md#d07-disposition)：单原键、零本地方法；配置、架构、DEF／资源及引用已对账；[P01](d07-p01-dll-project.md) 不重计。
  - [ ] 正式验收：有效导入及实际入口、库、资源和 PE 待证。
  - [x] 整包结转；[动态](../../reviews/m01-av/index.md#m10-d07-closeout-next)。[组合模块核验](module-verification-a13-d07.md)。
**D02–D07 问题双向对账：** [D02／D03／D04／D06／D07 待证行](module-issue-reconciliation-a16-d07.md#L55-L59)及 [D05 P01–P11](module-issue-reconciliation-a16-d07.md#d05-issues)已回链原组，不关闭正式待证。

**C01–C11 模块组合核验：** [逐组覆盖、局部候选回链与独立缺口](module-verification-c01-i17.md)。[逐包双向对账](module-issue-reconciliation-c01-c11.md)已全文回读后结转 C 全域 35 包／24 个开放追踪簇，不改以下正式复选框。

<a id="c01-task"></a>

- [ ] M10-S2-C01 — C01；[queue C01](../../plans/m10-abi/queue-001.md#L35)；[权威账](index.md#c01-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] `C01:19` `extern "C" BOOL DllMain(HINSTANCE, ULONG, CONTEXT*)` — [P01 静态签名与职责](c01-p01-control-entry.md)；CRT 与候选绑定待证。
  - [x] [静态父项](c01-control-entry-static-closure.md#c01-disposition)：单原键、一个既有入口定义及职责边界已对账。
  - [ ] 正式验收：实际编译、入口符号、CRT 与候选职责映射待证。
  - [x] 整包结转；[动态](../../reviews/m01-av/index.md#m10-c01-closeout-next)。
<a id="c02-task"></a>

- [ ] M10-S2-C02 — C02；[queue C02](../../plans/m10-abi/queue-001.md#L36)；[权威账](index.md#c02-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] `C02:17` `HRESULT WINAPI MediaControl_CanAttach(PCWSTR, BOOL*)` — [P01](c02-p01-control-exports.md)。
  - [x] `C02:35` `HRESULT WINAPI MediaControl_Attach(PCWSTR, void**)` — [P01](c02-p01-control-exports.md)。
  - [x] `C02:55` `void WINAPI MediaControl_Release(void*)` — [P01](c02-p01-control-exports.md)。
  - [x] `C02:60` `HRESULT WINAPI MediaControl_GetDataPtr(void*, void**)` — [P01](c02-p01-control-exports.md)；四项实际绑定及 ABI 待证。
  - [x] [静态父项](c02-control-exports-static-closure.md#c02-disposition)：单原键、四个原方法键及上下游边界已对账。
  - [ ] 正式验收：实际 PE、封送、失败和寿命等价待证。
  - [x] 整包结转；[动态](../../reviews/m01-av/index.md#m10-c02-closeout-next)。
<a id="c03-task"></a>

- [ ] M10-S2-C03 — C03；[queue C03](../../plans/m10-abi/queue-001.md#L37)；[权威账](index.md#c03-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] `C03:78` `MediaControlHandle()` — [P01](c03-p01-managed-attach.md)。
  - [x] `C03:85` `MediaControlHandle.IsInvalid.get` — [P01](c03-p01-managed-attach.md)。
  - [x] `C03:91` `bool MediaControlHandle.ReleaseHandle()` — [P01](c03-p01-managed-attach.md)。
  - [x] `C03:125` `MediaControl()` — [P01](c03-p01-managed-attach.md)。
  - [x] `C03:131` `MediaControl(int)` — [P01](c03-p01-managed-attach.md)；四条导入另作支持，封送与寿命待证。
  - [x] `C03:151` `static MediaControl Attach(int)` — [P02](c03-p02-managed-factories.md)。
  - [x] `C03:160` `static bool CanAttach(int)` — [P02](c03-p02-managed-factories.md)。
  - [x] `C03:170` `bool ShowDirtyRegionOverlay.get` — [P02](c03-p02-managed-factories.md)。
  - [x] `C03:178` `bool ShowDirtyRegionOverlay.set` — [P02](c03-p02-managed-factories.md)。
  - [x] `C03:596` `static void IFT(int)` — [P02](c03-p02-managed-factories.md)；名称绑定与共享指针借用期待证。
  - [x] `C03:190` `bool ClearBackBufferBeforeRendering.get` — [P03](c03-p03-backbuffer-dirty-region.md)。
  - [x] `C03:198` `bool ClearBackBufferBeforeRendering.set` — [P03](c03-p03-backbuffer-dirty-region.md)。
  - [x] `C03:210` `bool DisableDirtyRegionSupport.get` — [P03](c03-p03-backbuffer-dirty-region.md)。
  - [x] `C03:218` `bool DisableDirtyRegionSupport.set` — [P03](c03-p03-backbuffer-dirty-region.md)；渲染消费者与借用期待证。
  - [x] `C03:230` `bool EnableTranslucentRendering.get` — [P04](c03-p04-translucency-alpha.md)。
  - [x] `C03:238` `bool EnableTranslucentRendering.set` — [P04](c03-p04-translucency-alpha.md)。
  - [x] `C03:250` `bool AlphaEffectsDisabled.get` — [P04](c03-p04-translucency-alpha.md)。
  - [x] `C03:258` `bool AlphaEffectsDisabled.set` — [P04](c03-p04-translucency-alpha.md)；标志消费待证。
  - [x] `C03:270` `bool PrimitiveSoftwareFallbackDisabled.get` — [P05](c03-p05-software-fallback.md)。
  - [x] `C03:278` `bool PrimitiveSoftwareFallbackDisabled.set` — [P05](c03-p05-software-fallback.md)。
  - [x] `C03:290` `bool PurpleSoftwareFallback.get` — [P05](c03-p05-software-fallback.md)。
  - [x] `C03:298` `bool PurpleSoftwareFallback.set` — [P05](c03-p05-software-fallback.md)；实际回退及标记消费待证。
  - [x] `C03:310` `bool FantScalerDisabled.get` — [P06](c03-p06-fant-draw3d.md)。
  - [x] `C03:318` `bool FantScalerDisabled.set` — [P06](c03-p06-fant-draw3d.md)。
  - [x] `C03:330` `bool Draw3DDisabled.get` — [P06](c03-p06-fant-draw3d.md)。
  - [x] `C03:338` `bool Draw3DDisabled.set` — [P06](c03-p06-fant-draw3d.md)；实际渲染分支待证。
  - [x] `C03:350` `int FrameRate.get` — [P07](c03-p07-frame-composition-metrics.md)。
  - [x] `C03:362` `int DirtyRectAddRate.get` — [P07](c03-p07-frame-composition-metrics.md)。
  - [x] `C03:374` `int PercentElapsedTimeForComposition.get` — [P07](c03-p07-frame-composition-metrics.md)；统计口径及溢出配置待证。
  - [x] `C03:386` `int TrianglesPerFrame.get` — [P08](c03-p08-triangle-metrics.md)。
  - [x] `C03:398` `int TrianglesPerFrameMax.get` — [P08](c03-p08-triangle-metrics.md)。
  - [x] `C03:410` `int TrianglesPerFrameCumulative.get` — [P08](c03-p08-triangle-metrics.md)；写入与复位规则待证。
  - [x] `C03:422` `int PixelsFilledPerFrame.get` — [P09](c03-p09-filled-pixel-metrics.md)。
  - [x] `C03:434` `int PixelsFilledPerFrameMax.get` — [P09](c03-p09-filled-pixel-metrics.md)。
  - [x] `C03:446` `int PixelsFilledPerFrameCumulative.get` — [P09](c03-p09-filled-pixel-metrics.md)；计数口径、更新与复位待证。
  - [x] `C03:458` `int TextureUpdatesPerFrame.get` — [P10](c03-p10-texture-update-metrics.md)。
  - [x] `C03:470` `int TextureUpdatesPerFrameMax.get` — [P10](c03-p10-texture-update-metrics.md)。
  - [x] `C03:482` `int TextureUpdatesPerFrameCumulative.get` — [P10](c03-p10-texture-update-metrics.md)；更新范围与复位待证。
  - [x] `C03:494` `int VideoMemoryUsage.get` — [P11](c03-p11-video-memory-metrics.md)。
  - [x] `C03:506` `int VideoMemoryUsageMax.get` — [P11](c03-p11-video-memory-metrics.md)。
  - [x] `C03:518` `int VideoMemoryUsageMin.get` — [P11](c03-p11-video-memory-metrics.md)；统计单位与来源待证。
  - [x] `C03:530` `int SoftwareRenderTargets.get` — [P12](c03-p12-render-target-counts.md)。
  - [x] `C03:542` `int HardwareRenderTargets.get` — [P12](c03-p12-render-target-counts.md)；计数范围与更新待证。
  - [x] `C03:554` `int HardwareIntermediateRenderTargetsMax.get` — [P13](c03-p13-intermediate-target-max.md)。
  - [x] `C03:562` `int HardwareIntermediateRenderTargetsMax.set` — [P13](c03-p13-intermediate-target-max.md)。
  - [x] `C03:574` `int SoftwareIntermediateRenderTargetsMax.get` — [P13](c03-p13-intermediate-target-max.md)。
  - [x] `C03:582` `int SoftwareIntermediateRenderTargetsMax.set` — [P13](c03-p13-intermediate-target-max.md)；溢出、复位及跨侧借用期待证。
  - [P14 布局支持](c03-p14-shared-layout.md)：30 槽声明对照，不计方法；实际打包、异名槽语义与映射借用期仍待证。
  - [P15 数据指针支持](c03-p15-data-pointer-borrow.md)：静态 `_data`→`_pFile` 与解除映射边已定位；实际绑定、封送和跨调用借用期仍待证，不计方法。
  - [P16 异名标志支持](c03-p16-recolor-flag.md)：整体清零及三个原生着色读边已定位；实际偏移、可达性与同步仍待证，不计方法。
  - [P17 节名与版本支持](c03-p17-section-name-version.md)：创建、附着与探查版本边已定位；`MilCore-` 创建方、实际绑定及兼容性待证，不计方法。
  - [P18 导入与出口支持](c03-p18-import-export-marshalling.md)：四个导入同名对照，不重复计声明；实际 PE、调用约定和封送待证。
  - [P19 原文件对账](c03-p19-source-reconciliation.md)：47 个唯一方法键和非方法边界已对照；实际编译纳入及 ABI 等仍待证，不计方法。
  - [x] [静态父项](c03-control-managed-static-closure.md#c03-disposition)：单原键、47 个既有方法、4 个既有导入及布局／借用边界已对账。
  - [ ] 正式验收：程序集纳入、绑定、ABI、节名生产方及实际借用期待证。
  - [x] 整包结转；[动态](../../reviews/m01-av/index.md#m10-c03-closeout-next)。
<a id="c04-task"></a>

- [ ] M10-S2-C04 — C04；[queue C04](../../plans/m10-abi/queue-001.md#L38)；[权威账](index.md#c04-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] [静态父项](c04-control-def-static-closure.md#c04-disposition)：单原键、零本地方法，四条配对及 DEF 链接声明已对账；[P01](c04-p01-control-def.md) 不重计。
  - [ ] 正式验收：实际链接输入、PE 导出与绑定待证。
  - [x] 整包结转；[动态](../../reviews/m01-av/index.md#m10-c04-closeout-next)。[候选反查](module-candidate-named-exports.md)记录四名原侧差集；[异名负证](module-candidate-residual-contracts.md#milctrl-handoff)已回挂 C02–C04，四名仍 `Unmapped / NeedsEvidence`。
<a id="c05-task"></a>

- [ ] M10-S2-C05 — C05；[queue C05](../../plans/m10-abi/queue-001.md#L39)；[权威账](index.md#c05-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] [静态父项](c05-control-dll-resource-static-closure.md#c05-disposition)：单原键、零本地方法，唯一包含、来源边界及资源消费已对账；[P01](c05-p01-control-resource.md) 不重计。
  - [ ] 正式验收：有效资源包含、实际输入身份及产物版本待证。
  - [x] 整包结转；[动态](../../reviews/m01-av/index.md#m10-c05-closeout-next)。
<a id="c06-task"></a>

- [ ] M10-S2-C06 — C06；[queue C06](../../plans/m10-abi/queue-001.md#L40)；[权威账](index.md#c06-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] [静态父项](c06-control-dll-project-static-closure.md#c06-disposition)：单原键、零本地方法，配置、导入、DEF／入口和项目项已对账；[P01](c06-p01-control-project.md) 不重计。
  - [ ] 正式验收：有效平台、实际编译项及链接输入／入口待证。
  - [x] 整包结转；[动态](../../reviews/m01-av/index.md#m10-c06-closeout-next)。
<a id="c07-task"></a>

- [ ] M10-S2-C07 — C07；[queue C07](../../plans/m10-abi/queue-001.md#L41)；[权威账](index.md#c07-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] [静态父项](c07-control-dll-pch-static-closure.md#c07-disposition)：单原键、零本地方法、PCH 声明与消费对账；[P01](c07-p01-control-pch.md) 不重计。
  - [ ] [正式验收](c07-control-dll-pch-static-closure.md#c07-disposition)：有效编译项、PCH 选项、宏和实际头解析待证。
  - [x] 整包结转；[唯一续接](../../reviews/m01-av/index.md#m10-c07-closeout-next)。
<a id="c08-task"></a>

- [ ] M10-S2-C08 — C08；[queue C08](../../plans/m10-abi/queue-001.md#L42)；[权威账](index.md#c08-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] [静态父项](c08-control-common-static-closure.md#c08-disposition)：单原键、零本地方法，宏定义次序与直接消费已对账；[P01](c08-p01-control-common.md) 不重计。
  - [ ] 正式验收：实际头解析、宏覆盖／展开及产物绑定待证。
  - [x] 整包结转；[动态](../../reviews/m01-av/index.md#m10-c08-closeout-next)。
<a id="c09-task"></a>

- [ ] M10-S2-C09 — C09a/C09b；[queue C09](../../plans/m10-abi/queue-001.md#L43)；[权威账](index.md#c09-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] `C09a:29` `CPerformanceCounter(UINT)` — [P01](c09-p01-performance-counter.md)。
  - [x] `C09a:55` `void CPerformanceCounter::Initialize()` — [P01](c09-p01-performance-counter.md)。
  - [x] `C09a:65` `UINT CPerformanceCounter::GetCurrentRate()` — [P01](c09-p01-performance-counter.md)。
  - [x] `C09b:40` `void CPerformanceCounter::Inc()` — [P01](c09-p01-performance-counter.md)；实际调用顺序与同步待证。
  - [x] `C09a:91` `CMediaControl::CMediaControl()` — [P02](c09-p02-control-init.md)。
  - [x] `C09a:102` `HRESULT CMediaControl::Initialize(PCWSTR)` — [P02](c09-p02-control-init.md)；实际资源及布局待证。
  - [x] `C09a:174` `HRESULT CMediaControl::InitializeAttach(PCWSTR)` — [P03](c09-p03-attach-probe.md)。
  - [x] `C09a:426` `BOOL CMediaControl::CanAttach(PCWSTR)` — [P03](c09-p03-attach-probe.md)；实际映射、宏与清理待证。
  - [x] `C09a:226` `HRESULT CMediaControl::Create(PCWSTR, CMediaControl**)` — [P04](c09-p04-control-lifetime.md)。
  - [x] `C09a:261` `HRESULT CMediaControl::Attach(PCWSTR, CMediaControl**)` — [P04](c09-p04-control-lifetime.md)。
  - [x] `C09a:296` `CMediaControl::~CMediaControl()` — [P04](c09-p04-control-lifetime.md)。
  - [x] `C09a:310` `CMediaControlFile* CMediaControl::GetDataPtr()` — [P04](c09-p04-control-lifetime.md)；实际借用与布局待证。
  - [x] `C09a:320` `void CMediaControl::UpdateMaxValuePair(DWORD*, DWORD*)` — [P05](c09-p05-per-frame-counters.md)。
  - [x] `C09a:341` `void CMediaControl::UpdatePerFrameCounters()` — [P05](c09-p05-per-frame-counters.md)；实际同步与复位协议待证。
  - [x] `C09a:361` `void CMediaControl::TintARGBBitmap(ARGB*, UINT, UINT, UINT)` — [P06](c09-p06-argb-tint.md)；颜色布局及缓冲区合同待证。
  - [P07 布局与原文件对账](c09-p07-native-layout-reconciliation.md)：15 个方法键及原生声明边界；生效布局与运行时合同待证，不计方法。
  - [x] [静态父项](c09-control-util-static-closure.md#c09-disposition)：两原键、15 个原方法键及消费／布局已对账。
  - [ ] 正式验收：生效 ABI、映射、同步及生命周期待证。
  - [x] 整包结转；[动态](../../reviews/m01-av/index.md#m10-c09-closeout-next)。
<a id="c10-task"></a>

- [ ] M10-S2-C10 — C10a/C10b；[queue C10](../../plans/m10-abi/queue-001.md#L44)；[权威账](index.md#c10-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] [静态父项](c10-control-util-pch-static-closure.md#c10-disposition)：两原键、零本地方法、PCH 创建／消费声明；[P01](c10-p01-util-pch.md) 不重计。
  - [ ] [正式验收](c10-control-util-pch-static-closure.md#c10-disposition)：有效配置、头解析、宏和实际 PCH 产物待证。
  - [x] 整包结转；[唯一续接](../../reviews/m01-av/index.md#m10-c10-closeout-next)。
<a id="c11-task"></a>

- [ ] M10-S2-C11 — C11；[queue C11](../../plans/m10-abi/queue-001.md#L45)；[权威账](index.md#c11-local)；静态闭合，正式 `NeedsEvidence`。
  - [x] [静态父项](c11-control-util-project-static-closure.md#c11-disposition)：单原键、零本地方法，六种配置、静态库及两个 DLL 的引用；[P01](c11-p01-util-project.md) 不重计。
  - [ ] 正式验收：有效配置、产物及实际链接待证。
  - [x] 整包结转；[动态](../../reviews/m01-av/index.md#m10-c11-closeout-next)。
