# M10 A03-NE01：内嵌／栈存储、着色器 pass 与候选直边

[堆生产与失败](a03-ne01-brush-production-delta.md) · [原簇](a03-solid-inventory.md#a03-solid-support) · [定义反查](a03-ne01-definition-reconciliation.md)。以下位置相对原 `WpfGfx` 或候选生产根。

## 非堆工厂存储

- `core/api/api_base.h:69–133`：`LocalMILObject<T>` 默认构造基类、禁止直接使用自身 new（只有私有声明）；零售 AddRef/Release 不延长寿命，DBG 初始计数 1、析构检查回到 1，Release 不可删除。类成员随宿主析构，栈实例随作用域析构；不要把其地址当 `ProcessHeap` 单独释放。`core/resources/BrushRealizer.cpp:291,318,407,623–640,838–872`：NoRef 可进入 `SetRealizedBrush`；`UtilMisc.h:69` 先归还旧引用再持有新值，解绑定/析构归还。对堆对象这是实际引用，对内嵌对象是上述受限协议；不能以指针暂存证明资源宿主被保活。
- **Solid：** `solidcolorbrush.h:121`/`.cpp:62–64`、`ImplicitInputBrush.h:65`/`.cpp:52–54`、`lineargradient.h:124`/`.cpp:88–91`、`radialgradient.h:131`/`.cpp:181–184` 为资源内嵌返回 NoRef；`BrushRealizer.h:120`/`.cpp:271–276,868–872` 的固色为 realizer 自有成员。**Linear/Radial：** `lineargradient.h:123`/`.cpp:78–91,117` 和 `radialgradient.h:132`/`.cpp:128–189,215` 内嵌渐变；单 stop 回各自 Solid，径向中间面为另一堆 Bitmap；清梯度资源不是销毁成员对象。
- **Bitmap：** `tilebrush.h:361`/`.cpp:363–386,493`、`BitmapCacheBrush.h:98`/`.cpp:150–166` 为内嵌、返回 NoRef；`drawingcontext.cpp:3968,3977,4045`、`swsurfrt.cpp:1418,1437,1468,1523,1564` 用栈 `bbBrush` 借用 layer 位图，作用域 setter 撤借后才析构画刷。setter 体沿用 [P13](a03-p13-bitmap-local-setter.md)，不把 source 借用当 COM 首持有。

## Shader：堆缓存与两条不保活的反向边

- `generated_resource_factory.cpp:136–137`（`core/uce`）是 effect 宿主的普通 new；`core/resources/ShaderEffect.h:36–41,290` 使用清零堆宏初始化宿主缓存槽，区别于画刷本身的非清零标量分配。`core/sw/swlib/swsurfrt.cpp:1015–1028` 调 effect；`ShaderEffect.cpp:962–1009` 懒建堆刷并接收首引用、短期 realizer 再持有，宿主析构 `:30–34` 归还缓存，采样/配置/绘制失败不销毁缓存。刷仅存 `m_pShaderEffectWeakRef`（`api_brush.cpp:958–974`），不反持宿主。
- `swrast.cpp:880–890,1271–1294` → sRGB 缓存 span → `brushspan.cpp:1674–1695` 写 NoRef 后调用 `PreparePass` → `api_brush.cpp:1070–1077` 解引用宿主 → `ShaderEffect.cpp:1033–1107,1189–1207` 取采样器、锁与 compiler；scRGB 同入口 `swrast.cpp:1548–1557` 返回 `E_NOTIMPL`，不进入这条链。`PixelShader.cpp:334` 的 compiler 交付与 span 的画刷借用不是同一引用。
- `swrast.cpp:680–728,1188–1207`：正常交出的 span 随 ReleaseCS 清昂贵资源；`brushspan.cpp:1658–1663` 清 NoRef 并归还 compiler。`Initialize` 失败先于 span 写出，不能套用成功 ReleaseCS；本地 Cleanup 不清已写入的 NoRef，未见该字段其他读边。effect 的共同 Cleanup 清 sampler texture/lock，不等于清 span。另 `PrepareSoftwarePass` 的空 shader 分支可写空 compiler，而 `Initialize` 成功后直接解引用；未证该分支在有效生产路径可达，不登记成已确认运行缺陷。以上均为源码上的边界，不宣称失败或并发安全。

## K3：候选生产根的限定搜索

- 在 `WpfGfxShape/Code/WpfGfxShape` 搜 `NativeImmediateSolidRealization`、`Create{LinearGradient,RadialGradient,ShaderEffect}Brush`、`CMILBrushShaderEffect`、`Generated{LinearGradient,RadialGradient,ShaderEffect}`、`PrepareSoftwarePass|PreparePass`。已核候选实接线：`Core/SoftwareBrushRealization.cs:11–28,123–179` 为帧所有者创建固色 immediate，primitive 退出归还临时位图 owner，Dispose 与正在使用时的延迟释放分列；`Core/Direct3D9SoftwareImageRenderer.ImageMask.cs:120–174` 三条 `CreateBitmap` 路径先存 `candidate`，成功移交并清槽，失败 `finally` 归还，QI 获得的 source 局部引用单独归还。`Abi/BitmapRenderTargetExports.Drawing.cs:333–401` 消费位图映射、裁剪及工作格式。这些是候选自己的生产/失败边，不等同于原始成员 NoRef、进程堆缓存或数组/placement。
- 渐变命中 `Core/GeneratedBrushResources.cs:161–185` 的协议类型与 `GeneratedValueResources.cs:295–296` 的工厂登记；效果命中 `GeneratedEffectResources.cs:144–182`、`FrozenVisualTree.cs:71`、`FrozenShaderInvocation.cs:13–19` 的数据路径；限定词未定位原式类名、pass 或同名创建合同。不能从协议/冻结数据证明原式宿主弱引用、span 失败配对或相同 ABI；也不据负证判缺实现。K3 全集、异名等价及有效绑定继续留原簇。
