# M08 S17 ShaderGen 调度与构建支持（静态整组）

<a id="s17-shadergen-entry-support-review"></a>

[原队列 Q／CA](../../plans/m08-device/queue-002.md#L27) · [六个物理键](../../inventory/m08-device/files-003.md#L41-L46)。逐文件读至末尾，不执行工具或触发导入。

| 原文件 | 已审本地定义／支持合同 |
| --- | --- |
| S17a [main.cpp 1–50][main] | 唯一显式函数 `int __cdecl main()`，20–49。旧 C++ 生成分支被注释；用 `CResourceGen`、RC/header 相对输出、起始 ID 100；按 11A、11L、20A、20L 调度，首个失败进入统一 cleanup；以 HRESULT 成功/失败分别打印与返回 0/1。空类不加定义；局部资源对象离开 `main` 析构，打印结果不证明关闭成功。 |
| S17b [precomp.cpp 1–6][pcpp] | 只包含 `precomp.h`；是项目声明的 PCH 编译单元，不是独立定义或已生成 PCH。 |
| S17c [precomp.h 1–27][ph] | 置 `WIN32_LEAN_AND_MEAN`（若未定义），引入系统/COM/D3DX 与四个本地头；由 PCH 单元和工具实现消费，无本地方法。 |
| S17d [shadergen.nativeproj 1–37][proj] | 声明 PROGRAM、PCH、RC、四个 CPP、SDK 库和 `BinplaceRoot`；旧导入路径依赖 `_NTDRIVE`/`_NTROOT`。这是项目文本而非有效构建绑定。 |
| S17e [shadergen.rc 1–7][rc] | 仅包含 `fxver.h` 和 `fxver.rc`，由项目 `RCResourceFile` 引用；区别于工具输出的 `Shaders.rc`，不推断外部资源实际解析。 |
| S17f [tools.h 1–10][tools] | 四条支持宏，无独立方法。`IFC` 写入 `hr` 并检查失败，`IFH`/`IFCOOM` 在空时分别写 `E_FAIL`/`E_OUTOFMEMORY` 并转 cleanup；释放宏只在非空时调用 `Release` 并清空变量。直接消费见 `main`、S14/S15/S16，不重计其方法。 |

本组 **1** 静态定义（a +1，其余 0），五个支持文件均覆盖。S13 输入、S14–S16 方法和 H80/H81 资源消费留原组；有效导入、SDK/PCH/RC 解析、工具与产物绑定、候选和运行留待证。移出静态差集，不勾正式门。

[main]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/ShaderGen/main.cpp#L1-L50
[pcpp]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/ShaderGen/precomp.cpp#L1-L6
[ph]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/ShaderGen/precomp.h#L1-L27
[proj]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/ShaderGen/shadergen.nativeproj#L1-L37
[rc]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/ShaderGen/shadergen.rc#L1-L7
[tools]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/ShaderGen/tools.h#L1-L10
