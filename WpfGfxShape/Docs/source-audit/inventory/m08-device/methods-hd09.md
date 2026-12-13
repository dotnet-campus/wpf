# HD09 画刷上下文：独立静态证据

<a id="hd09-methods"></a>

[物理账](files-delta-001.md) · [审查入口](../../checklists/m08-device/delta-001.md#hd09)。实读 `core/hw/HwBrushContext.cpp`（017:1–149）、`HwBrushContext.h`（018:1–161）至 EOF；键 `M08-HDF<文件号>-L<名行>`，表中限定类均为 `CHwBrushContext`，状态 `SourceLocated / Reviewed / Unmapped`。以下 `RS`,`BS`,`D` 在模板参中分别代表 `CoordinateSpace::RealizationSampling`、`BaseSampling`、`Device`。

| 位置 | 签名 | 源级合同 |
|---|---|---|
| 017:30–81 | `void GetRealizationBoundsAndTransforms(CMILBrushBitmap*, CMultiOutSpaceMatrix<RS>&, BitmapToXSpaceTransform&, CDelayComputedBounds<RS>&) const` | 委托位图画刷求理想采样变换；BaseSampling 分支另取位图到世界变换，Device 分支复用理想变换。按同一空间给延迟边界设置对应矩形和结果到输入的矩阵。 |
| 017:96–146 | `void GetRealizationBoundsAndTransforms(const CMatrix<RS,BS>&, CMultiOutSpaceMatrix<RS>&, BitmapToXSpaceTransform&, CDelayComputedBounds<RS>&) const` | 以输入 RS→BS 左乘次序接 BS→D 构成理想变换；BaseSampling 用原 RS→BS，Device 用组合结果；提交匹配的边界与变换。两重载的设置不读取逆矩阵结果。 |
| 018:18–30 | `CHwBrushContext(const CContextState*, const CMatrix<BS,D>&, MilPixelFormat::Enum, BOOL)` | 借状态指针与矩阵引用，保存目标格式、回退能力；分析标志初始为假。 |
| 018:49–65 | `void SetDeviceRenderingAndSamplingBounds(const CMILSurfaceRect&)` | 保存渲染矩形并标记，转换四边为浮点后委托采样设置。 |
| 018:67–71 | `const CMILSurfaceRect& GetDeviceRenderingBounds() const` | 断言已设，借渲染矩形。 |
| 018:74–80 | `void SetBaseSamplingBounds(const CRectF<BS>&)` | 断言原空间未设置，写 BS 视图。 |
| 018:82–110 | `void SetDeviceSamplingBounds(const CRectF<D>&)` | 断言非空且两轴至少 1；四边各内收 0.5，使用像素中心的闭闭边界，不是多采样通用规则；写 D 视图。 |
| 018:113–116 | `const CContextState* GetContextStatePtr() const` | 借状态指针。 |
| 018:118–121 | `MilPixelFormat::Enum GetFormat() const` | 返回目标格式。 |
| 018:137–140 | `const CMatrix<BS,D>& GetWorld2DToIdealSamplingSpace() const` | 返回借用矩阵引用。 |
| 018:142–145 | `BOOL CanFallback() const` | 返回回退标志。 |

018:123–135 两声明回配 017；33–34 私有复制/赋值、44–46 三个私有分配重载仅声明用来禁止对应操作，不计体。148–157 为数据；DBG_ANALYSIS 字段 155–157 对应构造 28 与设置 53，017:54/120 的 `WHEN_DBG` 仅记录空间标签；无完整替代体。坐标类型与转换视图只是依赖，模板类型使用不是显式实例化；`CDelayComputedBounds` 定义归 H21。项目 87、`hw.h` 39、017:15 PCH 仅作文本入口。

候选 `Code/WpfGfxShape/Core/Direct3D9SurfaceRenderTarget.cs:335–339` 的 `Direct3D9PathBrushContext(Matrix4x4,Direct3D9SurfaceRect,MilRectF,bool)` 只证 WorldToDevice、渲染/采样矩形及回退状态载体；`Direct3D9DelayedBounds.SetBoundsRectAndInverseTransform(MilRectF,Matrix3x2)`（`Direct3D9DelayedBounds.cs:13–21`）是 H21 邻接接口，不证明两重载的空间分流和类型合同。11 键未确立映射；不是未实现判决。

组内显式定义双向差集为空：017 两体、018 九体，共 **11 键**。有效配置、生产绑定及验收待证；四格 `NotRun`，`Stage3=GlobalLocked`。
