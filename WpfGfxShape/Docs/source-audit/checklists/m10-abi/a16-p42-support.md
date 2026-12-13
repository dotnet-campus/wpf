# A16-P42 显式键对账与支持

Owner `M10-S2-A16` · [领取](a16-p41-wic-context.md#next) · [清单](../../inventory/m10-abi/files-001.md#L40) · [队列](../../plans/m10-abi/queue-001.md#L27) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p42-next)。

- **局部差集：**回读签名账 :535–594；显式物理键依次为 18（:16–284）＋16（:295–510）＋3（:705–717）＋20（:746–1002）＝57，无重复或未勾的显式键。与 [P13 EOF 基线](a16-exports-tail.md#p13)及 P41 权威、动态结转一致；不将声明、支持边或宏调用点混入这 57 键。
- **PCH：**`core/api/exports.cpp:12` 直接使用 `precomp.hpp`；`core/api/api.vcxproj:42–54,67` 给出预编译头生成者 `precomp.cpp`、默认 Use 及 A16 编译项；共享归 [A12](a12-pch.md#p03)，不再登记物理键。有效包含顺序/编译配置未求值。
- **宏：**A16:621 的 `MtDefine` 在 `shared/inc/AvalonDebugP.h:214–235` 所示两分支为计量标签数据初始化或空，不是独立函数。A16:628 经 `core/api/api_base.h:45–48`、`common/shared/milcom.h:53–57` 生成三条 COM 内联体；`HrFindInterface` 声明回连已计 :717。A16:629 由 `shared/util/UtilLib/MemUtils.h:217–227` 给出六条分配/释放内联体，均不同于显式构析。九条已识别，正式登记与有限审查另包，不冒计本包。
- **导出支持：**`core/dll/wpfgfx.vcxproj:52,94,155–160` 从 api 项目引用、`.def` 输入到中间 `.i` 与链接配置有静态链；不是有效 x86/x64 导出表，更不是候选与托管实际绑定。按原组保留有效宏配置、符号自动生成、导出/导入身份及候选映射待证，另核配置及实际绑定；不会把支持视作等价。

本支持包 +0／+0，A16 **57／57**、M10 **353／353**，仅显式键。父项 `PendingExpansion`、正式分母 `Unknown / MethodInventoryIncomplete`、验收门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P43：仅登记 `:628` 三个 COM 转发内联键与 `:629` 六个分配/释放内联键，按宏体锚点去重；不提前勾审。
