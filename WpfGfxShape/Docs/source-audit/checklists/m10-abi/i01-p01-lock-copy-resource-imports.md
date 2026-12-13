# I01-P01 组合锁、复制与资源导入首窗

Owner `M10-S2-I01` · [领取](c11-p01-util-project.md#next) · [物理键](../../inventory/m10-abi/files-002.md#L26) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p01-next)。仅 `WpfGfx/include/exports.cs:1–171`，不是 Common/Graphics 或 control DLL 的同名文件。

- `I01:93` `static CompositionEngineLock Acquire()`：转调 `MilCoreApi.EnterCompositionEngineLock`，成功返回锁结构；本体无异常转换或所有权字段。
- `I01:108` `void CompositionEngineLock.Dispose()`：直接转调退出，没有本体重复释放保护。实际原生绑定、锁配对与调用线程仍待证。
- `I01:132` `static unsafe void DUCE.CopyBytes(byte*, byte*, int)`：调试断言检查对齐、四字节倍数与非负；按 `Int32` 从低索引向高索引复制。这里只记录静态行为；实际缓冲区条件与调用方合同仍待证。

:43 `DllImport` 是常量容器别名；:59–64 enum 声明三种值不计方法。:158–171 首两条 `extern` 按方法名声明 MilCore 资源创建／加引用与跨通道复制，`ref ResourceHandle` 是声明形状，不认定实际出参、引用归属或封送。以上 `NeedsEvidence` 保留。

方法 +3／+3，另 2 条导入声明不计方法；I01 **3／3**，M10 **433／433**。I01 `PendingExpansion`，正式分母和门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P02：核 `exports.cs:173–196` 的创建／销毁、关闭批／提交、同线程呈现和 marshal 类型六条声明，限支持不计有体方法。
