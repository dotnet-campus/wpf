# M02-S2-Q22：主句柄表证据账

[签名](../../checklists/m02-composition/methods-q22.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/A/Q22。

逐批签名：[B01](../../checklists/m02-composition/methods-q22.md#q22-b01) · [B02](../../checklists/m02-composition/methods-q22.md#q22-b02) · [B03](../../checklists/m02-composition/methods-q22.md#q22-b03) · [B04](../../checklists/m02-composition/methods-q22.md#q22-b04) · [B05](../../checklists/m02-composition/methods-q22.md#q22-b05) · [B06](../../checklists/m02-composition/methods-q22.md#q22-b06) · [B07](../../checklists/m02-composition/methods-q22.md#q22-b07) · [B08](../../checklists/m02-composition/methods-q22.md#q22-b08)

<a id="q22-b01"></a>
## B01 · 主表构造与条目借用

- **F039:M001（22–25）**：内嵌 HANDLE_TABLE 以 `sizeof(HANDLE_ENTRY)` 构造，空构造体；初始空表复用 Q21/B01，`htmaster.h:71–92` 的首字段类型、计数和延迟回收字段不是独立方法。判据：分别核步长、首字段偏移和初始空态，不从具体源码类型推定实际 ABI。
- **F039:M002（28–47）**：仅断言线程持有全局锁，本体不加锁；ValidEntry 成功后用 ENTRY_RECORD 借出槽地址，失败返回 NULL。判据：空/有效槽与加锁前提分别核，实际地址只在有效寿命内比较，扩容后不假定稳定。

候选近邻 `Core/SameThreadChannel.cs:376–399` 以字典查对象而非裸地址，`Core/GeneratedProtocol.cs:627–637` 是另一层资源表。未定位一对一低层借用或布局实现；实际锁、条目寿命和双架构布局待证。

<a id="q22-b02"></a>
## B02 · CreateOrAddRefOnChannel（独占）

F039:66–149 持全局锁，按输入句柄分支。零句柄时类型非空仅断言；先保留槽，再排入创建命令，发送成功才设引用为 1、写回句柄，发送失败回收槽。保留后 GetEntry 异常空值走独立 IFCNULL 出口，不套用发送失败的回收结论。非零句柄只查槽并递增引用，不读 type 或发命令，不见上界检查。

候选 `SameThreadChannel.cs:376–399` 先拒绝未闭命令；已有键检查引用上界，新建检查类型及编号，预留容量并记录包，再入表和写回。判据：分别核新建、发送失败、已有条目、缺失条目和引用上界的 HRESULT、输出、槽与排包；实际同步与异常清理待证。

<a id="q22-b03"></a>
## B03 · DuplicateHandle（独占）

F039:165–245 持全局锁，查原条目，以其类型保留目标主表槽后重取目标地址；在源通道排入包含目标通道与新句柄的复制包。成功置目标引用 1 并写出，不增原表槽计数；发送失败销毁目标保留槽，其他失败不一概套用此清理。方法内未核同分区，注释指向上层。

候选 `SameThreadChannel.cs:359–374` 先清输出，检查两通道未闭命令、同分区、来源和编号，预留目标字典，源排包后才提交目标。判据：同/异分区、缺原槽、成功及发送失败分别核 HRESULT、输出哨兵、源/目标引用和排包位置；实际提交/从表绑定、失败清理仍待证。

<a id="q22-b04"></a>
## B04 · ReleaseOnChannel（独占）

F039:264–355 持全局锁，可选删除标志先写 FALSE；缺槽或零引用诊断并返回 E_UNEXPECTED。非末引用只递减；末引用须先成功排删除包，再挂入通道延迟回收链、标 TRUE 并递减至零，槽类型不立即清除。发送失败不递减或挂链。

候选 `SameThreadChannel.cs:402–414` 同样先清标志，拒绝未闭命令；末引用在记录删除后立即删除字典键，未见此延迟链。判据：非末、末引用、排包失败、已释放条目逐项核 HRESULT、标志、引用及可见槽；区分排包、提交和从表实际释放。真正释放顺序与异常路径待证。

<a id="q22-b05"></a>
## B05 · GetRefCountOnChannel

F039:370–407 持全局锁，pChannel 未用；缺槽诊断 E_UNEXPECTED，成功写槽计数。`refCount` 为 UINT，`<0` 不拒绝零；延迟回收槽仍有类型时可读零。源码虽标可选输出，写入处未判空。候选 `Abi/UceChannelExports.cs:344–355` 先核句柄/通道，成功且输出非空才写；`Core/SameThreadChannel.cs:226–233` 查字典，并拒绝未闭命令。判据：活槽、已排删除但未回收、缺槽、空输出分别核 HRESULT 和预置值；实际上游空值约定及绑定待证。

<a id="q22-b06"></a>
## B06 · FlushChannelHandles（独占）

F039:424–453 全局锁内，零头不动作；遍历非零链时先读下一索引再清整槽，引用为零仅断言；不释放从表资源或返回失败码。`clientchannel.cpp:555–575` 明确每个闭合批先回收主表链、再 SubmitBatch；不能把回收写成提交成功后。候选沿 B04，排删除时移除主字典键，未定位同职责链。判据：空链、多项、提交失败分别核顺序、回收槽、后续编号及从表可见性；真实串行化和失败清理待证。

<a id="q22-b07"></a>
## B07 · 普通分配与释放

F040:36 实例化 `MemUtils.h:221–225`：M001 标量、M002 数组分别转 WPFAlloc，固定 ProcessHeap 与本类计量键，不要求清零、不转换返回；M003 标量、M004 数组分别转 WPFFree。原版搜索命中 `clientchannel.h:202` 的内嵌成员，不是本类堆运算符消费，未定位明确调用。候选沿 B01 的托管字典，不见对应的类级包装。判据：分别核标量/数组尺寸、失败返回和释放域、地址，数组额外布局与计量绑定待证。

<a id="q22-b08"></a>
## B08 · 放置分配与清理

F040:36 / `MemUtils.h:226–227`：M005 直接返回调用方地址，不分配或清零；尺寸不参与结果。M006 匹配放置 delete，忽略第二指针，第一指针交 ProcessHeap 的 WPFFree，不代替成功构造后的析构。B07 搜索未定位本类放置调用，候选字典路径也非对应入口。判据：真实绑定时分别核同址、原缓冲不变和构造失败清理时的释放域与次数；实际调用与 ABI 待证。

<a id="q22-reconciliation"></a>
## 局部静态对账

[队列](../../plans/m02-composition/queue-001.md#L33)、[物理登记](../../inventory/m02-composition/files-001.md#L51)与[签名](../../checklists/m02-composition/methods-q22.md)对齐：F039 七个类外定义、F040 六个计量宏运算符，B01–B08 各签名均勾且链接组账。配对声明、PCH、布局/idxFree 支持与隐式成员不重计。`uce.vcxproj:75` 为静态条目，不代证实际绑定。主从表提交、锁和借用寿命、异常、计量及双架构 ABI 仍待正式验收；四格 NotRun，Stage3GlobalLocked。
