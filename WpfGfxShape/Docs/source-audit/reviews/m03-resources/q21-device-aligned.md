# M03/B/Q21 · DeviceAlignedIntermediateRealizer 紧凑组账

[物理 F039/F040](../../inventory/m03-resources/files-001.md#L50) ↔ [原队列](../../plans/m03-resources/queue-001.md#L31) ↔ [任务](../../checklists/m03-resources/checklist-001.md#q21-expansion)。`core/resources/DeviceAlignedIntermediateRealizer.cpp:1–338` 与 `.h:1–73` 全读；methodId 以 M03 为前缀。

## `CDeviceAlignedIntermediateRealizer`（hand-written）

**构造与实现路径**

- [x] F039:M001 `CDeviceAlignedIntermediateRealizer::CDeviceAlignedIntermediateRealizer(__in_ecount(1) const BrushContext *pBrushContext, __in_ecount(1) const CMILMatrix *pmatContentToViewport, __in_ecount(1) const CMILMatrix *pmatViewportToWorld, __in_ecount(1) const MilPointAndSizeD *prcdViewport)`（31–48；F040:34–39）：输入转发基类，缓存参数固定 NULL；本体无额外资源、失败或锁。`TileBrushUtils.cpp:575–624` 只在非平铺、2D、无缓存时选择此路径。
- [x] F039:M002 `HRESULT CDeviceAlignedIntermediateRealizer::Realize(__deref_out_ecount(1) IMILRenderTargetBitmap **ppIRenderTarget, __deref_out_ecount(1) CDrawingContext **ppDrawingContext, __out_ecount(1) CMILMatrix* pmatSurfaceToSampleSpace, __out_ecount(1) BOOL *pfBrushIsEmpty, __out_ecount_opt(1) CParallelogram *pSourceClipSampleSpace)`（59–200；F040:41–47）：组合 viewport→world→sample，保留旋转后的平行四边形作为可选裁剪；轴对齐保守 shape bounds 交 sample clip 再交 viewport 紧包围框；无效或不相交则设 empty、返回初始 S_OK，未创建目标/上下文。非空时先写逆 scale/translate 矩阵，接着按无平铺创建并 PushTransform；本体不在成功路显式清 empty，不在失败路复位已写输出。Q11 基类 `BrushIntermediateRealizer.cpp:140–215` 调目标工厂、Clear、创建上下文、PushClipRect；各步失败传播 HRESULT，无本地回收已写出的目标/上下文。不能根据本层 HRESULT 断言失败输出回收或设备路径；调用者的初值、借用和释放须沿 Q92/M08/M09 验证。

**尺寸与坐标职责**

- [x] F039:M003 `void CDeviceAlignedIntermediateRealizer::CalculateSurfaceSizeAndMapping(__in_ecount(1) MilRectF *prcIdealSurfaceSampleSpace, __out_ecount(1) UINT *puSurfaceWidth, __out_ecount(1) UINT *puSurfaceHeight, __out_ecount(1) CMILMatrix *pmatIdealSurfaceToIntermediateSurface)`（214–255；F040:51–56）：单位矩阵初始化，X/Y 独立写尺寸及相应 scale/offset，再逐轴封顶；不是旋转矩阵。
- [x] F039:M004 `void CDeviceAlignedIntermediateRealizer::CalculateSurfaceSizeAndMapping1D(float rIdealSurfaceMin, float rIdealSurfaceMax, __out_ecount(1) __deref_out_range(1,INT_MAX) UINT *puSize, __out_ecount(1) float *prIdealToIntermediateScale, __out_ecount(1) float *prIdealToIntermediateOffset)`（270–301；F040:58–64）：下取整和上取整，跨度至少 1；初始 scale 1、offset 为负 floor。2D 和 int/float 范围是断言前提，无独立错误返回；不把超范围或反向输入当正常。
- [x] F039:M005 `void CDeviceAlignedIntermediateRealizer::AdjustSurfaceSizeAndMappingForMaxIntermediateSize1D(__inout_ecount(1) __deref_out_range(1,MAX_TILEBRUSH_INTERMEDIATE_SIZE) UINT *puSize, __inout_ecount(1) float *prIdealToIntermediateScale, __inout_ecount(1) float *prIdealToIntermediateOffset)`（314–336；F040:66–70 `static`）：超过 2048（Q11 头:29）才钳尺寸，同时按 cap/旧尺寸缩放 scale 与 offset；等于或低于 cap 不写。两个 helper 与 M003 均无分配、设备或锁。

## 非类支持、待证与局部闭环

- S01/F039：PCH（14）、空白/注释、坐标合同指向 Q11；`resources.vcxproj:73` 登记。S02/F040：`precomp.hpp:73` 包含，基类边与五条声明均回 F039，无本地内联、自由函数、模板、条件或生成定义。实际配置待证。
- C10 仍是候选线索；在候选 `WpfGfxShape/Code` 搜 `DeviceAlignedIntermediate`、`SurfaceToSampleSpace`、`MAX_TILEBRUSH_INTERMEDIATE_SIZE` 无命中，不推缺实现。待证：从真实 brush 呈现消费者追到坐标/半像素、旋转裁剪、空交集、单轴封顶、创建/Clear/Push 失败的资源归还；软硬件及 x86/x64 不外推。无 Confirmed/NotImplemented 新判定。
- **局部静态对账**：F039 五定义各唯一，F040 五声明不重复；2 支持片另列。新增 known/Reviewed 各 5；正式门未勾，四格 NotRun，Stage3GlobalLocked。
