# M06-S2-E-list · CEffectList 有限静态证据账

[组门](checklist-001.md) · [模块汇总](index.md#e-list-local) · [物理键](../../inventory/m06-effects/files-001.md) · [队列/C1](../../plans/m06-effects/queue-001.md) · [唯一入口](../../reviews/m01-av/index.md#stage2-evidence-blocker)。F001/F002=`common/effects/effectlist.cpp/.h`；键用物理定义起点（宏用调用点及成员名），本范围未检出既有 M06 方法编号；声明不重计。签名略 SAL，保留调用约定宏与 const；F001/F002 本身无局部预处理分叉，不推断被包含宏或 ABI 的实际构建分支。勾选只表示该签名的有限静态交付。

<a id="e-list-life"></a>
## B01 · 布局、构析与 QI

布局证据：F002:25–43 双基类 `IMILEffectList` / `CMILCOMBase`；嵌套 `ParamBlock` 无显式方法，记录 CLSID、字节大小/偏移、资源数量/偏移，三条 DynArray 分开保存元数据、字节、持有的 `IUnknown*`。F002:23 / F001:25 为计量标签声明/定义，不另记方法；F002:47–141 签名和宏调用点分别回挂实际定义。

- [x] `CEffectList::CEffectList()` · F001:77–79 ↔ F002:56。空方法体，基类及成员默认构造；`milcom.cpp:20–23` 基引用数起于 0。候选 `Abi/MilEffectList.cs:35–47` 用清零实例并直接设 1，比较应对齐创建交付边界，而非把两个初始数当作同一时刻。
- [x] `CEffectList::~CEffectList()` · F001:91–98 ↔ F002:57（virtual）。逐槽正序 Release，非空是前提（有断言但无空跳过）；空表零回调，重复槽各走一次。候选 `MilEffectList.cs:103–121,175–179` 先摘链，再按条目正序、条目内逆序释放；有观察顺序的回调可能区分，保留 E-LIST-NE01。
- [x] `STDMETHODIMP CEffectList::HrFindInterface(REFIID riid, void **ppvObject)` · F001:37–66 ↔ F002:47–50。空输出 E_INVALIDARG；公开 IID 返回接口子对象，内部 IID 返回类指针；未知 IID E_NOINTERFACE，子方法自身不清输出/增引用；外层负责。候选 `MilEffectList.cs:160–171` 识别三个 IID、有效输出先清零、成功都回同一指针并增引；不能据此证明原生指针身份等价。
- [x] `STDMETHOD_(ULONG, AddRef)(void)` · F002:61，`milcom.h:53–57` 展开。委派 `InternalAddRef`，`milcom.cpp:29–40` 检查已释放诊断状态并原子增；候选 `MilEffectList.cs:173` 原子增，非法寿命诊断未证。
- [x] `STDMETHOD_(ULONG, Release)(void)` · F002:61，同宏。`milcom.cpp:42–61` 原子减，归零标记后 `delete this`；候选 `MilEffectList.cs:175–179` 归零清表并释放实例。计数同步不等于列表线程安全；非法 Release 不作等价声明。
- [x] `STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)` · F002:61，同宏。`milcom.cpp:63–102` 直接处理 IUnknown；其他 IID 调虚入口，成功通过返回接口 AddRef，失败清非空输出，空输出 E_INVALIDARG。候选 QI 直接对同一实例增引；有效 IID 下的 HRESULT、身份和恰一次增引仍需绑定证据。

依赖截面（不领取其他组）：F003:4–35,42–58 声明 Debug/Release × Win32/x64/arm64、静态库、导入及公共 PCH Use；F004:6/F005:20–31 显示 `precomp.cpp` Create 与 `effectlist.cpp:23` 共用头，含 `std.h`、shared、内部 GUID、本地声明；`std.h:372` 引入 `wgx_render.h`。M10 `wgx_render.h:72,188,546–719` 给 IID、工厂声明和 IUnknown 后的十四个方法槽；`InternalGUIDs.h:29–31` 给内部 IID，候选槽表 `MilEffectList.cs:56–76` 仅作静态比对。`wgx_effect_types.h:24–45` 才定义 `EffectParams` 及 AlphaScale/AlphaMask；P-params F057:28–34,99–154 给采样与生成像素输入，不是该 `EffectParams`。未建立两者的直接传递边，未核真实 pack、编译参数或二进制身份。

**E-LIST-NE01（M06，验收待证）**：C1 实读 `Abi/MilEffectList.cs:1–76,98–121,160–179` 与 `Core/Direct3D9EffectList.cs:13–43,53–65`；Core 为托管条目/Dispose 模型，非原生槽位替身。后续按有界合同核 QI 各 IID 的指针/身份、无效 IID 的输出及 HRESULT、成功单次 AddRef、最后释放与逐槽回调顺序；需 x86/x64 原/候选 ABI 绑定和相同资源序列观察，未执行、未定 Confirmed。

<a id="e-list-alloc"></a>
## B02 · 堆宏的本地实例

F002:54 展开 `MemUtils.h:221–227`，绑定 `ProcessHeap`、`Mt(CEffectList)`；`ProcessHeap` 指向进程堆适配器（同头 :240–244）。以下为本类实例，不把公共宏模板或其他类实例重复计数。

- [x] `void * __cdecl CEffectList::operator new(size_t cb)` · F002:54/new。把 `cb`、进程堆、类计量标签交给 `WPFAlloc`，直接返回结果，不在这里转换 HRESULT；F001:593–605 工厂负责失败状态。
- [x] `void * __cdecl CEffectList::operator new[](size_t cb)` · F002:54/new[]。同样转发字节数，没有额外的数组初始化/清零；工厂只用标量 new。
- [x] `void __cdecl CEffectList::operator delete(void *pv)` · F002:54/delete。将指针交给同一进程堆的 `WPFFree`，不自行判空；最后引用释放见 B01。
- [x] `void __cdecl CEffectList::operator delete[](void *pv)` · F002:54/delete[]。同堆转发，不在宏体遍历元素；有限原始范围未见数组消费者。
- [x] `void * __cdecl CEffectList::operator new(size_t cb, void *pv)` · F002:54/placement-new。原样返回调用方地址，无自有分配、大小检查或初始化。
- [x] `void __cdecl CEffectList::operator delete(void *pv, void *)` · F002:54/placement-delete。向 `WPFFree` 传第一指针，忽略第二参数；不是空操作，不推断安装了构造失败处理器。

**E-LIST-NE02（M06，验收待证）**：原入口证据限 F001:585–605、B01 释放边以及上列宏；C1 实读 `Abi/MilEffectList.cs:35–47,103–121,175–179`，候选 `NativeMemory` 分配/释放覆盖工厂场景，未找到它直接对应数组或 placement 签名；Core 的条目列表不补证原生堆 ABI。下一步确认其他原调用者及编译选项；仅对可达的入口比较分配失败、交付引用、分配/释放配对，未判 NotImplemented。

<a id="e-list-add"></a>
## B03 · 添加委派

- [x] `STDMETHODIMP CEffectList::Add(REFCLSID clsid, UINT size, const EffectParams *pData)` · F001:144–151 ↔ F002:63–67。原样传 CLSID、字节数、输入缓冲，固定零资源和空数组，直接返回 `AddWithResources` 的 HRESULT；本层没有独立分配、验证或引用操作。候选 `Abi/MilEffectList.cs:50–54,62–63,181–185` 的第 3 槽同样将 count=0/resources=null 交核心，但直接调用共享 AddCore；第 4 槽亦调用同一核心，不代表原虚调用关系相同。Core `Direct3D9EffectList.cs:67–83` 限定有限 [0,1] alpha，是高层候选而非通用字节接口。

**E-LIST-NE03（M06，验收待证）**：第 3/4 槽的参数宽度、错误传播、零字节与非零空数据，以及 AddRef 回调可见的提交时序一并按 B04 审查；本片不把候选包装相似当等价。

<a id="e-list-addtxn"></a>
## B04 · 添加事务（复杂独片）

- [x] `STDMETHODIMP CEffectList::AddWithResources(REFCLSID clsid, UINT size, const EffectParams *pData, UINT cResources, IUnknown * const *rgpIUnknown)` · F001:166–231 ↔ F002:69–75。非零长配空缓冲/数组为 E_INVALIDARG，空资源槽为 E_POINTER；零长允许空，CLSID 是引用，不静态承诺原生空地址处理。依次加元数据、拷贝字节、拷贝资源地址，偏移取各数组追加前的逻辑长度。字节失败减元数据计数；资源失败回退字节及元数据计数；对应数组追加在失败时不增量（仅核 `dynarray.h:142–176`、`dynarrayimpl.cpp:443–480` 调用截面）。回退的是计数，不保证容量或借用地址不变。成功时三数组在首次 AddRef 前已更新，一槽一引用，按外部输入数组逐项调用；没有本地列表锁。

E-LIST-NE03 补证：候选 `Abi/MilEffectList.cs:124–157,181–185` 先验证、暂存并拷贝资源，再按暂存副本 AddRef，最后链入；异常路径由 finally 释放暂存条目。静态差异：AddRef 若在回调中查询表，原实现逻辑计数已追加，候选尚未链接；原实现回调循环取调用方数组，候选取已拷贝地址。验收需等 ABI 绑定后比较首个回调观察的计数、成功时逐槽引用、错误码及各分配失败后旧条目/借用地址的合同；不推断所有重入均受支持，不升级 Confirmed。

<a id="e-list-metadata"></a>
## B05 · 读取计数、CLSID、参数大小

- [x] `STDMETHODIMP CEffectList::GetCount(UINT *pCount) const` · F001:112–130 ↔ F002:79–81。有效输出写当前元数据计数，空表写 0，空输出 E_INVALIDARG；API trace 入口标记文本为 `Add`，不当作调用边。候选 `Abi/MilEffectList.cs:189` 读实例计数，空输出返回同类错误。
- [x] `STDMETHODIMP CEffectList::GetCLSID(UINT idxEffect, CLSID *pClsid) const` · F001:246–266 ↔ F002:83–86。先检查输出与索引，再拷贝完整 CLSID；无效 E_INVALIDARG 且不写。候选 `MilEffectList.cs:191–192` 用 `At` 取条目，写 GUID 而非字节拷贝；依赖布局及调用约定证据。
- [x] `STDMETHODIMP CEffectList::GetParameterSize(UINT idxEffect, UINT *pSize) const` · F001:280–300 ↔ F002:88–91。先检查输出与索引，再写记录的字节数（包括 0），无效 E_INVALIDARG 且不写。候选 `MilEffectList.cs:194–195` 从链表记录读 size；不据此推出后续参数拷贝的边界相同。

**E-LIST-NE04（M06，验收待证）**：按 `wgx_render.h:609–655` 与 `MilEffectList.cs:65–69,189–203` 对应槽，待绑定后比较空表、最大有效索引、首个无效索引和预置输出哨兵，验证 GUID/UINT 写入宽度与 HRESULT；参数内容和借用合同另见后续批。

<a id="e-list-paramdata"></a>
## B06 · 参数拷贝与借用

- [x] `STDMETHODIMP CEffectList::GetParameters(UINT idxEffect, UINT size, EffectParams *pData) const` · F001:314–337 ↔ F002:93–97。先取记录 `cbParamSize`，再以越界、容量不足或空输出转 E_INVALIDARG；有效路径按记录偏移只拷 `uiSize`，不是调用方整个容量。`dynarray.h:66–85` 显示索引在 `#ifdef DBG` 走 At，else 直接取缓冲；原代码在索引检查前已有数组访问，不能保证坏索引返回 E_INVALIDARG。候选 `MilEffectList.cs:197–203` 先判 `At` 结果，再判容量与空输出，且跳过零字节拷贝。
- [x] `STDMETHODIMP_(void) CEffectList::GetParamRef(UINT idxEffect, const void **ppvData) const` · F001:450–459 ↔ F002:111–117。断言索引有效且输出槽原值为空，直接返回内部字节缓冲加偏移，不分配、不持有引用，无 HRESULT；可能被追加扩容、清理或销毁失效。候选 `MilEffectList.cs:217–218` 容许空输出指针（不写）及坏索引（写空）；正常输出借用单条分配，不由其他条目追加搬移，零字节条目输出为 null。

**E-LIST-NE05（M06，验收待证）**：比较有效索引下恰好/超额/不足容量、零字节与输出哨兵；界定借用有效期以及哪些调用者依赖追加后地址稳定。坏索引的原生行为只登记静态次序和配置差异，不判定实际结果或作验收通过。

<a id="e-list-effectresources"></a>
## B07 · 逐效果资源读取

- [x] `STDMETHODIMP CEffectList::GetResourceCount(UINT idxEffect, UINT *pcResources) const` · F001:352–371 ↔ F002:100–103。非法索引/空输出在访问前报 E_INVALIDARG，否则写单条计数（可能为零）；候选 `MilEffectList.cs:205–206` 同样先验证再写。
- [x] `STDMETHODIMP CEffectList::GetResources(UINT idxEffect, UINT cResources, IUnknown **rgpResources) const` · F001:384–411 ↔ F002:105–109。必须精确匹配数量，即便零也需非空输出；失败不写，成功先整体拷贝再逐槽 AddRef（重复指针也逐槽），候选 :208–215 同序，Retain 对空值不调用，原生依赖槽非空。
- [x] `STDMETHODIMP_(void) CEffectList::GetResourcesNoAddRef(UINT idxEffect, UINT cResources, IUnknown **rgpResources) const` · F001:473–484 ↔ F002:119–124。前两项仅断言，输出须由调用方提供；复制指针而不续寿。候选 :220–225 对不合法参数直接返回；有效借用仍受替换、清表和最后引用约束。

**E-LIST-NE06（M06，验收待证）**：以 M10 槽声明 `wgx_render.h:665–697`、候选 `MilEffectList.cs:69–72,205–225` 为限；待绑定后对比空表、零/不匹配数量、重复槽回调和输出写入顺序，并确认借用消费者不越过寿命边界。

<a id="e-list-flat"></a>
## B08 · 平坦资源读取

- [x] `STDMETHODIMP CEffectList::GetTotalResourceCount(UINT *pcResources) const` · F001:498–514 ↔ F002:126–129。写资源数组总槽数（不去重），空输出 E_INVALIDARG；候选 `MilEffectList.cs:227–228` 读取独立计数，稳定状态可对账，回调中计数见 B04/B09。
- [x] `STDMETHODIMP CEffectList::GetResource(UINT idxResource, IUnknown **ppIUnknown) const` · F001:528–548 ↔ F002:131–135。平坦索引越界或空输出 E_INVALIDARG；有效时先写输出再对所写指针 AddRef。候选 `MilEffectList.cs:88–95,230–235` 按条目计数跨越各条目，先 Retain 再写输出，观察该槽的回调可能区分。

**E-LIST-NE07（M06，验收待证）**：以 `wgx_render.h:699–710`、`MilEffectList.cs:73–74,88–95,227–235` 对应槽为限；待比对空表、跨零资源条目的索引、重复槽、坏索引输出哨兵以及 AddRef 回调观察的输出值，不由静态时序差异推出调用方一定依赖。

<a id="e-list-mutation"></a>
## B09 · 清理与替换

- [x] `STDMETHODIMP_(void) CEffectList::Clear(void)` · F001:425–436 ↔ F002:77。先清空元数据和字节计数，再逐槽正序 Release，最后清空资源计数；无空值检查、无 HRESULT。候选 `MilEffectList.cs:103–121,187` 先摘链并将两种计数置零，再按条目释放（条目内逆序）并释放各块。回调观察的总计数和顺序可区分，清空后的借用指针均不应继续使用。
- [x] `STDMETHODIMP CEffectList::ReplaceResource(UINT idxResource, IUnknown *pIUnknown)` · F001:561–579 ↔ F002:137–141。先拒绝越界，再取槽引用调用 `UtilMisc.h:69`：先 Release 旧值，再赋值，再对非空新值 AddRef。没有同指针快捷路径或显式空值拒绝；仅持有列表内引用的同指针替换不能假定安全；传空可破坏后续非空假设。候选 `MilEffectList.cs:238–247` 先 Retain、重查槽、换值后 Release；重查失败回退临时引用，空值不会 Retain。

**E-LIST-NE08（M06，验收待证）**：按 `wgx_render.h:601,712–717` 与候选 :64,75 的槽位；后续先确认调用者对非空、同指针独立持有、回调重入的前置，再比对正常替换的引用/可见性、清表回调顺序及坏索引不改状态。未将超合同输入结果或设备寿命判定为已证。

<a id="e-list-closeout"></a>
## B10 · 自由函数及组尾

- [x] `HRESULT WINAPI MILCreateEffectList(IMILEffectList **ppiEffectList)` · F001:585–606 ↔ M10 `wgx_render.h:188`。空输出 E_INVALIDARG；有效输出下分配失败路径是 E_OUTOFMEMORY，不写输出槽；成功发布接口指针并 AddRef 一次。候选 `Abi/MilEffectList.cs:35–47` 先清空 out，再分配、以引用数 1 发布，捕获 OOM；`Core/Direct3D9SoftwareImageRenderer.cs:38–66` 是已读消费者，失败立即返回，成功走 Add/Capture 并 finally Release；不是同一公开导出证据。

**E-LIST-NE09（M06，验收待证）**：原消费者线索见 [M03 F022:756–764](../../reviews/m03-resources/q12-brush-realizer.md)；后续核工厂实际导出/绑定、失败是否观察预置输出、首个交付引用及位宽。现有成功消费边不能反证其他消费者或证明 OOM 等价。

支持处置：F001:23/25 是 PCH 消费及类内计量标签的定义，F002:23 为对应声明；F002:25–43 的布局见 B01，F002:54/61 的可执行宏只按本类九个实例登记。F001/F002 文件读到 EOF，接口声明与定义配对、不重计；未发现第二个可执行类型、自由函数、条件或匿名体。跨组 E-build/E-pch、P-params/M10 仍只记 B01 的依赖截面。F001 的工厂独立于类。有限静态证据齐备，验收待证、正式组门不勾；模块方法分母 Unknown / MethodInventoryIncomplete。四格 NotRun；Stage3GlobalLocked。
