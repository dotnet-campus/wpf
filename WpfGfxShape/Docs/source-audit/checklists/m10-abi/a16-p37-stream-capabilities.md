# A16-P37 流锁区、克隆与能力查询

Owner `M10-S2-A16` · [领取](a16-p36-stream-mutate.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p37-next)。仅 `:826`、`:836`、`:846`、`:854`、`:862`。

原 `core/api/exports.cpp:825–867`：LockRegion/UnlockRegion 原样传偏移、长度与类型，不自算区间；Clone 原样传接口双指针，不在本层预清或增引用；CanWrite/CanSeek 原样传 `BOOL*`，不归一化或预清。均传成员描述符地址及回传 HRESULT。

限深候选 `WpfGfxShape/Code/WpfGfxShape/Abi/ManagedStreamExports.cs:164–175,182–199`：相应槽形态使用 `ulong`、`uint`、`nint*` 或 `int*`，原样传参数并捕获异常返回 `Unexpected`。

五键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。实际锁定/解锁、克隆身份和引用、能力值及槽绑定留原组；另领从实际回调与消费方核取。+0／+5，A16 **57／50**、M10 **353／346**；正式门与分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P38：`:873` 创建描述符流与 `:917` 公开 IStream 写出口，不重计流成员。
