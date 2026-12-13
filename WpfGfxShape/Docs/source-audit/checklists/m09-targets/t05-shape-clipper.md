# M09／T05：CShapeClipperForFEB 整类（有限静态）

[组内签名](checklist-001.md#t05-shape-clipper-reviewed) · [权威账](index.md#t05-local) · [原队列 G／C5](../../plans/m09-targets/queue-001.md#L16) · [物理键](../../inventory/m09-targets/files-001.md#L22-L23)

<a id="t05-shape-clipper-evidence"></a>
## 整类边界与逐定义证据

`a`=`T05a/ShapeClipperForFEB.cpp`，`b`=`T05b/ShapeClipperForFEB.h`。核 a1–331、b1–139；主类 **9** 个显式定义（a 3、b 6）。b54–69、103–106 是配对声明，不另计；b16 为前置声明，b51–52 是注释，无显式默认构造或析构定义。定义键取函数名所在行，签名有前置返回类型时在证据范围中保留。定义均不在局部条件编译块内；`Assert` 不等同于发布校验。PCH 及跨模块依赖不重计，实际配置未核。

- `T05a:24` `CShapeClipperForFEB(__in_ecount(1) const IShapeData *pShape, __in_ecount(1) const CRectF<CoordinateSpace::Shape> *prcGivenShapeBounds, __in_ecount_opt(1) const CMatrix<CoordinateSpace::Shape,CoordinateSpace::Device> *pmatShapeToDevice)`（a24–44）：原形与当前形指向同一借用对象；保存输入边界的空标志，将形状空间边界放入平行四边形缓存，有矩阵才转设备空间。保存入参矩阵指针，不在此为内部矩阵赋值。
- `T05b:128` `MIL_FORCEINLINE HRESULT ApplyGuidelines(__in_ecount_opt(1) CSnappingFrame *pSnappingFrame, __inout_ecount(1) CShape *pScratchShape)`（b127–136）：帧为空指针或 `IsEmpty()` 时直接 `S_OK`，不修改状态；其余转发 `DoApplyGuidelines` 返回值。
- `T05a:237` `HRESULT DoApplyGuidelines(__in_ecount(1) CSnappingFrame *pSnappingFrame, __inout_ecount(1) CShape *pScratchShape)`（a236–325）：零图形不变；简单帧从现矩阵或单位矩阵复制到内部矩阵，按帧调整并发布其地址，不替换形状。复杂帧清空独立 scratch，逐图形建项；非空图形将起点及段变换到设备空间后吸附，保留闭合、可填充标志，整形沿用填充规则。全成功才发布 scratch 并清空矩阵指针；错误返回原 HRESULT，scratch 可部分写入。两条路径都不更新构造时的边界缓存。
- `T05a:64` `HRESULT ApplyBrush(__in_ecount_opt(1) const CMILBrush *pBrush, __in_ecount(1) const CMatrix<CoordinateSpace::BaseSampling,CoordinateSpace::Device> &matWorldToDevice, __inout_ecount(1) CShape *pScratchShape)`（a63–146）：无画刷、非位图、无源裁剪、原边界空时均跳过；否则取得设备空间源裁剪平行四边形，若按 `INSIGNIFICANT_PIXEL_COVERAGE_SRGB` 容差包含缓存边界也跳过。其余先 `Reset(FALSE)`，再用当前形状及其可空变换求交。成功才发布 scratch 并将变换清空为有效单位变换，不收紧缓存边界；失败传回 HRESULT，不能据此保证 scratch 未改写。

### 查询定义

- `T05b:71` `bool ShapeHasBeenCorrected() const`（b71）：只比较当前形状与原形指针，不比较几何内容，也不反映只调整矩阵的简单吸附。
- `T05b:73` `HRESULT GetBoundsInDeviceSpace(__out_ecount(1) CRectF<CoordinateSpace::Device> *prcBoundsDeviceSpace) const`（b73–90）：原输入边界空时写空并返回成功；否则将出参交给缓存平行四边形的 `GetCachedBounds` 并传回其 HRESULT。不是裁剪／吸附后的精确重算，也不以形状是否被替换决定空值。
- `T05b:92` `const IShapeData* GetShape() const`（b92）：返回原形或调用方 scratch 的只读借用，无复制或所有权移交；其有效期取决于对应对象。
- `T05b:94` `const CMatrix<CoordinateSpace::Shape,CoordinateSpace::Device> *GetShapeToDeviceTransformOrNull() const`（b93–94）：原样返回当前矩阵指针；可能借用入参或本实例的内部矩阵，空值保留给接受可空变换的消费者。
- `T05b:96` `const CMatrix<CoordinateSpace::Shape,CoordinateSpace::Device> *GetShapeToDeviceTransform() const`（b95–100）：有矩阵原样返回，否则调用静态 `pIdentity()`；`core/common/matrix.h:87–95` 核实它返回共享单位矩阵的类型化地址，不读取空指针所指对象。

<a id="t05-snapping-task-evidence"></a>
## 同上下文轻量余项：CSnappingTask（原 owner=M09/T05）

a158–225 的 cpp 内辅助类仅按自己的四个定义键入账，不算进 `CShapeClipperForFEB` 九键；没有独立显式析构或自由函数，基类遍历不重计。四个定义无局部条件编译。

- `T05a:161` `CSnappingTask(__in_ecount(1) CFigureData *pFigure, __in_ecount(1) const CMatrix<CoordinateSpace::Shape,CoordinateSpace::Device> *pmat, __in_ecount(1) CSnappingFrame *pSnappingFrame)`（a161–170）：保存目标图形、可空矩阵与吸附帧的借用，未构造几何。
- `T05a:172` `virtual HRESULT DoLine(const MilPoint2F &ptEnd)`（a172–183）：复制端点，有矩阵时变换，再吸附并追加直线端点；返回 `LineTo` 的结果。
- `T05a:184` `virtual HRESULT DoBezier(__in_ecount(3) const MilPoint2F *pt)`（a184–210）：变换三点到局部数组，或无矩阵时逐点复制，随后逐点吸附；返回 `BezierTo` 的结果。
- `T05a:214` `void SnapPoint(__inout_ecount(1) MilPoint2F &point)`（a214–219）：由帧就地吸附该点；起点、线段及贝塞尔段共用，不另计帧实现。

## 原生调用与依赖边界

- `core/sw/swlib/swrast.cpp:640–669,701–713` 与 `core/hw/hwsurfrt.cpp:1165–1189,1231–1242` 的普通填充先吸附后裁剪，使用两个不同 scratch；软件光栅化取显式单位矩阵回退，硬件传可空形式。`swrast.cpp:455–502` 的字形路径仅作反例边界：这里不调用本类吸附，只用画刷裁剪，是否换形用于文本管线。调用者留原模块，不纳入本批方法计数或展开文本审查。
- `core/api/api_brush.cpp:421–445`：已在采样空间则不再变换源裁剪，其他分支用所传矩阵；一致性断言仅 DBG。`core/geometry/shapebase.cpp:490–519,546–578`：先取绝对容差，满足两组侧边条件才向 scratch 填充，否则不填充。这只说明退化边的本地分支，不将任意奇异或非有限输入概括为相同结果；完整裁剪算法和采样合同留原 owner。

<a id="t05-ne01"></a>
## C5 候选及待证（owner=M09/T05）

有界核对 C5 下两处文本：`Abi/BitmapRenderTargetExports.Drawing.cs:330–386` 将源裁剪转为设备坐标覆盖区，有快速平行四边形裁剪和覆盖区相交分支；它操作覆盖区，不证明原类替换形状、保留原边界缓存、应用吸附或发布借用矩阵的合同。`Core/Direct3D9SurfaceRenderTarget.cs:3449–3482` 的源裁剪状态用于硬件字形路径选择，仅为邻边。未追实际生产绑定，不作全仓缺失结论；`mapping=NeedsEvidence`。

- [ ] `T05-NE01`：恢复时按 G 前置回连 M09/B、M04 几何和 M05 软件消费，再据实际绑定对照两种坐标传递、快路径容差、空边界与空交、退化和非有限值、简单／复杂吸附、scratch 借用与部分失败、两种架构及有效配置。未判 `Equivalent`、`Confirmed` 或 `NotImplemented`；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
