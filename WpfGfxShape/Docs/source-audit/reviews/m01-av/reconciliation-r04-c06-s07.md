# R04/C06 S07：F024 M001–M011 与头声明分类

[库存007](../../inventory/m01-av/methods-c06-007.md#L7) · [真实框007](../../checklists/m01-av/methods-c06-007.md#L5) · [头目录](../../inventory/m01-av/c06-header-closure.md) · [类型](../../inventory/m01-av/types-c06.md#L77)。以下键前缀 `M01-F024-`；共同类限定 `EvrPresenter`，物理 owner F024 `EvrPresenter.h`，每行唯一库存 SourceLocated / Reviewed（有限静态）、真实框 `[x]`。候选 G=`Core/Direct3D9SoftwareGdiPresenter.cs`，只转录报告窗口；实际 ABI、包含链、DBG/RETAILDEBUGLIB/ANALYSIS、PERFMETER 和 heap 绑定均 Unknown，不虚设配置副键。

| 键 / 专属段 | 完整成员签名 | F024 调用 / 支持体 | G 候选局部；原→候选待证 |
|---|---|---|---|
| [M001](M01-C06-F024-batch1.md#m01-f024-m001-getidealvideosize) | `STDMETHOD(GetIdealVideoSize)(__inout_opt SIZE *pszMin, __inout_opt SIZE *pszMax)` | 171–174 / precomp.hpp:65 | 35–102；理想尺寸 COM 槽、失败输出保持 |
| [M002](M01-C06-F024-batch1.md#m01-f024-m002-repaintvideo) | `STDMETHOD(RepaintVideo)()` | 202–203 / precomp.hpp:65 | 22–32、35–108；重绘入口、诊断和返回 |
| [M003](M01-C06-F024-batch1.md#m01-f024-m003-getcurrentimage) | `STDMETHOD(GetCurrentImage)(__inout BITMAPINFOHEADER *pBih, __deref_out BYTE **pDib, __out DWORD *pcbDib, __inout_opt LONGLONG *pTimeStamp)` | 205–210 / precomp.hpp:65 | 90–103；快照格式、内存所有权、失败输出 |
| [M004](M01-C06-F024-batch1.md#m01-f024-m004-setbordercolor) | `STDMETHOD(SetBorderColor)(__in COLORREF Clr)` | 212–214 / precomp.hpp:65 | 35–61、110–175；边框色输入和不存储合同 |
| [M005](M01-C06-F024-batch2.md#m01-f024-m005-getbordercolor) | `STDMETHOD(GetBorderColor)(__out COLORREF *pClr)` | 216–218 / precomp.hpp:65 | 35–90、110–195；边框色 COM 输出和失败保持 |
| [M006](M01-C06-F024-batch2.md#m01-f024-m006-普通-operator-new) | `__allocator inline __bcount(cb) void * __cdecl operator new(size_t cb)` | 61 / MemUtils.h:230 | 69–85、110–195；堆、对齐、清零、失败传播 |
| [M007](M01-C06-F024-batch2.md#m01-f024-m007-数组-operator-new) | `__allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb)` | 61 / MemUtils.h:231 | 110–133、169–179；数组元数据、清零范围、失败回收 |
| [M008](M01-C06-F024-batch2.md#m01-f024-m008-普通-operator-delete) | `inline void __cdecl operator delete(void *pv)` | 61 / MemUtils.h:232 | 275–278、303–332；析构配对、堆归属、空值 |
| [M009](M01-C06-F024-batch3.md#m01-f024-m009-数组-operator-delete) | `inline void __cdecl operator delete[](void *pv)` | 61 / MemUtils.h:233 | 110–195、269–278、303–332；数组指针调整、释放配对 |
| [M010](M01-C06-F024-batch3.md#m01-f024-m010-placement-operator-new) | `inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void *pv)` | 61 / MemUtils.h:234 | 69–90、110–195；调用者存储、容量、就地清零 |
| [M011](M01-C06-F024-batch3.md#m01-f024-m011-双参数-operator-delete) | `inline void __cdecl operator delete(void *pv, void*)` | 61 / MemUtils.h:235 | 69–90、110–195、269–278、303–332；匹配重载、异常路径及堆兼容 |

D=R=C=F024 M001–M011；三份报告 4＋4＋3 专属段、11 个真实 Reviewed，六向差集仅限已核文档为空。5 个 NOTIMPL 有完整体，正常返回意图不等于配置认证；h61 一次调用产生 6 个独立重载：两个清零分配、普通/数组释放、就地清零、双参数释放。模板只作支持，不在 F024 或其他 owner 另计，STDMETHOD 和诊断/堆支持也不增键。

## F024 头分类（既有文本目录，排除重复计数）

- **83 配对声明**：逐项 h 范围见本组 S01–S06；外层 58、嵌套 renderer 24、ProcessSamplesData 1。全回连 F023 原定义，声明 +0；M077 是 F023 cpp inline。
- **2 普通仅声明**：renderer `HRESULT ChooseSample(__in LONGLONG currentTime, __in bool isPaused, __out LONGLONG *pThisSampleTime)` h438–443；外层 `void CancelAndReleaseTimer(void)` h668–671。DeclarationOnly / DefinitionUnknown，未证实现 owner，不推缺实现；ClockWrapper 文档中的 TimerWrapper 同名定义不借用。
- **4 禁复制仅声明**：外层复制构造 h561–563、赋值 h565–568；renderer 复制构造 h429–431、赋值 h433–436。仅支持，不推缺实现或增加可执行键。
- **8 F025/C07 交叉声明**：外层 IsSoftwareFallbackError h287–291、TreatNonSoftwareFallbackErrorAsUnknownHardwareError h293–297、IsMandatorySoftwareFallbackError h299–303、GetSampleScheduler h305–309、CheckForShutdown h673–677；renderer CurrentRenderDevice h418–422、FallbackToSoftwareIfNecessary h462–466、IsTransientError h478–482。仅记 C06 头归属，未核 F025 体或 C07。
- 前向/枚举/别名、继承列表、字段与静态数据、MtExtern 不是本组方法。既有头文本 102 显式声明/带体宏调用＝83＋2＋4＋8＋5，另有 h61 的 6 个展开签名；108 是文本处置数，不是完整定义分母。历史头清单的 NotReviewed 快照不覆盖当前库存007/真实框。

候选→原缺 GDI 缓冲、窗口/绘制和托管清理向原 COM 槽及 ProcessHeap 重载的反向归属。最小补证（另授权）：先取得实际生成/配置下的 COM 槽和分配/释放调用点，再核输出、堆及消费者合同；不作本次续接。片内 +11，组内累计 94、组外片 +0，known/Reviewed/Confirmed/NotImplemented 均 +0；汇总只入组账一次。四格 NotRun，Stage3GlobalLocked，正式父门不勾，不做 C07。
