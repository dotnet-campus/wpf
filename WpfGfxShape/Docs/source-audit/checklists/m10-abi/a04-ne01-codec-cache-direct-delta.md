# M10 A04-NE01：编解码器工厂缓存、调用与失败输出

[原组](checklist-001.md#a04-task) · [原待证](a04-codec-factory.md#a04-ne01) · [既有收口](a04-codec-static-closure.md)。只补直接消费和扩大到 `src` 的限定反查；装载、guard、缓存体和 K2 已审内容只回链。

- 原 `src` 搜 `m_pIImagingFactory|GetImagingFactory|MILCreateImagingFactory|COMMENTED_OUT_FOR_DEC_REVERSE_INTEGRATION`，仅 A04a/b 命中。缓存成员拼写仅见 A04a:91–105 的条件体；本范围未定位声明、初始化、清除、末次 Release 或 `GetImagingFactory` 外部入边，也未定位护栏定义。不是 A05 其他同类成员、不是外部 SDK 或历史产物不存在的证明；没有可归属的线程现场，不把函数体无锁推成已确认竞争。
- [缓存体证据](a04-codec-factory.md#a04-cmil-reviewed)：冷缓存下游直接接收成员地址，若失败不回滚也不清调用者槽；热缓存或成功冷缓存才交出 `AddRef` 的接口。下游失败留非空或成功写空均不是本体提供的保证；无法用实际下游证据确认。不把 DLL 载入/导出解析失败与工厂返回失败合并，也不据此补造缓存归还或析构。
- 原生邻接生产者与输出：`core/uce/apifunc.cpp:675–712` 在既有 bitmap QI 失败后用 `WICCreateImagingFactory_Proxy` 及同名 SDK 版本常量，临时工厂造 bitmap；只在成功写 wrapper 到调用者，Cleanup 归还局部工厂和 bitmap。`core/sw/swlib/doublebufferedbitmap.cpp:157–198` 格式不同时 `CoCreateInstance`，缓存的是转换器包装，局部工厂成功或失败均归还，失败回收缓冲及转换器。二者是 `IWICImagingFactory` 的不同创建方式，不是原 `CodecDll` 转发或 `IMILImagingFactory` 成员的消费者。所见直接调用只是文本，不作实际初始化线程或 DLL 身份证明。
- 候选生产根同名搜索 `m_pIImagingFactory|GetImagingFactory|MILCreateImagingFactory|WICCreateImagingFactory` 无命中；复用 [K2 转换器实读](a04-codec-factory.md#a04-codecdll-reviewed)，候选激活局部工厂并释放，输出 bitmap，不交付缓存 factory。无新增本地 `CandidateOnly`；候选全集及异名语义差集未确定，不判缺实现。

**处置：** 已列 A04 缓存和调用直接静态余边，均以证据或限定负证处置。两文件至 EOF 的 [三条条件键对账](a04-codec-factory.md#a04-finite-reconciliation) 双向 0／0，重复 0，不重计组、方法或问题。有效翻译单元、外部声明/绑定与 ABI 归产物，实际 DLL、线程及失败输出/引用归另行授权；原簇不销项，四格 `NotRun`，`Stage3=GlobalLocked`。