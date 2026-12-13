# A05-P11 工厂入口：单签名有限静态审查

Owner `M10-S2-A05` · [范围](a05-p10-tail-location.md#next-scope) · [签名账](checklist-001.md#a05-task) · [权威账](index.md#a05-local) · [动态](../../reviews/m01-av/index.md#m10-a05-p11-next)。

<a id="evidence"></a>

- 原键 `A05a:29`：`HRESULT WINAPI MILCreateFactory(__deref_out_ecount(1) IMILCoreFactory **ppIFactory, UINT SDKVersion)`。复核 :29–65：空输出先走 `E_INVALIDARG`，随后检查 `MIL_SDK_VERSION`（不符记录 `APIError` 并走 `WGXERR_UNSUPPORTEDVERSION`）；创建成功才写输出并置空本地指针，清理只处理仍持有的本地引用。未见失败预清输出。:39–40 明写此入口不用 `API_ENTRY`；不据注释推导整个初始化合同。:75–97 的直接回链先分配、加引用、`Init`，成功转移、失败走清理；本包不结转 `A05a:75`。
- 候选仅核 K1 `Abi/BitmapRenderTargetExports.cs:9–43,62–76,127–161`。同名 `UnmanagedCallersOnly` 声明 Stdcall，空输出和版本失败均先返回，检查常量 `0x200184C0`，分配零填充对象后设工厂表及引用数 1，再写输出；捕获 `OutOfMemoryException` 映射到 `0x8007000E`。工厂表前 3 槽连到 Query/AddRef/Release，工厂分支接受 IUnknown／FactoryId，成功返回本体并加引用，归零释放对象。Query 自身预清输出不等于创建入口预清。候选入口未见原 `Init` 回链；只比较所读入口，不判缺实现或完整等价。

<a id="a05-ne01"></a>

**A05-NE01 验收待证，owner M10-S2-A05：** 需原常量与 `IFC`/`RRETURN` 有效展开、原导出与消费者绑定、两架构输出布局与 IUnknown 身份、初始化失败及寿命的对应证据。候选属性、数值和表只证明文本现场，不证明有效二进制 binding。先回查实际声明与构建/消费接线；运行取证须另行授权。A04-NE01 不迁移、不关闭。

本键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`；**+0 定位／+1 有限静态 Reviewed**。A05 `PendingExpansion`、正式方法分母 `Unknown / MethodInventoryIncomplete`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继：有限审查 `A05a:75,106,122,138` 的分配／构造／初始化／销毁，限 A05a:75–157、A05b:26–39,111–136；K1 仅工厂构造和释放回链，P11 入口不重计。外部设备管理器和共享宏仅标待证。
