# A16-P34 流包装器接口查找

Owner `M10-S2-A16` · [领取](a16-p33-stream-lifetime.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p34-next)。仅 `A16:717`。

- 原 `core/api/exports.cpp:716–743`：空出参为 `E_INVALIDARG`；`IID_IStream`、`IID_IManagedStream` 分别写相应强转指针并回 `S_OK`；其他 IID 回 `E_NOINTERFACE`，本层不清槽、不 AddRef。`common/shared/milcom.cpp:63–102` 的外围内部查询负责 IUnknown 分支、成功 AddRef 与失败清槽；作为支持边，不另计数。
- 限深候选 `WpfGfxShape/Code/WpfGfxShape/Abi/ManagedStreamExports.cs:83–94`：把空出参、预清、三个 IID 判断、加引用及返回实例地址集中在一个 QueryInterface 槽。不能把候选公开槽直接与原内部查找的失败写槽或引用行为判为不一致。

`SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。实际 IID、指针身份与槽布局、客户端取接口后的引用配对及两架构绑定仍归原组；影响接口发现及生命周期。另领按实际流对象和调用者核同层合同。+0／+1，A16 **57／37**、M10 **353／333**；正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P35：仅 `:746`、`:756`、`:768`、`:777` 流回调读、定位、状态、写，核可选输出和回传。
