# M08 H02 调试诊断与步进接线

<a id="h02-diagnostic-condition-review"></a>

对照 [余项原定位](h02-remainder-inventory.md)、[B46](checklist-001.md#h02-b46)。以下只核调试职责，不证明有效配置，不改变普通路径。

| 条件定义 | 已核本地合同 |
| --- | --- |
| a79–83 `void DbgInjectDIE(HRESULT *)`（`!DBG`）／a6528–6557 同签名（`DBG`） | 非 DBG 为空；DBG 只有诊断标签开启且入参为成功码时参与采样计数，在命中时记录并改写为测试用驱动内部错误。不主动制造设备输出，同一签名两处物理条件体。 |
| a138–170 `bool DbgIsPixelZoomMode()`（`DBG`） | 在最近窗口的 DPI 作用域内看标签，未开启返回假；启用后依据源码原掩码判定鼠标状态，命中时记录并转换到客户区、返回假，另一支返回真，不检查坐标 API 失败。比例与坐标全局量不是方法，不 将注释中的位号替作源码字面量。 |
| b760 `const IDirect3DDevice9 *DbgGetID3DDevice9() const`（`DBG==1`） | 借出原设备指针，不 `AddRef`，不是发布态访问器。邻接 `DbgTraceDeviceCreationFailure` 只声明，B46 已计 a 定义。 |
| b1073/1077 `void DbgBeginStepRenderingPresent()`／`void DbgEndStepRenderingPresent()`（`DBG_STEP_RENDERING`） | 对预期旧值断言，再分别置真/假，不加锁或调用 Present。 |
| b1081 `bool DbgInStepRenderingPresent() const`／b1095 `BOOL DbgCanShrinkRectLinear() const`（同上） | 分别读步进位与线性缩小能力掩码；不是从实际缩放结果反查。保存 / 恢复仅配对 a 的 B46 定义，不重计。 |

以上 8 个条件物理体（a3/b5，7 个签名）单列为已复核条件支持；不混入普通 Reviewed 或重加已复核的 `IsPureDevice`。尚需继续签名/归属对账，运行、配置与绑定不动。
