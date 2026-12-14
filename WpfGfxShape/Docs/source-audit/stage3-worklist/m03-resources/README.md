# M03 Resources

选题提示：`shared-resource-update`（多个对象引用同一资源时可见的更新）、`resource-unbinding`（解除或替换资源引用后的绘制结果）。

[阶段二入口](../../plans/m03-resources/) · [编写规范](../AUTHORING.md) · [总入口](../README.md)

## 待办

- [ ] M03-0027 [差异] D3DImage 双槽最终释放时对齐可观察的退役顺序
  原版依次 Release 互操作、软件槽；候选先退役软件后互操作，活动 pin 可延后实际释放。[Q18 双槽析构](../../reviews/m03-resources/q18-d3dimage.md#q18-b03)
  候选入口：`GeneratedD3DImageResource.cs:162–169`。分别用双槽无租约、软件槽仍被借用的场景，对照两接口末次释放次序、每槽只减自身引用一次且借用源仍可读。
- [ ] M03-0026 [差异] 软件 Gaussian 模糊后共享输入的可见像素应与原版一致
  原版 Gaussian 第二遍写回输入缓冲，Box 不写回；候选复制输入后写独立位图。原生产路径上的输入共享与锁可见性仍待验。[Q07 软件效果入口](../../reviews/m03-resources/q07-blur-effect.md#q07-b13)
  候选入口：`GeneratedSoftwareBlurEffect.cs:17–46,70–81`。让另一消费者在模糊后读取同一生产输入；分别对照零半径、Box、Gaussian 的输入读回与输出，另核绘制失败后锁释放。
- [ ] M03-0025 [差异] RenderData 更新中途失败时不得继续绘制旧指令流
  原版先销毁旧流，绑定失败再清临时数据且不走成功通知；候选先组装指令与依赖再提交。[Q76 更新](../../reviews/m03-resources/q76-render-data.md#L8) · [Q77 候选提交](../../reviews/m03-resources/q77-render-data-generated.md#L7)
  候选入口：`GeneratedRenderDataVisual3DResources.cs:147–176`。先装可见旧流，再提交前段有效、后段句柄无效的更新；对照错误、后续不绘旧流、旧与临时依赖解绑且无成功通知。
- [ ] M03-0024 [差异] GuidelineSet 第二轴更新失败时按原版清除旧集合
  原版进入更新即释放旧轴，Y 段失败也清掉已复制的 X、保留新动态位并通知；候选校验失败在提交前退出，保留旧轴且不通知。[Q51 末片](../../reviews/m03-resources/q51-tail-reconciliation.md#L9) · [更新及消费](../../reviews/m02-composition/q15-b01-transport.md#q15-b03-update-contract)
  候选入口：`GeneratedVisualTargetResources.cs:93–107`。带非空旧集合提交 X 有效、Y 越界的更新；对照错误、动态位、通知及下一次绘制不再使用旧对齐线。
- [ ] M03-0023 [差异] DrawingGroup 子表更新失败时按原版撤销旧订阅
  原版先撤旧依赖，子表解析或登记失败仍通知，不回滚已写选项；候选显式校验失败保留旧状态且不通知。[Q51 末片](../../reviews/m03-resources/q51-tail-reconciliation.md#L5) · [替换合同](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b63-replacement-contract)
  候选入口：`GeneratedDrawingResources.cs:89–112,202–217`。已有可见子项时以错误类型替换末尾子项；对照更新错误、旧子项是否仍绘制、选项和通知，并检查部分新订阅没有残留。
- [ ] M03-0022 [差异] 瓦片画刷换源失败时按原版撤旧并保留已写参数
  ImageBrush、DrawingBrush、VisualBrush 最后才解析来源；原版此时已撤旧、写入公共参数，失败仍通知；候选共用先校验再提交路径。[图像与绘图画刷](../../reviews/m03-resources/q51-image-drawing-brush-members.md#L12) · [VisualBrush](../../reviews/m03-resources/q51-visual-cache-dash.md#L17)
  候选入口：`GeneratedBrushResources.cs:224–255`。各类型先装可见源，再改 viewport 并以错类型来源更新；核对返回码、参数、旧源解绑、监听者通知和后续渲染。
- [ ] M03-0021 [差异] 渐变色标校验失败后不得继续使用已撤旧的色标
  原版先撤旧，更新端点或半径等基值后才校验色标，失败仍通知；候选检查枚举和精确尾长、先解析依赖再提交。[Q51 渐变](../../reviews/m03-resources/q51-gradient-brush-members.md#L3)
  候选入口：`GeneratedBrushResources.cs:150–196`。在线性、径向资源已有色标时，用合法几何参数加长度不足的色标更新；对照错误、基值、旧色标清除、通知和下一帧。
- [ ] M03-0020 [差异] DrawingImage 收到无效 Drawing 句柄时按原版解除旧引用
  原版先解绑，非零错句柄报错且仍通知；候选先验长度和句柄再提交。[Q51 DrawingImage](../../reviews/m03-resources/q51-shader-image-transform-group.md#L8)
  候选入口：`GeneratedDrawingImageResource.cs:35–43`。让两处共享同一 DrawingImage，再用错类型句柄更新；核对 HRESULT、旧 Drawing 引用与通知，并确认两处后续都不再绘制旧图。
- [ ] M03-0019 [差异] ShaderEffect 后段 sampler 绑定失败时不得保留旧 sampler
  原版先清旧 sampler，再更新生成字段、逐项绑定；错误不恢复旧 sampler 或已写字段。候选先验证再提交。[Q86 全入口](../../reviews/m03-resources/q86-shader-effect.md#L7) · [Q51 生成体](../../reviews/m03-resources/q51-shader-image-transform-group.md#L5)
  候选入口：`GeneratedEffectResources.cs:150–180`。已有 sampler 时改 padding，并使第二个新 sampler 的 Brush 类型错误；对照返回、后续采样、padding、通知和旧/新引用余额。
- [ ] M03-0018 [差异] 效果动画或变换句柄更新失败时按原版处理已写字段与监听
  隐式输入画刷、模糊、阴影的原版更新先解绑、逐字段写入，错误后仍通知；候选先解析依赖再提交，模糊另校验 kernel/bias。[Q51 效果](../../reviews/m03-resources/q51-effect-members.md#L8)
  候选入口：`GeneratedEffectResources.cs:49–142`。分别以错类型变换、radius 动画、阴影末段动画触发失败；以旧状态、新基值和未到达字段可区分为前提，对照 HRESULT、监听、通知及后续效果。
- M03-0017 已并入 [M02 主清单](../m02-composition/README.md) 的 M02-0025。
- [ ] M03-0016 [差异] 三维平移动画句柄无效时按原版保留已写分量而非旧整组
  原版先撤旧，按 X/Y/Z 逐写基值再验动画，失败仍通知；候选固定包先检查依赖再 Commit。[Q51 三维变换](../../reviews/m03-resources/q51-transform3d-members.md#L14) · [候选提交](../../reviews/m03-resources/q51-transform3d-members.md#L39)
  候选入口：`Generated3DResources.cs:229–233,269–271`。在共享变换上令 X、Y 基值改变、Y 动画类型错；核 X/Y 已写、Z 未写、旧监听解除、错误及通知与原版一致。
- [ ] M03-0015 [差异] 材质 Brush 句柄无效时按原版撤旧并保留已写颜色
  原版先撤 Brush：漫反射已写颜色和环境色、自发光已写颜色、镜面已写颜色但未写高光幂；候选先解析 Brush 再提交。[Q51 材质](../../reviews/m03-resources/q51-surface-materials.md#L3)
  候选入口：`Generated3DResources.cs:229–233,266–268`。各材质由可见旧 Brush 更新为错类型句柄；对照 HRESULT、颜色/高光幂、旧 Brush 解绑、通知与后续照明。
- [ ] M03-0014 [差异] 网格含合法 UV 时按原版宽度解析并对齐尾长边界
  原版 UV 按 `MilPoint2D` 校验，更新体只要求各块不越界并先清旧实现；候选 UV 步长 8（`MilPoint2F`）且要求总长相等。[Q51 网格](../../reviews/m03-resources/q51-model-mesh-material-group.md#L8)
  候选入口：`Generated3DResources.cs:291–301`。用两组可辨 UV 对照纹理位置，再分别加尾部、截短末块；通过实际入口核 HRESULT、旧网格是否撤掉及后续绘制。
- [ ] M03-0013 [差异] GeometryModel3D 绑定有效派生几何时按 Geometry3D 基类接收
  原版按 Geometry3D 基类查询可空 geometry，候选谓词只接受 MeshGeometry3D；是否存在可实际绑定的其他派生仍需确认。[Q51 模型](../../reviews/m03-resources/q51-model-mesh-material-group.md#L16)
  候选入口：`Generated3DResources.cs:265`。核真实句柄表中可达的 Geometry3D 类型；对可达的非网格派生、网格、空与无关类型逐一比较更新结果、绑定和绘制，不用伪类型证明生产差异。
- [ ] M03-0012 [差异] 点光与聚光末段动画无效时按原版保留已写光照值
  原版撤旧后逐写衰减或聚光角，晚段句柄失败仍通知；候选在准备状态和提交前先解全部依赖。[Q51 点光与聚光](../../reviews/m03-resources/q51-point-spot-lights.md#L3)
  候选入口：`Generated3DResources.cs:229–233,263–264`。分别以错类型的二次衰减、内角动画替换已生效依赖；对照 HRESULT、已写基值、订阅、通知及下一次照明结果。
- [ ] M03-0011 [核验] DrawingGroup 遮罩求界限失败后下一帧应与原版一致
  原版求界限失败时恢复 transform/clip，却跳过重新 Enter 和标记复位；是否能在实际渲染触发以及如何影响下一帧未证。[Q27 求界限](../../reviews/m03-resources/q27-drawing-group.md#L8)
  候选入口：`GeneratedDrawingInstructions.cs:62–95` 的组与遮罩消费。使首次子项求界限失败、第二次恢复正常；比较首帧返回与栈余额，以及次帧是否重新求界限和正确应用遮罩。
- [ ] M03-0010 [差异] DrawingGroup 有指南或遇循环子项时按原版继续可绘内容
  原版压 guideline 并在循环分支短路，普通子项错误不覆盖组 HRESULT；候选遍历拒绝 guideline、循环及部分非默认选项。[Q27 遍历与候选](../../reviews/m03-resources/q27-drawing-group.md#L29)
  候选入口：`GeneratedDrawingInstructions.cs:30–32,62–95`。分别用可见 guideline 和含循环边且有正常兄弟的组比较结果码、兄弟绘制顺序与像素；组结束后再绘独立图元确认栈未污染。
- [ ] M03-0009 [差异] 双缓冲位图零指针更新须保留旧位图并按原版通知
  原版更新体在改槽前拒绝零指针，仍通知；候选零输入提前返回，不走通知。[Q24 更新](../../reviews/m03-resources/q24-double-buffered-bitmap.md#L23) · [候选](../../reviews/m03-resources/q24-double-buffered-bitmap.md#L35)
  候选入口：`GeneratedDoubleBufferedBitmapResource.cs:23–82`。先装位图并挂监听者，再提交能进入资源更新的零指针包；核对 HRESULT、旧位图、通知与传输引用余额。
- [ ] M03-0008 [差异] DashStyle 走到资源更新体后须对齐尾长判断与失败清理
  原版只检查声明的 DOUBLE 段不超过余量，且先解绑、失败清理；候选要求精确尾长并先准备后提交。原版外层是否收额外尾部未证。[Q19 对照](../../reviews/m03-resources/q19-dash-style.md#L31)
  候选入口：`GeneratedDrawingResources.cs:112–128`。带旧虚线与 offset 动画，从真实入口比较恰好、额外尾部、载荷短于声明三组的停止点、HRESULT、动画监听及下一次描边。
- [ ] M03-0007 [差异] D3DImage Present 遇换源重入时对齐回退提交和事件交还
  原版 Present 与取回退都成功后换软件槽并通知，无候选那样的重入后换源/释放检查；进入本体的路径均尝试置位并关闭事件。[Q18 Present](../../reviews/m03-resources/q18-d3dimage.md#q18-b08)
  候选入口：`GeneratedD3DImageResource.cs:134–147`。对照成功、取回退失败和 Present 回调换源三组的最终软件像素、通知、HRESULT；每次进入均只交还一次事件。
- [ ] M03-0006 [核验] D3DImage 只有软件源或硬件禁用时区分可绘源与元数据
  原版软件可作绘制源，但内容门与元数据看互操作槽；无互操作时 DPI 为 96、边界为空。候选取源优先软件，未证查询保持分离。[Q18 查询及选源](../../reviews/m03-resources/q18-d3dimage.md#q18-b04)
  候选入口：`GeneratedD3DImageResource.cs:55–89`。用纯软件、双源且尺寸/DPI 不同、硬件禁用三组，比较 HasContent、边界、DPI 与实际绘制选源，禁止用绘制源替代元数据期望。
- [ ] M03-0005 [差异] 组合几何遇递归或曲线输入时按原版输出形状
  原版递归返回 S_OK/NULL，四种组合可处理曲线并配平访问计数；候选冻结路径拒绝循环，已定位的边界运算限矩形域，实际绘制路由待证。[Q16 组合](../../reviews/m03-resources/q16-combined-geometry.md#q16-b04)
  候选入口：`FrozenGeometry.cs:31,58`、`GeneratedGeometryBounds.cs:103–129`。对照互引用和带变换的相交曲线在四种模式下的返回与像素；断环后再画，必须正常恢复。
- [ ] M03-0004 [核验] tile 缓存缩放在阈值内时复用符合裁剪容差的旧中间面
  原版按双轴缩放比及重映射裁剪的像素接近度判定，候选已定位路径按键相等，是否等价地用于同一消费者待验。[Q10 复用](../../reviews/m03-resources/q10-brush-cache.md#q10-b08)
  候选入口：`GeneratedBrushResources.cs:307–314`。固定内容并跨两轴边界值改变比例，再加入纯平移和裁剪；比较真实缓存命中、重建及边缘像素，不能只对照键值。
- [ ] M03-0003 [核验] 软件模糊在半整数舍入边界时与原版输出同字节
  原版转换 lane 后以两次无符号饱和打包，候选逐通道 ToEven 和钳位；有效像素到达临界值时结果尚未验证。[Q07 打包](../../reviews/m03-resources/q07-blur-effect.md#q07-b27)
  候选入口：`GeneratedSoftwareBlurEffect.cs:119–124,144–149`。对 Box、Gaussian 分别选择通道不同且触达半整数的有效输入，对照横纵两遍的首末像素、通道字节和饱和端点。
- [ ] M03-0002 [差异] BitmapCache 单独启用 ClearType 或像素对齐时不得直接报不支持
  原版两标志各有缓存实现分支，非零即真；候选更新仅接受 0/1，软硬件消费遇任一标志真即返回不支持。[Q05 标志判据](../../reviews/m03-resources/q05-bitmap-cache-mode.md#q05-b01)
  候选入口：`GeneratedBrushResources.cs:301–302`、`GeneratedBitmapCacheBrushResource.Hardware.cs:64`。对两位分别启用并与关闭对照，比较各后端 HRESULT、文字亚像素结果及小数平移后的像素对齐。
- [ ] M03-0001 [差异] BitmapCacheBrush 换目标失败时按原版处理依赖和缓存配对
  原版生成失败可能已撤旧且仍通知；新缓存登记失败时旧配对已撤、不恢复。候选解析失败在提交前返回并保留旧依赖。[Q04 更新与配对](../../reviews/m03-resources/q04-bitmap-cache-brush.md#q04-b04)
  候选入口：`GeneratedBrushResources.cs:368–381`、`GeneratedTransformResources.cs:146–167`。先装有效目标，再分错依赖、成功换对、新配对登记失败对照 HRESULT、订阅/通知余额及后续绘制来源。
