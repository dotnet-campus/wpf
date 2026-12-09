# M08 H49 普通线性渐变画刷与色源交接

<a id="h49-linear-brush-review"></a>

从[唯一串行入口](../../reviews/m01-av/index.md#m08-h49-linear-brush-next)续接 [H49a／H49b](../../inventory/m08-device/files-002.md#L23-L24)（[B／C4](../../plans/m08-device/queue-001.md#L49)）。范围为 `CHwLinearGradientBrush` 的自有普通显式定义；下列七键均为 `SourceLocated / Reviewed`（原生有限静态）。

## H49a · 逐签名证据

| 定义 | 配对声明 | 普通合同 |
|---|---|---|
| [`CHwLinearGradientBrush(IMILPoolManager *, CD3DDeviceLevel1 *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLinearGradientBrush.cpp#L26-L32) | h35–38 | 池管理器与设备转交基类；色源初始为空，不分配。缓存 token 在首次零引用设置分支写入，构造时不写。 |
| [`~CHwLinearGradientBrush()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLinearGradientBrush.cpp#L41-L44) | h40 | 通过 `ReleaseInterfaceNoNULL` 归还成员持有的色源引用；不用清空即将销毁的成员。 |
| [`bool IsValid() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLinearGradientBrush.cpp#L54-L62) | h44 | 面向成功设置后的调用；断言有色源，返回 `m_fValid && (m_pLinGradSource != NULL)`，不检查纹理是否已实现化。 |
| [`HRESULT SetBrushAndContext(CMILBrush *, const CHwBrushContext &)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLinearGradientBrush.cpp#L74-L104) | h48–51 | 仅在无成员色源时调用工厂，直接接收引用；工厂失败不进入内部设置，内部设置失败也上返。此层不回滚、不释放已取得的成员。 |
| [`HRESULT SetBrushAndContextInternal(CMILBrush *, const CHwBrushContext &)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLinearGradientBrush.cpp#L114-L227) | h66–69 | 取渐变画刷并断言其类型合同。已有引用时仅当 `UINT` 唯一性 token 不等才更新并标记实现化待刷新；零引用时写入 token、标记刷新，并准备缓存。两路均把画刷、世界坐标到理想采样空间矩阵及上下文状态交给色源。设置失败即返回，不尝试缓存、不撤销先前标记。仅零引用且设置成功后尝试取缓存索引并登记；索引失败短路跳过登记，任一缓存失败均不改本层 `hr`。 |
| [`HRESULT SendOperations(CHwPipelineBuilder *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLinearGradientBrush.cpp#L236-L249) | h55–57 | 断言成员已设置，仅将色源指针传给 `Set_Texture` 并上返失败，本层不增减引用、不直接提交设备状态。 |
| [`HRESULT GetHwTexturedColorSource(CHwTexturedColorSource ** const)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLinearGradientBrush.cpp#L258-L272) | h61–63 | 断言成员已设置，写出同一指针后 `AddRef` 一次，返回 `S_OK`；调用方接管该额外引用。此接口没有本地失败分支，断言不是 HRESULT 检查。 |

## 直接边 · 不计入 H49

- **引用与清理：** [H50 工厂](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwlineargradientcolorsource.cpp#L26-L43)直接写分配结果，失败时输出为空，成功 `AddRef` 一次。[池中新建路径](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBrushPool.cpp#L496-L539)先清空画刷出参，成功设置后才列入池管理并交付带引用画刷，设置失败直接 `delete`；[闲置复用路径](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBrushPool.cpp#L424-L462)移出闲置项并检查有效性，成功时交付引用，失败时销毁并可尝试新建。[共享目标调用侧](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L481-L542)在线性／径向分支取得带引用画刷后调用 getter，清理时归还画刷引用；与输出的色源引用分开。
- **普通数值边界：** H49 比较 token 相等性而不做差值或排序；矩阵和上下文原样下传，不推导纹理尺寸。[H50 接收侧](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwlineargradientcolorsource.cpp#L83-L135)借用渐变画刷而不增持，读取三个端点，使用传入矩阵、渐变类型、环绕方式及硬件归一化 `[0,1]` 坐标计算尺寸和映射；texel 上限在此处可见为断言，不是 H49 的运行时钳制。[失效入口](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwlineargradientcolorsource.cpp#L333-L337)仅设置颜色待更新标志，并不立即释放纹理。色源增持不等于增持被借用的渐变画刷。
- **分派：** [固定功能接收边](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L1433-L1478)将纹理作为首个颜色源，使用 `MILVFAttrUV1`；[着色器接收边](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.cpp#L323-L362)按 UV1 可引用性选纹理片段，成功后登记首颜色操作的 Alpha 乘法位置。不由此推定实际选择、绑定或设备行为。[H54 径向入口](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRadialGradientBrush.cpp#L65-L93)交付径向色源引用给继承成员，复用内部设置；径向行为留原组。

## 范围收口

[H49b 类体](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLinearGradientBrush.h#L30-L80)的七个声明均已对到 H49a 定义；H49a 文件尾无剩余自有普通显式定义，H49b 无自有普通显式方法体。分配／计量宏、继承及隐式成员不计；H50、H54、池、目标和 builder 直接边不重计。实际局部盘点：H49a **7**、H49b **0**。有效配置、C4 生产绑定、候选对应及验收仍 `NeedsEvidence`；不判定候选存在、缺失或等价。正式分母保留 `Unknown / MethodInventoryIncomplete`，不改正式门。
