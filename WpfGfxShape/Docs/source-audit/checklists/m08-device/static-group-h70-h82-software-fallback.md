# M08 H70／H82 软件回退：静态整组对账

<a id="h70-h82-static-closure"></a>

以 [H70a/b](../../inventory/m08-device/files-002.md#L64-L65)、[H82a/b](../../inventory/m08-device/files-003.md#L14-L15) 分别归属；复用旧证的全文件读审和逐签名合同，不并组、不重审外部消费者。

| 原组 | 手写正文与原证对账 | 本地支持及条件处置 |
| --- | --- | --- |
| H70 | [全文件旧证](methods-h70-3d-software-fallback.md#h70-3d-software-fallback-review)覆盖 a1–714、b1–140；a 的既审定义起行 `{33,64,80,156,309,359,410,427,490,511,662,681}`，b 手写正文为零。设备取得、尺寸调整、锁内预拷贝/清零、成功后的脏位门控和回写是同一表面职责。 | [b:53][h70b] 的 [COM 宏][com]三条转发分别返还 `InternalAddRef`、`InternalRelease`、`InternalQueryInterface` 的结果；末条传原 IID 与输出地址，不能把本地 `HrFindInterface` 的 `E_NOINTERFACE` 扩写为全部 QI 行为。`DBG_ANALYSIS_PARAM_COMMA` 为 Begin/End/Composite 声明与定义附加缓冲尺寸，a229–233 检查预拷贝每行末地址，a547–549 检查回写范围；均非另一个手写定义。计量/分配实例留支持，不移入基类。 |
| H82 | [全文件旧证](methods-h82-software-fallback.md#h82-software-fallback-review)覆盖 a1–836、b1–173；a 定义起行 `{25,46,132,190,239,334,448,558,588,607,658,670,715,746,762,798}`，b:46 一个空析构体。双瓦片与可选辅助纹理、软件 span 写入、解锁后硬件提交，下游失败不回滚已提交格。 | [b][h82b] 保留两槽常量、锁记录、扫描管线和借用设备字段，无 COM 转发；a 的 `OutputSpan` 把两个分析尺寸传给扫描管线，调色开关只染主输出；`CalculateScanlineOffset` 的 `DBG_ANALYSIS` 断言检查瓦片局部坐标，不改变步幅公式。计量/分配接口为原组支持，非额外算法。 |

两组手写定义及本地条件／转发支持闭合；既有键不重计，宏转发只登记支持。H70 的软件设备实现、H82 的锁和纹理对实现、实际构建展开、消费绑定及运行验收保留在原归属，不阻塞本次源码静态出差，也不宣告正式完成。

[h70b]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsw3dfallback.h#L18-L126
[h82b]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/swfallback.h#L18-L173
[com]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/milcom.h#L53-L57
