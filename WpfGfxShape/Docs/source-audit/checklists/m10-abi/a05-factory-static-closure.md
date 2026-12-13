# M10 A05 — API 工厂静态收口

[原账](checklist-001.md#a05-task) · [权威账](index.md#a05-closeout) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-a05-closeout-next)。复用 [P22](a05-p22-reconciliation.md#evidence) 两文件及 15 个既有显式键，不重审。`api_factory.h:26–39` 的 `CMILFactory` 直接用 `DECLARE_COM_BASE`，不走 `DECLARE_MIL_OBJECT`；两宏均公开、无局部条件。

共同合同见 [A10](a10-shader-static-closure.md#allocation)，下列分配键绑定 ProcessHeap 和 `Mt(CMILFactory)`。`:38@` 的共享物理行来自 `milcom.h`，`:39@` 来自 `MemUtils.h`；共享体不再计。

- [x] `A05b:38@54` `ULONG CMILFactory::AddRef()` — 单次转发并返回原计数；`milcom.cpp:29–40` 的原子增引和负计数诊断属内部实现。
- [x] `A05b:38@55` `ULONG CMILFactory::Release()` — 单次减引转发；`milcom.cpp:42–61` 归零标负后删除，向调用方返回零。
- [x] `A05b:38@56` `HRESULT CMILFactory::QueryInterface(REFIID, void**)` — 转发 IID、出参及 HRESULT；`milcom.cpp:63–102` 单独处理 IUnknown，否则委派既有 `A05a:166`，成功加返回接口的引用，失败清有效槽，空槽参数返回 `E_INVALIDARG`。
- [x] `A05b:39@222` `void* __cdecl CMILFactory::operator new(size_t)` — 原字节数交计量堆、不清零。
- [x] `A05b:39@223` `void* __cdecl CMILFactory::operator new[](size_t)` — 同堆、同 meter，不计算元素数。
- [x] `A05b:39@224` `void __cdecl CMILFactory::operator delete(void*)` — 原指针直接交堆。
- [x] `A05b:39@225` `void __cdecl CMILFactory::operator delete[](void*)` — 同堆；不逐元素操作。
- [x] `A05b:39@226` `void* __cdecl CMILFactory::operator new(size_t, void*)` — 原址返回，不分配。
- [x] `A05b:39@227` `void __cdecl CMILFactory::operator delete(void*, void*)` — 配对仍走同堆，不推实际触发或外部指针可释放。

**接线与候选差异。** `api.vcxproj:60` 列源；A14 聚合头包含工厂头，PCH 配置不等于生产生效。[P12](a05-p12-factory-lifetime.md#evidence) 的创建、Init 失败清理与 [P13](a05-p13-interface.md#evidence) 查找为消费边，不重新审查；共享本体显示负计数诊断和通过返回接口加引用。K1 候选 `BitmapRenderTargetExports.cs` 工厂分配清零并发布初始引用，以显式槽查询与释放本体，不是该 C++ 类中的多继承转发与计量分配，不将未见同种诊断当作缺失或等价。K2 和 A04-NE01 保持原归属。

<a id="a05-disposition"></a>
静态父项可结转：15＋9＝24，+9 定位／+9 Reviewed。正式 [A05-NE01](a05-p11-create-factory.md#a05-ne01) 仍待证：实际宏与 ABI、接口调整及身份、初始化失败的清理责任、发布与末次释放／锁／设备管理器寿命，需授权后核两架构的有效构建信息、槽绑定和故障观察。四格 `NotRun`，`Stage3=GlobalLocked`。
