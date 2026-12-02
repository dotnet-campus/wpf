# M02-S2-Q19：字形缓存桥证据账

[签名](../../checklists/m02-composition/methods-q19.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/E/Q19。

逐批签名：[B01](../../checklists/m02-composition/methods-q19.md#q19-b01) · [B02](../../checklists/m02-composition/methods-q19.md#q19-b02) · [B03](../../checklists/m02-composition/methods-q19.md#q19-b03) · [B04](../../checklists/m02-composition/methods-q19.md#q19-b04) · [B05](../../checklists/m02-composition/methods-q19.md#q19-b05) · [B06](../../checklists/m02-composition/methods-q19.md#q19-b06) · [B07](../../checklists/m02-composition/methods-q19.md#q19-b07) · [B08](../../checklists/m02-composition/methods-q19.md#q19-b08) · [B09](../../checklists/m02-composition/methods-q19.md#q19-b09) · [B10](../../checklists/m02-composition/methods-q19.md#q19-b10) · [B11](../../checklists/m02-composition/methods-q19.md#q19-b11)

<a id="q19-b01"></a>
## B01 · 构造与析构

- **F033:M001（29–39）**：保存组合指针，设置超过 1,000,000 字节时的修剪上限、800,000 字节目标和 100 帧延迟值。体内未给计数/工厂指针赋值；`h:27` 的清零分配宏只为相应分配路径提供前提，不把它等同于所有构造语境。无 HRESULT 或新增引用。
- **F033:M003（84–87）**：体内只通过 ReleaseInterface 释放 DWrite 工厂，不直接释放组合指针或迭代字形回调；不从空缺推定成员隐式析构或上游顺序。

候选职责定位：在 `WpfGfxShape/Code` 查字形缓存类与 `DWriteCreateFactory`，已读 `Core/GeneratedGlyphAlpha.cs:119–153` 的分析路径按调用取工厂，未定位同职责缓存容器构析，不能判为缺实现。判据：对正常与提前失败销毁分别核工厂引用、组合借用寿命和计数初态；若候选走按调用取工厂，再核是否存在独立的缓存配置和释放 owner。实际构造方式、成员初态、生产绑定与 ABI 待证。四格 NotRun，Stage3GlobalLocked。

<a id="q19-b02"></a>
## B02 · Create（独占）

F033:48–75：分配缓存后用 loader 请求共享 DWrite 工厂，再 QI 并将所得接口保存在缓存内；仅成功写调用方输出并转移缓存。统一尾部释放临时 IUnknown、删除仍未转移的缓存；IFCOOM/IFC 传播，不在入口清输出。配对析构和清零分配前提沿 B01，构建绑定待证。

候选职责对照 `Core/GeneratedGlyphAlpha.cs:119–143,185–191`：分析调用按需请求接口，失败返回，finally 释放工厂/分析/字形面；不是同一缓存对象的创建出口。判据：用预置输出分别区分分配、loader、QI 失败与成功，比较 HRESULT、输出保持和接口引用；对候选另核工厂按调用还是长期持有及异常传播。未定位一对一工厂，不判缺实现。

<a id="q19-b03"></a>
## B03 · TrimCache（独占）

F033:96–132：总字节严格超过上限、链表非空且头项帧差转 LONG 后严格超过延迟才开始。按头向后累计纹理尺寸，目标是减至目标字节量；到年轻项、链尾或达到减量即停。先保存 next，再调用可回删链节点的 DeleteAlphaMap；DBG 分支核总量差，不额外删除。候选 `Core/Direct3D9GlyphModel.cs:121–184` 的字形 bank 按条目容量，在成功创建后以最小访问 stamp 淘汰并 Dispose；已读路径无字节目标或帧龄门，不等同同一层缓存。

判据：分别核等于/超过字节阈值、等于/超过帧龄、老项与年轻项混合及回删后继续遍历；比较保留项、释放次数和记账，候选另区分达到条目容量与达到字节阈值。实际调用时序、借用节点寿命及生产映射待证。

<a id="q19-b04"></a>
## B04 · ProcessPendingAnimations（独占）

F033:144–171：取一次 realization 帧，从数组尾逆序巡视；到期（含恰好相等）先通过无引用指针回调再移除索引，未到期保留；仅剩项非零才请求下一次合成。`composition.cpp:694` 为消费者；`glyphrunslave.h:139–142` 回调直接 NotifyOnChanged。当前边没有新增引用或重入保护，不由此推定通知能安全改队列。

候选 `WpfGfxShape/Code` 搜索 AnimationTimeoutCallback、RequestSubsequentPass、RealizationFrame 未中同名；B03 bank 只标访问 stamp，不是帧回调证据。判据：同帧含到期/未到期项时核反向回调次序、移除及后续调度；空队列不请求。通知重入、借用寿命与候选生产调度待证，不判缺实现。

<a id="q19-b05"></a>
## B05 · 帧计数与请求查找

- **M006（182–196）**：读取最近合成帧，只在与记录不同时更新记录并递增一次 realization 帧，不补计跳过的帧；递增方向只断言。判据：分别比较同帧重复读取、跳帧及倒序后的计数与诊断。
- **M011（304–315）**：从首项按指针身份线性查找，返回第一个匹配索引，缺失为 UINT_MAX，不变更数组。判据：空队列、两个内容相同但地址不同的资源、命中与缺失分别核返回和状态。

候选搜索范围沿 B04；`Direct3D9GlyphModel.cs:121–152` 的 stamp 按访问递增、字典以 bank key 查找，与这两个合同不同，不作一对一映射。生产时序及请求寿命待证。

<a id="q19-b06"></a>
## B06 · RequestSubsequentPass（独占）

F033:207–229：按指针查找，已有项只重设期限，缺失时追加无引用指针；两支期限均为当前 realization 帧加常量（`glyphrunslave.cpp:37` 为 2）。追加失败经 IFC 返回且不调度；成功均请求合成。`glyphrunslave.cpp:556` 是直接请求边；候选一对一入口仍未定位，搜索范围沿 B04，bank stamp 不代证。

判据：同资源重复请求核单项和延期，不同资源核各自期限；追加失败核 HRESULT、数组及无调度；成功核下一合成请求与到期通知。借用对象销毁、外层调度及生产绑定待证。

<a id="q19-b07"></a>
## B07 · UnRegisterForSubsequentPass

F033:240–255：按指针找首个请求，缺失不改状态；命中时移除，在 `#ifdef DBG` 下额外收集 HRESULT 并断言成功，其余不检查结果，方法没有返回状态或新调度。`glyphrunslave.cpp:111` 定位取消调用边；不把此调用点当成所有析构/并发时序的证明。候选搜索沿 B04 未定位同职责取消；bank 失效释放与取消帧回调不是同一边。

判据：对存在、缺失和重复取消分别核请求保留、随后有无到期回调和 DBG 诊断，辅以对象销毁与消费顺序。实际调用时序、诊断配置、生命周期与候选映射待证。

<a id="q19-b08"></a>
## B08 · 实现项增删与记账

F033:265–276 的 M009 先按传入尺寸加总，再把未挂链的无引用节点追加至尾，链指针前后仅断言；M010（285–294）空指针不动作，非空减总量、断言非负后摘链，不释放对象。`glyphrunslave.cpp:1784,1809` 定位创建与删除边，`glyphrunslave.h:377–378` 定位同尺寸摘链再追加的刷新边；实际串行化待证。候选 `Direct3D9GlyphModel.cs:137–184` 以字典、stamp 和条目容量管理并处分 realization，无该字节配对边。判据：分别核插入、空移除、等尺寸移除/重挂、删除回调后的字节差、尾顺序和释放责任；不把原生断言当生产校验。

<a id="q19-b09"></a>
## B09 · 普通分配与释放

F034:27 实例化 `MemUtils.h:229–233`，固定 ProcessHeap 与本类计量键。M001 标量 new、M002 数组 new[] 分别转 `WPFAllocClear`，不改写返回、不在包装层处理失败；M003 标量 delete、M004 数组 delete[] 分别把传入地址交 `WPFFree`。B02 的 F033:54,73 只定位标量配对；本组未定位数组消费。候选 B01 的托管字形路径不提供这些类级堆运算符。判据：单对象和数组分别核清零、失败结果及对应释放域；对数组另核编译器传入的尺寸与地址，不由包装推断 cookie 或 ABI。实际堆绑定及运行行为待证。

<a id="q19-b10"></a>
## B10 · 放置分配与清理

F034:27 展开 `MemUtils.h:234–235`。M005 不取新堆块，直接对传入地址按 cb 字节清零并返回同址；不校验容量或地址。M006 是匹配的两指针 delete，忽略第二参数，把第一地址交 ProcessHeap 的 WPFFree，不是成功构造后的析构替代。B02 仅定位标量 new/delete，未定位本类放置调用。候选 `Core/GeneratedGlyphAlpha.cs:119–143,185–191` 是托管入口与 COM 接口清理，不对应原生放置内存。判据：实际绑定时分别核清零范围/返回地址，以及构造失败调用匹配释放时的参数、堆来源和释放次数；可达性、编译器匹配与 ABI 待证。

<a id="q19-b11"></a>
## B11 · 链表验证与工厂借用

- **M007（F034:40–43）**：只转发无引用链表的 ValidateList，丢弃布尔返回；`common/shared/List.h:176–202` 空表早退，非空前后遍历并断言异常，不修链。`composition.cpp:1054` 是直接消费者。候选 bank 为字典，未定位同职责链检。判据：空/非空有效链均不改状态，诊断与实际配置单独确认。
- **M008（F034:74–77）**：直接借出保存的工厂指针，不 AddRef、不判空；`glyphrunslave.cpp:859` 定位调用，实际生命周期依赖缓存 owner。候选 B02 的分析入口按调用取工厂并释放，不是借用 getter。判据：分别核返回身份、引用计数不变及消费者退出与缓存销毁的先后；实际 ABI 与生命周期待证。

<a id="q19-reconciliation"></a>
## 局部静态对账

[原队列](../../plans/m02-composition/queue-001.md#L30)、[物理登记](../../inventory/m02-composition/files-001.md#L45)、[签名](../../checklists/m02-composition/methods-q19.md)与 B01–B11 对齐：F033 的 11 个类外定义与 F034 的 2 个显式类内定义、6 个宏运算符各有勾选和证据。头文件配对声明、计量、PCH、typedef、数据成员及错误宏不重复计数。`uce.vcxproj:72` 仅证明有静态编译条目。实际 PCH、DBG、宏/堆绑定、缓存和回调生命周期及候选等价仍待正式处置；组门未勾，四格 NotRun，Stage3GlobalLocked。
