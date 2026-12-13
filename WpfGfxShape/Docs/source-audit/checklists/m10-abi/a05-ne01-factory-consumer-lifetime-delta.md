# A05-NE01 工厂出口直接消费、初始化失败与寿命

Owner `M10-S2-A05` · [原簇](a05-p11-create-factory.md#a05-ne01) · [原组](checklist-001.md#a05-task) · [静态处置](a05-factory-static-closure.md#a05-disposition)。源码路径下文相对于 `src/Microsoft.DotNet.Wpf/src`。仅核出口、直接创建者及一跳清理支持，不追各位图／显示／设备分支。

## 全集（传递复核，不重审）

[P10 原始定位 → P22 逐键往返](a05-p22-reconciliation.md#evidence)给出 14 个 `A05a`＋1 个 `A05b` 显式定义，定位减原签名、反向和重复均为 0。[静态收口](a05-factory-static-closure.md)逐条追加不相交的 `A05b:38@54–56` 与 `A05b:39@222–227`，分别为 3 COM、6 分配；与[模块核验](module-verification-a03-a11.md#a05-verification)及[权威账](index.md#a05-closeout)传递吻合：两文件，24／24，双向差集及重复均为 0。宏共享体、`IMILCoreFactory` 槽声明、[D05 DEF/候选同名声明](d05-p03-com-factory-exports.md)不加键。

## 本次处置的三束直接余边

1. **出口 → 消费与发布。** 限 `src` 的 `MILCreateFactory` 精确词命中为原定义（`core/api/api_factory.cpp:29`）、声明及注释、DEF 和 `PresentationCore/System/Windows/Media/UnsafeNativeMethodsMilCoreApi.cs:1087–1091` 导入；`MILFactory2.CreateFactory` 的精确调用见同目录 `FactoryMaker.cs:21–36`。静态缓存为空才在锁内 `out s_pFactory`，`HRESULT.Check` 返回后才增实例数及置有效；Dispose/终结在有效对象分支减数，最后一个通过 `MILUnknown.ReleaseInterface` 释放并清缓存（:40–80）；`FactoryPtr` 返回裸指针 (:83–90)，不是新引用，也不把相邻 WIC 缓存改归 A05。原 `WpfGfx/include/wgx_sdk_version.h:17` 与 processed 头 :39 均为 `0x200184C0`，与 K1 文本同值；`wgx_error.h:43` 仅证失败码别名指向 `WINCODEC_ERR_UNSUPPORTEDVERSION`。原导出仅成功写有效槽，不用托管 `out` 推出失败槽归零。位置与命名不证明有效装载。
2. **内部创建 → 失败与交接。** `WpfGfx/core/uce/composition.cpp:105–144` 是另一个精确 `CMILFactory::Create(` 调用，不经过导出的版本检查；局部先置空，目标管理器、缓存管理器、字形缓存均通过才 `SetInterface` 入成员，Cleanup 总处理局部引用，析构 :90 另释放成员。`api_factory.cpp:75–97,138–155` 的 Init 失败清理回边接 [P12](a05-p12-factory-lifetime.md#evidence) 与静态收口的基类末次 Release。`WpfGfx/shared/util/UtilLib/Locks.h:54–86` 从未初始化开始，Win32 初始化成功才置位，析构仅在置位时删锁。`instrumentationapi.h:242–243,707,737–742,897` 提供 `RRETURN3`、失败跳转、Win32 失败及 OOM 的仓内宏路径，不当作实际预处理结果。
3. **寿命 → 设备管理器和诊断。** `WpfGfx/core/hw/d3ddevicemanager.cpp:105–123,368–415` 的 Get/Release 是同一全局管理器的 caller 账，不是返回 COM 引用；在管理锁内增减，只有归零才进入已加载 D3D／显示集及待切换显示集的清理分支，不删除全局对象。`WpfGfx/core/common/AssertDllInUse.h:28–41` 的 Enter/Leave 仅 DBG 更新计数，非 DBG 为空，不能解释成模块保活。K1 沿用 [P11/P12](a05-p11-create-factory.md#evidence) 的对象与槽文本对照，不从未见原清理链推断候选整体缺失。

**净减：3 束有界静态余边；正式簇 −0、方法 +0／+0。** A05-NE01 保留：需有效 x86/x64 宏、SDK 及错误常量，原／候选真实导出、槽、接口指针调整、身份和消费者绑定；失败输出、引用／锁／设备交错及末次释放需另行授权观察。四格 `NotRun`，`Stage3=GlobalLocked`。
