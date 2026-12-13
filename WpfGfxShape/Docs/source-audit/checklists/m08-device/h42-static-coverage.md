# M08 H42 显示目标与呈现：本地覆盖

<a id="h42-static-closure"></a>

复用 [H42 原组分账](checklist-002.md#h42-task)的 20 普通键（a19/b1），构析、清空/3D、绘制、失效、呈现和帧节拍不重审。补查两个物理文件 a1–1327/b1–239 中下列余项，按普通与条件分别归档。

| 余项 | 本地合同 |
| --- | --- |
| a26 `BOOL IsOnPixelBoundary(float)` | 自由函数，先把输入按 FIX4 缩放并经 `CFloatFPU::Round`，再用整数余数检查对齐；不是原始浮点与整数直接等值，无错误或运行期布局保证。 |
| a258 `STDMETHODIMP HrFindInterface(REFIID, void **)` | 仅诊断不应进入 QI，返回 `E_NOINTERFACE`，不写出参。不是宏生成的公共 `QueryInterface`；b71 COM 三转发各留实例归属。 |
| a614 `ShowSteppedRendering`，仅 `DBG_STEP_RENDERING` | DBG 由标签门控，其他配置由全局标志门控；先借目标或把软件位图转表面；不同目标按宽高选局部复制/缩小，必要时保存覆盖区域，非 COPY 交换效应保存全目标。保存/复制成功才呈现，遮挡归为成功；可选独立只读锁和断点，不把诊断结果传播为普通呈现结果。清理归还锁/表面、尝试还原已保存区域并结束步进，主要 HRESULT 在本层被忽略。 |
| a997 `DbgStepCreateD3DSurfaceFromBitmapSource`，同条件 | 查位图描述，PBGRA32 是断言；配置 A8R8G8B8 单层，锁系统内存、算所需字节数、复制、解锁、上传，再从显存纹理取得第零层包装。首错跳共同 HRESULT 出口；本体没有单独的失败后解锁动作，不从成功序列推清理等价。 |
| b207–236 | DBG 的 `DbgSetValidContents` 与 `DbgSetInvalidContents` 分别给 `m_fDbgInvalidContents` 写 TRUE/FALSE，以实写而非按名字反推；DBG 的 `DbgAssertNothingDirty` 只见声明。非 DBG 三个同名空体单记条件支持；步进字段及两声明与 a 配对。 |

普通静态 Reviewed **20→22**（a21/b1），另有七个物理条件正文（a2/b5）只列支持，数据、宏与未配对声明不另计。源码的构析、呈现、绘制和诊断职责闭合，H42 从静态差集移出；有效步进条件、设备/窗口绑定、真实帧结果、候选与验收仍待证，正式门不动。
