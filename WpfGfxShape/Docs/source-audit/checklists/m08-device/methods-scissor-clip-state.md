# M08 H57 裁剪矩形及已设标记

<a id="scissor-clip-state-review"></a>

[串行交付记录](../../reviews/m01-av/index.md#m08-scissor-clip-state-next) · [H57 组任务](checklist-003.md#h57-task) · [H57a／H57b](../../inventory/m08-device/files-002.md#L38-L39) · [权威账](index.md#scissor-clip-state-local)。仅核有界正常矩形、空指针禁用分支和提交失败；按物理文件＋限定名＋参数类型及 `const` 去重。下列均为 `CHwRenderStateManager` 的完整原定义，未见定义级条件分支。

- [x] `void InvalidateScissorRect()` · [H57a 942–947](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L942-L947)：仅把 `D3DRS_SCISSORTESTENABLE` 槽置为未知并清零 `m_rcScissorRect`；不调用设备，不清逻辑裁剪标记或矩形。
- [x] `void ScissorRectChanged(const MilPointAndSizeL *)` · [H57a 960–966](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L960-L966)：从必填指针复制矩形字节到 `m_rcScissorRect`；不改启用槽或逻辑裁剪，不调用设备，也不保留指针。
- [x] `HRESULT SetScissorRect(const MilPointAndSizeL *)` · [H57a 978–1046](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L978-L1046)：空指针只走禁用开关；非空请求启用，正宽高与端点顺序为断言。已知关闭或请求矩形与缓存字节不同才先提交 `(X,Y,X+Width,Y+Height)`，成功才记矩形，随后再走启用开关。已知关闭即使同矩形也重新提交；未知开关本身不满足“已知关闭”，若矩形仍同值，只走开关路径。成功禁用不抹去矩形缓存。
- [x] `void SetClipSet(BOOL)` · [H57b 516–517](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L516-L517)：只写 `m_fClipSet`，置假也不清 `m_rcClip`，不触碰设备。
- [x] `BOOL IsClipSet(const MilPointAndSizeL *) const` · [H57b 519–522](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L519-L522)：先读标记；未设时短路，不读入参或缓存矩形，已设时按固定大小比较字节，依赖有效输入指针；不查询硬件。
- [x] `BOOL IsClipSet() const` · [H57b 524–525](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L524-L525)：只返回逻辑标记，不表示 scissor 已启用或矩形已提交。
- [x] `MilPointAndSizeL GetClip() const` · [H57b 527–528](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L527-L528)：按值读逻辑矩形，不查标记、不回退全目标；是否读取由调用方按标记决定。
- [x] `void SetClip(MilPointAndSizeL)` · [H57b 530–531](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L530-L531)：按值写逻辑矩形，不设置标记、不校验或提交硬件；与前两条逻辑查询共用 `m_rcClip`，所以随本包核对。

**失败与缓存边界。** 矩形提交失败先尽力请求关闭（走同一判重链，若已知关闭可跳过设备调用），忽略该次结果并保留原矩形提交失败；矩形或开关提交失败均清本地矩形和开关已知位，不回滚设备状态，也不改逻辑标记或矩形。若矩形已提交、随后开关失败，刚写入的矩形缓存同样失效。开关链仅作直边：[H57b 转发](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L167-L176)／[判重](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L219-L245) → [H57a 强写](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L579-L600) → [H67 同值判断](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L149-L154)／[已知位清除](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L388-L403)／[结果写回](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L438-L472)。本包不涉及 COM 引用交接或独立加锁合同。

**直接边与停止点。** [设备包装转发](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3drenderstate.h#L434-L488)及[初始化失效调用](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3drenderstate.cpp#L738-L748)不计。[H02 B08](checklist-001.md#h02-b08) 回链目标切换：普通入口清逻辑标记后，支持 scissor 时才通知矩形变更；效果入口不显式通知。[H02 B10](checklist-001.md#h02-b10) 回链逻辑裁剪写入顺序、按标记读取、视口备用路径和既有候选边，不重审 H02 入口。视口走独立 `m_rcViewport`，本包只作边证，不计 `SetViewport`／`GetViewport`。候选沿用 B10 已定位的设备及 scissor 状态边，不据此确认八条签名的逐键映射；生产绑定、候选匹配、实际设备失败后的状态和运行验收待证。

**本包计数。** 仅八条新原定义：H57a **3**、H57b **5**。与前五个 H57 局部片无重键；H02、H67、通用开关链、初始化／默认状态、配对声明、包装与视口均不重计。完整分母不在本包。
