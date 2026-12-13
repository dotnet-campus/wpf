# I01-P30 资源接口声明族

Owner `M10-S2-I01` · [领取](i01-p29-tail-notifications.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p30-next)。原 `WpfGfx/include/exports.cs:2860–2895`，`DUCE.IResource` 与文件终止闭括号/空行。无条件指令、无默认接口本体，以下七签名只计声明支持，不计导入或方法。

- `:2865` `DUCE.ResourceHandle AddRefOnChannel(Channel channel)`；`:2871` `void ReleaseOnChannel(Channel channel)`：同通道输入、加引用返回键而释放无返回值，声明不承诺对称异常处理或锁。
- `:2867` `int GetChannelCount()`；`:2869` `DUCE.Channel GetChannel(int index)`：只给计数／索引形状，不为两次调用提供快照或边界合同。
- `:2873` `DUCE.ResourceHandle GetHandle(Channel channel)`；`:2881` `DUCE.ResourceHandle Get3DHandle(Channel channel)`：同形但不同槽语义，注释以视口双代理作线索。
- `:2887–2889` `void RemoveChildFromParent(IResource parent, DUCE.Channel channel)`：明确父接口与通道，不保证任何实现都能移除。实读 `PresentationCore/System/Windows/Media3D/Visual3D.cs:86–115`：3D 键来自 `_proxy`，移除走父 3D 键与本对象键到 P25；对应本体不归本文件，不计。

接口分发、不同资源实现的支持边界、引用所有权、枚举一致性和候选等价仍 `NeedsEvidence`；后续按实际实现及调用链核证，不以接口注释代表所有实现。独立支持 +1（七接口声明），方法 +0／+0、导入不增。I01 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P31：对原 `WpfGfx/include/exports.cs` 的既有 P01–P30 窗口、显式定义键、支持声明、物理归属与项目纳入做只读差集对账；缺口保持待证，不能用到达 EOF 代替完整分母。
