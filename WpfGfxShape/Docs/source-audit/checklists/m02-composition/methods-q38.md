# M02-S2-Q38：图形流资源 API

[组](checklist-002.md#q38-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L22) · [物理登记](../../inventory/m02-composition/files-002.md#L33) · [组账](../../reviews/m02-composition/q38-graphics-stream.md)。owner M02/A/Q38。

F070 `rsapi.cpp:1–185` 三个自由函数；F071 `rsapi.h:1–25` 只有 pragma 和单条配对声明，零本地定义。函数指针 typedef、全局临界区对象及诊断数组归支持，不另立定义键。无本地条件定义，OS/动态导入为运行时分支。签名省略 SAL。

- [x] <a id="q38-b01"></a>B01 · F070:M001 `HRESULT GetGraphicsStreamClient(UINT uIndex, UUID* pUuid)` · 50–107，独占。[证据](../../reviews/m02-composition/q38-graphics-stream.md#q38-b01)
- [x] <a id="q38-b02"></a>B02 · F070:M002 `HRESULT WINAPI MilContent_AttachToHwnd(HWND hwnd)` · 115–144。[证据](../../reviews/m02-composition/q38-graphics-stream.md#q38-b02)
- [x] B02 · F070:M003 `HRESULT WINAPI MilContent_DetachFromHwnd(HWND hwnd)` · 152–181。[证据](../../reviews/m02-composition/q38-graphics-stream.md#q38-b02)

- [x] <a id="q38-s01"></a>S01 · F070 PCH、动态签名、全局临界区及仪表支持。[证据](../../reviews/m02-composition/q38-graphics-stream.md#q38-s01)
- [x] <a id="q38-s02"></a>S02 · F071 声明、包含及零本地定义证据。[证据](../../reviews/m02-composition/q38-graphics-stream.md#q38-s02)
- [x] <a id="q38-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q38-graphics-stream.md#q38-reconciliation)，不代替正式验收。
- [ ] 正式支持及映射验收；四格 NotRun，Stage3GlobalLocked。
