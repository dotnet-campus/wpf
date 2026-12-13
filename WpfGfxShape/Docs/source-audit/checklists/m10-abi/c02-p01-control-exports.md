# C02-P01 control DLL 四个平面出口

Owner `M10-S2-C02` · [领取](c01-p01-control-entry.md#next) · [物理键](../../inventory/m10-abi/files-002.md#L14) · [原队列](../../plans/m10-abi/queue-001.md#L36) · [原账](checklist-002.md#c02-task) · [权威账](index.md#c02-local) · [动态](../../reviews/m01-av/index.md#m10-c02-p01-next)。实读 `core/control/dll/exports.cpp:1–77` 至 EOF；四个 `WINAPI` 定义，无本地条件定义，PCH 属 C07。

| 原签名键（省略 SAL） | 本地参数、返回与写入边 | 直接下游（C09，不计方法） |
|---|---|---|
| `C02:17` `HRESULT WINAPI MediaControl_CanAttach(PCWSTR, BOOL*)` | 两参数任一为空走 `E_INVALIDARG`、不写 out；通过检查后写查询结果，返回 `S_OK`。 | `util/control.cpp:426` `CMediaControl::CanAttach` |
| `C02:35` `HRESULT WINAPI MediaControl_Attach(PCWSTR, void**)` | 仅在本层拒绝空 out；名称转发给下游；下游成功后把对象指针写给调用者，失败路径不写调用者 out。 | `util/control.cpp:261` `CMediaControl::Attach` |
| `C02:55` `void WINAPI MediaControl_Release(void*)` | 将指针转换为 `CMediaControl*` 并 `delete`，无返回值；它与 Attach 交出的对象配对，不用于释放数据指针。 | `util/control.cpp:296` 析构 |
| `C02:60` `HRESULT WINAPI MediaControl_GetDataPtr(void*, void**)` | 空对象或空 out 走 `E_INVALIDARG`；否则写下游返回指针并返回 `S_OK`，本层不另验返回指针是否为空，也不转移所有权。 | `util/control.cpp:310` `CMediaControl::GetDataPtr` |

`milctrl.def:10–13` 四名字对应上述定义，正式出口声明归 C04。`exports.cs:91–117,141–143` 仅作消费者回链：Attach 为 `out SafeHandle`，`ReleaseHandle` 调 Release，GetDataPtr 为 `out IntPtr`；映射结构、指针有效期及竞态归 C03/C09。`WpfGfxShape/Code` 以四个精确名称及 `CMediaControl` 搜索无命中；不认定缺实现。实际 PE/调用绑定、ABI 布局、失败与生命周期等价待证。

四项均 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`；方法 +4／+4，C02 **4／4**，M10 **368／368**。C02 保持 `PendingExpansion`；正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C03-P01：按[原队列 C03](../../plans/m10-abi/queue-001.md#L37)先盘 `exports.cs` 的四个导入、SafeHandle 与附着构造的限批边；结构与其他方法按后续窗口拆分，不重复 C02。
