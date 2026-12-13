# M10 A01-NE01：对象生产、首末引用与存储期

[A01 原簇](a01-interface-identity.md#a01-ne01)的有界直边；复用[12 个独立键及反配](module-verification-a01.md)和[A16 K0 转发](a16-p14-p15-com-object-delta.md)。以下生产者不另计 A01 键。

- **同一原生刷类的两种存储。** `core/api/api_brush.cpp:36–81` 的 `CMILBrushSolid::Create` 在堆上构造，成功时显式 AddRef 建首引用，赋色后交出指针并清局部；未交出的局部由本函数 Release。构造交 `CMILObject` 的工厂指针不是该处获取的工厂引用。`:131–149` 的派生查找回基类，不另交私有接口；`common/shared/milcom.cpp:20–94` 从零初始化，查询对返回接口加引用，Release 降到零才 delete。反例 `core/resources/solidcolorbrush.h:121` 将同类包入 `LocalMILObject` 成员，`solidcolorbrush.cpp:25–28,41–65` 析构注销监听，归实现时只返回 NoRef 成员地址；`api_base.h:109–172` 的 AddRef/Release 固定 1，DBG 额外计数与 QI 拒绝不改变成员存储主导。不得把成员 NoRef 当成堆创建交付或给它设计末次 Release 销毁。
- **候选对象先分槽族。** `Abi/ComIdentityExports.cs:10–23` 只转标准 IUnknown 槽 0/1/2；正例 `Abi/BitmapRenderTargetExports.cs:32–75,127–162` 的工厂生产 Vtable 与 References=1，QI 按 IID 选同一实例或目标内部视图并加引用，末次释放清目标相关资源及实例，具体有效对象仍由生产入口决定。反例 `Core/SoftwareBrushRealization.cs:96–136` 的图像实现每 primitive 建 `Abi/NativeResourceBrushRealization.cs:22–76` 的实例，尾部调用私有槽并归还 owner；其表 0/1/2 是 AddRef/Release/Delete，并非 IUnknown 三槽。不把私有绘制“画刷实现”当作 K0 对象，不从这一负证否定其他候选生产者。

**裁决：** 明确补齐本段可见的堆交付与成员借用两条原生路径、候选标准/私有槽边界；不证明所有对象已覆盖或同一实际对象跨导出。A01-NE01 保持开放，待冻结 DBG/非 DBG、x86/x64 对象布局和有效绑定，另获授权核身份、引用归还和释放；不新增方法/问题/勾选，四格 `NotRun`。调度仍见[唯一动态](../../reviews/m01-av/index.md#m10-module-static-verification-next)。