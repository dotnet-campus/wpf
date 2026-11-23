# M02-S2-Q05：F009 成员、计量与堆静态补证

[方法与支持账](../../checklists/m02-composition/methods-q05.md#member-meter-heap-support) · [组门](../../checklists/m02-composition/checklist-001.md#q05) · [权威续接](../m01-av/index.md#stage2-evidence-blocker)

**范围与处置。** owner：M02/C/Q05。原生路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`；下文 `MemUtils.*` 位于 `shared/util/UtilLib/`。仅核成员的容量参数、增长/修剪/析构直接堆包装与同名计量配对；外部支持不计入 Q05 定义，不重审既有方法。以下均为源码文本证据。

| 来源（文件:行） | 生产/消费、适用条件、所有权与失败边界 |
| --- | --- |
| `core/uce/clipstack.h:18,38–39` → `core/common/WatermarkStack.h:44–49,104–111` → `core/common/WatermarkStack.inl:27–49` | `CBaseClipStack` 按值持有 `CWatermarkStack<CMilRectF, 8, 2, 8>`；头提供模板参数与字段，第 111 行引入模板体。初始容量、大小、观察计数及高水位均为零，缓冲为 NULL。`TMinCapacity=8` 是分配下限，不是构造时预分配；`TGrowFactor=2`，`TTrimCount=8` 是观察计数阈值。 |
| `core/common/WatermarkStack.inl:74–115` | 满栈才增长：检查 `UIntMult(旧容量, 2)`，取与 8 的较大值；首个增长请求 8 个元素。`HrMalloc(Mt(CWatermarkStack), sizeof(TValue), 新容量, &临时指针)` 取得新缓冲；随后检查旧数据字节数、复制、`WPFFree(ProcessHeap, 旧缓冲)`，最后提交新指针/容量并清掉临时指针。提交前失败经 Cleanup 释放临时指针并返回 HRESULT，原指针、容量及栈深未改；成功入栈后更新高水位。无原地 realloc。 |
| `core/common/WatermarkStack.inl:215–270` | `Optimize` 要求空栈（源码断言）。入口观察计数等于 8 才评估；由零起算，前 8 次只递增，第 9 次评估并重置。候选为 `max(高水位, 8)`；仅在候选乘 `2+1` 的检查成功且结果不大于旧容量时，才用同一计量 tag 分配替换缓冲。因空栈不复制；分配成功才释放旧缓冲并替换，乘法/分配失败保留旧缓冲与容量；进评估分支仍重置高水位及计数。返回 `VOID`，不向调用方返回 HRESULT。 |
| `core/uce/clipstack.h:18,39`；`core/common/WatermarkStack.inl:57–60` | 外层虚析构函数体为空，按值成员仍析构；成员析构无条件调用 `WPFFree(ProcessHeap, m_pElements)`。仅证明缓冲的直接释放调用，不据此判定实际空指针处理、堆寿命或关闭顺序。 |

| 直接包装/配对（文件:行） | 静态证据 |
| --- | --- |
| `MemUtils.h:66–72`；`MemUtils.inl:118–128,163–165`；`MemUtils.cxx:493–536` | `HrMalloc` 宏经注解助手调用 `WPF::HrMalloc`；栈调用方将输出指针初始化为 NULL。包装拒绝空输出地址、零尺寸/数量及 `cbElementSize >= SIZE_T_MAX / cElements`（`E_INVALIDARG`）；合法尺寸传给 `Alloc(g_pProcessHeap, mt, cbSize)`，空分配结果为 `E_OUTOFMEMORY`。 |
| `MemUtils.h:50,240–244`；`MemUtils.inl:22–28,42–46,72–78,93–98` | `WPFFree(ProcessHeap, p)` → `WPF::Free` → `pheap->Free(p)`；`ProcessHeap` 从同一个 `WPF::g_pProcessHeap` 转为 `WPF::Heap*`，此处仅见指针声明。`PERFMETER` 定义时 `Alloc` 向堆转交 tag，未定义时不转交；两分支的 `Free` 均无 tag 参数。到此止于直接堆调用，不追堆实现。 |
| `core/common/WatermarkStack.h:42`；`core/common/WatermarkStack.cpp:14–15`；`core/common/WatermarkStack.inl:86–91,243–248`；`shared/inc/AvalonDebugP.h:192,214–218,229–235` | `MtExtern(CWatermarkStack)` 与 `MtDefine(CWatermarkStack, Stack, "CWatermarkStack")` 同 tag 配对；同一文件还声明了 `Stack` 计量定义，其父为 `Mem`。`PERFMETER` 定义时声明/定义 `g_mtCWatermarkStack`，定义以 `DbgExMtRegister("mtCWatermarkStack", "mtStack", "CWatermarkStack", 0)` 初始化，两处分配消费该 tag；未定义时声明/定义展开为空，`Mt(CWatermarkStack)` 为逗号表达式、结果为零。不据此确认实际编译、链接或注册。 |

**验收待证。** 实际 `PERFMETER` 分支、计量注册与堆绑定、初始化/关闭顺序、故障触发以及 x86/x64 布局均未验证；[正式支持及映射验收](../../checklists/m02-composition/methods-q05.md#pending-evidence)维持 `NeedsEvidence`。本批未查矩形合同、宏诊断、C6 或 Q25。

**状态。** Q05 仍 15/15 静态 Reviewed、0 未审，定义、Reviewed、CandidateOnly、Confirmed、NotImplemented 净增均为 0。M02 仍 4/51 组已展开、47 组 PendingExpansion，82 个已登记且 Reviewed；完整方法分母 Unknown / MethodInventoryIncomplete。Q05、C 子域、M02 和全局正式门均未勾。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。
