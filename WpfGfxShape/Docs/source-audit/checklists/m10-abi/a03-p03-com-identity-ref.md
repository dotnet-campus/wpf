# M10／A／A03-P03 `CMILBrushSolid` COM 身份与引用

<a id="a03-p03-evidence"></a>

唯一 owner `M10-S2-A03`。[首片盘点](a03-solid-inventory.md#a03-solid-inventory) · [原签名账](checklist-001.md#a03-p03-com-identity-ref) · [M10 权威账](index.md#a03-local) · [唯一动态续接](../../reviews/m01-av/index.md#m10-a03-solid-next)。仅核 `core/api/api_brush.cpp`（A03a）`:131–149` 和 `core/api/api_brush.h`（A03b）`:63` 展开的三条 COM 签名。原生路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`。原键按物理路径、限定签名和局部条件保留；`A03b:63` 是调用点，不是单一方法键。排除 `A03b:59` 六个分配键、P01／P02 和原组余窗；共享被调体、已审签名及配对声明只作支持，净增定位 0。

## 逐签名证据

<a id="a03-p03-find-interface"></a>

- **`A03a:131`** `HRESULT CMILBrushSolid::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)`。`:135–148` 从 `S_OK` 开始，空输出位置经 `MIL_THR(E_INVALIDARG)` 写入 `hr`，跳过基类；非空则限定调用 `CMILObject::HrFindInterface`。基类 `core/api/api_base.cpp:39–52` 对有效输出位置统一返回 `E_NOINTERFACE`，不按 IID 交付接口。此辅助方法不写输出、不加引用；失败清空是对外查询的职责。`A03b:63` 经 `api_base.h:48` 只生成配对声明，不再计一体。

<a id="a03-p03-addref"></a>

- **`A03b:63`** `ULONG STDMETHODCALLTYPE CMILBrushSolid::AddRef(void)`。`common/shared/milcom.h:54` 直接返回 `InternalAddRef()`；`milcom.cpp:20–23,29–40` 表明共享计数从零开始，原子递增并返回新值，本类包装无独立计数。堆创建的第一次持有是 `A03a:53–62` 成功分配后的显式 `AddRef`，只回链 [P01](a03-p01-create-lifetime.md#a03-p01-evidence)；负计数诊断不提供对失效指针的保护合同。

<a id="a03-p03-release"></a>

- **`A03b:63`** `ULONG STDMETHODCALLTYPE CMILBrushSolid::Release(void)`。`milcom.h:55` 直接返回 `InternalRelease()`；`milcom.cpp:42–61` 在有效持有路径原子递减，非末次返回剩余值；归零时将对象内计数再减到负值作诊断标记，经虚析构 `delete this`，最终返回局部保存的零。虚析构见 `milcom.h:33`、`A03b:56`；本结论不提前审核分配宏或将诊断断言当作零引用误用的错误返回。

<a id="a03-p03-query-interface"></a>

- **`A03b:63`** `HRESULT STDMETHODCALLTYPE CMILBrushSolid::QueryInterface(REFIID riid, void **ppvObject)`。`milcom.h:56–57` 转给 `InternalQueryInterface`。`A03b:32–34` → `api_base.h:24–25` → `milcom.h:24` 给出 `CMILObject`／`CMILCOMBase` 的身份链。`milcom.cpp:63–102`：空输出位置返回 `E_INVALIDARG`；非空且 `IID_IUnknown` 返回该基类的 `static_cast<IUnknown*>(this)` 和 `S_OK`，不经查找；其他 IID 虚派发至本类查找，返回 `E_NOINTERFACE` 并清空有效输出槽。成功由共享层对**返回的接口**调用一次虚 `AddRef`，对普通 `CMILBrushSolid` 取得一个由调用方负责释放的引用；失败不转移引用。不从这个文本转换推出对象偏移或 vtable 布局。

## 宏分支与支持边界

- `A03b:63` → `core/api/api_base.h:45–48` 的 `DECLARE_MIL_OBJECT` → `common/shared/milcom.h:53–57` 的 `DECLARE_COM_BASE`。本地三宏体和一显式体均无独立 `DBG` 等条件；`STDMETHOD`／`STDMETHOD_` 沿用原账签名拼写，未验证有效 SDK 展开或调用约定。[A01 身份](a01-interface-identity.md#a01-identity-evidence)与[寿命](a01-com-lifetime.md#a01-com-lifetime-evidence)为共享边，不重计。
- `shared/util/UtilLib/instrumentationapi.h:32–44` 经 `ASSIGN_HR_PREFASTOKAY` 先写 `hr`；`shared/inc/AvalonDebugP.h:760–786` 的 `DBG == 1` 分支还调用 `TraceHR`，另一分支直接赋值；`Instrumentation.h:181–200` 按失败触发检查，不改调用方局部 `hr`。`AvalonDebugP.h:403–446,473–495,505–538`：`FreRIPW` 在 `ANALYSIS` 下展开为退出，非分析下走诊断，`NT_FREASSERT && 0` 不可达；`AssertConstMsgW` 在 `ANALYSIS` 下是分析假定，非分析的 `!DBG && !RETAILDEBUGLIB` 下为空，其余非分析配置转发诊断断言。差异属诊断，不是四键的独立定义或有效生产配置证明。
- 不把普通对象的释放规则套到 [A01 局部模板](a01-com-lifetime.md#a01-local-template-evidence)：`api_base.h:113–133` 的覆盖固定返回 1，只在 `DBG` 跟踪局部引用；`:135–164` 仅 `DBG` 覆盖查询与查找，断言并置空输出、返回 `E_FAIL`。这是已审支持边，不领取实例或扩大本包。

## 限深候选与保留项

- 仅看 [K0／K3](../../plans/m10-abi/mapping.md#L11-L14) 的生产候选 `Abi/ComIdentityExports.cs:11–23` 与 `Abi/NativeImmediateSolidRealization.cs:158–185,205–213,230–236,244–256`（相对 `WpfGfxShape/Code/WpfGfxShape/`）。K0 导出按对象槽转发，不建立对象身份或寿命绑定；K3 的计数和归零销毁位于 realizer owner，不能拿来证明其返回的内嵌 solid 视图可独立持有。
- K3 solid 表槽 0 的 `QueryBrush`：空输出或空 IID 指针返回 `E_POINTER`，有输出槽时先清空；非 `IUnknown` IID 返回 `E_NOINTERFACE`，匹配则返回 `self`，没有加引用。槽 1／2 固定返回 1，不管理 owner 寿命。空输出 HRESULT 和成功引用交接与普通 A03 对象不同；原 `REFIID` 不提供可空 IID 指针合同。这个借用视图没有显示本类 `HrFindInterface` 的直接绑定，不能推出整个生产路径缺实现、等价或故障。

<a id="a03-p03-ne01"></a>

四个原键均为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`，只表示上列有限静态证据。候选生产对象身份、首末持有、有效宏／SDK、布局及 x86/x64 ABI 留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)；日后获授权方沿实际生产者、查询返回接口与释放调用核实，不关闭、不另派。`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。
