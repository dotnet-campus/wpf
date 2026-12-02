# M05 Q12：字形 painter → 覆盖与颜色 → 写入

[组门](checklist-001.md#L61) · [类进度](class-progress.md)。F023=`core/sw/swlib/swglyphpainter.cpp`，F024=`core/sw/swglyphpainter.h`。仅正常兼容性静态审查；四格 NotRun，Stage3GlobalLocked。

<a id="q12-painter-init"></a>
## B01 · `CSWGlyphRunPainter` 初始化、分派与轮廓

- [x] `HRESULT CSWGlyphRunPainter::Init(__inout_ecount(1) DrawGlyphsParameters &pars, FLOAT flEffectAlpha, __inout_ecount(1) CGlyphPainterMemory* pGlyphPainterMemory, BOOL fTargetSupportsClearType, __out_ecount(1) BOOL* pfVisible)` · F023:42–240 ↔ F024:34–40 · [B01](#q12-painter-init)：基类决定可见性并准备 realization；ClearType 需推荐模式且目标支持。仅可见时取得/创建 SW run 并验证，空 run 标不可见。平移且 Y 近整数并允许快速路径时取线性偏移/分数，否则求逆并构造含半像素修正的 16.16 变换及子像素偏移；分别绑定灰度/ClearType、Copy/Over、BGR/PBGRA。水平轮廓用过滤矩形 X 除三，最后取 gamma 表。失败透传，不声称已建立的 run 或状态回滚。
- [x] `ScanOpFunc CSWGlyphRunPainter::GetScanOpCopy(MilPixelFormat::Enum fmtColorSource)` · F023:252–264 ↔ F024:46 · [B01](#q12-painter-init)：BGR 取其 Copy，其他断言 PBGRA 后取对应 Copy。
- [x] `ScanOpFunc CSWGlyphRunPainter::GetScanOpOver(MilPixelFormat::Enum fmtColorSource)` · F023:276–288 ↔ F024:47 · [B01](#q12-painter-init)：同格式分派，返回 Over 操作。
- [x] `__outro_ecount(1) const CRectF<CoordinateSpace::Shape> & CSWGlyphRunPainter::GetOutlineRect(__out_ecount(1) CMatrix<CoordinateSpace::Shape,CoordinateSpace::Device> & mat) const` · F023:300–312 ↔ F024:42–44 · [B01](#q12-painter-init)：写由 3×2 变换扩展的矩阵，借用返回轮廓，不交独立副本。
- [x] `BOOL CSWGlyphRunPainter::IsClearType() const` · F024:49 · [B01](#q12-painter-init)：返回初始化存的模式标志。
- [x] `float CSWGlyphRunPainter::GetEffectAlpha() const` · F024:51 · [B01](#q12-painter-init)：返回缓存效果系数，不再次应用；原消费者见 Q08 B03。

本片无方法内预处理、独立锁或设备状态；painter 无本类计量堆宏（F024:32），run/基类归原组。**Q12-NE01（owner M05/Q12）**：候选 `GeneratedGlyphAlpha.cs:28–68` 使用有界 alpha 数组并取中心子像素，已见灰度 Copy/Over 入口，不证明原模式选择或 ClearType AUX。以相同有效 run、整/非整 Y 平移、灰度/ClearType 目标及 Copy/Over 对照轮廓、选样和最终像素；色彩辅助见 B02，扫描模板另片。

<a id="q12-alpha"></a>
## B02 · 覆盖取样与合成辅助

以下为 `CSWGlyphRunPainter` 成员；[本批证据](#q12-alpha)。

- [x] `MIL_FORCEINLINE __int32 GetAlphaBilinear(__int32 s, __int32 t) const` · F023:324–360：16.16 坐标取四邻点，越出纹理的点贡献零，先横后纵插值。
- [x] `unsigned __int32 GetReciprocal(unsigned __int32 alpha)` · F023:372–378：非零字节 alpha 查反预乘倒数表。
- [x] `MIL_FORCEINLINE unsigned __int32 ApplyAlphaCorrection(unsigned __int32 alpha, unsigned __int32 color) const` · F023:390–403：按覆盖索引 gamma 表，以色值计算校正覆盖。
- [x] `template<bool fSrcHasAlpha> MIL_FORCEINLINE void ApplyGreyScaleCopy(unsigned __int32 alpha, unsigned __int32 src, unsigned __int32 &dst)` · F023:416–479：零覆盖写零，全覆盖直写（BGR 补不透明 alpha）；其余如有源 alpha 则反预乘并合成覆盖，用双倍绿权亮度校正后重新预乘。
- [x] `template<bool fSrcHasAlpha> MIL_FORCEINLINE void ApplyGreyScaleOver(unsigned __int32 alpha, unsigned __int32 src, unsigned __int32 &dst)` · F023:491–576：零覆盖保留目标，完全不透明直写；其余校正后按反 alpha 混合各目标通道。
- [x] `template<bool fSrcHasAlpha> MIL_FORCEINLINE void ApplyClearTypeCopy(unsigned __int32 alphaR, unsigned __int32 alphaG, unsigned __int32 alphaB, unsigned __int32 src, unsigned __int32 &dstAlpha, unsigned __int32 &dstColor)` · F023:588–674：按通道合成并校正覆盖，分开写颜色和三通道 alpha；不是单一灰度 alpha。
- [x] `template<bool fSrcHasAlpha> MIL_FORCEINLINE void ApplyClearTypeOver(unsigned __int32 alphaR, unsigned __int32 alphaG, unsigned __int32 alphaB, unsigned __int32 src, unsigned __int32 &dst)` · F023:688–793：RGB 分别按校正覆盖合成；常规路径目标 alpha 按未校正的绿覆盖（有源 alpha 时乘源 alpha）合成，全覆盖快路写不透明，不照搬注释称原样保留。

仅借用状态和目标，无独立锁或设备操作。模板定义各计一次，DBG 辅助归支持。候选 `GeneratedGlyphAlpha.cs:34–68` 可见中心点及灰度快路/反预乘；Q12-NE01 对照邻点越界、0/255 及中间覆盖、有无源 alpha 的写入，ClearType 比较 RGB 与独立 alpha 输出，不以灰度入口替代。

<a id="q12-closeout"></a>
## B03 · 扫描模板、目标交接与局部组末

以下均为 `CSWGlyphRunPainter` 的静态成员模板。`P` 表示 `__in_ecount(1) const PipelineParams *pPP`，`S` 表示 `__in_ecount(1) const ScanOpParams *pSOP`；均返回 `VOID`，声明带 `FASTCALL`。[共同证据](#q12-closeout)。

- [x] `template<bool fSrcHasAlpha> VOID FASTCALL ScanOpGreyScaleBilinearCopy(P, S)` · F023:842 起 ↔ F024:70–74：按矩阵逐点推进双线性坐标，中心覆盖送灰度 Copy，写目标。
- [x] `template<bool fSrcHasAlpha> VOID FASTCALL ScanOpGreyScaleBilinearOver(P, S)` · F023:890 起 ↔ F024:76–80：同一中心覆盖取样，Over 读取并合成现有目标。
- [x] `template<bool fSrcHasAlpha> VOID FASTCALL ScanOpGreyScaleLinearCopy(P, S)` · F023:937 起 ↔ F024:82–86：整数行、横向步长三；两邻点按分数插值，左右越界补零，整行越界清零目标。
- [x] `template<bool fSrcHasAlpha> VOID FASTCALL ScanOpGreyScaleLinearOver(P, S)` · F023:1032 起 ↔ F024:88–92：同样横向分段与取样；整行越界保留目标。
- [x] `template<bool fSrcHasAlpha> VOID FASTCALL ScanOpClearTypeBilinearCopy(P, S)` · F023:1124 起 ↔ F024:94–98：中心与正负子像素偏移分别取覆盖；原地更新 `m_pvSrc1` 的颜色，`m_pvDest` 写三通道 alpha。
- [x] `template<bool fSrcHasAlpha> VOID FASTCALL ScanOpClearTypeBilinearOver(P, S)` · F023:1176 起 ↔ F024:100–104：同样三点取样，源色不被改写，合成写目标。
- [x] `template<bool fSrcHasAlpha> VOID FASTCALL ScanOpClearTypeLinearCopy(P, S)` · F023:1227 起 ↔ F024:106–110：四个横向覆盖组成三个相邻插值；颜色原地写、alpha 分开写。整行越界只清 alpha，不改颜色缓冲。
- [x] `template<bool fSrcHasAlpha> VOID FASTCALL ScanOpClearTypeLinearOver(P, S)` · F023:1359–1462 ↔ F024:112–116：同样三通道线性覆盖，写既有目标；整行越界不写。

不持有目标、不加锁或操作设备。Q08 B03 将 ClearType Copy 的颜色重定向到 DEST、alpha 重定向到 AUX；灰度 Copy 只重定向绘制结果，Over 写 DEST。候选仍只证 `GeneratedGlyphAlpha.cs:34–68` 灰度入口；Q12-NE01 按同一 run、边界越界、整数与非整数平移核覆盖与目标写入，特别比较 ClearType 的 AUX 消费及线性 Copy 越界行为，不宣称已映射。

支持：F023:24 使用 PCH，`sw.vcxproj:75` 列源，`precomp.hpp:64` → `sw.h:52` → F024。F023:28 的 DBG 校正宏只作诊断分支证据；F023:802–822 的 `!ANALYSIS` 下 16 个 `ScanOpFunc` 绑定与 F024 静态声明配对，不计作 16 个模板定义。F024 两个访问器为本地内联，无堆宏；基类与 SW run 另组。局部 **21 条定义（F023 19、F024 2）、1 类、2 个支持片**；正式验收与配置绑定仍待证，不阻塞 Q13。
