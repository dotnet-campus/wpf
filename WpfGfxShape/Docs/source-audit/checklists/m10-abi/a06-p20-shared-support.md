# A06-P20 两文件共享支持处置

Owner `M10-S2-A06` · [领取](a06-p19-rgb-helpers.md#next-scope) · [签名账](checklist-001.md#a06-task) · [权威账](index.md#a06-local) · [动态](../../reviews/m01-av/index.md#m10-a06-p20-next)。

<a id="evidence"></a>

| 支持键 | 实读处置 |
|---|---|
| A06a:14–19，A06b:33 | 源含 PCH、memory 与计量定义；头消费 `ProcessHeap`/`Mt(CMILLightData)`。`shared/inc/AvalonDebugP.h:192–235` 的 PERFMETER 分支以 `DbgExMtRegister` 初始化标签，不启用时定义为空、Mt 给零值表达式。这是全局计量支持，不是 A06 独立显式函数。 |
| A06b:33 分配合同 | `shared/util/UtilLib/MemUtils.h:219–227,240–244` 展开候选为标量/数组 new 和 delete（WPFAlloc/WPFFree），以及 placement new（返 pv）/delete（WPFFree，不为空体）；六体来自一个共享宏调用点，不按包含者重计，也不并入 35 个显式定义。源 WpfGfx 精确搜 `new CMILLightData` 未命中，不排除数组、间接或宏分配。 |
| 内联与 DBG | `core/common/basetypes.h:44–48` 有 DBG inline/非 DBG __forceinline；另定位 `common/shared/basetypes.h:46/48` 的同名定义，不声称实际选中哪个。A06a:302/512/538/917 是既有独立键；A06a:68–70、235–240、A06b:133–135/184–186 是 spot 计数的调试分支/布局，不造额外签名，回链 [P16](a06-p16-light-registration.md#evidence) 和 [P17](a06-p17-light-lifetime.md#evidence)。 |
| 头与声明 | `core/api/api_include.h:68–72` 实读 lights → lightdata → rendercontext 包含顺序；A06b 前置和配对声明、类内定义的包含实例分别作声明去重、定义单计。A06a/A06b 均有可执行定义，不作为零方法支持文件。 |

<a id="a06-ne08"></a>

`A06-NE08`：静态处置仅及共享定义/实际消费者；未证双架构有效 PCH/预处理绑定、计量标签、分配调用闭包或候选等责实现。候选根沿用 P17 的类型/寿命词搜索，并补查本包分配与计量专属词；未定位同责不判缺实现。下一取证：按有效配置确认展开、调用点、异常清理/堆配对和 ABI，再与候选对象存储绑定对账。+0 定位／+0 有限静态 Reviewed；不批准正式处置门，原待证不变。

<a id="next-scope"></a>

唯一后继 A06-P21：显式签名双向去重对账并回挂支持/待证；仅在有限对账闭合后登记 A07，不解锁正式门。
