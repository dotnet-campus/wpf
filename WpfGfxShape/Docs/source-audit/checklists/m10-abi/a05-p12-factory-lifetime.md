# A05-P12 工厂分配、初始化及销毁：有限静态审查

Owner `M10-S2-A05` · [范围](a05-p11-create-factory.md#next-scope) · [签名账](checklist-001.md#a05-task) · [权威账](index.md#a05-local) · [动态](../../reviews/m01-av/index.md#m10-a05-p12-next)。

<a id="evidence"></a>

按已读 A05a:75–157、A05b:26–39,111–136 审四键；头声明及宏仅作支持，不重计。

| 键 | 有限静态所见 |
|---|---|
| `A05a:75` `HRESULT CMILFactory::Create(__deref_out_ecount(1) CMILFactory **ppFactory)` | `new` 后 `IFCOOM`、先 `AddRef` 再 `Init`；成功写出并清空本地，清理释放未移交引用。没有本体级输出预清或显式判空，入口 :29 的校验不代表其他调用者。分配宏和实际清理展开待证。 |
| `A05a:106` `CMILFactory::CMILFactory()` | 显式令显示集为空、最后更新结果为 `S_OK`；本体调用 `CD3DDeviceManager::Get` 后 `CAssertDllInUse::Enter`，不由这些名字推定同步或进程生存期保证。 |
| `A05a:122` `CMILFactory::~CMILFactory()` | 顺序释放显示集、`Leave`、设备管理器 `Release`；头声明为虚析构。此处未证明基类引用归零到析构的有效绑定。 |
| `A05a:138` `HRESULT CMILFactory::Init(void)` | `IFC(m_lock.Init())` 后断言显示集仍空，未在本体创建显示集；锁初始化失败如何触发全链回滚仍受宏与引用绑定制约。 |

K1 限已读 `Abi/BitmapRenderTargetExports.cs:17–43,62–76,147–161`：候选工厂入口分配清零对象并设表、引用数；归零时执行共享清理后释放内存。这些分支未见原构造与析构中的显示集、设备管理器、DLL-use 及独立锁初始化调用；只界定所见，不证明候选整体缺失。入口 `A05a:29` 不再计。

四键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`；**+0 定位／+4 有限静态 Reviewed**。分配、基类释放、设备管理器引用与锁失败支持链回挂 [A05-NE01](a05-p11-create-factory.md#a05-ne01)，未处置。A04-NE01、A05 `PendingExpansion`、完整方法分母 `Unknown / MethodInventoryIncomplete`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继：`A05a:166` 的 `HrFindInterface` 有限静态审查。限 A05a:166–190、A05b:26–39,121–122，K1 仅对照 `BitmapRenderTargetExports.cs:9–15,32–43,127–148` 的工厂 QI/引用边；原共享 COM 宏不展开为 A05 新键。
