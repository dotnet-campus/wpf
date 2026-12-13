# C03-P11 显存用量读数

Owner `M10-S2-C03` · [领取](c03-p10-texture-update-metrics.md#next) · [原账](checklist-002.md#c03-task) · [权威账](index.md#c03-local) · [动态](../../reviews/m01-av/index.md#m10-c03-p11-next)。方法窗口 `core/control/dll/exports.cs:492–526`，字段 :54–56 不重复计数。

- `C03:494` `int VideoMemoryUsage.get`：将 `_pFile` 转为 `MediaControlFile*`，读取用量字段并由 `UInt32` 转 `int`，不作单位换算。
- `C03:506` `int VideoMemoryUsageMax.get`：读取 `VideoMemoryUsageMax` 并转换；虽然最大值属性先于最小值属性，声明中的字段顺序相反，访问器按字段名取值。
- `C03:518` `int VideoMemoryUsageMin.get`：读取 `VideoMemoryUsageMin` 并转换，未从当前值推导最小值。

不凭属性顺序认定原生布局；统计单位、来源、极值周期和溢出配置、映射借用期仍 `NeedsEvidence`。

方法 +3／+3，C03 **41／41**，M10 **409／409**；C03 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C03-P12：`exports.cs:528–550`，核软件及硬件渲染目标数量两个只读访问器。
