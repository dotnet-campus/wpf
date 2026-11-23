# M02-S2-Q09：连接生命周期签名与支持

[组清单](checklist-001.md#q09-expansion-next) · [原队列](../../plans/m02-composition/queue-001.md#L20) · [物理清单](../../inventory/m02-composition/files-001.md#L27) · [续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)

唯一 owner：M02 / A / Q09。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`；核读 `connection.cpp:1–498`、`connection.h:1–112`。F015 12 个类外定义；F016 12 个定义（6 分配宏 + 3 COM 宏 + 1 类内 + 2 自由函数）。F016 配对声明回连 F015，不重计；`SubmitBatch` 的基接口声明不计。类型作用域、参数和限定决定签名键；以下保留实现参数名（如 `CreateChannel` 的 `hChannelSource` 与声明 `hChannel` 同键）。无模板、lambda、额外匿名体或文件自有预处理条件；宏体及下游诊断配置另记。无 CandidateOnly；已展开，24/24 静态 Reviewed（F015 12/12，F016 12/12；仅方法静态完成）。

<a id="constructor-next"></a>

## B01 · 连接构造（静态已审）
- [x] **M02-F015-M001** `CMilConnection::CMilConnection()` · cpp:32–35，h:27 · [review](../../reviews/m02-composition/M02-F015-M001.md)。初值、双架构绑定及连接寿命仍待证。

<a id="connection-factory-next"></a>

## B02 · 连接工厂（独占，静态已审）
- [x] **M02-F015-M003** `static HRESULT CMilConnection::Create(__in MilMarshalType::Enum marshalType, __out CMilConnection** ppConnection)` · cpp:59–80，h:39–41 · [review](../../reviews/m02-composition/M02-F015-M003.md)。

<a id="client-transport-init-next"></a>

## B03 · 初始化（独占，静态已审）
- [x] **M02-F015-M004** `HRESULT CMilConnection::InitializeClientTransport(MilMarshalType::Enum marshalType)` · cpp:100–122，h:28 · [review](../../reviews/m02-composition/M02-F015-M004.md)。

<a id="marshal-handles-next"></a>

## B04 · 封送及句柄访问（静态已审）
- [x] **M02-F016-M010** `MilMarshalType::Enum CMilConnection::GetMarshalType() const` · h:55–58 · [review](../../reviews/m02-composition/M02-F016-M010-M012.md)。
- [x] **M02-F016-M011** `inline CMilConnection *HandleToPointer(HMIL_CONNECTION hTransport)` · h:102–105 · [review](../../reviews/m02-composition/M02-F016-M010-M012.md)。
- [x] **M02-F016-M012** `inline HMIL_CONNECTION PointerToHandle(__in_ecount_opt(1) CMilConnection *pTransport)` · h:107–110 · [review](../../reviews/m02-composition/M02-F016-M010-M012.md)。

<a id="connection-regular-allocation-next"></a>

## B05 · 常规分配/释放（静态已审）
- [x] **M02-F016-M001** `__allocator inline __bcount(cb) void * __cdecl CMilConnection::operator new(size_t cb)` · h:25，`MemUtils.h:230` · [review](../../reviews/m02-composition/M02-F016-M001-M004.md)。
- [x] **M02-F016-M002** `__allocator inline __bcount(cb) void * __cdecl CMilConnection::operator new[](size_t cb)` · h:25，`MemUtils.h:231` · [review](../../reviews/m02-composition/M02-F016-M001-M004.md)。
- [x] **M02-F016-M003** `inline void __cdecl CMilConnection::operator delete(void *pv)` · h:25，`MemUtils.h:232` · [review](../../reviews/m02-composition/M02-F016-M001-M004.md)。
- [x] **M02-F016-M004** `inline void __cdecl CMilConnection::operator delete[](void *pv)` · h:25，`MemUtils.h:233` · [review](../../reviews/m02-composition/M02-F016-M001-M004.md)。

<a id="connection-placement-next"></a>

## B06 · 定位分配/释放（静态已审）
- [x] **M02-F016-M005** `inline __bcount(cb) void * __cdecl CMilConnection::operator new(size_t cb, __bcount(cb) void *pv)` · h:25，`MemUtils.h:234` · [review](../../reviews/m02-composition/M02-F016-M005-M006.md)。
- [x] **M02-F016-M006** `inline void __cdecl CMilConnection::operator delete(void *pv, void*)` · h:25，`MemUtils.h:235` · [review](../../reviews/m02-composition/M02-F016-M005-M006.md)。

<a id="connection-com-ref-next"></a>

## B07 · COM 引用转发（静态已审）
- [x] **M02-F016-M007** `STDMETHOD_(ULONG, AddRef)(void)` · `CMilConnection::AddRef`，h:37，`milcom.h:54` · [review](../../reviews/m02-composition/M02-F016-M007-M008.md)。
- [x] **M02-F016-M008** `STDMETHOD_(ULONG, Release)(void)` · `CMilConnection::Release`，h:37，`milcom.h:55` · [review](../../reviews/m02-composition/M02-F016-M007-M008.md)。

<a id="connection-query-interface-next"></a>

## B08 · 接口查询（独占，静态已审）
- [x] **M02-F016-M009** `STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)` · `CMilConnection::QueryInterface`，h:37，`milcom.h:56–57` · [review](../../reviews/m02-composition/M02-F016-M009.md)。

<a id="create-channel-next"></a>

## B09 · 通道创建入口（独占，静态已审）
- [x] **M02-F015-M007** `HRESULT CMilConnection::CreateChannel(HMIL_CHANNEL hChannelSource, __out_ecount(1) CMilChannel **ppChannel)` · cpp:213–247，h:46–49 · [review](../../reviews/m02-composition/M02-F015-M007.md)。

<a id="create-channel-helper-next"></a>

## B10 · 通道创建辅助（独占，静态已审）
- [x] **M02-F015-M006** `HRESULT CMilConnection::CreateChannelHelper(HMIL_CHANNEL hChannel, HMIL_CHANNEL hChannelSource, __in_ecount(1) CLIENT_CHANNEL_HANDLE_ENTRY *pEntry, __out_ecount(1) CMilChannel **ppChannel)` · cpp:158–201，h:77–82 · [review](../../reviews/m02-composition/M02-F015-M006.md)。

<a id="synchronize-channel-next"></a>

## B11 · 同步刷新（独占，静态已审）
- [x] **M02-F015-M009** `HRESULT CMilConnection::SynchronizeChannel(HMIL_CHANNEL hChannel)` · cpp:307–372，h:53 · [review](../../reviews/m02-composition/M02-F015-M009.md)。

<a id="submit-present-next"></a>

## B12 · 提交与分区呈现（静态已审）
- [x] **M02-F015-M010** `HRESULT CMilConnection::SubmitBatch(__in CMilCommandBatch *pBatch) override` · cpp:385–397，h:60 · [review](../../reviews/m02-composition/M02-F015-M010-M012.md)。
- [x] **M02-F015-M012** `HRESULT CMilConnection::PresentAllPartitions()` · cpp:478–495，h:67；SameThread/其他运行分支 · [review](../../reviews/m02-composition/M02-F015-M010-M012.md)。

<a id="post-message-client-next"></a>

## B13 · 反向通知（独占，静态已审）
- [x] **M02-F015-M011** `HRESULT CMilConnection::PostMessageToClient(__in const MIL_MESSAGE *pNotification, HMIL_CHANNEL hChannel)` · cpp:417–468，h:62–65；zombie、flush reply、默认分支 · [review](../../reviews/m02-composition/M02-F015-M011.md)。

<a id="destroy-channel-next"></a>

## B14 · 通道销毁（独占，静态已审）
- [x] **M02-F015-M008** `HRESULT CMilConnection::DestroyChannel(HMIL_CHANNEL hChannel)` · cpp:261–293，h:51 · [review](../../reviews/m02-composition/M02-F015-M008.md)。

<a id="shutdown-transport-next"></a>

## B15 · 关闭传输（独占，静态已审）
- [x] **M02-F015-M005** `void CMilConnection::ShutdownClientTransport()` · cpp:135–145，h:44 · [review](../../reviews/m02-composition/M02-F015-M005.md)。

<a id="connection-destruction-next"></a>

## B16 · 连接析构（独占，静态已审）
- [x] **M02-F015-M002** `CMilConnection::~CMilConnection()` · cpp:47–50，h:31 · [review](../../reviews/m02-composition/M02-F015-M002.md)。

**已交付：[Q09 局部静态对账](../../reviews/m02-composition/q09-static-reconciliation.md)**；不替代正式验收。

<a id="pending-evidence"></a>

## 支持与映射（未验收）

- [ ] **F015:M002 析构。** [B16](../../reviews/m02-composition/M02-F015-M002.md) 已核 context 释放与末引用；回告排空、部分构造、实际槽及候选映射仍待证。

- [ ] **F015:M005 关闭传输。** [B15](../../reviews/m02-composition/M02-F015-M005.md) 已核忽略频道关闭 HRESULT 后释放 context；入口、部分失败与保活待证。

- [ ] **F015:M008 通道销毁。** [B14](../../reviews/m02-composition/M02-F015-M008.md) 已核退表与关闭；末引用、事件及异步失败待证。

- [ ] **F015:M011 反向通知。** [B13](../../reviews/m02-composition/M02-F015-M011.md) 已核分流与复制；布局、锁序和频道寿命待证。

- [ ] **F015:M010、M012 提交与分区呈现。** [B12](../../reviews/m02-composition/M02-F015-M010-M012.md) 已核批移交、根频道及重试；失败清理、根顺序、配置与映射待证。

- [ ] **F015:M009 同步刷新。** [B11](../../reviews/m02-composition/M02-F015-M009.md) 已核批提交和事件等待；断开竞争、事件保活、失败传递与候选 barrier 待证。

- [ ] **F015:M006 创建辅助。** [B10](../../reviews/m02-composition/M02-F015-M006.md) 已核两端建立与引用；部分打开/关闭失败、源频道寿命及登记竞态仍待证。

- [ ] **F015:M007 通道创建。** [B09](../../reviews/m02-composition/M02-F015-M007.md) 已核分槽与发布；事件失败、嵌套锁、句柄归属及异步登记/断开待证。

- [ ] **F016:M009 接口查询。** [B08](../../reviews/m02-composition/M02-F016-M009.md) 已核失败清槽、成功增持；双架构 ABI、IID 消费及末释放待证。

- [ ] **F016:M007–M008 COM 引用转发。** [B07](../../reviews/m02-composition/M02-F016-M007-M008.md) 已核零值销毁；双架构槽、断开/回调及最后频道寿命待证。

- [ ] **F016:M005–M006 定位分配/释放。** [B06](../../reviews/m02-composition/M02-F016-M005-M006.md) 已核外供存储与同堆释放；实际重载选择、存储来源和异常清理待证。

- [ ] **F016:M001–M004 常规分配/释放。** [B05](../../reviews/m02-composition/M02-F016-M001-M004.md) 已核连接实例；实际堆、数组重载、失败清理及双架构绑定待证。

- [ ] **F016:M010–M012 封送及句柄访问。** [B04](../../reviews/m02-composition/M02-F016-M010-M012.md) 已核封送字段与指针变换；双架构 ABI、身份失效、线程与末引用待证。

- [ ] **F015:M004 初始化。** [B03](../../reviews/m02-composition/M02-F015-M004.md) 已核初始化顺序；双架构、部分失败锁清理及 context/scheduler 寿命待证。

- [ ] **F015:M003 工厂。** [B02](../../reviews/m02-composition/M02-F015-M003.md) 已核输出与引用；双架构 ABI、失败清理、scheduler 寿命及身份映射待证。

- [ ] **F015:M001 构造。** [B01](../../reviews/m02-composition/M02-F015-M001.md) 已核清零与 COM 初值；成员构造、发布前失败、首引用与双架构仍待证。

- [ ] **编译/包含/计量。** `uce.vcxproj:62` 编译 F015；`connection.cpp:16 → precomp.hpp:87 → uce.h:35 → connection.h`。h:16 `MtExtern(CMilConnection)` 对 cpp:18 `MtDefine`；cpp:20 `ExternTag(tagMILConnection)` 供通道 TraceTag；不计方法。需核 tag 定义归属、双架构 PCH、项目求值、计量、断言和诊断配置。
- [ ] **宏、声明与数据。** `MemUtils.h:229–235,244` 和 `milcom.h:53–57` 是共享宏来源；生成的九个签名只在 F016 实例入账。h:18 前置类型、h:84–99 字段和基类属支持；h:71–75 `OnVersionReplyNotification` 在两文件无定义，列为声明待证（需有界核全仓定义与消费，不凭此判缺实现）。cpp:403 旧 `CMilTransport` 注释不另计；TS 情景注释不是编译分支。
- [ ] **依赖和映射。** 两文件的可执行内容已分类；Q10/Q27 保留为直接依赖，不展开。后续按签名记录候选、失败、锁、借用与寿命，确认实际配置与映射边界。四格 NotRun，Stage3GlobalLocked；Q09/A/M02/全局正式门均未勾。
