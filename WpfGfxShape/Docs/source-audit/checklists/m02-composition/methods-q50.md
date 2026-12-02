# M02-S2-Q50：视觉目标 HWND 关联

[组](checklist-002.md#q50-expansion-next) · [队列](../../plans/m02-composition/queue-002.md#L34) · [物理登记](../../inventory/m02-composition/files-002.md#L53) · [证据账](../../reviews/m02-composition/q50-visual-target.md)。owner M02/D/Q50。

F090 `vt_api.cpp:1–103` 两个自由函数；全局数组不是本地方法，无本地条件编译。Q38 DWM 内容提示是另一组。

- [x] <a id="q50-b01"></a>B01 · F090:M001 `HRESULT WINAPI MilVisualTarget_AttachToHwnd(HWND hwnd)` · 24 起，独占。[证据](../../reviews/m02-composition/q50-visual-target.md#q50-b01)
- [x] <a id="q50-b02"></a>B02 · F090:M002 `HRESULT WINAPI MilVisualTarget_DetachFromHwnd(HWND hwnd)` · 67 起。[证据](../../reviews/m02-composition/q50-visual-target.md#q50-b02)
- [x] <a id="q50-s01"></a>S01 · PCH、导出、HWND 表及锁支持。[证据](../../reviews/m02-composition/q50-visual-target.md#q50-s01)
- [x] <a id="q50-reconciliation"></a>[局部静态对账](../../reviews/m02-composition/q50-visual-target.md#q50-reconciliation)，不代替正式验收。
- [ ] 正式支持及映射验收；四格 NotRun，Stage3GlobalLocked。
