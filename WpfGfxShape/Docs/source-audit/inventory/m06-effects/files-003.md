# M06 物理清单 003：Compiler、PixelShader、Platform

[计划](../../plans/m06-effects/index.md) · [001](files-001.md) · [002](files-002.md)
R=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；完整路径均相对R。
全部owner=M06；NE=NeedsEvidence，B=Build；枚举FileListed，方法页未建立/Unknown。
NE纳入来源/定义盘点，B纳入配置/包含合同；无排除。mapping=NeedsEvidence、review=NotReviewed。

| fileId | 原始物理路径 | owner | 分类 | 唯一组 | 纳入理由 |
|---|---|---|---|---|---|
| F087 | core/fxjit/Compiler/Assemble.cpp | M06 | NE | C-Assemble | 编码定义 |
| F088 | core/fxjit/Compiler/Assemble.h | M06 | NE | C-Assemble | 编码接口 |
| F089 | core/fxjit/Compiler/BitArray.h | M06 | NE | C-BitArray | 位集/内联；[本地签名与布局证据](../../checklists/m06-effects/methods-c-bitarray.md#c-bitarray-contract) |
| F090 | core/fxjit/Compiler/Bubbler.cpp | M06 | NE | C-Bubbler | 排序定义 |
| F091 | core/fxjit/Compiler/Bubbler.h | M06 | NE | C-Bubbler | 排序接口 |
| F092 | core/fxjit/Compiler/Coder86.h | M06 | NE | C-Coder86 | 编码/架构 |
| F093 | core/fxjit/Compiler/Compiler.vcxproj | M06 | B | C-build | 项目配置 |
| F094 | core/fxjit/Compiler/DependencyGraph.cpp | M06 | NE | C-DependencyGraph | 依赖图 |
| F095 | core/fxjit/Compiler/Dump.cpp | M06 | NE | C-Dump | 诊断/条件实现待核 |
| F096 | core/fxjit/Compiler/FlowControl.cpp | M06 | NE | C-FlowControl | 控制流 |
| F097 | core/fxjit/Compiler/FlushMemory.cpp | M06 | NE | C-FlushMemory | 内存状态 |
| F098 | core/fxjit/Compiler/FlushMemory.h | M06 | NE | C-FlushMemory | 状态接口 |
| F099 | core/fxjit/Compiler/Locator.cpp | M06 | NE | C-Locator | 定位定义 |
| F100 | core/fxjit/Compiler/Locator.h | M06 | NE | C-Locator | 定位接口 |
| F101 | core/fxjit/Compiler/makefile | M06 | B | C-build | 构建入口 |
| F102 | core/fxjit/Compiler/Mapper.cpp | M06 | NE | C-Mapper | 映射定义 |
| F103 | core/fxjit/Compiler/Mapper.h | M06 | NE | C-Mapper | 映射接口 |
| F104 | core/fxjit/Compiler/Operator.cpp | M06 | NE | C-Operator | 操作定义 |
| F105 | core/fxjit/Compiler/Operator.h | M06 | NE | C-Operator | 操作接口 |
| F106 | core/fxjit/Compiler/OperatorFlags.cpp | M06 | NE | C-OperatorFlags | 操作属性 |
| F107 | core/fxjit/Compiler/OperatorOpcodes.cpp | M06 | NE | C-OperatorOpcodes | 操作编码 |
| F108 | core/fxjit/Compiler/precomp.cpp | M06 | NE | C-pch | PCH翻译单元 |
| F109 | core/fxjit/Compiler/precomp.h | M06 | NE | C-pch | 包含依赖 |
| F110 | core/fxjit/Compiler/program.cpp | M06 | NE | C-Program | 程序定义 |
| F111 | core/fxjit/Compiler/Program.h | M06 | NE | C-Program | 程序接口 |
| F112 | core/fxjit/Compiler/Register.h | M06 | NE | C-Register | 寄存器定义 |
| F113 | core/fxjit/Compiler/Shuffle.cpp | M06 | NE | C-Shuffle | 调度 |
| F114 | core/fxjit/Compiler/ShuffleRegs.cpp | M06 | NE | C-ShuffleRegs | 寄存器调度 |
| F115 | core/fxjit/Compiler/ShuffleRegs.h | M06 | NE | C-ShuffleRegs | 调度接口 |
| F116 | core/fxjit/PixelShader/d3d9caps.h | M06 | NE | P-caps | 能力协议/来源待核 |
| F117 | core/fxjit/PixelShader/d3d9types.h | M06 | NE | P-d3dtypes | D3D类型/来源待核 |
| F118 | core/fxjit/PixelShader/d3dhal.h | M06 | NE | P-d3dhal | HAL协议/来源待核 |
| F119 | core/fxjit/PixelShader/macros.h | M06 | NE | P-macros | 翻译宏 |
| F120 | core/fxjit/PixelShader/makefile | M06 | B | P-build | 构建入口 |
| F121 | core/fxjit/PixelShader/PixelShader.vcxproj | M06 | B | P-build | 项目配置 |
| F122 | core/fxjit/PixelShader/precomp.cpp | M06 | NE | P-pch | PCH翻译单元 |
| F123 | core/fxjit/PixelShader/precomp.h | M06 | NE | P-pch | 包含依赖 |
| F124 | core/fxjit/PixelShader/pshader.cpp | M06 | NE | P-shader | 像素程序定义 |
| F125 | core/fxjit/PixelShader/pstrans.cpp | M06 | NE | P-trans | 翻译定义 |
| F126 | core/fxjit/PixelShader/pstrans.hpp | M06 | NE | P-trans | 翻译接口 |
| F127 | core/fxjit/PixelShader/rdpstrans.cpp | M06 | NE | P-rdtrans | 翻译辅助定义 |
| F128 | core/fxjit/PixelShader/rdpstrans.h | M06 | NE | P-rdtrans | 翻译辅助接口 |
| F129 | core/fxjit/PixelShader/shaderreg.cpp | M06 | NE | P-reg | shader寄存器定义 |
| F130 | core/fxjit/PixelShader/shaderreg.h | M06 | NE | P-reg | shader寄存器接口 |
| F131 | core/fxjit/PixelShader/windowsshim.h | M06 | NE | P-shim | 系统适配 |
| F132 | core/fxjit/Platform/makefile | M06 | B | L-build | 构建入口 |
| F133 | core/fxjit/Platform/Platform.cpp | M06 | NE | L-platform | 平台支持 |
| F134 | core/fxjit/Platform/Platform.vcxproj | M06 | B | L-build | 项目配置 |
| F135 | core/fxjit/Platform/precomp.cpp | M06 | NE | L-pch | PCH翻译单元 |
| F136 | core/fxjit/Platform/precomp.h | M06 | NE | L-pch | 包含依赖 |

## 对账

- Compiler逐目录29文件；PixelShader逐目录16文件；Platform递归列表5文件；均无更深目录/截断。
- 本页50文件=29+16+5，NE44/B6；001页38+002页48+本页50=136。
- 总effects5，fxjit131=根2+Collector31+Public48+Compiler29+PixelShader16+Platform5。
- fxjit共5子目录；effects共0子目录；完整文件枚举0排除。
- 总分类NE125/B11；Handwritten/Generated/ThirdParty/Data/Tool/Debug已确认各0，不证明NE无此来源。
- d3d头不能凭名字判ThirdParty；Dump.cpp不能凭名字判Debug排除；precomp不可默认为无执行定义。
- x86/x64均NotRun；物理完整不等于类型/方法完整。
