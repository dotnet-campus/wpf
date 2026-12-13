# A16-P19–P20 位图目标直接消费合同

Owner `M10-S2-A16` · [原签名账](checklist-001.md#a16-task) · [原待证](module-issue-reconciliation-a16-d07.md#a16-issues)。共同生产边复用 [P16](a16-p16-bitmap-target-delta.md)，只核它交付的本地软件目标，不把结果推及任意外部槽。原原生路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx`，候选路径相对 `WpfGfxShape/Code/WpfGfxShape`。

<a id="p19"></a>
## P19 `A16:140`：WIC 输出与临时引用

- [原包装](a16-p19-get-bitmap.md)的本地生产细节：`core/sw/swlib/swsurfrt.cpp:2222–2234` 直接交出表面并 AddRef，已完成创建的软件对象在此没有普通失败分支；`common/scanop/bitmapwrappers.cpp:331–358,463–483` 另建 WGX→WIC 包装器、持有表面引用并公开 `IWICBitmap`／`IWICBitmapSource`，析构归还。原出口统一放临时位图；包装分配失败不改调用方出参。
- 候选 `Abi/BitmapRenderTargetExports.cs:46–58,163–190` 的本地槽 9 即 `GetMilBitmap`：先清本地槽、QI MIL 接口，以 `E_NOINTERFACE` 为条件才改走适配器；成功后出口 QI 获得 WIC 接口并释放临时 MIL 引用，不总是创建独立 WIC 包装。外部槽 9 若失败却写入持有引用，候选在进入 `finally` 前返回，原包装则清理其非空临时引用；这是条件性源码差异，不断言本地槽或合规外部对象会这样返回。候选有效出参较早清零；末尾 WIC QI 的失败写槽仍受该接口实现约束。
- 直接调用：`src/Microsoft.DotNet.Wpf/src/Common/Graphics/wgx_exports.cs:15–25` 的导入与 `PresentationCore/System/Windows/Media/Imaging/RenderTargetBitmap.cs:233–260` 对应。后者用 P16 创建目标，再取位图；只在 HRESULT 成功后计算大小并保存为 `WicSourceHandle`，与目标句柄分开持有；释放入口沿用 [P14/P15](a16-p14-p15-com-object-delta.md)。
- [x] P19 静态交付处置：本地生产、失败清理分歧与 WIC 消费链已核；不追未知外部对象实现。
- [ ] P19 正式待证：另行授权后核两架构实际导入和槽绑定；用成功目标及受控失败槽记录 HRESULT、哨兵、身份 QI、目标先于 WIC 释放后的可读性与引用平衡。风险为错误使用陈旧输出或泄漏失败临时引用；不把非标准失败槽假设当成已观测问题。

<a id="p20"></a>
## P20 `A16:166`：透明清屏与浮点状态

- [原包装](a16-p20-clear.md)向同一目标取渲染接口，`core/common/AliasedClip.h:17–48` 的首字段是原生 `BOOL`，后接 `CMilRectF`；空裁剪只设置该标志，`core/common/rtutils.cpp:257–283` 直接选整个非空表面，不读矩形。`core/sw/swlib/swsurfrt.cpp:247–320,2059–2069` 走软件写锁、按表面界限求范围，失败也解锁。`common/shared/real.cpp:19–94` 的 x87 保存、必要时设单精度／舍入及恢复受 `_X86_` 宏约束；不能把此精度合同推广到 x64。
- 候选 `Abi/BitmapRenderTargetExports.cs:46–54,202–225,244–305` 源码槽 4 指向本地 `Clear`；顺序结构为 `int` 加四个 `float`，`IsNull=1` 时走全宽高，不读矩形；16/26 分支取写锁后以 stride 和长度限界，四分量传零。非 16/26 的回退不是 P16 本地生产白名单内的主路径。没有对应 x87 守卫；这里只核空裁剪语义，不声明完整布局、舍入或字节等价。
- 同一托管导入文件 `:21–25` 与 `RenderTargetBitmap.cs:190–217`：HRESULT 成功才标记源未缓存、关闭旧转换句柄、安排更新并通知；失败不走此刷新路径。
- [x] P20 静态交付处置：本地槽、空裁剪的直接消费、x86 条件和托管刷新门已核；不扩大到任意非空裁剪或硬件目标。
- [ ] P20 正式待证：另行授权后针对有效 x86/x64 软件目标核接口布局、预填非零图面的 16/26 全面透明清除、失败后刷新状态及 x86 调用前后浮点控制字；风险为漏清、失败后内容不同步或浮点状态变化。

两个原正式簇保留；未增签名、候选或问题计数，四格 `NotRun`，`Stage3=GlobalLocked`。
