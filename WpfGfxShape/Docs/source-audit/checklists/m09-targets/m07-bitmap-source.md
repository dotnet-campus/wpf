# M09／M07：CAdjustBitmapSource 整类（有限静态）

[组内签名](checklist-001.md#m07-bitmap-source-reviewed) · [权威账](index.md#m07-local) · [原队列 G／C5/C1](../../plans/m09-targets/queue-001.md#L25) · [物理键](../../inventory/m09-targets/files-001.md#L35)

<a id="m07-bitmap-source-evidence"></a>
## 整类边界与逐定义证据

原 owner=M09／M07。核 `core/meta/metaadjustbitmapsource.h:1–241`：一个类、七个本地显式定义，无自由函数、嵌套类型、本地显式模板实例或额外可执行宏定义。未见既有独立 methodId，按 `M07`＋定义起行去重；37–49、59–60 的同文件声明不计，前五项的 `MIL_FORCEINLINE` 在配对声明上。`DBG` 控制诊断字段、构造中的诊断初始化和最后两个定义；构造只计一次。隐式、继承和包含者不另计。

- `M07:76` `CAdjustBitmapSource::CAdjustBitmapSource(__in_ecount_opt(1) IWGXBitmapSource **ppIBitmapSource)`（76–86）：借用可空的调用方指针槽地址，不读写槽内值，不为位图加引用；初始化 `m_pMetaBitmapRT` 为 NULL，`DBG` 另置无引用诊断快照为 NULL。
- `M07:97` `CAdjustBitmapSource::~CAdjustBitmapSource()`（97–102）：调用基类 `EndPrimitiveAdjust()`；只有恢复标志已设才触发恢复，随后断言缓存的 meta 引用已清。析构不拥有槽地址。
- `M07:113` `HRESULT CAdjustBitmapSource::BeginPrimitiveAdjustInternal(__out_ecount(1) bool *pfRequiresAdjustment)`（113–149）：初始 `S_OK`，若槽地址为空或槽值为空则不查询；正常初始状态下写 `false`。非空槽值仅查询 `IID_CMetaBitmapRenderTarget`；失败先清成员，普通位图的 `E_NOINTERFACE` 归一为 `S_OK` 并写 `false`，槽仍原样；其他失败经 `IFC` 出口传播，不写布尔出参。成功且取得非空 meta 引用才写 `true`，本步不替换槽值；布尔出参须有效。
- `M07:161` `HRESULT CAdjustBitmapSource::BeginDeviceAdjustInternal(__in_ecount(idx+1) MetaData *prgMetaData, UINT idx)`（161–188）：不使用入参元数据数组；从保存的 meta 源自己的 `m_rgMetaData` 以当前索引取 `uIndexOfRealRTBitmap`，再从映射项的 `pIRTBitmap` 获取设备位图源。映射项启用与非空只作断言，依赖生产者和调用方给出有效索引及子目标。`GetBitmapSource` 成功后才 `Release` 槽内当前引用，把返回引用移入槽并清临时指针，不额外 `AddRef`；失败原样传播、清理非空临时引用，不替换槽（若已经切换过，保留的是上一次成功的槽值）。下一次设备切换仍以保存的 meta 源求映射，不对当前槽值重新查询。
- `M07:199` `void CAdjustBitmapSource::EndPrimitiveAdjustInternal()`（199–207）：释放槽内当前引用（未切换时可能仍指向 meta 源），将保存的查询引用作为 `IWGXBitmapSource *` 转回槽，再清成员，不对保存引用二次释放。恢复依赖槽在整个 primitive 生命周期内保持有效；按位图源接口恢复，不靠诊断快照恢复地址。
- `M07:219` `void CAdjustBitmapSource::DbgSaveState()`（219–222，`#if DBG`）：只记录槽内指针值，不取得引用或复制像素。
- `M07:233` `void CAdjustBitmapSource::DbgCheckState() const`（233–236，`#if DBG`）：比较快照与槽内指针并断言相等；不是位图内容、COM 引用计数或线程同步检查，不是发布路径错误返回。

## 直接支持边（保留原归属，不另结转）

- `core/meta/metaadjustobject.h:107–128,141–160,172–184`（M09／M09）成功且要求调整才设恢复标志；设备调整前查诊断态、成功后保存新快照；结束时按标志恢复并清标志。`core/meta/metaiterator.cpp:43–59,88–90,162–175,188–207,250–256`（M09／M12a）借用传入槽，不要求调整时清分派指针，有指针才按设备调用；设备调整成功才写出当前目标。`core/meta/metart.cpp:614–662`（M09／M13a）证明 `DrawBitmap` 向栈上迭代器借出本地参数槽 `&pIBitmap`，子目标消费当时的槽值，正常结束或 `IFC` 离开该作用域都析构迭代器；效果列表不是此槽替换的对象。此链证明作用域内顺序，不证明跨线程或 GPU 同步；本类未显式加锁、等待或复制像素。
- `core/meta/metabitmaprt.cpp:172–205,250–315`（M09／M11a）核私有 IID 识别及映射的自指／复用前项来源；`common/shared/milcom.cpp:63–102` 核共用内部 QI 的成功 `AddRef` 与失败清输出；`core/sw/swlib/swsurfrt.cpp:2169–2189` 核软件子目标成功返回带 `AddRef` 的位图源。仅用于确认查询、映射及引用移交合同，不推断所有子目标实现细节。

<a id="m07-ne01"></a>
## C5/C1 生产映射及兼容验收待证（owner=M09／M07）

在 `WpfGfxShape/Code/WpfGfxShape` 有界搜索 `MetaBitmap`、`uIndexOfRealRTBitmap`、`CAdjustBitmapSource` 未命中；实际核读 `Core/Direct3D9SurfaceRenderTarget.cs:986–1028` 的 `ProductionDrawBitmap` 转发单个位图源，以及 `Core/Direct3D9SoftwareRenderTargetBitmap.cs:51–68` 的软件位图源获取成功加引用。它们分别是绘制消费与引用取得邻边，不能证明生产入口是否执行同等的普通位图直通、按目标选择／共享子位图、失败保留与退出还原。`mapping=NeedsEvidence`，不因同名未命中判缺实现。

后续取证先确认实际 ABI 入口、生产分派和有效配置，再分别对照空槽／空源的成功跳过、普通位图 `E_NOINTERFACE` 后无替换且下游仍消费原源、其他查询失败的 HRESULT／不写出参、首个及后续设备取源失败时的槽值、共享索引、正常及提前退出的源身份和引用平衡；另核双架构接口布局与需要的设备寿命保证。以上是验收判据，不是已运行结果。组及三个子门、G／M09／全局正式门不动；`Confirmed`／`NotImplemented` 不增，四格 `NotRun`，`Stage3=GlobalLocked`。
