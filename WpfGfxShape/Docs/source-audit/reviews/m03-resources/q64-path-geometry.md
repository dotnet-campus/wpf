# M03/G/Q64 · PathGeometry

[物理](../../inventory/m03-resources/files-002.md#L59) · [组任务](../../checklists/m03-resources/checklist-004.md#q64-expansion)。核 F122:19–384、F123:19–87。

- [x] F122:M001 `CMilPathGeometryDuce::~CMilPathGeometryDuce()`（25–28）：委派生成解绑。
- [x] F122:M002 `HRESULT CMilPathGeometryDuce::GetShapeDataCore(__deref_out_ecount(1) IShapeData **ppShapeData)`（40–72）：无数据借出空形状；否则取矩阵后用借用缓冲更新内嵌路径视图并返借用指针。矩阵失败不写输出。
- [x] F122:M003 `HRESULT CMilPathGeometryDuce::Create(__in_ecount(1) CMilTransformDuce *pTransform, MilFillMode::Enum fillRule, UINT32 cbFiguresSize, __in_bcount(cbFiguresSize) MilPathGeometry *pFiguresData, __deref_out CMilPathGeometryDuce **ppPathGeometry)`（79–103）：分配/AddRef，初始化成功才移交对象，失败释放局部对象而不预清输出槽。
- [x] F122:M004 `HRESULT CMilPathGeometryDuce::Initialize(__in_ecount(1) CMilTransformDuce *pTransform, MilFillMode::Enum fillRule, UINT32 cbFiguresSize, __in_bcount(cbFiguresSize) MilPathGeometry *pFiguresData)`（112–137）：先登记 transform，再接管缓冲，校验成功才置 dirty。失败时是否已接管取决于失败阶段；应同 Q40 的调用方转移与析构对账。
- [x] F122:M005 `inline HRESULT IncrementPolySegment(__inout_ecount(1) BYTE *&pFigureData, __inout_ecount(1) size_t &nBytesLeft)`（139–161）：非成员；检查点数乘法、加法及剩余长度后才推进，失败保留游标；调用前须已有可读 poly 头。
- [x] F122:M006 `HRESULT CMilPathGeometryDuce::ProcessUpdateCore()`（165–169）：只委派校验并透传；不是生成入口。
- [x] F122:M007 `HRESULT CMilPathGeometryDuce::ValidateData()`（171–384）：遍历图形/段，核反向偏移、定长项及 poly 点数分组、末段偏移、段数和剩余；region 只接受三点 PolyLine。空/短头与 poly 头读取前提，以及数据未验的头部字段与下游行为保留待证，不认定完整验证或与候选等价。
- [x] F123:M007 `CMilPathGeometryDuce(__in_ecount(1) CComposition* pComposition)`（33–37）：仅转交 Geometry 基类。
- [x] F123:M008 `CMilPathGeometryDuce()`（41）：空本体，直接工厂随后初始化；不等同传 composition 重载。
- [x] F123:M009 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（52–55）：本类或基类。
- [x] F123:M001 `void* operator new(size_t cb)`：同堆零填充。
- [x] F123:M002 `void* operator new[](size_t cb)`：同堆零填充数组。
- [x] F123:M003 `void operator delete(void* pv)`：同堆释放。
- [x] F123:M004 `void operator delete[](void* pv)`：同堆数组释放。
- [x] F123:M005 `void* operator new(size_t cb, void* pv)`：清区间返原址。
- [x] F123:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放；六键均 F123:31 CLEAR，共享限定见 Q40。

S01/F122：PCH、计量、MAX_POINT_DATA_SIZE 定义；S02/F123：计量 extern、友元、声明、本地视图及生成字段。F123:57–67 回接 [Q51 M137–M139](q51-combined-path-solid.md)，不重审或重计。候选沿 Q51 路径 ABI 与 Q65/M04 消费核校验阶段、空路径与失败所有权。新增 16 定义（15 成员、1 非成员）、2 支持片；显式本体完成，正式门未勾，四格 NotRun，Stage3GlobalLocked。
