# M03/S/Q51 · 文件末片及物理对账

[归属全表](q51-generated-member-map.md) · [组任务](../../checklists/m03-resources/checklist-003.md#q51-expansion)。末片核 F097:7459–7855（EOF）。`Table` 为 `__in_ecount(1) CMilSlaveHandleTable* pHandleTable`，命令为同注解的 const 指针。共享撤旧、失败再撤且各出口通知；不复原旧值。

- [x] F097:M181 `HRESULT CMilDrawingGroupDuce::ProcessUpdate(Table, const MILCMD_DRAWINGGROUP* pCmd, __in_bcount(cbPayload) LPCVOID pPayload, UINT cbPayload)`（7459–7613）：ClipGeometry→Opacity/Double→Mask/Brush→Transform→GuidelineSet（各可空），继而写 EdgeMode/BitmapScalingMode/ClearTypeHint，再解析子表 TYPE_DRAWING，禁止空句柄。不在此检查枚举或尾长归零，子表失败后已写标量保留。复用 [M02/B63](../m02-composition/q15-dispatch-volume-3.md#q15-b63-replacement-contract) 的候选状态替换差异。
- [x] F097:M182 `HRESULT CMilDrawingGroupDuce::RegisterNotifiers(Table)`（7615–7629）：子表先于 Clip→Mask→Transform→Guideline→Opacity，首错停。
- [x] F097:M183 `void CMilDrawingGroupDuce::UnRegisterNotifiers()`（7631–7646）：先撤并释放子表、清指针和计数，再同序撤五槽。
- [x] F097:M184 `CMilSlaveResource* CMilDrawingGroupDuce::GetResource()`（7648–7651）：借出 this；回接 [Q27 手写](q27-drawing-group.md)，求界限错误仍待证。
- [x] F097:M185 `HRESULT CMilGuidelineSetDuce::ProcessUpdate(Table, const MILCMD_GUIDELINESET* pCmd, __in_bcount(cbPayload) LPCVOID pPayload, UINT cbPayload)`（7653–7751）：先写 IsDynamic，按 X→Y 对各非零段验证剩余字节及 DOUBLE 整倍数，分配复制推进；零段跳过。无尾长耗尽、双数配对或排序，不等同 Q43 转换；Y 失败释放已复制 X，仍通知。候选/实际验收沿 [M02/B03](../m02-composition/q15-b01-transport.md#q15-b03-update-contract)。
- [x] F097:M186 `HRESULT CMilGuidelineSetDuce::RegisterNotifiers(Table)`（7753–7761）：无句柄注册，固定 S_OK。
- [x] F097:M187 `void CMilGuidelineSetDuce::UnRegisterNotifiers()`（7763 起）：释放两轴自有块，指针与大小清零，不等同已转换集合销毁；[Q43 手写](q43-guideline-collection.md)已审。
- [x] F097:M188 `HRESULT CMilBitmapCacheDuce::ProcessUpdate(Table, const MILCMD_BITMAPCACHE* pCmd)`（7783 起）：先写 RenderAtScale，按 Double 读可空动画；非法非零报 MALFORMEDPACKET，尚未写 SnapsToDevicePixels/EnableClearType。动画合法后写两标志，再登记；无范围校验，也不执行缓存配对。
- [x] F097:M189 `HRESULT CMilBitmapCacheDuce::RegisterNotifiers(Table)`（7841 起）：仅 RenderAtScale 动画，传错。
- [x] F097:M190 `void CMilBitmapCacheDuce::UnRegisterNotifiers()`（7852–7855）：仅撤该槽；回接 [Q05 手写](../../checklists/m03-resources/methods-q05.md)，不与 Q04 画刷合并。实际候选状态提交和缓存绑定待证。

## 文件级支持及去重

- S01/F097：文件头声明自动生成、13 行 PCH；只读核 `codegen/mcg/generators/DuceResource.cs:50–57` 写入路径、头与数组模板，`core/resources/resources.vcxproj:101` 声明编译此文件。生成器是生产者证据，不是 F097 物理方法；生成数据布局归 Q20，消息派发归 M02，手写包装各归原组。未验证实际再生、配置、链接和四格执行。
- Q51 从 F097:1 至 7855 由连续片按物理顺序覆盖：2 个非成员＋188 个成员＝190 个键（M001–M190）；末片净增 10 定义、1 支持片。类型逐行回挂，未把整个文件当作类；不将已有声明、调用或模板实例重计。局部静态对账闭合，不是正式支持验收。
- Q27/Q43/Q05 手写本体与生成段已对账，转显式本体完成；Q43 的 DoublePair 不重计。正式门未勾，四格 NotRun，Stage3GlobalLocked。原 [Q52](../../plans/m03-resources/queue-002.md#L23) 为历史后继，现行续接见[动态索引](../m01-av/index.md#stage2-evidence-blocker)。
