# A16-P16 工厂位图目标：合同余差

Owner `M10-S2-A16` · [原簇](module-issue-reconciliation-a16-d07.md#a16-issues) · [原出口](a16-p16-factory-target.md) · [A05 位图](a05-p14-bitmap-target.md)／[WIC](a05-p15-wic-target.md) · [P14/P15 生产与身份](a16-p14-p15-com-object-delta.md)。只补 `A16:54/:94`；签名、包装、工厂槽与生产边沿用既有证据。下述原路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx`，候选相对 `WpfGfxShape/Code/WpfGfxShape`。

## 数值、分支与输出

- `:54`：`include/Generated/wgx_misc.h:670–696` 给出 Default/SoftwareOnly/HardwareOnly/Null = 0/1/2/3；`include/Generated/wincodec_private_generated.h:252,309` 给出 PBGRA32/PRGBA128Float = 16/26。`core/api/api_factory.cpp:261–310` 与候选 `Abi/BitmapRenderTargetExports.cs:85–93` 的顺序相同：基本参数 → 拒绝高位或 3（不是创建空目标）→ 拒绝其他格式 → 2 返回未实现，0/1 进软件。原生 `include/wgx_error.h:36,45` 分别别名到 `E_NOTIMPL` 与 `WINCODEC_ERR_UNSUPPORTEDPIXELFORMAT`，候选对应 `0x80004001` 与 `0x88982F80`（出口文件 `:10`、`Core/Direct3D9Factory.cs:45`）；不以托管镜像中的常量替代原生宏。非空出参在前置失败时保持原值，两侧进入软件创建才先清零。
- 原软件路径 `core/sw/swlib/swsurfrt.cpp:1869–1927,1959–1999`：内部位图分配和 DPI 设置失败时已清零；目标分配或 `SetSurface` 失败也无目标写出；成功以 QI 交一个目标引用，释放构造引用及位图临时引用。`SetSurface:65–132` 持有表面引用，失败时构造目标释放走清理（`:37–63`）。候选 `Abi/BitmapRenderTargetExports.cs:105–125,148–162` 清零后才分配，成功移交位图引用给首引用为 1 的目标；失败释放未移交位图，目标归零释放位图。这些是直接生产边，不推导底层分配与 DPI 结果必相同。
- `:94`：两边空工厂或 bitmap 早返不写有效出参。原 `core/api/api_factory.cpp:349–387` 先创建 WIC 包装；`common/scanop/bitmapwrappers.cpp:724–751` 的分配失败只涉及本地包装槽，不触及调用方出参。包装构造 AddRef 输入、析构归还；工厂放本地包装引用，目标 `SetSurface` 留存自己的包装引用。候选 `Abi/BitmapRenderTargetExports.cs:343–389` 过空参检查即清零，WIC QI、适配或格式检查失败均在其后；成功转交所持 WIC 视图，退出放未移交引用，目标归零归还。分歧是清零时点及中间引用路径；外部 QI 行为不由候选源码保证。
- `:94` 格式差异：原包装转发 GetPixelFormat，经 [`WicPfToMil`](i17-wic-private-static-closure.md) 取同族 GUID 尾字节；`SetSurface` 还取尺寸、色彩空间、DPI，要求非索引且 >8bpp（`common/shared/pixelformatutils.h:332–399`）。例如同族 24bpp BGR 通过原格式门（其他步骤仍须成功）；候选 `Abi/SoftwareBitmap.cs:120–126` 解码后只放行 16/26（出口文件 `:374–377`），对该输入在格式门返回 unsupported、出参为零。已证源码分支差异，不宣称原 DLL 总能创建该目标。

## 逐簇静态处置

- [x] P16 静态交付处置：限定本地工厂、两条创建路径及直接目标／包装释放边，原簇列出的可读数值、分支、写槽与所有权均已取证；不扩到任意外部对象及分配器内部。
- [ ] 正式验收待证：有效 x86/x64 工厂身份、导入与调用绑定仍须核对实际产物；仅运行可确认的部分保留 `NeedsEvidence`。另行授权后用两架构对照有效工厂，以非零哨兵覆盖早返、WIC 包装创建失败与候选 QI/格式失败，记录 HRESULT/写槽；用 24bpp BGR 与两白名单格式记录实际接受范围；对成功对象核目标末次 Release、输入独立释放顺序及失败引用平衡。风险为失败后误用陈旧地址或引用失配。此项未验收，四格 `NotRun`，模块正式门不变，`Stage3=GlobalLocked`。
