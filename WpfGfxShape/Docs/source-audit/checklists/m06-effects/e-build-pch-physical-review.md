# M06 Effects：E-build／E-pch 原件覆盖对账

<a id="e-build-pch-physical"></a>

[原 E-build](checklist-001.md#e-build-task) · [原 E-pch](checklist-001.md#e-pch-task) · [原清册](../../inventory/m06-effects/files-001.md#L14) · [C0](../../plans/m06-effects/mapping.md#L10)。2 个原组、3 个物理文件，一次支持批；既有 [E-list 依赖截面](methods-e-list.md#L17)只回链，不重审实现。

| 原件 | 全文范围 | 静态证据 |
|---|---|---|
| E-build F003 `effects.vcxproj` | 1–59 | 本地配置矩阵 Debug/Release × Win32/x64/arm64；声明非 CLR 静态库，目标名 `effects`。文本先导入默认 C++ 属性，再导入 `WpfCppProps` 和 C++ 属性，尾部导入 C++ targets。默认 `ClCompile` 使用 `precomp.hpp` 并追加项目目录。仅列两个本地编译项：`precomp.cpp` 明示 `Create`，`effectlist.cpp` 无本地覆写；两项未见项目项条件或排除。无本地源码体或附加任务定义。 |
| E-pch F004 `precomp.cpp` | 1–6 | 仅署名及一个尖括号包含 `precomp.hpp`；没有本地方法、宏或条件。F003:50–53 仅为创建者声明。 |
| E-pch F005 `precomp.hpp` | 1–33 | 全部执行性文本为五个包含：`wpfsdl.h`、`std.h`、共享头、内部 GUID 头、`effectlist.h`，依次出现。无本地分支、宏、包含保护或显式函数定义。未把传递头内定义计入 F005。 |

**支持与映射。** F003 的 `Create/Use` 与 F004:6、F005 的包含列表相符，E-list 的使用边沿旧截面；仅能建立本地文本对应，不能证明最终导入后的项、首选包含目录或实际产物。既有 C0 没有建立候选原生 PCH 对等项，托管默认编译行为不能充当等价证据。

**差集。** 原件 3/3、本地正文未展开差集为 0，0 个本地 C++ 定义，已有方法计数不动。正式待证另列：实际配置/导入、继承项目项、头解析、PCH 创建和消费的有效绑定、编译/链接证据及 C0。均未执行或推断，四格 NotRun、Stage3GlobalLocked。
