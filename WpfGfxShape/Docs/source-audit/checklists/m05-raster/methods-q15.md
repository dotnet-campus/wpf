# M05 Q15：软件光栅初始化与关闭

[组门](checklist-001.md#L76) · [类进度](class-progress.md)。F029=`core/sw/swlib/swinit.cpp`，F030=`core/sw/swinit.h`。静态正常兼容性；四格 NotRun，Stage3GlobalLocked。

<a id="q15-closeout"></a>
## B01 · 自由函数、条件支持与局部组末

- [x] `HRESULT SwStartup()` · F029:36–107 ↔ F030:22 · [B01](#q15-closeout)：全局选路标志初始 false；PRERELEASE 才查询用户配置的两个禁用值，读取成功且大小合约满足才采用；不禁用且 CPU 声明对应能力时置 true。函数不是每次重写两个标志。最后初始化 JIT 锁并传回失败，不声明回滚此前选路。
- [x] `void SwShutdown()` · F029:109–113 ↔ F030:23 · [B01](#q15-closeout)：委托反初始化同一锁，不在此重置 CPU 标志。

`core/common/milcoredllentry.cpp:94–96,148–150` 文本显示一般启动→SW→HW，退出 HW→SW→一般关闭；不扩审其余模块。F029 PCH 及 `sw.vcxproj:77` 编译项 → `sw.h:79` 引 F030；F030:25–26 是标志声明，:28 `HwShutdown` 不计本地定义。支撑 CPU 分支是配置证据，不证明实际架构选择。

**Q15-NE01**：候选 `Direct3D9SoftwareRasterizer.cs:119–151` 是按显示状态和锁缓存软件设备注册结果，不证明对应进程级 SW 初始化、SIMD 标志或 JIT 锁寿命。验收须匹配实际启动/关闭入口、各分支消费者和失败传播；不因职责相近认定等价。局部 **2 个自由函数、0 类、2 个支持片**。正式验收待证，不阻塞 Q16。
