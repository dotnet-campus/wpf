# M03/I/Q41 · GlyphRunResource 类组账

[物理 F078/F079](../../inventory/m03-resources/files-002.md#L15) · [队列](../../plans/m03-resources/queue-002.md#L12) · [组任务](../../checklists/m03-resources/checklist-002.md#q41-expansion)。已交付 `CGlyphRunResource` 与嵌套字体缓存显式本体；同组 [`CGlyphRunRealization` 和物理支持](q41-glyph-run-realization.md) 已对账。

- [x] F078:M001 `CGlyphRunResource::CGlyphRunResource(__in_ecount(1) CComposition *pDevice)`（66–69）：空本体，未保存 pDevice；注释指明状态零值依赖 CLEAR，实际实例仍留 F079 对账。
- [x] F078:M002 `void CGlyphRunResource::DeleteRealizationInArray(__in DynArrayIA <CGlyphRunRealization*, 2> *pArray)`（80–94）：遍历释放数组所持引用，再 Reset(FALSE)；调用前需有效数组，未在本体加锁。
- [x] F078:M003 `CGlyphRunResource::~CGlyphRunResource()`（105–118）：释放高质量、动画及二值实现，再从 glyph cache 取消后续 pass、清混合参数并释放几何。调用 cache 无空检查；初始化失败后是否走此析构，需核工厂、错误回滚及基类，不认定已触发。
- [x] F078:M004 `void CGlyphRunResource::Disable()`（132–138）：仅清三类实现；不销毁几何或混合参数，不在此解除回调登记。重复调用面对已清空数组，实际通道寿命待证。
- [x] F078:M005 `HRESULT CGlyphRunResource::ProcessCreate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_GLYPHRUN_CREATE* pCmd, __in_bcount_opt(cbPayload) LPCVOID pPayload, UINT cbPayload)`（150–170）：InitStorage 用 pCmd 与头大小加 payload 长度，未读独立 pPayload；失败透传且不取 cache，成功才借用 composition 的 GlyphCache。本体不验证头尾相邻或长度运算，须回接调度边界、InitStorage 及失败清理。

原资源目录限定名搜索定位后续缓存、几何和字体职责；候选限 `WpfGfxShape/Code` 搜 `GeneratedGlyphRunResource|ProcessGlyphRunCreate`，`GeneratedProtocol.cs:748` 和 `GeneratedGlyphRunResource.cs:21` 为解包/资源候选，不能证明原生 InitStorage、三类缓存及回调寿命等价。待结合 Q40/M07/M08 对照构造后失败、通道删除和持有引用。静态常量及字体缓存数据（26–51）已定位，不计定义；支持片暂不计。

## F078 · 缓存选择与创建（171–1217）

- [x] F078:M006 `bool CGlyphRunResource::GetAvailableScale(__inout_ecount(1) float* pScaleX, __inout_ecount(1) float* pScaleY, __in_ecount(1) const DisplaySettings *pDisplaySettings, MilTextRenderingMode::Enum textRenderingMode, MilTextHintingMode::Enum textHintingMode, __out RenderingMode *pRecommendedRenderingMode, __out_ecount(1) CGlyphRunRealization** ppRealization, IDpiProvider const* pDpiProvider)`（194–720）：先清实现输出，拒绝非正轴；Natural 的 Fixed 取高质量精确项，Animated 取网格精确项，Auto 用高质量匹配分数和动画项末次请求比例/年龄区分开始与停止，动画质量路径请求后续 pass。GDI Classic 用字体大小乘主屏 DPI，当前 per-monitor DPI 查询成功才覆盖；按混合模式选择二值或高质量数组。不支持的 measuring mode 走 DebugBreak，不视为正常失败返回。复用时 AddRef，创建委派 M008；补混合参数和 alpha map 后才写比例、移交引用并清理旧高质量项，失败释放局部引用并返回 false。编译混合参数失败时本层未清已分配字段，重试是否使用不完整状态待证。
- [x] F078:M007 `void CGlyphRunResource::GetBlendMode(MilTextRenderingMode::Enum textRenderingMode, RenderingMode displayRenderingMode, __out RenderingMode *pRecommendedBlendMode)`（729–774）：Auto 从显示设置取值，显式模式优先；Natural 不输出 BiLevel，二值需求降为灰度，默认 ClearType。
- [x] F078:M008 `HRESULT CGlyphRunResource::CreateRealization(float scaleX, float scaleY, bool fAnimationQuality, bool fBiLevelRequested, __in const DisplaySettings *pDisplaySettings, MilTextRenderingMode::Enum textRenderingMode, __out CGlyphRunRealization **ppRealization)`（779–939）：以 scale/em 构建变换，动画追加非零交叉项抑制 hinting；取缓存字体、按当前数组和字段组成 glyph run，调用 DWrite analysis（pixelsPerDip=1、原点为零）。实现优先进入二值数组，否则按质量入槽，缓存与输出各持一引用；失败清局部分析、字体和实现，输出未预清。offset 布局断言及异常/配置待证。
- [x] F078:M009 `void CGlyphRunResource::GetDWriteRenderingMode(__in IDWriteFontFace *pIDWriteFontFace, MilTextRenderingMode::Enum textRenderingMode, bool fAnimationQuality, float scaleFactor, __in const DisplaySettings *pDisplaySettings, __out DWRITE_RENDERING_MODE *pDWriteRenderingMode)`（961–1036）：Display+Aliased 走 aliased，Natural 动画强制 symmetric，Display 灰度/CT 走 GDI Classic；其余按灰度或字体建议，建议失败回落而非向上传错，显式 CT 再归并 symmetric/non-symmetric。
- [x] F078:M010 `void CGlyphRunResource::PurgeOldEntries(__in DynArrayIA <CGlyphRunRealization*, 2> *pRealizationArray)`（1054–1085）：仅初始槽数大于四时反向扫描，移除空槽和超过帧阈值的引用；不保证最后至少四项，不直接删除位图缓存。
- [x] F078:M011 `void CGlyphRunResource::FindMatchingRealization(__in const DynArrayIA <CGlyphRunRealization*, 2> *pRealizationArray, bool fUseLastFulfilledScale, float desiredScaleX, float desiredScaleY, __out double *pMatchQuality, __out bool *pFoundExactMatch, __out bool *pFoundMatch, __out UINT *pFoundIndex)`（1105–1172）：空槽断言后跳过，选实际或末次满足的比例，分数相同取后项但双轴近似即提前停。无命中时索引初值为零而非注释中的 -1，须检查 found。
- [x] F078:M012 `double CGlyphRunResource::InspectScaleQuality(__in double scaleX1, __in double scaleX2, __in double scaleY1, __in double scaleY2)`（1188–1216）：基于每轴和、差的平方构成双轴分数；不防除零和非有限值，不能把注释中的 [0,1] 当作任意输入保证。

候选沿既有 `GeneratedGlyphRunResource` 入口与 `GeneratedGlyphAlpha.cs:111` 创建入口定位；未证明 Q41 三数组、DPI 回落、阈值及重试语义等价。沿 M07/M08 对照相同缩放序列、缓存引用余额、失败后重试和渲染模式，继续保留待证。

## F078 · 几何、显示参数与网格

- [x] F078:M013 `bool CGlyphRunResource::ShouldUseGeometry(__in_ecount(1) CMultiOutSpaceMatrix<CoordinateSpace::LocalRendering> const * pWorldToDevice, __in_ecount(1) DisplaySettings const * pDisplaySettings)`（1228–1289）：取变换基线长度和垂直高度的较大者问 DWrite，仅 OUTLINE 且成功取得几何才返回 true；错误转 false，释放字体引用。
- [x] F078:M014 `void CGlyphRunResource::EnsureGeometry()`（1300–1371）：缓存为空才创建 Q40 sink，按大小、数组、sideways、RTL 查询轮廓并按基线产出几何。DBG 检查 offset 字段顺序；失败清几何以便回落位图，始终释放 sink/字体。
- [x] F078:M015 `HRESULT CGlyphRunResource::GetGammaTable(__in_ecount(1) const DisplaySettings *pDisplaySettings, __deref_out_ecount(1) GammaTable const* * ppGammaTable)`（1382–1402）：禁止 gamma 时索引零，否则读混合参数；成功才写表指针，释放当前 display set；表寿命待证，不推断输出持有引用。
- [x] F078:M016 `HRESULT CGlyphRunResource::GetEnhancedContrastTable(float k, __deref_out_ecount(1) EnhancedContrastTable **ppTable)`（1413–1434）：先清输出，零系数成功不查表；非零交 display set 并传错，统一释放 display set。
- [x] F078:M017 `void CGlyphRunResource::GetBounds(__out_ecount(1) CRectF<CoordinateSpace::LocalRendering> * prcBounds, __in_ecount(1) CBaseMatrix const * pWorldToDevice) const`（1450–1458）：复制预计算本地矩形，不用矩阵，也不重新求轮廓。
- [x] F078:M018 `float CGlyphRunResource::SnapToScaleGrid(__in double x)`（1471–1508）：两端钳位，二分后按相邻格点乘积与 x² 比较，等于分界时取低；不把结果解释为算术最近。

## F078 · 嵌套 `CDWriteFontFaceCache`

- [x] F078:M019 `HRESULT CGlyphRunResource::CDWriteFontFaceCache::GetFontFace(__in IDWriteFont *pFont, __out IDWriteFontFace **ppFontFace)`（1957–1999）：先清输出，Interlocked 竞争成功才查 MRU/数组，命中 AddRef；忙或未中在门外转创建。字体有效是前提，槽以字体指针身份比较。
- [x] F078:M020 `void CGlyphRunResource::CDWriteFontFaceCache::Reset()`（2010–2024）：仅取得门时释放每槽字体及 face 并重置 MRU；竞争失败不等待，不保证已清空。
- [x] F078:M021 `HRESULT CGlyphRunResource::CDWriteFontFaceCache::AddFontFaceToCache(__in IDWriteFont *pFont, __out IDWriteFontFace **ppFontFace)`（2035–2073）：先建调用者 face，失败透传；取得门才替换槽并分别持有额外字体/face 引用，忙时只交新 face。F079:240 容量实际为一，不取注释中的四。

## F079 · `CGlyphRunResource` 内联和 CLEAR

- [x] F079:M007 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（60–63）：仅匹配 TYPE_GLYPHRUN。
- [x] F079:M008 `CMilGeometryDuce *GetGeometryRes()`（90–93）：返回借用的可空缓存。
- [x] F079:M009 `float BlueSubpixelOffset()`（95–98）：直接读取已建混合参数，无空检查。
- [x] F079:M010 `UINT GetGammaIndex()`（100–103）：直接读已建混合参数的索引。
- [x] F079:M011 `bool IsRGBFullCleartype(__in_ecount(1) const DisplaySettings *pDisplaySettings)`（109–114）：RGB、ClearType 且偏移近 1/3 才真；依赖混合参数先初始化。
- [x] F079:M012 `void AnimationTimeoutCallback()`（139–142）：只 NotifyOnChanged(this)，本体不重登或复位状态。
- [x] F079:M013 `static void ResetFontFaceCache()`（209）：委派嵌套缓存 Reset，沿用忙时无操作合同。

F079:49 CLEAR，共享 `MemUtils.h:230–235` 不重计：

- [x] F079:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`：同堆零填充分配。
- [x] F079:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：同堆零填充数组。
- [x] F079:M003 `inline void __cdecl operator delete(void* pv)`：同堆归还。
- [x] F079:M004 `inline void __cdecl operator delete[](void* pv)`：同堆归还数组。
- [x] F079:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：清零给定区间并返原址。
- [x] F079:M006 `inline void __cdecl operator delete(void* pv, void*)`：匹配定位失败释放。

外层显式本体 31 定义，嵌套缓存 3 定义各自对账；原 WpfGfx 限域类名搜索未见 Q51 生成本体，基类/消费者不计。`FontFaceCacheEntry` 仅数据布局，不作执行类计数。候选沿 Q40 outline 和 `GeneratedGlyphAlpha.cs:111` 回接几何/alpha，字体缓存并发、显示表寿命和 ABI 未证，不判缺实现。

<a id="q41-next"></a>
本页 34 定义不重计；同组[实现类及支持](q41-glyph-run-realization.md)另有 35 定义、2 支持片。Q41 局部对账闭合；正式门未勾，四格 NotRun，Stage3GlobalLocked。
