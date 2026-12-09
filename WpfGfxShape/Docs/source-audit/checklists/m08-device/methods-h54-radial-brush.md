# M08 H54 普通径向渐变画刷与色源交接

<a id="h54-radial-brush-review"></a>

从[唯一串行入口](../../reviews/m01-av/index.md#m08-serial-after-h55)续接 [H54a／H54b](../../inventory/m08-device/files-002.md#L32-L33)（[B／C4](../../plans/m08-device/queue-001.md#L54)）。`CHwRadialGradientBrush` 的构析、设置及提交属于同一资源合同，一次交付。以下四键仅为 `SourceLocated / Reviewed`（原生有限静态），以原文件键和定义行定位，不另造正式 methodId。

## H54a · 逐签名证据

- [x] [`CHwRadialGradientBrush(IMILPoolManager *, CD3DDeviceLevel1 *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRadialGradientBrush.cpp#L35-L40) · h44–47。将池管理器和设备转交线性画刷基类，函数体为空；继承色源槽起始为空，此处不分配径向色源。
- [x] [`~CHwRadialGradientBrush()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRadialGradientBrush.cpp#L51-L53) · h49。空体，无第二次释放；由线性画刷基类析构归还成员引用。
- [x] [`HRESULT SetBrushAndContext(CMILBrush *, const CHwBrushContext &)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRadialGradientBrush.cpp#L65-L93) · h53–56。仅继承槽为空时调用 H55 工厂；工厂失败直接返回首错，不设置上下文。成功后将工厂交付的一份引用移入槽并清空局部指针，不再 `AddRef`。槽已非空时复用。两路均调用基类内部设置，原样传递画刷和上下文；内部设置失败即上返，H54 不释放成员、不撤销已发生的状态更新，也不在本层重试。
- [x] [`HRESULT SendOperations(CHwPipelineBuilder *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRadialGradientBrush.cpp#L104-L121) · h60–62。对已设置槽及径向转换结果作断言，借用指针调用 `Set_RadialGradient`；不增减引用，失败按原 HRESULT 上返，无本地回退，也不直接上传常量、绑定纹理或提交设备状态。

## 普通图形及资源直接边 · 不计键

- **上下文与数值：** [H49 内部设置](methods-h49-linear-brush.md#h49-linear-brush-review)负责 token 相等性、实现化刷新标志及零引用时的缓存尝试；色源设置失败过早退出，不撤销先前状态，缓存尝试失败不改设置结果。[H50 共有路径](methods-h50-linear-color-source.md#h50-linear-color-source-review)消费渐变类型、端点、环绕方式和坐标变换；[H55 已审路径](methods-h55-radial-color-source.md#h55-radial-color-source-review)消费同心／偏心标志和纹素参数。H54 自身不重算这些参数；设置成功不证明纹理已实现化或径向句柄已写回。
- **交付与释放：** [径向池新建入口](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBrushPool.cpp#L554-L601)先清画刷出参，设置成功才入池并 `AddRef` 交付画刷；设置失败直接 `delete`，从而经基类析构释放可能已移入的色源引用。继承 getter 交付的额外色源引用与画刷引用分开；H55 借入的底层画刷也不是本次移入的色源引用。
- **提交边界：** [固定功能入口](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L1489-L1495)直接返回 `E_NOTIMPL`，这里只记录原生 HRESULT，不是候选 `NotImplemented`。着色器路径见 [H59 已审提交](methods-h59-radial-color.md#h59-radial-color-review)：管线追加条目后独立增持，按管线清理合同归还；同心／偏心参数句柄仅在相应提交成功后写回。槽追加失败与缓存推进失败留下的状态不同，不能由 H54 转发失败推定条目已撤销、句柄已就绪或已完成设备清理。

## 范围收口

核至 cpp126 与 h68 文件末；h39–63 类体四个声明均配对，H54b 无自有普通显式方法体。实际局部盘点 H54a **4**、H54b **0**，自有普通显式定义局部差集归零。配对声明、分配／计量宏、继承和隐式成员不计；H49／H50／H55／H59 及池、固定功能和管线直接边均不重计。有效配置、C4 生产绑定、候选映射、设备寿命及验收仍 `NeedsEvidence`；不推断候选缺失或等价，不审漏洞或利用。四格 `NotRun`，`Stage3=GlobalLocked`。[局部权威账](index.md#h54-radial-brush-local)不推进正式门。
