# M02-S2-Q21：通用句柄表证据账

[签名](../../checklists/m02-composition/methods-q21.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/A/Q21。

逐批签名：[B01](../../checklists/m02-composition/methods-q21.md#q21-b01) · [B02](../../checklists/m02-composition/methods-q21.md#q21-b02) · [B03](../../checklists/m02-composition/methods-q21.md#q21-b03) · [B04](../../checklists/m02-composition/methods-q21.md#q21-b04) · [B05](../../checklists/m02-composition/methods-q21.md#q21-b05) · [B06](../../checklists/m02-composition/methods-q21.md#q21-b06) · [B07](../../checklists/m02-composition/methods-q21.md#q21-b07) · [B08](../../checklists/m02-composition/methods-q21.md#q21-b08) · [B09](../../checklists/m02-composition/methods-q21.md#q21-b09)

<a id="q21-b01"></a>
## B01 · 构造与析构

- **F037:M001（43–66）** 记录条目宽度，初始容量零、下次搜索从 1 开始、缓冲空；宽度大于 DWORD 且为 UINT 倍数是断言；不分配。判据：初态、零保留位及布局前提分开核。
- **F037:M002（78–116）** DBG 下遍历地址，非空条目断言另受 NEVER 门；最终只 FreeHeap，不释放槽内对象。判据：分别核空表、正常清空后的表和生产诊断绑定；区分缓冲与资源引用所有者。
- **F038:M001（h:207–209）** 只显式构造 CMILRefCountBase，空构造体，无表缓冲设置或返回状态；不是 HANDLE_TABLE 的另一个入口。判据：区分基类引用初态与派生句柄表状态，基类实现及实际 ABI 待证。

候选 `Core/GeneratedProtocol.cs:627–637,669–679` 是字典资源表，构造记录可选 owner，显式 ReleaseAll 逐项移除并释放资源；不把高层对象清理当作原版裸缓冲析构映射。实际 PCH、诊断和调用者所有权待证。

<a id="q21-b02"></a>
## B02 · ResizeToFit（独占）

F037:131–189：先拒绝达到容量上限的句柄并返回 OUTOFHANDLES；以 UIntAdd 计算句柄加增长步长，再钳至上限，仅比现容量大才调用 Resize，并传播失败。本层不写槽或搜索游标。F038:25–37 的步长区分 DBG 与其他配置。候选 `GeneratedProtocol.cs:627–666` 以字典按实际键存储；`SameThreadChannel.cs:380–399` 按条目数预留，独立的编号上限并非原版槽容量。判据：已有容量、必须增长、接近或达到上限与下游失败，分别核 HRESULT、现有条目和容量；实际宏配置与分配器待证。

<a id="q21-b03"></a>
## B03 · Resize（独占）

F037:209–252：拒绝缩小，不拒绝同容量；安全乘法求旧/新字节数，ReallocHeap 成功后清零新增尾区，最后才写表地址和容量。不更新搜索索引。乘法或空返回失败在写状态前退出；旧堆块的失败存续仍取决于分配器合同。候选沿 B02 的字典与 EnsureCapacity，并非裸缓冲迁移。判据：正常扩展比较旧槽内容、新槽初态与地址变化；缩小、同容量、算术或分配失败分别核 HRESULT、旧地址/容量及释放责任。实际堆绑定和 ABI 待证。

<a id="q21-b04"></a>
## B04 · GetNewEntry（独占）

F037:273–366：类型非零只断言；先确保最小容量，此步失败不写输出。随后先写输出零，从搜索游标环扫非零槽；找到空槽直接标记类型，满表则先更新游标再扩容，成功使用旧容量起点，失败可留输出零及更新后的游标。最后写正句柄，不创建槽内对象。候选 `SameThreadChannel.cs:380–399` 只在新建时递增编号，先预留字典容量和记录命令，再入表、推进编号及写输出，没有该环扫回收机制。判据：空表、回绕复用、满表增长和两种增长失败分别核 HRESULT、输出和下一搜索起点；真正布局和生产分配待证。

<a id="q21-b05"></a>
## B05 · AssignEntry（独占）

F037:390–438：零类型/零槽先拒绝；越界才交 ResizeToFit，失败传播；只在空位写类型，已占用返回 E_INVALIDARG，不覆盖或接管资源。候选 `GeneratedProtocol.cs:639–666,695–707` 的创建/复制以字典拒绝冲突（malformed），成功提交完整资源，复制还取得引用；无独立仅标记槽。判据：零值、已有空位、已占位及有效越界扩容分别核返回、原条目和引用；扩容失败核未提交类型。真实映射和布局待证。

<a id="q21-b06"></a>
## B06 · 条目验证与类型查询

共同边：零或越界句柄不读取条目，各签名均不写表或变更引用。原版读取槽首 DWORD；候选 `GeneratedProtocol.cs:710–724` 直接读字典对象，无裸类型标记。

- **M007（459–487）**：仅匹配指定类型返回 TRUE；期望类型非零为断言，不是运行入口门。候选有类型重载对零返回 true/null。判据：对零、已有正确/错误类型分别核布尔、输出及其上层是否将空视为可选。
- **M008（507–528）**：检查非零、范围和非 EMPTY_ENTRY，不要求对象内容存在。候选无类型重载查字典键。判据：分别确认仅标记槽、已绑定与释放后的结果。
- **M009（538–548）**：范围内直接返回类型（空槽亦为零）；其他返回 EMPTY_ENTRY，无游标断言。候选只可从已取到的对象读取 ResourceType。判据：分别核空槽、零、越界及活槽的类型结果。

类型 ABI、调用层空值约定与生产绑定待证。

<a id="q21-b07"></a>
## B07 · DestroyHandle

F037:560–578：有效槽检查为断言；以 ENTRY_ADDRESS 和条目跨度清零整槽，不单独释放资源、不改搜索游标或容量。调用者先回收资源是前提。候选 `GeneratedProtocol.cs:681–693` 按键和类型验证，拒绝时不移除，成功从字典移除、必要时解除目标登记并释放资源。判据：分别核原版正常回收后类型与载荷清空、搜索游标不变，以及候选成功/拒绝时键与引用状态。上层释放顺序、断言配置及实际绑定待证。

<a id="q21-b08"></a>
## B08 · 普通分配与释放

F038:211 展开 `MemUtils.h:221–225`：M002 标量 new、M003 数组 new[] 各调用 WPFAlloc（ProcessHeap、CMILHandleTable 计量键），不请求清零，不改返回；M004 标量 delete、M005 数组 delete[] 各将传入地址交同堆 WPFFree，不代替析构。`serverchannel.cpp:50` 分配的是派生类，`htslave.h:26–34` 有自己的宏，不能算本类运算符的已证调用。候选 B01 字典路径未定位类级堆包装。判据：分别核标量/数组请求尺寸、失败返回与匹配释放域及地址；派生遮蔽、数组额外空间及真实 ABI 待证。

<a id="q21-b09"></a>
## B09 · 放置分配与清理

F038:211 / `MemUtils.h:226–227`：M006 返回原提供地址，不分配、不清零，尺寸不改变结果；M007 匹配两指针 delete，忽略第二参数、以 ProcessHeap 释放第一指针，不是成功构造后的析构。沿 B08 查找未定位本类生产放置调用，候选字典没有对应托管入口。判据：实际绑定时核同址与原缓冲保持，以及构造失败时匹配的释放地址、域和次数；调用、编译器绑定及 ABI 待证。

<a id="q21-reconciliation"></a>
## 局部静态对账

[队列](../../plans/m02-composition/queue-001.md#L32)、[物理登记](../../inventory/m02-composition/files-001.md#L49)与[签名](../../checklists/m02-composition/methods-q21.md)对齐：F037 十个定义，F038 一个类内构造及六个计量宏运算符；B01–B09 均勾且有组账锚点。配对声明、条目寻址/类型宏、DBG 常量及 PCH 不另计。`uce.vcxproj:74` 仅是静态编译条目。实际 DBG/NEVER、堆和 ABI，分配失败与调用者清理、候选绑定仍待证；正式门未勾，四格 NotRun，Stage3GlobalLocked。
