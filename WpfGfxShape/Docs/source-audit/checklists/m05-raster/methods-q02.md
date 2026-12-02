# M05 Q02 紧凑组账：边输入 → AA 扫描 → span 输出

[组门](checklist-001.md#L12) · [原队列](../../plans/m05-raster/queue-001.md#L13) · [F003/F004](../../inventory/m05-raster/files-001.md#L14-L15) · [类进度](class-progress.md) · [C1](../../plans/m05-raster/mapping.md#L13)。F003=`core/sw/swlib/aarasterizer.cpp`，F004=`core/sw/aarasterizer.h`。原组无已登记 methodId，按原 fileId/定义行去重；标记只表示有限静态交付。正式组未完整展开，所有正式门未改，四格 NotRun，Stage3GlobalLocked。

<a id="q02-edge-layout"></a>
## B01 · 四个边输入结构

| 限定类型 / 定义 | 本地合同（均无显式方法体） |
|---|---|
| `CEdge` · F004:48–60 | 活动链后继以尾哨兵而非 NULL 为结束；X/Dx/Error/ErrorUp/ErrorDown 为 DDA 状态，StartY/EndY 为扫描边界，方向为 ±1；Q01 的 B04 仅借用此结构。 |
| `CInactiveEdge` · F004:65–69 | 边指针和打包 StartY/X 排序键；活动边对象不跟随排序数组移动。F003:3018–3048 选栈或动态数组，给头尾留两项；数组不取得边对象所有权。 |
| `CEdgeAllocation` · F004:73–78 | 块链接、计数、内嵌边数组；F003:128–144 依据头内数组与扩展容量差分配更大物理块。F004:25–39 的 DBG 容量 10/11，其他按 `1600/sizeof(CEdge)` 与 `4032/sizeof(CEdge)`；不把尺寸相关分支当成实际架构验证。 |
| `CInitializeEdgesContext` · F004:196–203 | 首次 MaxY 约定为 INT_MIN，夹域为 28.4，借用 clip 与边仓并传 AA 模式；F003:1402–1404、1432、1710 读取并回写最大 Y。前置声明 F004:15 不计第二次。 |

**Q02-NE01（owner M05/Q02）**：C1 `SoftwarePathCoverage.cs:13–39,438–464` 保存量化端点并按采样行求交，没有在实读窗中展示同形块或哨兵 ABI；本组不要求表示相同。待证正常量化路径是否在相同剪裁与边界下得到相同活动边顺序/样本；优先对照负坐标、等 X、水平边和半开 Y 的输入输出。四结构各计一次，不造隐式构析签名。

<a id="q02-edge-store"></a>
## B02 · `CEdgeStore` 所有权、追加与枚举

- [x] `CEdgeStore::CEdgeStore()` · F004:105–114 · [B02](#q02-edge-store)：计数清零，当前块/游标指向内嵌块首项，剩余为全容量，块后继为空；枚举游标由枚举起始方法设置。
- [x] `CEdgeStore::~CEdgeStore()` · F004:116–128 · [B02](#q02-edge-store)：从内嵌块之后逐块保存后继再释放；空分配链无需释放，借用边的寿命不能超出边仓。
- [x] `__range(<=, UINT_MAX - 2) UINT CEdgeStore::StartEnumeration()` · F004:130–149 · [B02](#q02-edge-store)：枚举从头开始；尾块容量扣除未用项，加到总数，再清空当前块以结束追加，不承诺可重复调用。F003:2986–3009 用零总数分流空路径及补集。
- [x] `BOOL CEdgeStore::Enumerate(__deref_out_ecount(*ppEndEdge - *ppStartEdge) CEdge** ppStartEdge, __deref_out_ecount(0) CEdge** ppEndEdge)` · F004:151–164 · [B02](#q02-edge-store)：每步借出 `[start,end)`（可空），然后移至后继；FALSE 表示没有下一块，不是否定本次返回的末块。
- [x] `VOID CEdgeStore::StartAddBuffer(__deref_out_ecount(*puRemaining) CEdge **ppCurrentEdge, __deref_out_range(==, (this->CurrentRemaining)) UINT *puRemaining)` · F004:166–173 · [B02](#q02-edge-store)：借出游标和剩余容量，不消费条目。
- [x] `VOID CEdgeStore::EndAddBuffer(__in_ecount(remaining) CEdge *pCurrentEdge, __range(0, (this->CurrentBuffer->Count)) UINT remaining)` · F004:175–182 · [B02](#q02-edge-store)：提交调用者推进的游标与剩余量，不分配、不更新累计总数；范围为调用协议。
- [x] `HRESULT CEdgeStore::NextAddBuffer(__deref_out_ecount(*puRemaining) CEdge **ppCurrentEdge, __inout_ecount(1) UINT *puRemaining)` · F003:95–148 ↔ F004:184–187 · [B02](#q02-edge-store)：在当前块已用完时确保现有和新增容量可计数且另留两项；溢出返回 `WINCODEC_ERR_VALUEOVERFLOW`，分配失败在挂链或改出参前返回。成功追加块并提交两个游标；不搬旧边。

方法体不另分条件，容量沿用 B01 的 DBG/非 DBG；没有独立锁、回调、设备操作或导出 ABI。候选 C1 `SoftwarePathCoverage.cs:5–39` 托管列表负责保存边，无一一对应的块枚举和 HRESULT；不据此断定行为不同。Q02-NE01 正常验收判据：同一空/单块/跨块形状在活动边消费端无丢失或重计，尤其末块仍参与；候选分配失败接口对应未证。

<a id="q02-initialize-edges"></a>
## B03 · 自由函数 `InitializeEdges`

- [x] `HRESULT InitializeEdges(__inout_ecount(1) CInitializeEdgesContext *pEdgeContext, __inout_ecount(vertexCount) POINT *pointArray, __in_range(>=, 2) UINT vertexCount)` · F003:1368–1714 ↔ F004:209–214 · [B03](#q02-initialize-edges)。接受 28.4 点列并可原地改写。AA 先加半像素再按 8 倍展开；有裁剪时快速排除上下不相交的边、压缩连续同侧边，DBG:1498–1526 另用整数扫描范围断言。按 Y 方向确定 winding，只保存跨整数扫描位的边，终点 Y 排他。对正负斜率分别构建商/余数 DDA；推进到首个整数 Y、对 X 向上取整并保留误差，再按 clip 顶部推进。借用点列和边仓；仓满时传递 B02 HRESULT，失败跳过本批末尾的游标/MaxY 提交，不保证此前写入回滚。无导出 ABI、回调、独立锁或设备状态。

候选 C1 `SoftwarePathCoverage.cs:13–39,438–464` 按需裁剪浮点图形及量化后直接求交；原则上不能用相同填充规则替代交点舍入的验证。Q02-NE01 判据：固定同一量化后的顶点，分别以 AA/非 AA 对照跨越 clip 顶、完全裁掉、正负斜率、水平边和顶点恰在整数扫描位时的首末有效行及整数 X；`ClipEdge` 与排序不在本签名内另行计数。

<a id="q02-active-edges"></a>
## B04 · 非活动数组与活动边衔接

- [x] `INT InitializeInactiveArray(__in_ecount(1) CEdgeStore *pEdgeStore, __in_ecount(count+2) CInactiveEdge *rgInactiveArray, UINT count, __in_ecount(1) CEdge *tailEdge)` · F003:2404–2467 ↔ F004:272 起 · [B04](#q02-active-edges)。枚举含最后一块，写入边引用和 Y/X 键；在两端加哨兵，超过 8 项先快排，再插入排序；返回首边 StartY。DBG 核数组，正常调用者在零边分流后才进入。
- [x] `VOID InsertNewEdges(__inout_ecount(1) CEdge *pActiveList, INT iCurrentY, __deref_inout_xcount(array terminated by an edge with StartY != iCurrentY) CInactiveEdge **ppInactiveEdge, __out_ecount(1) INT *pYNextInactive)` · F003:2481–2524 ↔ F004:216–224 · [B04](#q02-active-edges)。仅插入 StartY 等于当前行的边，按 X 插入并回写下一边/行；尾哨兵提供 INT_MAX。源码 `SORT_EDGES_INCLUDING_SLOPE=0`（F003:27），候选编译分支斜率比较不当作当前路径。
- [x] `VOID FASTCALL SortActiveEdges(__inout_ecount(1) CEdge *list)` · F003:2541–2581 ↔ F004:226–230 · [B04](#q02-active-edges)。要求非空链，严格按 X 下降时交换相邻边，反复到无交换；等 X 不由此排序交换，尾哨兵终止。不额外分配或返 HRESULT。

三者只借用边仓/调用者数组，可改排序或链接，不转移边所有权，无锁、回调和设备操作。C1 `SoftwarePathCoverage.cs:438–464` 不排序物理活动链，按采样行从所有边累加 signed winding；NE01 以同 X 相遇、交叉跨行、末块、多于阈值时的覆盖与有效边集合判定，不要求等 X 边的物理序一致。快排、插排、打包和 DDA 辅助体仍各自独立待核。

<a id="q02-aa-lifetime"></a>
## B05 · `CAntialiasedFiller` 生命周期与子扫描行

- [x] `CAntialiasedFiller::CAntialiasedFiller(__in_ecount(1) COutputSpan *pOutputSpan, MilAntiAliasMode::Enum antiAliasMode)` · F003:324–334 · [B05](#q02-aa-lifetime)：借用输出者，初始化自有覆盖缓冲，默认关闭补集；构造体未使用 AA 参数，不能由签名推出可变采样率。
- [x] `CAntialiasedFiller::~CAntialiasedFiller()` · F003:379–383 · [B05](#q02-aa-lifetime)：销毁自有覆盖缓冲，不释放借用的输出者；缓冲内节点寿命见 Q01。
- [x] `bool CAntialiasedFiller::CreateComplementGeometry() const` · F003:314–317 · [B05](#q02-aa-lifetime)：仅按因子是否非负选分支，因子 0 仍启用。
- [x] `void CAntialiasedFiller::SetComplementFactor(float rComplementFactor, __in_ecount_opt(1) const CMILSurfaceRect *prcComplementBounds)` · F003:366–377 · [B05](#q02-aa-lifetime)：存因子、有边界即复制；非负因子要求非空边界，由断言表达，不作为 HRESULT 输入校验。
- [x] `HRESULT MIL_FORCEINLINE CAntialiasedFiller::FillEdges(MilFillMode::Enum fillMode, __in_ecount(1) const CEdge *activeList, INT iCurrentY)` · F003:437–469 ↔ 397–401 · [B05](#q02-aa-lifetime)：按填充规则调用 Q01；失败直接返回，不提交或重置该次扫描行；成功仅在最后一条子行（低三位全 1）调用输出再 Reset。活动链保持借用。

无局部条件编译；这些方法不加锁，不持有设备，回调衔接仅由下游输出负责。C1 `SoftwarePathCoverage.cs:438–464` 每像素构造采样掩码，无显式八子行提交 API；Q02-NE01 对照连续两行、部分首末子行、奇偶/非零模式的覆盖。补集映射继续回链 [Q01-NE01](methods-q01.md#q01-complement)，不移归属。F003:271–305 为友元自由函数声明，不算成员。

<a id="q02-aa-output"></a>
## B06 · `CAntialiasedFiller` 扫描驱动与 span 输出

- [x] `HRESULT CAntialiasedFiller::RasterizeEdges(__inout_ecount(1) CEdge *pEdgeActiveList, __inout_xcount(array terminated by an edge with StartY >= nSubpixelYBottom) CInactiveEdge *pInactiveEdgeArray, INT nSubpixelYCurrent, INT nSubpixelYBottom, MilFillMode::Enum fillMode)` · F003:2685–2851 ↔ 385–392 · [B06](#q02-aa-output)。借用并更新活动链。子行对齐且仅两条垂直边足够持久时，按过期边、下一非活动边和下界截出整行区间；等 X 只推进，否则累积八次并复用覆盖输出各行，然后 Reset。普通路径逐子行填充、推进 DDA、到启用行插边；补尾部非整行。补集路径还输出形状上方及下方的行；快速路径等 X 分支不调用输出，不推断其补集等价。任何累积失败沿 HRESULT 提前退出，不回滚已输出的行。DBG 活动链检查沿用 F004:232–262。
- [x] `HRESULT CAntialiasedFiller::RasterizeNoEdges()` · F003:2652–2663 ↔ 395 · [B06](#q02-aa-output)。约定补集已启用；以半开 Y 逐行提交补集宽度，空高度不提交，返回 S_OK；此接口没有子 span 的 HRESULT 可传播。
- [x] `MIL_FORCEINLINE VOID CAntialiasedFiller::GenerateOutput(INT yScaled)` · F003:943–993 ↔ 403 · [B06](#q02-aa-output)。将子行换算为像素行；补集交完整边界宽度，普通路径跳头哨兵，合并相连正覆盖区段后按零覆盖间隙分段（保持 SourceCopy 边界）。借用 `COutputSpan` 并调用其输出接口，无所有权转移、锁或设备状态。

C1 正常仿射像素写入的核读界见 [Q01/B07](methods-q01.md#q01-sourcecopy)，不同 span 分割不自动构成像素差异。Q02-NE01 对齐/不对齐竖边、跨行交叉、尾部残余与内孔须对照有效覆盖和最终像素；补集保留 [Q01/B08](methods-q01.md#q01-complement)，不当作已经等价。至此 CAntialiasedFiller 的显式成员文本走完，友元运算及 DowncastFiller 另计自由函数。

<a id="q02-aliased"></a>
## B07 · `CAliasedFiller` 整像素扫描

- [x] `CAliasedFiller::CAliasedFiller(__in_ecount(1) COutputSpan *pOutputSpan)` · F003:1013–1018 · [B07](#q02-aliased)：仅保存借用输出者，不分配覆盖缓冲，不造隐式析构签名。
- [x] `VOID MIL_FORCEINLINE CAliasedFiller::FillEdges(MilFillMode::Enum fillMode, __in_ecount(1) const CEdge *activeList, INT iCurrentY)` · F003:1183–1200 ↔ 1041–1045 · [B07](#q02-aliased)：按 Winding 或 Alternate 分派友元输出；非 Winding 分支断言 Alternate，不转换成 HRESULT。
- [x] `void CAliasedFiller::RasterizeEdges(__inout_ecount(1) CEdge *activeList, __inout_xcount(array terminated by an edge with StartY != iCurrentY) CInactiveEdge *inactiveArray, INT iCurrentY, INT yBottom, MilFillMode::Enum fillMode)` · F003:2603–2637 ↔ 1020–1027 · [B07](#q02-aliased)：先插入并填充首行，后续每整像素行推进 DDA 并插入到期边，遇排他的 yBottom 停止；首行无先行范围判断，依赖调用方范围合同。DBG 检查活动链，非 DBG 为空。借用并更新活动链，输出通过友元回调，无独立锁、设备状态或 HRESULT。

实际核 C1 `SoftwarePathCoverage.cs:418–436`：单像素按半开 Y 和交点求方向和，输出 0 或 64，不维护整行 DDA 或 span。NE01 的非 AA 判据：整数边界、首末行、同 X 交会与孔洞在两种填充规则下的触点像素集合；暂不以相同 0/64 范围证明等价。F003:1029–1038 友元不是成员；至此本类显式方法文本完成。

<a id="q02-aliased-span"></a>
## B08 · 非 AA 的两种 span 自由函数

- [x] `VOID FASTCALL FillEdges_Aliased_Alternate(__inout_ecount(1) CAliasedFiller *pFiller, __in_ecount(1) const CEdge *activeList, INT iCurrentY)` · F003:1061–1101 ↔ 1029–1033 · [B08](#q02-aliased-span)。有序活动边按奇偶配对；跳过同 X 的零宽区间，合并相接边，再输出半开 span。空链遇尾哨兵不回调。
- [x] `VOID FASTCALL FillEdges_Aliased_Winding(__inout_ecount(1) CAliasedFiller *pFiller, __in_ecount(1) const CEdge *activeList, INT iCurrentY)` · F003:1116–1168 ↔ 1034–1038 · [B08](#q02-aliased-span)。方向和回零时闭合区间；跳过零宽，遇同 X 的下一开边从新开边累计、保留原左端后再提交。空链不输出。

借用 filler 与边链，只经输出者回调，不分配、不改边、无锁或设备操作，`VOID` 不表示已通过下游写入。活动链检查按 F004:232–262 的 DBG/非 DBG 展开；其他断言只表达输入合同。C1 `SoftwarePathCoverage.cs:418–436` 逐点计算奇偶与非零，不直接合并 span。Q02-NE01 对照普通非 AA 下同向重叠、反向重叠、同 X 接触与分离孔洞的像素集合，不能只比回调次数。两者是友元自由函数，不新增类型。

<a id="q02-coverage-ops"></a>
## B09 · 管线衔接、格式分派与覆盖操作

- [x] `__ecount(1) OpSpecificData *DowncastFiller(__in_ecount(1) CAntialiasedFiller *pFiller)` · F003:416–422 · [B09](#q02-coverage-ops)：静态转换为基类借用指针；不复制、不延长栈上 filler 寿命。
- [x] `ScanOpFunc GetOp_ScalePPAACoverage(MilPixelFormat::Enum fmtColorData, bool fComplementAlpha, __out_ecount(1) MilPixelFormat::Enum *pFmtColorOut)` · F003:511–569 · [B09](#q02-coverage-ops)：PBGRA 普通、BGR 两种模式、BGRA 仅补集、浮点两种模式。BGR/BGRA 转 PBGRA，浮点维持格式。默认 RIP 后返回 NULL；不把其他 RIP 分支写成 HRESULT 或可恢复格式转换。
- [x] `static VOID MIL_FORCEINLINE ScalePPAACoverage_32bppPBGRA_Out_Slow(__in_ecount(1) const PipelineParams *pPP, __in_ecount(1) const ScanOpParams *pSOP, bool fHasAlpha, bool fComplementAlpha)` · F003:583–735 ↔ 300–305 · [B09](#q02-coverage-ops)：按 span 裁交区间，普通全覆盖保留有 alpha 的像素、无 alpha 补为 255；其他按 1/256 舍入缩放。补集的有/无源 alpha 路径见 [Q01 B08](methods-q01.md#q01-complement)。原地写中间颜色，不是最终目标合成。
- [x] `VOID FASTCALL ScalePPAACoverage_32bppPBGRA(__in_ecount(1) const PipelineParams *pPP, __in_ecount(1) const ScanOpParams *pSOP)` · F003:746–757 ↔ 275–277 · [B09](#q02-coverage-ops)：有 alpha、普通覆盖。
- [x] `VOID FASTCALL ScalePPAACoverage_32bppBGR(__in_ecount(1) const PipelineParams *pPP, __in_ecount(1) const ScanOpParams *pSOP)` · F003:768–779 ↔ 279–281 · [B09](#q02-coverage-ops)：无 alpha、普通覆盖。
- [x] `VOID FASTCALL ScalePPAACoverage_Complement_32bppBGR(__in_ecount(1) const PipelineParams *pPP, __in_ecount(1) const ScanOpParams *pSOP)` · F003:789–800 ↔ 283–285 · [B09](#q02-coverage-ops)：无 alpha、补集覆盖。
- [x] `VOID FASTCALL ScalePPAACoverage_Complement_32bppBGRA(__in_ecount(1) const PipelineParams *pPP, __in_ecount(1) const ScanOpParams *pSOP)` · F003:811–822 ↔ 287–289 · [B09](#q02-coverage-ops)：非预乘输入 alpha、补集覆盖。
- [x] `VOID FASTCALL ScalePPAACoverage_128bppPRGBA(__in_ecount(1) const PipelineParams *pPP, __in_ecount(1) const ScanOpParams *pSOP)` · F003:832–927 ↔ 271–273 · [B09](#q02-coverage-ops)：普通按样本数/64 缩放四通道，全覆盖跳过；补集按 `1−样本数/64×因子×输入 alpha` 缩放 RGB、写 alpha 为 1，无全覆盖跳过。

无方法体内条件编译；覆盖运算借用调用参数、覆盖链和中间缓冲，无独立锁、设备操作或 HRESULT。候选实际读界见 Q01 B07/B08：普通仿射按像素缩放，形差集与补集因子不是同一操作；浮点入口见 `Direct3D9SoftwareImageRenderer.cs:344–349`，不推定等价。Q02-NE01 按格式、半覆盖及全覆盖的中间通道、舍入和最终合成分别对照；补集归 Q01 待证。

<a id="q02-path-input"></a>
## B10 · 固定点路径输入与 DDA 辅助

- [x] `VOID ClipEdge(__inout_ecount(1) CEdge *edgeBuffer, INT yClipTopInteger, INT dMOriginal)` · F003:1221–1261 · [B10](#q02-path-input)：用 64 位分子跳进首个可见 Y，负余数路径作向下修正，再更新 StartY、X 和归一化误差；除法宏有 x86 汇编/普通分支。
- [x] `HRESULT TransformRasterizerPointsTo28_4(__in_ecount(1) const CMILMatrix *pmat, __in_ecount(cPoints) const MilPoint2F *pPtsSource, UINT cPoints, __out_ecount(cPoints) POINT *pPtsDest)` · F003:1272–1340 · [B10](#q02-path-input)：矩阵求值，不在内部再乘 16；包含端点的 ±2²³ 检查同时排除 NaN，失败返回 `WGXERR_BADNUMBER`，不回滚前缀；成功用 `CFloatFPU::Round`。
- [x] `VOID AppendScaleToMatrix(__inout_ecount(1) CMILMatrix *pmat, REAL scaleX, REAL scaleY)` · F003:1342–1354 ↔ F004:264–269 · [B10](#q02-path-input)：按输出轴缩放各线性项及平移，原地修改，不返状态。
- [x] `inline BOOL TurnLeft(__in_ecount(3) const POINT *points)` · F003:1732–1744 · [B10](#q02-path-input)：按 Y 向下坐标的叉积严格判断左转，等值不算，借用三点。
- [x] `BOOL ValidatePathTypes(__in_ecount(count) const BYTE *typesArray, INT count)` · F003:1782–1877 · [B10](#q02-path-input)：空序列通过；非空要求子路径起始、连续线段或三点 Bézier，坏标记返回 FALSE；只读类型字节。
- [x] `VOID AssertPath(__in_ecount(cPoints) const BYTE *rgTypes, const UINT cPoints)` · F003:1891–1911 ↔ F004:252–255 · [B10](#q02-path-input)：断言类型验证结果；`ASSERTPATH` 在非 DBG 为空，不替代生产 HRESULT 验证。
- [x] `HRESULT FixedPointPathEnumerate(__in_ecount(cPoints) const MilPoint2F *rgpt, __in_ecount(cPoints) const BYTE *rgTypes, UINT cPoints, __in_ecount(1) const CMILMatrix *matrix, __in_ecount(1) const RECT *clipRect, __inout_ecount(1) CInitializeEdgesContext *enumerateContext)` · F003:1937–2127 ↔ F004:280–288 · [B10](#q02-path-input)：按容量分块转换线段及展平 Bézier，续块保留原末点以抵消初始化可改写工作区；填充隐式闭合，传播转换或建边失败。枚举容量 DBG 15/其他 32，展平实现留原归属。
- [x] `MIL_FORCEINLINE VOID AdvanceDDAAndUpdateActiveEdgeList(INT nSubpixelYCurrent, __inout_ecount(1) CEdge *pEdgeActiveList)` · F004:372–436 · [B10](#q02-path-input)：已结束边从借用链摘除，尾哨兵停止；存活边推进误差与 X，严格乱序才重排，等 X 不触发；DBG 校验最终顺序。

均无所有权转移或独立锁/设备操作。候选已读 `SoftwarePathCoverage.cs:13–39,418–464` 直接克隆、量化/可选裁剪并求交，不证明原 28.4 路径分批或 Bézier 展平对应。Q02-NE01 对照半像素舍入、同一图形跨批接点、隐式闭合与顶端裁剪后的首边 X；比较有效边和覆盖，不比较缓冲划分。排序和调试辅助见 B11。

<a id="q02-sort-debug"></a>
## B11 · 排序与调试辅助

- [x] `inline VOID YX(INT x, INT y, __out_ecount(1) LONGLONG *p)` · F003:2143–2153 · [B11](#q02-sort-debug)：高位存 Y、低位存偏置 X，供有符号 64 位 Y 优先排序。
- [x] `VOID QuickSortEdges(__inout_xcount(f - l + 1 elements) CInactiveEdge *f, __inout_xcount(array starts at f) CInactiveEdge *l)` · F003:2172–2278 · [B11](#q02-sort-debug)：首中尾取枢轴，键与引用同步交换；仅递归超过阈值的区段，余留给插排，不保证自身稳定或完全排序。
- [x] `VOID FASTCALL InsertionSortEdges(__inout_xcount(count forward & -1 back) CInactiveEdge *inactive, INT count)` · F003:2293–2340 · [B11](#q02-sort-debug)：要求左侧头哨兵与至少两项，严格较小时移动键和边引用，完成全序。
- [x] `BOOL AssertActiveList(__in_ecount(1) const CEdge *list, INT yCurrent)` · F003:164–211 ↔ F004:238–241 · [B11](#q02-sort-debug)：哨兵、X 顺序、半开有效 Y 和偶数边同时断言/累计，不是发布路径的校验结果。
- [x] `VOID AssertActiveListOrder(__in_ecount(1) const CEdge *list)` · F003:225–248 ↔ F004:243–245 · [B11](#q02-sort-debug)：仅遍历验证哨兵与非降 X，不检查当前 Y。
- [x] `VOID AssertInactiveArray(__in_ecount(count) const CInactiveEdge *inactive, INT count)` · F003:2355–2384 ↔ F004:247–250 · [B11](#q02-sort-debug)：核键、次序和尾哨兵；`!ANALYSIS` 才检查左侧项。前三个排序辅助无局部配置分支；后面三个通过 F004 的 DBG 宏使用，F003 活动检查为 `#ifdef DBG`、非活动为 `#if DBG`，不推定实际定义值。

排序在调用者数组就地进行，不重新分配边，无锁、回调或独立错误码。C1 `SoftwarePathCoverage.cs:438–464` 无对应物理排序或断言，按采样交点求和；NE01 以阈值两侧、重复 X/Y 和首末边对覆盖的影响验收，而非要求排序步骤相同。

<a id="q02-entry"></a>
## B12 · 路径入口与 AA 模式

- [x] `HRESULT RasterizePath(__in_ecount(cPoints) const MilPoint2F *rgPoints, __in_ecount(cPoints) const BYTE *rgTypes, __in_range(>=,2) const UINT cPoints, __in_ecount(1) const CBaseMatrix *pMatPointsToDevice, MilFillMode::Enum fillMode, MilAntiAliasMode::Enum antiAliasMode, __inout_ecount(1) CSpanSink *pSpanSink, __in_ecount(1) CSpanClipper *pClipper, __in_ecount(1) const MilPointAndSizeL *prcBounds, float rComplementFactor, __in_ecount_opt(1) const CMILSurfaceRect *prcComplementBounds)` · F003:2860–3113 ↔ F004:318–334（默认 `-1`, `NULL`） · [B12](#q02-entry)。绑定 clipper 到 sink，初始化头尾；相交且点数至少二时用平移减半像素再乘 16 的矩阵建边。仅将明确的 `WGXERR_VALUEOVERFLOW` 降为成功无绘制，其他错误传回。零边时普通无输出、补集调用 B06；非零边以栈/堆分支安置 `count+2` 项，排序后按 AA 或非 AA 及裁剪下界分派，动态数组统一释放，边仓保有其边。斜率哨兵分支受源码常量 0 控制。AA sink 借用栈上 filler；原 `swsurfrt.cpp:1756–1760` 转到 `scanpipelinerender.cpp:606–615` 写入操作指针，不能据此证明调用返回后不会再读。片内无独立设备操作或锁。
- [x] `BOOL IsPPAAMode(MilAntiAliasMode::Enum aam)` · F003:3123–3139 ↔ F004:348–350 · [B12](#q02-entry)。None 为 FALSE，EightByEight 为 TRUE，其他断言且返回 FALSE；无状态或 HRESULT。原 `swrast.cpp:291,690` 使用此判定，不延伸其审查。

候选按 `SoftwarePathCoverage.cs:13–39,418–464` 与 [Q01 B07/B08](methods-q01.md#q01-sourcecopy) 的读界：已见量化、按 AA 采样和写入入口，不证明原空路径、超界状态或 sink 借用合同一一对应。NE01 验收按同一剪裁下的空路径/完全裁掉、整像素与亚像素边界、AA 与非 AA 及数值排除时绘制和返回值分别对照；补集继续归 Q01。

<a id="q02-closeout"></a>
## B13 · 物理支持与局部组末

| 支持片 | 实读证据与处置 |
|---|---|
| F003 · 编译、计量、运算分支和数据 | `sw.vcxproj:45–61` 列编译/PCH 项；`precomp.hpp:64` 引 `sw.h`，F003:18 使用 PCH。F003:20–21 的 `MtDefine` 遵循 [Q01 计量分支](methods-q01.md#q01-reconciliation)，Edge tag 用于 F003:129,3024；本轮 `core/sw` 同名搜索仅见 Interval tag 的声明。F003:40–76 两个商余宏在 `_USE_X86_ASSEMBLY` 用同一除法取得商余，否则用无符号 `/`、`%`；调用点为 B03/B10，保留两个文本分支而不声称实际构建绑定。F003:27,80,2170 分别为斜率开关、交换和排序阈值；F003:1760–1768 为四点数据，`core/sw` 同名搜索未定位使用者，不计方法。 |
| F004 · 包含、声明及诊断条件 | `sw.h:46–47` 在覆盖头前引入本头，供 Q01 填充及同组实现使用。F004:25–39 容量条件与类型尺寸见 B01/B10；F004:232–262 条件断言连接 B10/B11，非 DBG 为空；F003 的 `#ifdef DBG` / `#if DBG` 和 `!ANALYSIS` 保持各自条件，不等同实际配置。F004:190 的 instrumentation 宏仅声明静态 flags（见 Q01 B06）；无新增方法。 |

物理对账：[F003/F004](../../inventory/m05-raster/files-001.md#L14-L15) ↔ [原 Q02](../../plans/m05-raster/queue-001.md#L13) ↔ [检查页](checklist-001.md#L12) ↔ B01–B13 ↔ [类进度](class-progress.md)。本组 48 个独立本地定义：F003 41、F004 7；按责任为 18 个成员（3 类）及 30 个自由函数。F004 四个纯布局结构另计，不计隐式构析；对应声明、友元与包含依赖不重计。两个文件均含可执行定义，支持片不是零方法文件；候选体不计原分母。

**局部文本对账闭合，正式验收未通过。** Q02-NE01 仍待原/候选边量化、栅格选择、输出及下游借用合同，具体判据见 B01、B06、B09、B12；实际编译分支绑定未证。仅保留本组 owner，未判缺实现；Q01 补集不迁入。未决不作为 Q03 独立采样类型的领取前置；正式门与四格不变。