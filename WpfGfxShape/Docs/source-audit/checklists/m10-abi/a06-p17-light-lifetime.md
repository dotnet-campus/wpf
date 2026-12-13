# A06-P17 对象/灯集合寿命与复制

Owner `M10-S2-A06` · [领取](a06-p16-light-registration.md#next-scope) · [签名账](checklist-001.md#a06-task) · [权威账](index.md#a06-local) · [动态](../../reviews/m01-av/index.md#m10-a06-p17-next)。

<a id="evidence"></a>

实读 A06a:29–74、1010–1056，A06b:26–35、157–190；[登记](a06-p16-light-registration.md#evidence)只作为来源。

| 键 | 合同与边界 |
|---|---|
| `A06a:29` Reset | 清相机、环境 RGB（alpha 设 1）、点灯计数，重置模式、power=40、normal scale=-FLT_MAX、pass/handle 哨兵；仅 `true` 循环 delete 两数组所指灯，随后两数组 Reset(FALSE)；DBG 另清 spot 计数。不写四个材质色，不能认作全对象字节归零。|
| `A06b:30` 构造 | 类内调用默认 `Reset(false)`；非环境灯不是由这个入口堆建；Reset 未覆盖的成员不能由该调用推导初值。|
| `A06b:31` 析构 | 类内空体，成员仍按 C++ 析构；没有显式 Reset(true) 或逐灯 delete，成员容器释放不等于灯对象所有权。|
| `A06a:1010` Copy | 两数组依次清后复制指针元素（不克隆、无显式保活），两次成功后才按 `offsetof`／`sizeof` 字节复制数组前、后布局区间，包含配置相关尾部；IFC 直接退出无回滚。第一次失败可已清方向数组；第二次失败时方向数组已被替换而尾部计数尚未同步。无自复制防护：同对象时源数组在取数前已清，不能按保值复制使用。|

源边：定位 `uce/drawingcontext.cpp:305` 默认 Reset；类内构造至 Reset 与 Copy 至数组接口为实读边。无显式锁，不把调用串行或借用期限视为已证。候选生产根查 `CMILLightData|dynPointAndSpotLights|fDeleteLights` 无命中，避免用通用 Copy/Reset 词认定映射；[K4](../../plans/m10-abi/mapping.md#L15) 非寿命证据。

<a id="a06-ne05"></a>

`A06-NE05`：候选借用/拥有分支、成员布局与失败状态待证；从候选场景光源采集、绘制上下文清理追踪到复制消费者，分别核别名、自复制、两处追加失败及双架构/DBG 布局。原组分配宏不计入本包，需独立处置。+0 定位／+4 有限静态 Reviewed；原待证及正式门不动。

<a id="next-scope"></a>

唯一后继 A06-P18：光照计算启停与空间状态，限 `A06a:87/107/130/479`、`A06b:42/47/111`；共享转换保持调用边。
