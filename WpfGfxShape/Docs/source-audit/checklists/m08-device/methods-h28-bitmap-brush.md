# M08 H28：普通位图画刷的色源实现化与引用交接

<a id="h28-bitmap-brush-review"></a>

范围：[H28a/H28b](../../inventory/m08-device/files-001.md#L47-L48) `CHwBitmapBrush` 自有显式方法。下表 cpp/h 分别指 `WpfGfx/core/hw/HwBitmapBrush.cpp`、`HwBitmapBrush.h`；配对声明不另计。

| 键 | 定义 / 声明 | 有限静态事实 |
|---|---|---|
| H28-M01 | `CHwBitmapBrush(CD3DDeviceLevel1*)` cpp36–42 / h47–49 | 设备传给基类，主纹理和 bump map 成员均初始化为空。 |
| H28-M02 | `~CHwBitmapBrush()` cpp53–57 / h50 | 断言主纹理已由 `Release` 清理；若有 bump map 则释放，宏不写回成员。 |
| H28-M03 | `AddRef()` cpp68–73 / h52–53 | 此暂借画刷不支持常规加引用；断言后固定返回 1，不增计数。 |
| H28-M04 | `Release()` cpp87–93 / h55–56 | 释放非空主纹理并清空成员；仅断言 bump map 为空，不在此释放它；固定返回 0，不自删。 |
| H28-M05 | `SetBrushAndContext(CMILBrush*, const CHwBrushContext&)` cpp109–133 / h58–61 | 在新建或 `Release` 后调用；两成员为空及位图类型由断言表达。将设备、位图画刷和上下文交给色源派生，以主纹理成员为出参；本层不二次加引用或做额外错误清理。 |
| H28-M06 | `SendOperations(CHwPipelineBuilder*)` cpp144–177 / h63–67 | 先提交可选 bump map，再提交主纹理，再查询可选遮罩；存在遮罩时先重置 alpha 缩放，再提交乘法遮罩。任一步 `IFC` 失败短路到共用出口，出口释放局部遮罩引用，不撤销先前提交的操作，也不释放画刷主纹理成员。 |

**引用交接旁证（不计键）。** `HwBrushPool.cpp` 638、670–671、729–747：池分配、删除 scratch 对象；位图分支在设置成功后才交付借用指针，不为画刷加引用。h55–56、cpp78–93 表明借用方用毕调用 `Release` 清理主纹理，不删除画刷。`UtilMisc.h` 67、71 仅支持两种释放宏的语义。

- **主纹理。** `hwbitmapcolorsource.cpp` 342–365、406–413、541–551：复用和新建路径在出参交接时清空各自的本地指针；外层在交接后仍调用遮罩配置，若该调用失败，本层清理并不清空出参。不能把设置失败等同于主纹理成员必为空，也不据此断定池或其他调用方的实际恢复时序。
- **遮罩与管线。** `hwtexturedcolorsource.cpp` 536–562：先清出参，仅启用源裁剪时获取暂用遮罩并交接引用；H28 共用出口归还局部遮罩引用。按 [H59 既审提交及清理边](methods-h59-texture-source.md#引用归属与失败出口旁证不计)，着色器管线条目另持色源引用，槽追加失败不增持，缓存推进失败不撤销已追加条目；引用由管线资源清理或析构归还。不将该路径外推至所有 builder，也不推定失败后立即清理。

**边界。** H28a 六个自有显式定义，H28b 无显式余键；配对声明、宏、直接调用边不计。生产绑定、有效配置、失败后的调用方恢复、托管等价及验收仍 `NeedsEvidence`；四格 `NotRun`。见[权威局部账](index.md#h28-bitmap-brush-local)。

<a id="h28-static-closure"></a>

**静态整组复核。** [实现至 182](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBitmapBrush.cpp#L1-L182) 对上表六键，[头至 81](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBitmapBrush.h#L1-L81) 六条皆配对、后部只有两指针。无独立条件体；断言/诊断宏不等于发布态防护，`MtDefine` 与类级堆分配只作支持，不把池、色源或设备的引用行为计入本组。两文件差集清零，既有六键不重计；本组只归还实际持有的引用，不推断调用方失败恢复或有效生产绑定。
