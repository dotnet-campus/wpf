# M10 C02 — control DLL 原生导出静态收口

[原账](checklist-002.md#c02-task) · [物理键](../../inventory/m10-abi/files-002.md#L14) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-c02-closeout-next)。

唯一原键 `core/control/dll/exports.cpp:1–77` 至 EOF；4 个既有 `WINAPI` 定义覆盖全部本地方法，不重计。[P01](c02-p01-control-exports.md) 保留参数、写入边、失败处理和配对释放的原签名证据；候选原搜索只回链其范围，不扩大为缺实现判断。本文件无配置分支，`:15` 直接包含 PCH；宏作用域和实际配置回链 [C07](c07-control-dll-pch-static-closure.md) 与 [C08](c08-control-common-static-closure.md)。

接口分层：真实导出名的源码声明归 [C04](c04-control-def-static-closure.md)，项目纳入归 [C06](c06-control-dll-project-static-closure.md)。Attach／Release 配对的是控制对象，GetDataPtr 返回借用的 payload，两者不能用同一释放协议；映射控制对象归 [C09](c09-control-util-static-closure.md)，`SafeHandle` 与导入归 [C03 原账](checklist-002.md#c03-task)。静态配对不证明真实封送或并发时借用仍有效。

<a id="c02-disposition"></a>
静态父项可勾：1 原键、4 个既有方法及上下游边界已处置。正式 `NeedsEvidence`：实际项目纳入、PE 及 x86/x64 调用约定、参数与 out 封送、失败及寿命等价与候选映射。方法 +0／+0，C02 **4／4**，M10 **562／562**；正式组门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。
