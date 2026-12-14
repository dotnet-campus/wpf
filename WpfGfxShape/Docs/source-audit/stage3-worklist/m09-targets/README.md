# M09 Targets

选题提示：`target-resize`（渲染目标尺寸变化后有效的输出范围）、`offscreen-output`（离屏目标读回的像素范围与内容）。

[阶段二入口](../../plans/m09-targets/) · [编写规范](../AUTHORING.md) · [总入口](../README.md)

## 待办

- [ ] M09-0016 [差异] 不含 alpha 的表面正常退层时保留当前 ClearType 提示
  原 `EndLayer` 只在 `HasAlpha()` 时读回保存提示；所读候选正常退层无条件读回。[阶段二原合同](../../checklists/m09-targets/checklist-001.md#t02-layer-state-package) · [候选对照](../../checklists/m09-targets/checklist-001.md#t02-layer-state-evidence)
  候选入口：`Core/Direct3D9SurfaceRenderTarget.cs` 的 `EndLayer`。验收：在不含 alpha 的表面入层后反转提示，再正常退层；确认父层边界恢复、提示保留退层前值，并对照后续字形输出。

- [ ] M09-0015 [差异] 多显示目标查询待呈现帧数时取启用槽最大值
  原聚合先清输出，仅在全数查询成功后写最大值；候选表面入口只读单设备计数，聚合绑定未证。[阶段二证据](../../checklists/m09-targets/m13-enabled-slots.md#m13-enabled-slots-evidence)
  候选入口：`Core/Direct3D9SurfaceRenderTarget.cs` 的排队数查询。验收：启用槽计数 2、5，禁用槽计数 9 时输出 5；后槽查询失败时返回该错误且输出 0；全禁用返回 `S_OK`／0。

- [ ] M09-0014 [差异] 两个显示槽启用时逐槽返回完整显示掩码
  原聚合按槽覆盖调用方数组；候选软、硬件叶入口至多标记一个关联显示，不能直接替代聚合。[阶段二证据](../../checklists/m09-targets/m13-enabled-slots.md#m13-enabled-slots-evidence)
  候选入口：`Core/Direct3D9SurfaceRenderTarget.cs`、`Core/Direct3D9SoftwareIntermediateRenderTargetCreator.cs` 的显示掩码查询。验收：活动聚合槽为启用／禁用／启用时，哨兵数组被完整覆盖为真／假／真；全禁用时全为假。

- [ ] M09-0013 [差异] 内部视频绘制须实际分派并保留源矩形失败行为
  原聚合按启用槽绘制；无有效源矩形时优先从渲染器取矩形，取值失败时不派发。候选位图内部表槽 14 固定返回 `NotImplemented`，生产绑定未证。[阶段二证据](../../checklists/m09-targets/m13-drawing-dispatch.md#m13-shared-context-dispatch-evidence)
  候选入口：`Abi/BitmapRenderTargetExports.Internal.cs` 的 `InternalVideo`。验收：正常输入比较逐槽像素；注入渲染器取矩形失败，返回原 HRESULT、无槽绘制且 `SourceRectValid` 保留原版在调用前置位的结果。

- [ ] M09-0012 [差异] 内部效果合成须向每个启用槽传递隐式输入
  原聚合原样传下缩放矩阵、中间尺寸和可空隐式输入；候选位图内部表槽 12 固定返回 `NotImplemented`，另有单设备效果路径但生产绑定未证。[阶段二证据](../../checklists/m09-targets/m13-drawing-dispatch.md#m13-shared-context-dispatch-evidence)
  候选入口：`Abi/BitmapRenderTargetExports.Internal.cs` 的 `InternalEffect`。验收：双启用槽分别用空／非空隐式输入合成，逐槽参数、输出像素和 HRESULT 同原版；首槽失败不调用后槽。

- [ ] M09-0011 [差异] 内部网格绘制须派发并在失败时还原着色器中间资源
  原聚合绘制网格，退出时恢复着色器的元中间资源；候选位图内部表槽 9 固定返回 `NotImplemented`，生产绑定未证。[阶段二证据](../../checklists/m09-targets/m13-drawing-dispatch.md#m13-shared-context-dispatch-evidence)
  候选入口：`Abi/BitmapRenderTargetExports.Internal.cs` 的 `InternalMesh`。验收：有效网格和非空着色器的正常绘制像素同原版；中途失败时返回首败、不调用后槽，随后复用该着色器的结果同原版。

- [ ] M09-0010 [差异] 内部字形绘制须输出像素并在退场时归还页面边界
  原聚合按槽调整设备边界并绘制，退出时恢复原页面边界和画刷中间资源；候选位图内部表槽 13 固定返回 `NotImplemented`，生产绑定未证。[阶段二证据](../../checklists/m09-targets/m13-drawing-dispatch.md#m13-drawing-evidence)
  候选入口：`Abi/BitmapRenderTargetExports.Internal.cs` 的 `InternalGlyphs`。验收：不同设备偏移下的字形像素同原版；注入子槽失败，返回首败且调用者看到的页面边界恢复原值。

- [ ] M09-0009 [差异] 3D 开始部分失败须结束已成功槽，正常结束须遍历并保留首败
  原聚合空槽返回成功，开始失败只结束此前成功且仍启用的槽；候选位图、硬件表槽 5／6 固定返回 `0x80004001`，生产绑定未证。[阶段二证据](../../checklists/m09-targets/m13-3d-dispatch.md#m13-3d-dispatch-evidence)
  候选入口：`Abi/BitmapRenderTargetExports.cs`、`Abi/HardwareRenderTargetExports.cs` 的 `Begin3D`／`End3D`。验收：空槽 `S_OK`；第二槽开始失败时只结束第一槽且保留开始错误；正常结束逐一访问启用槽并返回首败。

- [ ] M09-0008 [差异] 硬件目标局部清屏须按槽裁剪且不改裁剪外像素
  原聚合把调整后的裁剪传给各启用槽，只在槽清屏成功后按需累计有效区；所读候选硬件表槽 4 拒绝非空裁剪指针，生产绑定未证。[阶段二证据](../../checklists/m09-targets/m13-drawing-dispatch.md#m13-drawing-evidence)
  候选入口：`Abi/HardwareRenderTargetExports.cs` 的槽 4。验收：以有效颜色清跨两个槽的局部矩形，HRESULT、裁剪内外像素及随后上报的失效范围与原版相同。

- [ ] M09-0007 [核验] 位图层退栈或丢弃时须释放所持蒙版和备份
  原层析构删除几何副本、释放画刷后析构后端数据；候选 `NativeLayer` 只记录前驱和四边，尚不清楚实际位图路径是否另存层资源。[阶段二证据](../../checklists/m09-targets/t04-layer-lifetime.md#t04-ne01)
  候选入口：`Abi/BitmapRenderTargetExports.Layers.cs`、`Abi/BitmapRenderTargetExports.Internal.cs`。验收：带蒙版和备份的双层分别正常退层、全部丢弃，记录的各层释放次数及退栈顺序同原版；丢弃不执行合成。

- [ ] M09-0006 [差异] 丢弃全部层后恢复全表面边界，但不改 ClearType 提示
  原表面即使空栈也重写全表面边界，丢弃不恢复 ClearType；所读候选空栈直接返回，非空会恢复底层提示。[阶段二证据](../../checklists/m09-targets/checklist-001.md#t02-layer-state-evidence)
  候选入口：`Core/Direct3D9SurfaceRenderTarget.cs` 的整栈丢弃。验收：有 alpha 的表面从空栈和带蒙版的嵌套层分别丢弃，边界均为全表面，ClearType 提示保持调用前值，且不合成层。

- [ ] M09-0005 [差异] 层透明度接近零或一时按目标色域阈值选择输出路径
  原层以色域对应的 `m_flAlphaMin` 严格比较 alpha 及 `1-alpha`；所读候选开始分支用 `<=0` 和 `<1`。[阶段二阈值](../../checklists/m09-targets/checklist-001.md#t01-region-clip-alpha) · [候选对照](../../checklists/m09-targets/checklist-001.md#t02-layer-state-evidence)
  候选入口：`Core/Direct3D9SurfaceRenderTarget.cs` 的 `BeginLayer`。验收：sRGB、scRGB 各取可表示的阈值两侧及等号用例，对照原版的空层、无蒙版快路径、捕获分支及合成像素。

- [ ] M09-0004 [差异] 空失效标记遇退化矩形时保留原决策，复杂脏区保留原覆盖范围
  原版空失效标记优先，要求呈现并返回原输入矩形；候选先拒绝退化输入。复杂交从原版区域借用缓冲输出，候选用相交矩形列表，生产绑定未证。[阶段二证据](../../checklists/m09-targets/t01-present-tail.md#t01-present-decision)
  候选入口：`Core/Direct3D9SurfaceRenderTarget.cs` 的呈现决策与提交。验收：先确认退化输入可达性，再以它叠加空失效标记；另用不连通脏区对照 COPY 提交的矩形及覆盖、非 COPY 不传脏区。

- [ ] M09-0003 [核验] 聚合离屏位图报告创建尺寸，但拒绝直接读回
  原聚合 `GetBitmapSource` 返回自身并增引用，`GetSize` 返回存储宽高；其 `CopyPixels` 返回 `E_ACCESSDENIED` 且不写缓冲。候选聚合位图源路由未证。[阶段二证据](../../checklists/m09-targets/checklist-001.md#m11-remaining-reviewed)
  候选入口：`Abi/BitmapRenderTargetExports.cs` 经中间目标取得的实际位图源。验收：用 7×3 聚合目标核尺寸和引用交付；分别用局部矩形与空矩形指针读回，两次均返回 `E_ACCESSDENIED` 且哨兵缓冲逐字节不变。

- [ ] M09-0002 [核验] 尺寸变化后按新渲染边界导出整目标及局部失效
  原 HWND 槽调整先清有效区；导出可同时置整目标标志并返回其他槽的局部条带。候选已定位尺寸入口，未证等效失效区输出。[阶段二证据](../../checklists/m09-targets/m01-hwnd-position-size.md#m01-invalid-regions-evidence)
  候选入口：`Abi/HardwareRenderTargetExports.cs` 的 HWND 更新／重绘路径。验收：改变窗口尺寸，另构造空有效槽与部分有效槽并存；同原版比较整目标标志、局部矩形顺序和最终像素，不复用失效的旧尺寸内容。

- [ ] M09-0001 [差异] HWND 等尺寸跨屏或调整失败时更新或归还对应显示槽
  原 `SetPosition` 即使尺寸不变也可启用新槽；子槽调整失败后对仍启用槽请求 `Resize(0,0)`，保留主错误。候选设置路径只在非零尺寸变化时调尺寸入口，该入口拒绝零尺寸。[阶段二证据](../../checklists/m09-targets/m01-hwnd-position-size.md#m01-position-size-ne01)
  候选入口：`Core/GeneratedVisualTargetResources.cs` 的窗口设置分派和 `Abi/HardwareRenderTargetExports.cs` 的 `Resize`。验收：等尺寸跨屏时槽交集和新旧屏输出像素同原版；注入调整失败，槽清理和返回的主 HRESULT 同原版。
