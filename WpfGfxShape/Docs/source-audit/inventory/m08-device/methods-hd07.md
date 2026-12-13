# HD07 设备统计：独立静态证据

<a id="hd07-methods"></a>

[物理账](files-delta-001.md) · [审查入口](../../checklists/m08-device/delta-001.md#hd07)。只读 `core/hw/d3dstats.cpp`（013:1–339）、`core/hw/d3dstats.h`（014:1–100）至 EOF。键 `M08-HDF013-L<名行>`；以下均 `SourceLocated / Reviewed / Unmapped`，限定类 `CD3DStats`。

| 名行 | 签名／正文范围 | 静态合同 |
|---|---|---|
| 39 | `CD3DStats()` 39–46 | 帧数置零，清三个历史快照。 |
| 58 | `void QueryStats(IDirect3DDevice9*)` 58–127 | 依 DDI、资源管理器、顶点顺序查询，逐项按 HRESULT 分流，失败记诊断仍继续下一项。 |
| 140 | `void OnPresent(IDirect3DDevice9*)` 140–150 | 每次先自增，只有 100 的整数倍才查询。 |
| 162 | `HRESULT QueryGetData(IDirect3DDevice9*,D3DQUERYTYPE,void*,DWORD)` 162–179 | 创建查询、发 END、一次 GetData（flags=0）；失败短路且统一释放。没有等候或重试；调用方以 `SUCCEEDED` 而非严格 S_OK 分流。 |
| 192 | `void OutputDDIStats(const D3DDEVINFO_DDISTATS&)` 192–231 | 输出命令字节、前端更新、shader 更新、flush 四项差，再保存当前快照。 |
| 243 | `void OutputResourceManagerStats(const D3DDEVINFO_RESOURCEMANAGER&)` 243–295 | 只读 texture 分类，先输出 thrashing/下载量/淘汰/创建/优先级现值，再输出工作集项数/字节和托管项数/字节之差；保存快照。 |
| 308 | `void OutputVertexStats(const D3DDEVINFO_D3DVERTEXSTATS&)` 308–335 | 输出绘制三角形及额外裁剪三角形增量，再更新历史。 |

## 条件、支持与差集

013:24–337 与 014:22–98 是外层 DBG，七个物理体均只在 DBG，非 DBG 无替代体。014:60/66/73/75–80/86–88 七条声明全部回配；014:36 的枚举转换宏只定义 DDI 查询号 7，37–43 为四字段布局，91–95 为历史/帧计数，013:28 是周期常量。配对计量为 013:26 和 014:24；014:58 从 `MemUtils.h:221–227` 引六个标量、数组与 placement new/delete 宏体位，独立支持，不计显式键。`MIL_THR/IFC/RRETURN/TraceTag` 为仪表和传播支持；无显式模板实例。项目 73、013:22 PCH、`hw.h` 29 只作纳入依据。H02 `d3ddevice.cpp:3225–3231` 在 DBG 且查询标签启用时调用，`d3ddevice.h:1116` 的成员不是本组方法；与 HD03 的日志入口不合并。

候选 `Code/WpfGfxShape/Core/Direct3D9Device.cs:4138–4160` 的 `UpdateMetrics(uint,uint)` / `ConsumeFrameMetrics()` 只累计顶点/图元并按可选回调消费后清零，源码 1445 有调用点；不是每 100 帧的三类驱动查询及差量输出。`DDISTATS|NumExtraClippingTriangles` 在托管源码检索未定位，不据此认定未实现。

7 同签名唯一键（013 七体、014 零显式体），组内双向显式差集为空，六个宏体位单列。候选映射、有效 DBG/SDK 查询支持、实际调用及验收待证；四格 `NotRun`，`Stage3=GlobalLocked`。
