# M10／A01：常规 COM 引用与对象生灭（有限静态）

<a id="a01-com-lifetime-evidence"></a>

[原队列 A01](../../plans/m10-abi/queue-001.md#L12) · [原物理归属](../../inventory/m10-abi/files-001.md#L13-L14) · [逐签名账](checklist-001.md#a01-com-lifetime-reviewed) · [权威账](index.md#a01-local)

沿用 `M10-S2-A01`、`A01a`、`A01b` 及既有 `fileId:定义行` 键。本包只收 `CMILObject` 四个签名：[接口身份包](a01-interface-identity.md#a01-identity-evidence)的 `QueryInterface` 和 `HrFindInterface` 仅回链，不重审、不重计。实际核读 `core/api/api_base.cpp:22–33`、`core/api/api_base.h:24–43` 及下列支持窗口；原生相对路径以 `src/Microsoft.DotNet.Wpf/src/WpfGfx/` 为根。

| 原签名键（仅四个） | 正常合同与生灭边界 |
|---|---|
| `A01b:28` `ULONG STDMETHODCALLTYPE CMILObject::AddRef(void)` | `common/shared/milcom.h:53–57` 的类内宏转发直接返回 `InternalAddRef()`。`milcom.cpp:20–23,29–40`：共享基类初始计数为零；正常持有路径原子递增并返回新计数。包装层不另存计数、不返回 HRESULT。 |
| `A01b:28` `ULONG STDMETHODCALLTYPE CMILObject::Release(void)` | 同一宏调用点直接返回 `InternalRelease()`。`milcom.cpp:42–61`：对有效持有引用原子递减，非末次返回剩余计数；归零走 `delete this`，通过虚析构完成清理，返回局部保存的零。诊断不构成额外的对外错误返回合同。 |
| `A01a:22` `CMILObject::CMILObject(__in_ecount_opt(1) CMILFactory *pFactory)` | `api_base.cpp:22–28` 初始化 `m_pFactory`（头 `:42` 为常量指针成员）并调用 `CAssertDllInUse::Enter()`。本体只保存可空工厂地址，不取得工厂引用，也不为自身建立首个持有引用；具体创建方的首次持有契约未核。 |
| `A01a:30` `CMILObject::~CMILObject()` | `api_base.cpp:30–33` 本体只调用 `CAssertDllInUse::Leave()`；头 `:33` 声明为虚析构。本层不释放 `m_pFactory`，不代替派生类清理；`milcom.h:24–38`、`milcom.cpp:25–27` 的共享基类析构只作支持。 |

四个本地定义没有独立的条件编译分支。构析调用的 `core/common/AssertDllInUse.h:28–41` 在 `DBG` 下原子增减 DLL 活对象诊断计数，非 `DBG` 为空操作；它与对象 COM 引用计数不同，也不证明实际 DLL 卸载策略。只确认文本分支，未判定有效配置；共享宏模板、基类实现、诊断函数、配对声明及别类调用点均不单计。结论限于正常引用和生灭，不覆盖异常调用、派生类、创建工厂或并发使用的有效性。

## K0 转发证据与待证

- 原 `core/dll/wpfgfx.def:8–12`、`core/api/exports.cpp:15–29`：`MILAddRef`／`MILRelease` 将有效 `IUnknown*` 转交对象虚方法并转回 `ULONG`。托管消费边 `src/Microsoft.DotNet.Wpf/src/PresentationCore/System/Windows/Media/UnsafeNativeMethodsMilCoreApi.cs:502–522`：`AddRef` 两个句柄入口返回 `UInt32`，`Release` 声明返回 `int`，`ReleaseInterface` 明确忽略返回值并清本地指针。记录声明的有符号差异，不据此判定 ABI 失败或等价。
- 当前候选核读限于 `WpfGfxShape/Code/WpfGfxShape/Abi/ComIdentityExports.cs:11–15`：两个 `CallConvStdcall` 导出将指针转给 IUnknown 槽 1／2，并返回 `uint`。这支持对有效对象的转发形态；入口自身不实现对象计数、工厂指针保留或析构，也未定位承接这四项的实际生产对象。
- 四键均为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。关联既有 [A01-NE01](a01-interface-identity.md#a01-ne01)，不另造问题、不判 `NotImplemented`。待另行授权后核对象生产者到 IUnknown 实现的绑定、初次持有和末次释放的对象清理，再分别核有效配置与 x86/x64 导出及托管导入；否则不能确认生命周期或 ABI 等价。

本包交付时仅定位 `A01b:69–172` 的不同模板；后续有限静态证据见下锚。正式组及父门不勾；x86/x64 原生和托管四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a01-local-template-evidence"></a>

## 局部对象模板寿命与 COM 接口（有限静态）

原组 `M10-S2-A01`；[逐签名账](checklist-001.md#a01-local-template-reviewed) · [权威账](index.md#a01-local)。本批核读 `api_base.h:17–174`、`api_base.cpp:1–54` 和 `common/shared/milcom.h:24–57`（相对原生根）；只评模板定义与本组同合同尾项。`LocalMILObject<MILObject>` 继承模板参数 `MILObject`，不是以 `CMILObject` 为参数的某个实例。`A01b:54–66,74–79` 的合同是存储期主导销毁：对象用作局部变量或成员，引用不得越过对象寿命，`Release` 不承担销毁；基类须提供能处理无工厂关联的默认构造。模板不自行建立工厂关联。

| 原签名键（模板定义，不计实例） | 条件与职责 |
|---|---|
| `A01b:82` `LocalMILObject<MILObject>::LocalMILObject()` | 两分支均以 `MILObject()` 构造基部；仅 `DBG` 将独立诊断计数设为 1，不建立常规基类 COM 持有引用。 |
| `A01b:89` `LocalMILObject<MILObject>::~LocalMILObject()` | 显式体仅 `DBG`：析构时断言计数为 1，检查外部引用已归还；不靠该计数触发析构。非 `DBG` 无此显式体，按隐式析构规则处理，不另计方法。 |
| `A01b:113` `ULONG STDMETHODCALLTYPE LocalMILObject<MILObject>::AddRef(void) override` | 私有虚覆盖；两分支都返回固定 `1`。仅 `DBG` 非原子递增独立计数，不调用基类 `InternalAddRef`；返回值不是实际计数，也不延长存储期。 |
| `A01b:123` `ULONG STDMETHODCALLTYPE LocalMILObject<MILObject>::Release(void) override` | 私有虚覆盖；仅 `DBG` 先断言计数大于 1 再递减，两分支都返回固定 `1`，均不调用 `InternalRelease` 或删除对象。断言是诊断，不是错误返回合同。 |
| `A01b:143` `HRESULT STDMETHODCALLTYPE LocalMILObject<MILObject>::QueryInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` | 私有、仅 `DBG` 定义；不按 IID 交付接口。若断言后继续且输出位置有效，置空并走 `RRETURN(E_FAIL)`，不移交引用；本体不检查输出指针。非 `DBG` 不定义此成员，查找/虚分派由实际基类合同决定。 |
| `A01b:155` `HRESULT STDMETHODCALLTYPE LocalMILObject<MILObject>::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` | 私有、仅 `DBG` 定义；相同断言、有效输出置空及 `RRETURN(E_FAIL)` 路径，不查找接口或取得引用，也不检查输出指针。非 `DBG` 不定义此成员，不把调试拒绝行为推及基类。 |

`A01b:166–171` 的 `UINT m_uDbgRefCount` 仅 `DBG` 存在，不读写共享基类计数；诊断不提供跨线程生存期保证。`RRETURN` 可见支持文本 `shared/util/UtilLib/instrumentationapi.h:242–243`；仓内另有同名宏，未判定具体包含链、断言动作或有效配置。`STDMETHODCALLTYPE` 只按源码签名记录，不推布局、虚表或跨架构 ABI。

### 同合同声明与宏归属（支持，不增方法数）

- `A01b:105–107` 三个私有、两分支共有的支持声明：`__allocator __out_bcount(cb) void * operator new(size_t cb)`、`__allocator __out_bcount(cb) void * operator new[](size_t cb)`、`__out_bcount(cb) void * operator new(size_t cb, __out_bcount(cb) void * pv)`。A01 头／实现均无配对定义；在 `WpfGfx` 内按 `LocalMILObject<…>::operator new` 的文本形态检索亦无命中，非全配置或所有拼写证明。注释的意图是访问限制、以及通过访问检查后若需要未提供的定义则留待链接诊断；未实测。`:65–66,108` 只说明基类已有支持时可用 `CBufferDispenser`，模板不另声明 `operator delete`；不核实际分配路径、实例或调用者。
- `A01b:24–43` 的构造、虚析构与 `STDMETHOD(HrFindInterface)` 声明分别回挂 `A01a:22/30/39`；`:42` 是保存工厂地址的成员。`:28` 的 `DECLARE_COM_BASE` 是 `CMILObject` 既有三个转发键的调用点。`:45–48` 的 `DECLARE_MIL_OBJECT` 是 A01b 提供的包装宏：复用 `common/shared/milcom.h:53–57` 转发体，并添加 `HrFindInterface` 的 `STDMETHOD` 声明；宏定义处不是额外的类方法定义。直接消费点见 `api_brush.h:63`、`api_mesh3d.h:37`、`api_renderstate.h:109`、`api_shader.h:132`、`exports.cpp:628`（均相对 `core/api/`），只定位归属，展开与配对留各原组。`:17–18,174` 是头保护。声明、包装宏、共享定义和外组调用点均不重计。

六个显式定义为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`，仅有限静态。候选证据仍限既有 K0 导出转发窗口，不把转发当成模板或局部对象的对应实现。实际实例、调用/分配闭包、有效配置和 ABI 留 [A01-NE01](a01-interface-identity.md#a01-ne01) 原归属；若另行授权，再沿生产对象取证基类绑定、存储期／引用归还及分支绑定，再核跨架构合同。不判缺实现，不宣称组覆盖；四格 `NotRun`，`Stage3=GlobalLocked`。
