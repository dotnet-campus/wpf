# M08 H26：三维几何流缓冲容量与区段选择

<a id="h26-geometry-stream-review"></a>

[H26 组框](checklist-001.md#h26-geometry-stream-buffer) · [权威账](index.md#h26-geometry-stream-local) · [物理文件键](../../inventory/m08-device/files-001.md#L43) · [P／C5 原队列](../../plans/m08-device/queue-001.md#L29)

只审普通图形静态合同。原生文件均在 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/`：H26a `hw3dgeometrystreambuffer.cpp`，H26b `Hw3DGeometryStreamBuffer.h`。以文件键与定义签名行为定位；H26b:45–108 的定位器含三个外置定义和六个内联定义。容量查询、状态读写和区段选择属于同一局部合同，分族列证、一次结转；H26b:55–57、60、62–67 为配对声明，不重复计，字段和隐式成员也不计。

## 状态初始化、容量与用量（5 键）

下表类名均为 `CHwD3DBufferSpaceLocator`，`[x]` 仅表示所列定义已静态核读。

| 已核定义键与签名 | 定义范围 | 静态实证 |
| --- | --- | --- |
| [x] H26a:66 `CHwD3DBufferSpaceLocator(UINT uNumBytes)` | a:66–73 | 按字节保存容量，当前区段起点与上段字节数置零；此处未写上段元素大小，由区段推进设置。 |
| [x] H26b:48 `UINT GetMaximumCapacity(UINT uElementSize) const` | b:48–53 | 总字节容量除以元素大小，向下取整，单位为元素；不考虑当前区段或三元组。 |
| [x] H26b:76 `UINT GetCapacity() const` | b:76–79 | 原样返回总字节容量。 |
| [x] H26b:81 `UINT GetCurrentBytePos() const` | b:81–84 | 原样返回当前区段的起始字节，不是区段结束位置。 |
| [x] H26b:86 `UINT GetNumBytesInLastChunk() const` | b:86–89 | 原样返回记录的区段字节数；推进写入申请量，用量回报可改写它。 |

## 尾部查询、区段推进与用量回报（4 键）

| 已核定义键与签名 | 定义范围 | 静态实证 |
| --- | --- | --- |
| [x] H26b:93 `UINT GetNumberOfElementsAfterCurrentChunk(UINT uElementSize) const` | b:93–98 | 从总容量扣当前区段起始字节与记录长度，再除以查询元素大小；不先按新步幅对齐起点。 |
| [x] H26a:148 `UINT GetNextUsableNumberOfElements(UINT uElementSize) const` | a:147–174 | 查询尾部元素数；少于 3 才改用整缓冲元素数，最终一律向下取到 3 的倍数，可返回 0。不修改状态，不预测实际锁结果。 |
| [x] H26a:87 `void AdvanceToNextChunk(UINT cElementsRequired, UINT uElementSize, DWORD * const pdwLockFlags, UINT * const puStartElement)` | a:86–134 | 先断言请求字节量在容量内；按上段记录字节数推进，再按新元素大小向上对齐，登记本段申请字节量与元素大小。对齐后的区段末端不超过容量（含正好相等）时输出 `D3DLOCK_NOOVERWRITE`；否则输出 `D3DLOCK_DISCARD` 并把起点重置为 0。输出起始元素索引为起始字节除以本段元素大小。只选区段及标志，不执行 D3D 锁。 |
| [x] H26b:69 `void ReportNumberOfElementsUsedInLastChunk(UINT cElementsUsed)` | b:69–74 | 用最近一次登记的元素大小乘实际使用量，覆盖记录长度；不改当前起点与总容量。下一次推进依据该记录长度。 |

**待证（留 H26）。** 静态表达式以有效元素大小和已有区段状态为前提。尾部查询未计入新步幅对齐，实际追加／回绕以推进后的对齐结果为准。本批不证明生产调用约束、锁／解锁结果及失败后的状态、写入、提交、候选映射或 x86/x64 绑定；不据此判运行等价。H02 的设备创建与 H26 交接旁证见 [B36](checklist-001.md#h02-b36)，不归入本批。定位器已定位普通显式定义无余键，但整组仍 `PendingExpansion`，方法分母 `Unknown / MethodInventoryIncomplete`；四格 `NotRun`，`Stage3=GlobalLocked`。
