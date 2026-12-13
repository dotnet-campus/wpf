# M08 H68 硬件渲染目标：本地整组覆盖

<a id="h68-static-closure"></a>

以 [H68a/b 原组](checklist-003.md#h68-task)及[普通末批](index.md#h68-ordinary-remainder-local)反查 45 个普通键（a39/b6）：生命周期、3D 目标/深度、2D 状态与绘制、层保存/合成以及内容输出分别留既有职责，不复制旧签名或借用外层组作本地证据。额外条件定义按下表核对源码，不混入 45 个普通体。

| 源条件 | 本地完整职责 |
| --- | --- |
| a1500–1653 `DBG` | `DbgDrawBoundingRectangles` 分别受描边与几何标签控制：描边有 pen 且取紧边界成功才绘蓝框；填充取得边界后变换为设备外包再绘红框。自由函数 `DbgReinterpretDeviceAsShape` 编译时断言尺寸、借原矩形的重解释引用，不作数值变换。`DbgDrawBox` 跳过空框，沿一像素描边扩展形状；取得临时画刷才调用填充，忽略诊断填充 HRESULT 并归还画刷。 |
| a3446–3464 与 b420–425 | DBG 的 `DbgResetStateUponTraceTag` 只在标签开时请求设备重置，忽略返回；非 DBG 头内有同签名空体，两条物理条件体互斥，不当两种同时生效的方法。 |
| b427–461 `DBG_STEP_RENDERING` | `DbgGetSurfaceBitmapNoRef` 输出空，`DbgGetTargetSurface` 输出目标并额外 `AddRef`，`DbgTargetWidth/Height` 按值返成员。步进宏只有父目标非空才请求展示并附功能名；非步进宏为空。引用归属不从 NoRef 名传给另一入口。 |

九个条件体（a4/b5）单列支持，不重复普通计数；b 的 `IntersectsRenderTargetBounds` 留仅声明。运行期标签、`DBG` 体内诊断、步进父链和数据均非额外普通定义。按原有全文件范围及上述条件闭合，H68 两文件移出静态差集。实际产物、设备状态、派生消费者和候选/验收正式门不动。
