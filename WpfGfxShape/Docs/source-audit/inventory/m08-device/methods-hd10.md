# HD10 画刷池：独立静态证据

<a id="hd10-methods"></a>

[物理账](files-delta-001.md) · [审查入口](../../checklists/m08-device/delta-001.md#hd10)。实读 `core/hw/HwBrushPool.cpp`（019:1–753）、`HwBrushPool.h`（020:1–373）至 EOF。键 `M08-HDF<文件号>-L<名行>`；全表 `SourceLocated / Reviewed / Unmapped`。下表 `B` 代表 `(CMILBrush*, const CHwBrushContext&, CHwBrush**)`，输出指针的外层 const 不改变签名。

| 位置 | 签名 | 静态合同 |
|---|---|---|
| 019:38,67 | `CHwBrushPoolManager::CHwBrushPoolManager(CD3DDeviceLevel1*)`；`CHwBrushPoolManager::~CHwBrushPoolManager()` | 初始化释放/跟踪链、计数、头尾和借设备；析构只应在计数 -1 时，清未用后核空。 |
| 019:90 | `void CHwBrushPoolManager::Release()` | owner 释放时清未用，将跟踪中的画刷标为无效，再减 outstanding；仍在外的对象可稍后归还。 |
| 019:125,152 | `void CHwBrushPoolManager::AddToList(CHwCacheablePoolBrush*)`；`void CHwBrushPoolManager::Remove(CHwCacheablePoolBrush*)` | 前者插全量跟踪链，不加引用；后者只搜就绪单链，命中减计数并修尾，未命中不动。 |
| 019:214,237 | `void CHwBrushPoolManager::UnusedNotification(CMILPoolResource*)`；`void CHwBrushPoolManager::UnusableNotification(CMILPoolResource*)` | 前者可跨线程原子推入未用栈并减 outstanding；后者只把对象从就绪名单移除。 |
| 019:259 | `void CHwBrushPoolManager::ConsolidateUnusedLists()` | 原子摘取未用栈，逆序构造旧到新链并计数，追加至就绪尾。 |
| 019:331,365 | `void CHwBrushPoolManager::ReleaseUnusedBrushes()`；`void CHwBrushPoolManager::MarkAllBrushesInvalid()` | 前者合并后删除所有就绪对象，清尾与计数；后者遍历全链只写有效位。 |
| 019:398 | `HRESULT CHwBrushPoolManager::AllocateHwBrush B` | 先合并，再反复取最旧就绪项；有效才实现，失败/无效则删，复用成功增引用。复用失败则调专用工厂；最终成功才增 outstanding。 |
| 019:497,555 | `HRESULT CHwLinearGradientBrushPoolManager::CreateHwBrush B`；`HRESULT CHwRadialGradientBrushPoolManager::CreateHwBrush B` | 分配各自类型，先清出参；设置成功才登记并 AddRef，失败直接删，避免把失败对象推回未用栈。 |
| 019:613,631 | `CHwBrushPool::CHwBrushPool()`；`CHwBrushPool::~CHwBrushPool()` | 四指针置空；析构删除固色/位图暂借包装，并对两个派生池走 Release。 |
| 019:651,687 | `HRESULT CHwBrushPool::Init(CD3DDeviceLevel1*)`；`HRESULT CHwBrushPool::GetHwBrush B` | 依固色、线性、径向、位图分配，首错停止；分派时固色覆色后加引用、渐变委托各池、位图设置成功后交暂借对象（本入口不另增引用）；未知类型清输出并 E_NOTIMPL。 |
| 020:50,56 | `HRESULT CHwCacheablePoolBrush::CacheAddRef()`；`void CHwCacheablePoolBrush::CacheRelease()` | COM 调用约定由 STDMETHOD 系列给出；转发增、减，前者返回 S_OK。 |
| 020:68,84 | `CHwCacheablePoolBrush::CHwCacheablePoolBrush(IMILPoolManager*,CD3DDeviceLevel1*)`；`CHwCacheablePoolBrush::~CHwCacheablePoolBrush()` | 初始化两个基类、空未用节点、自环跟踪节点、有效位；析构从全链摘节点。 |
| 020:190 | `void CHwBrushPoolManager::DecOutstanding()` | 原子减至 -1 才删除自身。 |
| 020:269,311 | `CHwLinearGradientBrushPoolManager::CHwLinearGradientBrushPoolManager(CD3DDeviceLevel1*)`；`CHwRadialGradientBrushPoolManager::CHwRadialGradientBrushPoolManager(CD3DDeviceLevel1*)` | 空体，只转交设备参数给父池。 |

019:53–55、69–71、92–96 和 020:196–198/233–239 的 DBG 内容分别是标志初始化/断言/转态与字段，无完整替代体。020:61–64、174–178 纯虚声明不计；143–172、180–182、203–207、278–282、320–324、347–358 的外定义声明回配 019；前置、友元、链节点联合体及计数均为支持。020:48 用 `ResourcePool.h:51–53` 实例化 AddRef/Release 两转发；267/309 两处各有 `MemUtils.h:221–227` 的六个堆重载体位，合计 14 宏体位不计显式键。020:24 与 019:27 配计量；项目 88、019:24 PCH、`hw.h` 73 为文本纳入；无显式模板实例。H28/H49/H54 的具体画刷仍归原文件，不重计。

候选 `Code/WpfGfxShape/Core/Direct3D9PathFillPipeline.cs:36–79` 的 `Direct3D9PathHardwareBrush` 两构造保存管线描述委托及释放动作，不证线性/径向池、计数 -1 或跨线程归还。按文件名 `BrushPool` 的托管树检索无命中，不据此判缺实现；本批 24 键无确立映射。

组内双向显式差集为空：019 十七体、020 七体，共 **24 键**。正式条件、生产绑定及验收待证；四格 `NotRun`，`Stage3=GlobalLocked`。
