# R04/C03 S04：F027 五个手写 inline 与九个宏实例

[库存004](../../inventory/m01-av/methods-c03-004.md#L7)与[真实框004](../../checklists/m01-av/methods-c03-004.md#L5)逐行对应。键前缀 `M01-F027-`，限定类型 `CFakePP`，SC=`STDMETHODCALLTYPE`。全为 `DBG!=0`，SourceLocated / Reviewed（有限静态），CandidateOnly / NeedsEvidence。M044–M057 是报告序号，不是 F026 键。候选 A=VideoComposition.cs、B=IndependentVideoPlaybackOwner.cs、I=IndependentMediaIdentity.cs（Core/Av）。

| 真键 / 独立报告 | 限定成员签名 | F027 位置 / 宏定义行 | 候选局部与 N01 |
|---|---|---|---|
| M001 / [M044](M01-C03-M044.md) | `BOOL SC CanUseBackBuffer()` | 82，手写 | VideoSlave.cs 5–34、IndependentVideoFrameOwner.cs 13–44/49–73、A 32–56；能力选择 |
| M002 / [M045](M01-C03-M045.md) | `void SetFrameDuration(DWORD dwFrameDuration)` | 189，手写 | B 47–77/90–127/270–287；间隔、单位与并发 |
| M003 / [M046](M01-C03-M046.md) | `void SetFrames(UINT uiFrames)` | 190，手写 | B 38–46/270–291、IndependentVideoFrameOwner.cs 13–44；总帧数与发布计数 |
| M004 / [M047](M01-C03-M047.md) | `void SetVideoWidth(UINT uiVideoWidth)` | 191，手写 | B 90–127/270–287/294–303、IndependentVideoFrameOwner.cs 13–44；宽度来源及可见性 |
| M005 / [M048](M01-C03-M048.md) | `void SetVideoHeight(UINT uiVideoHeight)` | 192，手写 | 同 M047 窗口；高度域及成对发布 |
| M006 / [M049](M01-C03-M049.md) | `ULONG SC AddRef(void)` | 49 / milcom.h 54 | A 1–58、B 1–89；共享引用增量与寿命 |
| M007 / [M050](M01-C03-M050.md) | `ULONG SC Release(void)` | 49 / milcom.h 55 | A 1–58、B 1–89；归零析构与异步关闭 |
| M008 / [M051](M01-C03-M051.md) | `HRESULT SC QueryInterface(REFIID riid, void **ppvObject)` | 49 / milcom.h 56–57 | A 1–58、B 1–89；IID、输出与引用（F026 M034 仅转引） |
| M009 / [M052](M01-C03-M052.md) | `__allocator inline __bcount(cb) void * __cdecl operator new(size_t cb)` | 37 / MemUtils.h 230 | A 1–58、B 7–40、I 132–144/925–948/1220–1247；标量清零、OOM 与布局 |
| M010 / [M053](M01-C03-M053.md) | `__allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb)` | 37 / MemUtils.h 231 | 同 M052 窗口；数组调用和 ABI/cookie |
| M011 / [M054](M01-C03-M054.md) | `inline void __cdecl operator delete(void *pv)` | 37 / MemUtils.h 232 | 同 M052 窗口；释放配对与归零时序 |
| M012 / [M055](M01-C03-M055.md) | `inline void __cdecl operator delete[](void *pv)` | 37 / MemUtils.h 233 | 同 M052 窗口；数组释放基址、元素生命周期 |
| M013 / [M056](M01-C03-M056.md) | `inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void *pv)` | 37 / MemUtils.h 234 | 同 M052 窗口；调用方存储清零、对齐及异常回收 |
| M014 / [M057](M01-C03-M057.md) | `inline void __cdecl operator delete(void *pv, void *)` | 37 / MemUtils.h 235 | 同 M052 窗口；首参数释放、所属堆及匹配异常清理 |

D=R=C=F027 M001–M014；D−R、R−D、D−C、C−D、R−C、C−R 在已核文档内均为空。手写 5；F027:49 `DECLARE_COM_BASE` 3；F027:37 `DECLARE_METERHEAP_CLEAR(ProcessHeap, Mt(CFakePP))` 6。共享模板 `common/shared/milcom.h`:53–57、`shared/util/UtilLib/MemUtils.h`:229–235 仅作支持；不得把 CFakePP 与 C02 的独立实例合并，也不另计模板。标量/数组 new 清零分配，标量/数组 delete 释放；CLEAR placement new 写零，placement delete 释放首参数，不套用全局 no-op。F027:28 前向声明、枚举和计量登记不是方法；F026 的 43 个配对声明已在 S01–S03 配对，不计此次头体。

原→候选缺实际 DBG/COM 身份、堆/分支/生成、数组和 placement 调用及完成合同；候选→原缺 A/B/I 的消费者及身份存储反向归属（I 的槽表不是分配操作符）。最小后续取证（须另授权）：先钉住实际 F027 编译/包含配置与实例调用者，再核引用和分配配对。片内覆盖 14（组内累计 57），组增量 0，新增 known/Reviewed 0；不计 B07 组外片。四格 NotRun，Stage3GlobalLocked，父门不勾。
