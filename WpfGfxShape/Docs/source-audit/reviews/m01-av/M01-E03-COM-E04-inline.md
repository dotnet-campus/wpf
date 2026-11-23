# M01 E03 最后三个COM宏与E04唯一inline：四方法有限静态报告

S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；C=`WpfGfxShape/Code/WpfGfxShape/Core/Av/`。唯一串行，只读源码并写文档，无委派、终端、脚本、运行、源码修改或artifacts整理。四个原完整体及以下必要支持实际核读；每段独立，不以共享基类支持新增known。起点Reviewed681/known685，E03 13/16，E04 0/1。

## F035-M001 AddRef

完整签名`STDMETHODIMP_(ULONG) CMFMediaBuffer::AddRef(void)`；真实类内宏写法`STDMETHOD_(ULONG, AddRef)(void) {return InternalAddRef();}`，实例core/av/mediabuffer.h52，模板common/shared/milcom.h53–57完整读取。ULONG返回和COM调用约定保留，不是HRESULT方法；本体只返回基类计数操作结果，没有输出参数或失败HRESULT。
必要支持milcom.cpp20–40完整核读：基类构造m_cRef=0；InternalAddRef先在m_cRef<0时FreRIPW报告已释放对象，再return InterlockedIncrement(&m_cRef)。不能把这个诊断当作可恢复HRESULT，也不能由原子计数推导整个对象线程安全。mediabuffer.cpp29–56完整构造调用AddRef取得初始引用1，设备另由SetInterface保留。
局部candidate：C/IndependentMediaIdentity.cs915–918完整`private static uint AddRef(nint self)`以RegistryGate锁住注册表，存在则++_references，否则0。它是媒体identity而非已证的CMFMediaBuffer，锁/注册表与原对象内Interlocked计数不可直接等同。C/SystemVideoSample.cs10–20完整构造/Source/Acquire转发不增COM引用；不能以托管构造冒充AddRef。E03-F035-M001-N01归I001 NeedsEvidence：buffer身份、初值、借用转持有及关闭后调用合同待证；下一需绑定实际buffer生产者/消费者与IUnknown表。静态交付完整，非Equivalent/Confirmed/NotImplemented，不修复。

## F035-M002 Release

完整签名`STDMETHODIMP_(ULONG) CMFMediaBuffer::Release(void)`；原完整体`STDMETHOD_(ULONG,Release)(void) {return InternalRelease();}`，h52实例、milcom.h55模板；无HRESULT、输出或本地额外清理。milcom.cpp42–61完整InternalRelease先Assert计数>0，InterlockedDecrement返回ULONG cRef；仅cRef==0时再将成员m_cRef减至负值并delete this，最后return cRef。基类析构为virtual；mediabuffer.cpp63–78完整析构释放MF buffer、EVR加载引用、service/render device及D3D loader。非法重复Release不能从断言推导为安全幂等；派生最终清理仍须另证。
局部candidate：C/MediaFoundationSample.cs127–149完整Close先CheckThread，依次slot2释放sample/buffer并清字段，随后按_started执行MFShutdown并缓存HRESULT；168–169完整Table/Release表达式仅调用目标vtable slot2，不提供该目标计数实现。C/IndependentMediaIdentity.cs921–933完整Release在RegistryGate内查表/递减，零引用移除注册，锁外BeginClose(true)并启动FreeIdentityAsync后返回0；935–948完整异步释放等待Completion，记录异常后finally释放native identity。此关闭时序不同于原delete this立即进入虚析构，但owner尚未对应，不能判错或缺实现。E03-F035-M002-N01归I001 NeedsEvidence：最终buffer引用、派生清理、线程/在途操作与延后释放对应待证。Reviewed不等于验收，不修复。

## F035-M003 QueryInterface

完整签名`STDMETHODIMP CMFMediaBuffer::QueryInterface(REFIID riid, void **ppvObject)`；真实完整宏`STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject) { return InternalQueryInterface(riid, ppvObject); }`，h52实例、milcom.h56–57模板。milcom.cpp63–102完整基类体：hr初始E_INVALIDARG；ppvObject==NULL直接返回该值且不写输出；非空且IID_IUnknown则输出基类IUnknown子对象并S_OK，否则虚调用HrFindInterface；成功对实际输出接口调用AddRef，失败将*ppvObject=NULL，然后返回hr。不是本地统一E_POINTER，也不是成功仅加基类裸计数。riid为REFIID，未虚构可空GUID指针分支。
必要core/av/mediabuffer.cpp374–415完整HrFindInterface：IMFMediaBuffer、IMFGetService、IID_CMFMediaBuffer分别static_cast对应this；其他IID记录错误并E_NOINTERFACE，本体不AddRef。外层明确补足成功AddRef与失败清空，纠正此前M013外层待证中的这一有限事实；仍不关闭候选身份、派生覆写和ABI配置验收。
局部candidate：C/IndependentMediaIdentity.cs899–912完整Query先验证output、清零，再验证iid，随后RegistryGate内校验注册项，仅MediaId/UnknownId成功，++_references并输出self；无项ClosedError，未知IID为0x80004002。PointerError符号数值本轮未核，不擅填。C/SystemVideoSample.cs22–65完整Acquire仅以固定provider IID调用外部media slot0，失败原hr返回，成功空provider转换NoInterface；finally释放provider及临时renderer/source，它是调用方而非buffer QI实现。E03-F035-M003-N01归I001 NeedsEvidence：三个buffer IID、IUnknown规范身份/偏移、错误码与候选owner映射待证。非Equivalent/Confirmed/NotImplemented，不修复。

## F036-M001 GetContinuity

完整签名`inline LONG CMFMediaBuffer::GetContinuity(void) const`；core/av/mediabuffer.inl22–30原完整体为`inline LONG CMFMediaBuffer::GetContinuity(void) const { return m_continuity; }`。h114–118声明、h180包含关系及inl1–32全文核读。唯一动作返回LONG成员；没有HRESULT、输出参数、锁、递增、时间换算或AddRef。cpp29–56构造以传入LONG continuity初始化成员；本入口未体现更新，不能推断全库不写该字段或并发安全。
局部candidate：C/SystemVideoSample.cs10–17完整构造记录source和long Timestamp，Source只Volatile.Read(_source)，Timestamp为get-only属性；22–65完整Acquire由renderer slot3取得long timestamp及changed并组装sample。时间戳不是已证的LONG连续性代号，不能因都为整数即映射。限定Core/Av文本检索AddRef/Continuity/continuity未见continuity命中，非全库缺实现证据。E04-F036-M001-N01归同一I001 NeedsEvidence：连续性producer/consumer、复用/切换与候选generation身份待证，下一需按调用边取证，不在本轮扩审。唯一physical owner为E04/F036；不再计入E03 16方法或新增known。

## 有限结算与门

上述四段须全文回读后才登记Reviewed及签名框。仅新增Reviewed4：M01 Reviewed685/known685，E03 16/16，E04 1/1；本闭包17唯一physical owner不变，基类宏模板归共享支持不重计。完整模块/配置分母仍Unknown，known685不是全模块总分母。四个N01归I001 NeedsEvidence，Confirmed0；只补足原基类QI清输出/加引用事实，不等于候选映射验收。所有支持、配置、映射、问题验收、组及模块/全局父门保持Unknown且不勾。x86/x64/托管NotRun。Stage3GlobalLocked至全部13模块第二阶段全审完且另获授权，禁止修复。
下一真实queue组仅名字：E05 — hwmediabuffer.cpp / hwmediabuffer.h；不展开、不领取其方法。
