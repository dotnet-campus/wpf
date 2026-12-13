# M08 X10／X11／X12 工厂选择：整组静态覆盖

<a id="x10-x12-static-closure"></a>

[原 X 工厂账](checklist-005.md#x10-factory-selector)与[原物理账](../../inventory/m08-device/files-003.md#L56-L58)分别反查。三文件实读至末尾，只判各自的包含与后端公开合同。

| 原组 | 全文件源证及本地闭合 |
| --- | --- |
| X10 | [`factory.hpp` 1–20][selector]：`#pragma once`；两宏都定义或都不定义时报错，仅定义其一选对应头。判断存在性而非数值；`D3DX9` 是注释/诊断拼写，不是第三选择宏。无方法体、类型别名或传递宏定义。 |
| X11 | [`factory9.hpp` 1–37][dx9]：单守卫 `D3D9EXTENSIONS`，九个直接包含，`dx_apiset=d3dx9` 和八个公开别名；不开启宏时不发布这些声明。本头不做互斥检查或模板显式实例化。 |
| X12 | [`xmfactory.hpp` 1–42][xm]：单守卫 `DIRECTXMATH`，一个公共头、五个基础头、八个后端头，`dx_apiset=xmath` 和八个同形别名；无直接 X24。保留源码 `xmath/` 大小写文本与物理目录的区别，不推定有效解析。 |

三组各零本地方法，均从静态差集移出；别名不能证明两个后端行为或 ABI 等价，包含目标留原组，正式门不动。

[selector]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/Factories/factory.hpp
[dx9]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/Factories/factory9.hpp
[xm]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/DirectXLayer/Factories/xmfactory.hpp
