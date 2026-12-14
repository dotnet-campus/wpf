# M08 Device

选题提示：`device-recovery`（图形设备丢失前后的绘制结果及恢复时机）、`adapter-capabilities`（适配器能力不足时的硬件路径选择与可见回退结果）。

[阶段二入口](../../checklists/m08-device/index.md) · [编写规范](../AUTHORING.md) · [总入口](../README.md)

## 待办

- [ ] M08-0020 [差异] 位图变换求逆失败时仍保留本次选定的滤波状态
  原版先选滤波再求逆，失败不回滚滤波且保留旧 UV；候选求逆成功才写插值枚举。[H30 变换更新](../../checklists/m08-device/checklist-002.md#h30-bitmap-context-transform-review)
  入口：`Direct3D9BitmapColorSourceRealizationState` → `Direct3D9BitmapColorSourceDeviceState`；先成功绑定线性滤波，再用奇异矩阵请求最近点，确认保留旧 UV、登记最近点、不发布失败对象，并对比错误码。
- [ ] M08-0019 [差异] 纹理中间目标仅在原版尺寸调整返回码下拒绝尺寸
  原版描述计算只把 `S_FALSE` 视为尺寸不支持，候选把所有非零成功码都视为不支持；实际能力回调能否给出其他正码需核实。[H73 目标创建](../../checklists/m08-device/methods-h73-texture-target-lifetime.md)
  入口：`Direct3D9TextureRenderTarget.TryCreate` 的描述计算；分别对照正常成功、`S_FALSE` 和能力回调可返回的其他正成功码，核最终返回、纹理分配次数及是否发布目标。
- [ ] M08-0018 [差异] 常量色源从 UV 映射切走时释放旧纹理并更新派发标志
  原版非 UV 映射立即归还旧纹理，且 flags 随纹理是否存在变化；候选保留旧纹理并固定 `Constant | Texture`。[H38 直接边与候选](../../checklists/m08-device/methods-h38-constant-color-source.md)
  入口：`Direct3D9Pipeline` 常量色源／`Direct3D9PipelineExecution` 实现派发；同一色源依次使用 UV、非 UV，核旧纹理归还时点、是否再次派发纹理实现以及输出颜色。
- [ ] M08-0017 [差异] 跨设备依赖色源未建成时仍尝试普通位图实现
  原版忽略依赖创建的 `false`，缓存未命中后尝试普通实现；候选可能改传前缓冲快照，所列绘制端对无源跳过、对负 HRESULT 直接返回。[H77 对照](../../checklists/m08-device/methods-h77-dependent-color-source.md#h77-dependent-color-source-review)
  入口：`InteropDeviceBitmapExports` → `GeneratedD3DImageResource` → `GeneratedHardwareVisualRenderer`；异 LUID 且主源仍有有效像素、以及依赖创建失败时，最终选源、返回码与画面须分别与原版相同。
- [ ] M08-0016 [差异] D3DImage 适配器恢复时保持前缓冲更新与可见像素时序
  启用软件回退时，原版有效通知解除硬件禁用；候选还在此时登记整幅脏区，失效时成功取得的软件位图也是新对象而不是复用快照。[H77 状态转换](../../checklists/m08-device/methods-h77-interop-bitmap-lifetime.md#h77-interop-bitmap-lifetime-review)
  入口：`InteropDeviceBitmapExports` 适配器通知与 `PresentLocked`；先显示一帧，再失效并恢复，恢复后不提交新脏区；回调状态、首次硬件更新帧、更新区域和保留像素须与原版相同。
- [ ] M08-0015 [差异] 有效分格的非顶行扫描仍按普通线段输出
  原版分格终点仍按视口分流，非顶行每片写二点线列表；候选终点固定写六点三角条带。静态拓扑不同，像素影响未证。[H75 扫描对照](../../checklists/m08-device/methods-h75-complex-scan.md)
  入口：`Direct3D9VertexPipelineOwner`／`Direct3D9VertexBufferBuilder` 的 `AddComplexScan`；从真实扫描生产入口跨一格输出，验证顶行走条带、非顶行走线列表，比较裁剪边界的覆盖和像素。
- [ ] M08-0014 [差异] 索引批超过 32767 个顶点时提交旧批并从零续批
  原版达到阈值仍留在本批，越界才提交和重置；候选追加入口越界即抛异常，未见该入口交接，需核上游是否已拆批。[H75 预留](../../checklists/m08-device/methods-h75-vertex-buffer-flush.md#h75-buffer-reservation-review)
  入口：`Direct3D9VertexBufferBuilder` 普通索引追加；比较 32767 个顶点、再追加一个、旧批提交失败三例。旧批提交次数、新批起始索引和失败后是否继续须与原版一致。
- [ ] M08-0013 [差异] MSAA 中间目标创建失败时保留原版主表面路径
  原版在中间目标创建失败时仍借用主表面，不从该辅助入口传播错误；候选直接返回创建失败，预拷贝也另加成功门。[H68 3D 生命周期](../../checklists/m08-device/checklist-003.md#h68-3d-lifecycle-review)
  入口：`Direct3D9SurfaceRenderTarget` 的 `Begin3D`／3D 目标设置；仅令中间目标创建失败而主表面可用，比较 `Begin3D` 结果、实际绑定表面、预拷贝和后继绘制。
- [ ] M08-0012 [差异] 裁剪状态失效后，同值重新启用也必须提交给设备
  原版目标槽失效后同值会重提；候选失效仅清裁剪对象的私有状态，重新启用仍经过设备标量槽判重。[H67 状态表](../../checklists/m08-device/methods-h67-state-table-contract.md)
  入口：`Direct3D9Device` 裁剪失效／`Direct3D9ScissorState`；先令启用槽已知，执行生产失效路径后同值开启，确认设备收到一次标量提交，且未失效的其他槽不被重提。
- [ ] M08-0011 [差异] HWND 换链后取不到第零后备面时保留已交付的新链
  原版在取面失败后保留新链和已写尺寸，禁用渲染；候选失败统一清槽。原版清脏区失败另保留链、面和入场渲染开关。[H46 换链](../../checklists/m08-device/methods-h46-resize.md)
  入口：`Direct3D9SurfaceRenderTarget.Resize`；分别比较取面、清脏区失败后的 HRESULT、链和面、下一次 `Present` 的返回与再次 Resize 时的引用归还。
- [ ] M08-0010 [核验] 脏区覆盖目标全幅时不接纳旧纹理实现
  原版判断单块脏区是否覆盖目标原图；候选要求它与候选原图矩形精确相等。实际生产的矩形表示能否使两者分流未证。[H30 色源复用](../../checklists/m08-device/checklist-002.md#h30-reusable-realization-sources-review)
  入口：`Direct3D9BitmapColorSourceRegistry` → `Direct3D9BitmapReusableRealizationSources`；其余筛选条件均满足时，对照略超全幅和未满全幅的单块脏区：前者不接纳，后者接纳；最终像素不得复用已脏内容。
- [ ] M08-0009 [核验] 原池表面读回非零原点的子矩形时保持同一像素映射
  原版 CPU 路径锁原点矩形再按相交区域复制；候选在原池路径锁传入源矩形，并用 `finally` 解锁，实际复制偏移是否等价未证。[HD08 表面方法账](../../inventory/m08-device/methods-hd08.md)
  入口：`Direct3D9Surface.ReadIntoSystemMemoryBuffer`；用有坐标标记的 Systemmem 表面、非零源原点和不同 pitch／stride，分别带裁片和不带裁片，逐字节对比输出及未写区域。
- [ ] M08-0008 [核验] 非方形后备面走全缓冲 GDI 呈现时保持原版借还和输出
  原版空矩形支路借源 DC 的 bottom 取宽、目标 bottom 取高；生产入参及候选包装最终行为未证。[H02 B29](../../checklists/m08-device/checklist-001.md#h02-b29)
  入口：`Direct3D9SoftwareGdiPresenter`／`Direct3D9SwapChain`；走真实 GDI 分支且不传矩形，用宽高不同的有色测试图对比实际借用源区、目标高度、屏幕像素和返回码，并确认成功借用的 DC 都归还。
- [ ] M08-0007 [差异] 通用纹理分配遇可回收显存不足时仍用原参数重试
  原版仅在资源管理器同意时回收并重试；所读候选通用核心收到负 HRESULT 便释放临时接口并映射错误，未见同层重试。[H02 B23](../../checklists/m08-device/checklist-001.md#h02-b23)
  入口：`Direct3D9Device` 通用 `CreateTexture`；首次返回 `D3DERR_OUTOFVIDEOMEMORY` 且可回收时，应以相同格式、池和级数重试并交付纹理；无可回收项时，最终错误及输出须与原版一致。
- [ ] M08-0006 [差异] ShaderEffect 的 UV 导数索引不得越过原版 31 号槽
  原版导数写入仅允许 `0 <= index < 32`；候选效果路径的文字上限是 224，不等同于对外导数校验。[H02 B16](../../checklists/m08-device/checklist-001.md#h02-b16)
  入口：`GeneratedHardwareShaderEffect` 导数参数提交；通过实际效果入口分别传入 31、32、223，核对原版允许的写入槽、拒绝时的结果及是否仍执行后续绘制。
- [ ] M08-0005 [差异] ShaderEffect 中途提交失败时保留原版纹理解绑时序
  原版采样或常量失败会跳过绘制及绘后解绑；候选在 `finally` 中解绑已绑定项。失败帧结束时设备状态可能不同。[H02 B16](../../checklists/m08-device/checklist-001.md#h02-b16)
  入口：`GeneratedHardwareShaderEffect` 采样和常量提交；先绑定至少一个纹理，再分别令后续采样、常量提交返回失败，比较首错、解绑顺序，以及下一次绘制实际读取的绑定。
- [ ] M08-0004 [差异] VS／PS float4 近邻值保持原版判重行为
  默认 DirectXMath 原版按分量近似比较，候选用 `Vector4` 比较，有限近邻值可触发不同设备提交。[H02 B16](../../checklists/m08-device/checklist-001.md#h02-b16)
  入口：`Direct3D9Device` 的 VS／PS float4 常量提交；以同值、原版判等的有限近邻值、以及一行明确变化分别提交，要求设备调用次数、起始槽和重提范围与原版相同。
- [ ] M08-0003 [差异] 硬件目标工厂采用有效的 MSAA 注册表上限
  原版设备初始化可由 `MaxMultisampleType` 覆盖默认值；候选只有显示集工厂传入读取器，硬件目标工厂沿用默认上限。[H02 B03](../../checklists/m08-device/checklist-001.md#h02-b03)
  入口：`HardwareRenderTargetExports` → `Direct3D9Objects` → `Direct3D9MultisampleSupport`；能力相同且将默认 4 倍覆写为 2 倍时，比较两个工厂的探测上限和实际目标采样，不得因工厂不同忽略设置。
- [ ] M08-0002 [差异] 创建返回 INVALIDCALL 且带兼容位时沿同一 API 重试一次
  原版清 `DISABLE_DRIVER_MANAGEMENT_EX` 后沿原 `CreateDevice` 或 `CreateDeviceEx` 重试，不从 Ex 降级；候选另受独立选项控制。[H03 创建设备](../../checklists/m08-device/checklist-001.md#h03-new-device-creation)
  入口：`Direct3D9Objects` 创建设备工厂与 `Direct3D9DeviceManager`；分别走基础与 Ex 生产入口，核首次返回 `INVALIDCALL` 时的调用数、API、行为位和最终返回；无兼容位不重试。
- [ ] M08-0001 [核验] 复用设备后显示集变化时归还本次取得的设备引用
  原版终检失效无条件归还非空交付引用并清设备槽；候选终检仅对新建设备调用 `Dispose`，复用对象是否有等价的归还边未证。[H03 设备取得](../../checklists/m08-device/checklist-001.md#h03-device-acquisition)
  入口：`Direct3D9DeviceManager` 设备取得；分别命中旧设备、创建新设备后触发终检失效，核对 `WGXERR_DISPLAYSTATEINVALID`、无设备交付且本次取得的持有已平衡。
