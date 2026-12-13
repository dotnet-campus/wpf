# C11-P01 control util 项目与链接合同

Owner `M10-S2-C11` · [领取](c10-p01-util-pch.md#next) · [物理键](../../inventory/m10-abi/files-002.md#L25) · [原账](checklist-002.md#c11-task) · [权威账](index.md#c11-local) · [动态](../../reviews/m01-av/index.md#m10-c11-p01-next)。实读 `core/control/util/util.vcxproj:1–59` 全文，只计支持。

- :3–28 声明 Debug、Release 分别配 arm64、Win32、x64；:29–40 声明 `StaticLibrary`、禁用 CLR、目标名 `gcutil`，并导入三个属性文件，:58 导入 C++ 目标。列出的项目配置不等于实际解决方案选择或编译结果。
- :42–57 声明预编译头使用、项目目录搜索、`precomp.cpp` 创建和 `control.cpp` 编译。C10 已核源码生产／消费，不复计方法或 PCH 包。
- GUID `:38` 与 `core/control/dll/milctrl.vcxproj:38–40` 的项目引用一致；后者通过 `WpfGraphicsDir` 组成引用路径。只证静态引用，未证明解析路径、选定配置、库输出、最终链接输入或导出；仍 `NeedsEvidence`。

支持 +1、方法 +0／+0；C09 **15／15**，M10 **430／430**；C11 `PendingExpansion`，正式分母和门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P01：按[原队列](../../plans/m10-abi/queue-001.md#L46)领取 I01 的 `include/exports.cs` 文件头及首个导入族，声明与有体定义分账、每包最多五个方法，不复计 C03 或 Common/Graphics 同名文件。
