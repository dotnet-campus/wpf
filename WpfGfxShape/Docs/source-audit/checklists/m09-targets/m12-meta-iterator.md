# M09／M12 — `CMetaIterator` 普通图形分派与借用寿命

<a id="m12-iterator-evidence"></a>

唯一串行、有限静态整类。原根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/`；[物理键](../../inventory/m09-targets/files-001.md#L41-L42) M12a=`metaiterator.cpp:1–269`，M12b=`metaiterator.h:1–105`。两窗共七个本地显式定义；以 fileId＋定义起始行定位，签名下列分别记键。b26–46、b49、b53–55 的声明配对不另计；a23 PCH 与 `precomp.hpp:57` 回含只作文本支持，b58 布尔成员不是方法且推进不读它。不补计隐式特殊成员；a34/a111 的 `DBG_ANALYSIS` 条件在同一物理定义内部，不拆成两套定义，有效配置未证。

### 首项、读取与推进（3 键）

- [x] `M12a:34` `CMetaIterator::CMetaIterator(MetaData *, UINT, UINT, bool, CDisplaySet const *, CAliasedClip *, CMilRectF const **, CMultiOutSpaceMatrix<CoordinateSpace::LocalRendering> *, CContextState *, IWGXBitmapSource **)`（a34–98 ↔ b26–37）：槽表、计数、首个启用索引、上下文及显示集合取调用方输入；无空集合探测，不接管这些借用。启用及索引范围由断言表达，断言不是运行时拒绝合同；独立矩阵／裁剪与上下文的互斥同理。有偏移时矩阵取显式矩阵，或从上下文选 3D 投影修饰／2D WorldToDevice；裁剪取上下文或显式裁剪。边界、位图调整器独立接参。无偏移时不做矩阵数值偏移，`DBG_ANALYSIS` 下有矩阵则切换 PageInPixels→Device 标记。
- [x] `M12b:47` `UINT CMetaIterator::CurrentRT() const`（b47）：直接读当前索引，既不检测启用也不推进或转移引用；实用于 `metart.cpp:424–433` 将本次绘制结果关联回同一槽。推进返回 false 后不再把该值当有效槽。
- [x] `M12b:92` `bool CMetaIterator::MoreIterationsNeeded()`（b92–102）：先增索引，再在范围内跳过禁用槽，返回是否仍在范围内；最后一个启用槽之后可经过禁用尾部到上界。不是纯查询，不处理首次选槽，不重置游标、不发布目标。正常调用方在首次使用之后推进，到 false 即停止；不承诺对画图期间外部槽变更提供快照。

### 准备、设备分派与退场（4 键）

- [x] `M12a:132` `HRESULT CMetaIterator::PrepareForIteration()`（a132–176 ↔ b41）：按变换、边界、裁剪、位图建立图元级调整；边界记录布尔条件，其余不需要调整时清对应指针。任一 HRESULT 步骤失败即经 Cleanup 返回，不继续后续准备；局部已完成操作不是事务，本体不重建初态。正常顺序为准备一次，随后按槽分派。
- [x] `M12a:188` `HRESULT CMetaIterator::SetupForNextInternalRT(IRenderTargetInternal **)`（a188–208 ↔ b43–45）：使用已经选中的索引，不推进；启用与范围由断言表达。先完成该槽调整，成功才写 `pInternalRT`；失败不会清空或写新输出。返回的是 NoAddRef 借用，不额外持有或交接引用，亦不做槽指针有效性探测。
- [x] `M12a:220` `HRESULT CMetaIterator::BeginDeviceAdjust(UINT)`（a220–266 ↔ b53–55）：依次做变换、边界、裁剪、位图调整，最后才更新可选上下文的显示设置。前面任一 HRESULT 失败会跳过余项及显示设置；无每槽回滚。边界步骤为 void；`core/api/api_rendercontext.h:211–224` 表明上下文可替换它自己的显示集合引用并缓存该槽设置，不是迭代器持有显示集合，也不是退出时恢复的显示设置。
- [x] `M12a:111` `CMetaIterator::~CMetaIterator()`（a111–119 ↔ b39）：析构体只有 `DBG_ANALYSIS` 下的 Device→PageInPixels 标记恢复。退出作用域时，成员析构按逆序清理而不是释放 NoAddRef 目标；变换、裁剪、位图均走各自 `EndPrimitiveAdjust`，由基类标志决定是否执行恢复。边界调整器不同：它可能借出指向成员矩形的指针，析构空体，不回填指针；使用须限定在迭代器寿命内。

### 直接支持与边界（不重计）

- `metart.h:281–295` 的首项扫描在没有启用槽（含空集合）时返回 FALSE；`metart.cpp:381–442` 的 `Clear` 因而不构造迭代器、不给子目标调用，保留初始成功状态。命中时栈上构造，准备后 `do…while`，每次设置借用输出再同步调用；`IFC` 退出到外层 Cleanup 会离开该作用域。`metart.cpp:1132–1205` 的 `BeginLayer` 可见局部边界指针在迭代器存活时解引用，成功索引仅在子目标开始成功后保存。以上是代表调用边，不是 M13 定义审查或全调用者证明。
- `metart.cpp:134–141` 由聚合目标析构释放槽引用及显示集合；迭代器两处借用与该释放边界分离。`metaadjusttransforms.h:131–134`、`metaadjustaliasedclip.h:96–99`、`metaadjustbitmapsource.h:97–100,161–207`、`metaadjustobject.h:172–184` 证实各成员退出路径，其中位图取得槽源后交换引用、结束时归还原源；`MetaAdjustBounds.h:73–96,107–109,135–166` 证实边界指针和成员矩形的作用域限制。迭代器本体未见锁；不从同步调用样例推出完整线程、设备失效或重入保证。

<a id="m12-ne01"></a>

- [ ] **M12-NE01（owner=M09／M12）**：上列 `source=SourceLocated`、`review=Reviewed`（仅原生有限静态），共同 `mapping=NeedsEvidence`、`finding=NeedsEvidence`（验收缺口，非已确认缺陷）。[C7](../../plans/m09-targets/mapping.md) 仅定位邻近 ABI 文件；本轮在 `WpfGfxShape/Code` 查 `CMetaIterator|FindFirstEnabledRT|SetupForNextInternalRT` 无同名文本，不说明候选没有分散实现。待授权后从 C7 生产绘制入口核对首项／禁用尾项、目标借用期间的持有者及失效边界、调整失败与退场（含显示缓存与边界借用），并核 `DBG_ANALYSIS`／PCH 有效绑定与双架构兼容验收。不升 `CandidateMapped`、`Confirmed` 或 `NotImplemented`。

四格 `NotRun`（x86/x64 Managed、x86/x64 Native），`Stage3=GlobalLocked`；仅文档修改，未执行、未委派。完整方法分母及所有正式父门不因七个显式键清零而变化。
