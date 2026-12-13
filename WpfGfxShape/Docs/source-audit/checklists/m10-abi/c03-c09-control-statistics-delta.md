# M10 C03／C09：control 统计生产、单位及复位

[原问题账](module-issue-reconciliation-c01-c11.md)最后 4 个未结转直接静态簇：C03-P07–P10、P11–P13 各一簇，C09-P01/P05 各一簇。复用[布局与标志](c03-c09-control-layout-render-flags-delta.md)，不重计已审方法。路径相对 WpfGfx。

| 字段职责 | 仓内生产、单位与复位 |
|---|---|
| 帧率与合成比例 | `core/uce/crossthreadcomposition.cpp:236–240,290,477–531` 在控件/QPC 条件下取合成起点；完成端计算整数毫秒，窗口严格大于 1000ms 才写入帧/秒与整数百分比，随后重置帧数、累计时间和起点。两个共享槽分别写，不是一个快照，也不是 GPU 呈现计数。 |
| 脏矩形与通用 QPC | `dirtyregion.cpp:35–53,302–326` 全局计数器只在相应非空剪裁分支递增，完成端更新 `DirtyRectAddRate`。`control.cpp:18–81` 的对象构造仅在静态支持位为真时取起点，后续 `Initialize` 只取频率/支持位；与全局计数器及 `partitionmanager.cpp:239–243` 的调用顺序相对照，所核链未见后置 Initialize 给既有对象重置首窗。该速率不满窗返回上次值，严格超过窗口才复位。未检查取样 QPC 的返回值；保留首窗、失败和整数乘除风险，不声称已观察到异常。 |
| 三角形、像素、纹理 | `core/hw/d3ddevice.h:1149` 累加 primitive 数；`d3ddevice.cpp:2648–2658` 至少有按源矩形（否则目标矩形）面积的像素生产边，非唯一像素或覆盖率；`hwbitmapcolorsource.cpp:3914–3921` 按脏矩形累加更新像素，不是上传调用次数。`d3ddevice.cpp:3093–3104,3173–3210` 在 D3D Present 内提交前分别更新当前、累计和最大；三角形 0 时不发布该组（保留上次当前值），纹理/像素的原计数另清零。各写/清零并不构成同一原子更新。 |
| 显存与普通目标数 | `d3dresource.cpp:302,320–381,844` 资源登记/移除以字节增减，只有控制对象存在且非 SW device 才改共享槽；Add 更新最大，Subtract 更新最小；映射默认零起点，未在该增减路径见首次最小值另设哨兵，不把该槽当驱动显存或保证非零。`hwdisplayrt.cpp:210–245` 与 `swhwndrt.cpp:215–249` 在对应构造/析构中增减目标数，不当作所有渲染面总数。 |
| 中间目标极值 | `hwsurfrt.cpp:2207`、`swsurfrt.cpp:1911` 分别写 HW/SW 当前计数；`core/meta/desktoprt.cpp:757–770` 在 Present 的 Cleanup 调 `UpdatePerFrameCounters`，并不以呈现成功为条件；`control.cpp:321–353` 读比较后更新最大，再清当前。`exports.cs:549–588` 托管暴露最大槽读写，写的是调用者给的值而非强制零。统计 getter 的 `UInt32`→`int` 和 setter 的逆向 cast 是声明事实，有效 checked 未证。 |

**差集与递延：** 4 簇静态生产/消费/复位余边已处置；不将待证初始值、有效布局、转换、并发窗口、原子组合或计数含义外推为正式结果。有效编译/布局与 sidecar/托管绑定属于产物；首窗、计时失败、溢出、并发更新/取样与失败呈现另行授权。C 域 24 个原簇均保留（构建 8、接入 7、布局/渲染 5、统计 4）；无新增方法/候选键，四格 `NotRun`，正式门未勾。只从[唯一动态](../../reviews/m01-av/index.md#m10-module-static-verification-next)领取。