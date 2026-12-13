# A16-P33–P38、P44 托管流桥直接合同

Owner `M10-S2-A16` · [问题账](module-issue-reconciliation-a16-d07.md#a16-issues) · [DEF](d05-p07-buffer-stream-version.md) · [已有对象生产与释放](a16-p14-p15-com-object-delta.md)。范围限 `System.IO.Stream` 生产的描述符和其原/候选包装；外部 WIC 流不是此身份，公开写也可接外部 IStream。共 21 个既有键，不纳入 P39、P45–P46。

<a id="p33"></a>

**[P33](a16-p33-stream-lifetime.md) `:705/:711`。** `StreamAsIStream.cs:13–59,65–89,625–660` 用静态字段保活委托，逐项装入顺序结构，Normal `GCHandle` 根住包装对象；原 `exports.cpp:530–619,701–714` 与候选 `ManagedStreamExports.cs:12–28,65–109` 都把 14 个回调及指针宽尾部句柄复制进对象。末次释放触发 Dispose；这里的 `StaticDispose` 释放 GCHandle，不调用底层 `Stream.Dispose`。`IStreamFrom(Stream)` 的创建失败路径未见就地 Free，不以此断言所有异常路径都泄漏。候选 Release 用 `finally` 释放实例，未把 Dispose 异常映成 HRESULT；其他转发的 catch 也不能证明反向封送及目标提取的所有异常都被拦截。

<a id="p34"></a>
<a id="p44"></a>

**[P34](a16-p34-stream-query.md) `:717` 与 [P44](a16-p44-com-inline.md) `:628@54–56`。** 原局部查找只分 IStream、IManagedStream；公开 QueryInterface 的 IUnknown、失败清槽与成功 AddRef 由 `milcom.cpp:63–102` 完成；三条宏键分别对应公开 AddRef、Release、QI，不另计查找支持体。`InternalGUIDs.h:64–66` 的 IManagedStream GUID 与候选一致；`ManagedStreamExports.cs:39–59,83–109` 槽 0/1/2 合并公开查询/加减，三 IID 成功回同一地址再交查询引用，失败清有效槽，空输出 `E_INVALIDARG`，不能据此认证原两个 C++ 转型地址相同。原处置用删除前负计数哨兵，候选在零触发回调后释放；都不能据此认可回调期间重入。`BitmapEncoder.cs:346,450–453`、`BitmapDecoder.cs:1515–1538` 接收并释放的是调用者自有流引用，不替代每次 QI 所得引用的释放。

<a id="p35"></a>

**[P35](a16-p35-stream-io.md) `:746/:756/:768/:777`。** 候选槽 3/5/12/4 与原包直传一致，Seek/Write 各自为缺省输出补局部槽。`StreamAsIStream.cs:132–145,263–367,390–412,430–452,534–568`：Read 先清读量，可 `S_OK` 短读；Write 先清写量，底层成功才报全量；Seek 超 EOF 先设虚位置，后续读写/提交可实际扩长，非法 origin 无默认拒绝分支，失败不保证新位置被写；Stat 预置默认值，成功写流类型、长度、`grfLocksSupported=2`、空名称，不采用标志选择。Read 的 Span 构造与公共目标提取在实例方法异常转换之外，不能把包装器 `catch` 当 ABI 级防线。

<a id="p36"></a>

**[P36](a16-p36-stream-mutate.md) `:789/:804/:812/:820`。** 候选槽 7/6/8/9；CopyTo 两个计数缺省各用独立局部槽。`StreamAsIStream.cs:162–246,282–297,372–388`：CopyTo 分段读后直写目标，不取持久目标引用；先加源读量，短写径直接回写调用的 HRESULT，不把该次部分写入累加进写量，也无回滚；SetSize 是底层 SetLength，Commit 先 Flush 后实现虚位置（不使用 flags），Revert 在 Verify 成功后 `E_NOTIMPL`。封送的托管 `long` 与原 `ULARGE_INTEGER`／候选 `ulong` 不可直接作全值域一致结论。

<a id="p37"></a>

**[P37](a16-p37-stream-capabilities.md) `:826/:836/:846/:854/:862`。** 槽 10/11/13/14/15。`StreamAsIStream.cs:148–162,248–260,415–428,453–487` 的 Lock/Unlock/Clone 在 Verify 成功后返回 `E_NOTIMPL`，Clone 先写空、不生成引用；CanWrite/CanSeek 先写 false，再读底层能力，原为 `BOOL*`、候选为 `int*`、托管委托为 `out bool`。`Stat` 的锁支持字段不证明回调真加锁。

<a id="p38"></a>

**[P38](a16-p38-stream-exports.md) `:873/:917`。** `UnsafeNativeMethodsMilCoreApi.cs:53–54` 创建导入传 `ref StreamDescriptor`／`out IntPtr`；候选公开创建空参 `E_POINTER`，原 `E_INVALIDARG`，拒绝/分配失败没有源码预清。`StreamAsIStream.cs:227,665–666` CopyTo 通过 `LPArray` 加计数和 `out uint` 调公开写；公开出口空流 HRESULT 同样存在两侧差异，候选调用目标 vtable[4]，原虚调 Write，均不替换空的写量指针；只在本地流包装槽内才有缺省局部补槽，不能投射给外部目标。

**正式递延决定。** 另获授权后先冻结实际 x86/x64 导入与描述符布局、调用约定和有效封送。P33 观察创建失败、回调保活及末次关闭；P34 观察实际 IID 指针和查询引用；P44 另记录末次计数、重入、异常与释放顺序；P35 记录短读、定位失败、STATSTG、短写/哨兵；P36 记录部分复制、数据和计数、设长/提交后长度与回滚结果；P37 记录锁区、克隆槽及能力宽度；P38 捕获两个真实导出、边界 HRESULT 与外部目标槽。七原簇仍开放，只撤这 21 个键的直接静态余差，不新计方法、候选或问题；四格 `NotRun`，`Stage3=GlobalLocked`。
