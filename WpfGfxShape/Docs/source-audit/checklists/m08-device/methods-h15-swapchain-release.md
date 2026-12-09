# H15／R／C7：普通交换链资源管理器释放与配对释放器

[物理账](../../inventory/m08-device/files-001.md#L26-L27) · [原队列](../../plans/m08-device/queue-001.md#L18) · [组内签名框](checklist-001.md#h15-swapchain-release-review) · [M08 权威账](index.md#h15-swapchain-release-local)

边界：`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/` 下 H15a `d3dswapchain.cpp`、H15b `d3dswapchain.h`。三个显式定义是同一生命周期包；“受管”指原生资源管理器，不表示 .NET 托管实现。[创建五键](methods-h15-swapchain-create.md)与[普通 DC 三键](checklist-001.md#h15-dc-pilot)只回链；管理器、堆封装和宏只作直接边，不重计。

| 键／签名 | 完整体／配对声明 | 原生静态 Reviewed：本地合同 |
|---|---|---|
| H15a:304 `void CD3DSwapChain::ReleaseD3DResources()` | a:303–322／b:118 | 断言已失效或引用计数为零，并检查 `IsValid()` 与有效位一致；这是管理器调用合同，不是运行时拦截，也不在本体设置有效位。先归还链及 Ex 引用，再按索引归还每个非空包装面引用，逐项清空；不释放尾数组或包装体存储。 |
| H15b:45 `void __cdecl CD3DSwapChain::operator delete(void *)` | b:45，内联定义 | 普通对象删除对应的存储释放器，只执行 `WPFFree(ProcessHeap, pv)`；不执行资源回调或析构。普通链对象与尾数组同属 a:132 的分配块，不另释放数组。 |
| H15b:48 `void __cdecl CD3DSwapChain::operator delete(void *, size_t)` | b:48，配对 b:46–47／a:132 | 与 `operator new(size_t, size_t)` 在构造未完成时的回收角色配对，第二参数对应分配实参，不参与释放；同样调用 `WPFFree(ProcessHeap, pv)`。不是 `Init` 返回失败时的专用路径；不据声明推断各生产配置生成或实际调用了该路径。 |

- **管理器与包装体分工：** `d3dresource.cpp:1142–1162` 的失效入口先清有效位再进入 `DestroyResource`；后者检查线程保护，先虚回调，再清管理器并摘链（792–853），本身不删除包装体。零引用延迟回收路径先调用 `DestroyResource`，再经有虚析构的基类指针 `delete`（743–782；`d3dresource.h:119`）；基类析构断言已脱离管理器（`d3dresource.cpp:60–65`）。不把失效、回调和删除视作同一步。
- **清空与析构兜底：** `UtilMisc.h:67,71` 分别定义非空时 `Release` 后置空、以及非空仅 `Release`。a:312 经 `const_cast` 写回 b:124 的链指针槽，Ex 和各数组槽也清空；已清空的槽不会被 a:204–213 的析构再次归还。析构只处理仍非空的引用（先面、后链和 Ex），与回调的顺序不同。包装面的引用归还不等于其底层资源在同一时点销毁。
- **堆配对：** a:151–153 用 `WPFAlloc(ProcessHeap, …)`；b:45、48 传相同堆标识，`MemUtils.h:50` 将 `WPFFree` 转交 `WPF::Free`。工厂 a:41–119 的 `Init` 失败是对象已构造后的引用回滚，见创建证据。

## H15 普通显式差集与保留项

以 H15a/H15b 的文件内定义对照原账：H15a 共九个普通显式定义＝创建 `{42,132,172,204,223}`、普通 DC `{268,333,364}`（沿用原账的返回类型行锚）、本包 `{304}`；H15b 两个普通显式定义＝本包 `{45,48}`。回填后**已定位普通显式差集为空**，局部 known／原生静态 Reviewed 各 **8 → 11**（H15a 9、H15b 2）。这不是整个 C7 行为或正式方法分母：b:84–89 `DBG`、b:106–111 `PERFMETER` 留原组待配置绑定，不计普通差集；b:69–71 `GetFrontBuffer` 只见声明，在当前 `src` 文本核对未定位对应实现或调用，不计、不作缺实现结论。呈现与重置只保留跨组合同，不在 H15 文件内另拆普通方法包。

生产配置的管理器调用与线程保护、失效／零引用分支、原生引用身份及回收时序、堆配对与编译器绑定、x86/x64 原生槽、托管实际绑定和候选等价仍待证。H15 保持 `PendingExpansion`、映射 `NeedsEvidence`，正式分母 `Unknown / MethodInventoryIncomplete`；四格 `NotRun`，`Stage3=GlobalLocked`，正式门不动。无运行观测，不作漏洞结论。
