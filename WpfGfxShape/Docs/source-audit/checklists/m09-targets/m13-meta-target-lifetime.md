# M09／M13 — `CMetaRenderTarget` 聚合目标创建与释放

<a id="m13-lifetime-evidence"></a>

唯一串行、有限静态生命周期包。原根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`；[物理键](../../inventory/m09-targets/files-001.md#L43-L44) M13a=`core/meta/metart.cpp`，M13b=`core/meta/metart.h`。按 fileId＋定义起始行计四键；b96–101、b175–182 是配对声明。b35–84 的槽结构和 b240–268 的成员是数据证据，不计方法。

### 构造、创建与释放（3 键）

- [x] `M13a:111` `CMetaRenderTarget::CMetaRenderTarget(MetaData *, UINT, CDisplaySet const *)`（a111–125 ↔ b96–100）：保存调用方提供的槽表地址、槽数和显示集合；偏移与有效边界累积标志初始为 false。槽数不超显示数是断言，不是运行时拒绝；显示集合必须有效，槽表须能容纳声明的元素。对显示集合 `AddRef`，清零整张槽表，不在此分配槽表或创建子目标。
- [x] `M13a:1040` `HRESULT CMetaRenderTarget::CreateRenderTargetBitmap(UINT, UINT, IntermediateRTUsage, MilRTInitialization::Flags, IMILRenderTargetBitmap **, DynArray<bool> const *)`（a1039–1098 ↔ b175–182）：先清空输出；没有显式显示掩码时直接借原槽表给 M11 工厂，有掩码时分配浅拷贝，只覆盖副本各槽的 `fEnable`，不改原表或为浅拷贝另增引用。掩码须覆盖槽数；本地未比较长度，子目标非空检查为断言。临时分配或工厂失败均经 Cleanup，输出仍为空；成功将工厂返回的一份引用交给输出，不另 `AddRef`。两条路径都到 Cleanup，释放的是临时缓冲，不逐项释放其中借来的指针。
- [x] `M13a:134` `CMetaRenderTarget::~CMetaRenderTarget()`（a134–141 ↔ b101）：按槽数遍历，不以 `fEnable` 作释放条件；逐个对非空 `pInternalRT` 调 `Release`，然后释放显示集合引用。`ReleaseInterfaceNoNULL` 跳过空值且不回写槽（`shared/util/UtilLib/UtilMisc.h:67–71`）。基类不释放槽表缓冲，也不清理派生类专用联合体字段；槽表存储须活到基类析构完成。

### 直接显示集合借用（1 键）

- [x] `M13b:103` `CDisplaySet const *CMetaRenderTarget::DisplaySet() const`（b103）：直接返回基类通过构造持有的集合，不增引用、不交接所有权。`desktoprt.cpp:236,289`、`desktoprt.h:92–95` 是即时读取例；不把借用推广为脱离聚合目标寿命仍有效。

### 直接支持（原 owner，不重计）

- [M11](checklist-001.md#m11-creation-reviewed)：`metabitmaprt.cpp:49–57,73–115,131–141` 表明槽表随派生对象尾部分配，工厂增引用后初始化，失败释放对象；`:154–160,309–355` 表明位图槽保存创建结果与 `QueryInterface` 获得的基类槽引用。派生析构先释放 `pIRTBitmap`，基类随后释放 `pInternalRT`；这不是对同一份引用重复释放。`metabitmaprt.h:55–57` 才是该对象缓冲的释放入口。
- `desktoprt.cpp:424–448,466–504`：桌面派生类传入自己的槽表；为写入基类槽的内部目标另增一份引用，派生析构释放软／硬件目标字段，非引用计数的 `pInternalRTHWND` 不在这两份释放内。`:1143–1161` 仅证明桌面包装器有到聚合创建的直接边，不纳入其分支审查。`core/common/Display.h:248`、`core/common/display.cpp:959–971` 证明显示集合独立计数，`Release` 不等同于立即销毁。
- [M12](m12-meta-iterator.md#m12-iterator-evidence) 的槽表、目标、显示集合借用边只作支持，不继承 `Reviewed`，不扩审绘制分派、层或 3D 扇出。启用槽查询也不在本包。

<a id="m13-ne01"></a>

- [ ] **M13-NE01（owner=M09／M13）**：四键 `source=SourceLocated`、`review=Reviewed`（仅原生有限静态）；`mapping=NeedsEvidence`、`finding=NeedsEvidence`（验收缺口，非已确认缺陷）。[C7／C0](../../plans/m09-targets/mapping.md#L9-L18) 仍只是邻近入口；本轮在 `WpfGfxShape/Code` 检索 `CMetaRenderTarget|CMetaBitmapRenderTarget` 无命中，不排除按合同分散实现。另行授权后从生产创建／销毁入口查槽表存储寿命、显示集合借用与持有、显式掩码约定、部分初始化失败回收及成功引用交接，再核有效配置和双架构兼容验收。M11、M12 待证留原 owner，不在此关闭。

仅改审计文档；四格 `NotRun`（x86/x64 Managed、x86/x64 Native），`Stage3=GlobalLocked`。完整方法分母未知；不关闭 M13、I、M09 及全局正式门。
