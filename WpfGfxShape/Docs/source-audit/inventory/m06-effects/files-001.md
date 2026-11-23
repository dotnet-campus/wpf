# M06 物理清单 001：effects、fxjit根与Collector

[计划](../../plans/m06-effects/index.md) · [002 Public](files-002.md) · [003其余子树](files-003.md)
原始根 R=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；路径均相对R，保留物理大小写。
全部owner=M06；NE=NeedsEvidence（内容/生成/第三方来源待核），B=Build。
每行枚举=FileListed，方法页=未建立/Unknown，review=NotReviewed，mapping=NeedsEvidence。
NE纳入后续来源与方法盘点；B纳入配置/包含合同盘点，均不排除物理分母。
唯一逻辑组为队列键；跨Collector/Public配对不合并物理文件。

| fileId | 原始物理路径 | owner | 分类 | 唯一组 | 纳入理由 |
|---|---|---|---|---|---|
| F001 | common/effects/effectlist.cpp | M06 | NE | E-list | 效果列表定义 |
| F002 | common/effects/effectlist.h | M06 | NE | E-list | 列表声明/内联待核 |
| F003 | common/effects/effects.vcxproj | M06 | B | E-build | 项目配置 |
| F004 | common/effects/precomp.cpp | M06 | NE | E-pch | PCH翻译单元 |
| F005 | common/effects/precomp.hpp | M06 | NE | E-pch | 包含依赖 |
| F006 | core/fxjit/Directory.Build.Props | M06 | B | J-build | 父级与本地导入 |
| F007 | core/fxjit/fxjit.props | M06 | B | J-build | 公共包含路径 |
| F008 | core/fxjit/Collector/Branch.cpp | M06 | NE | J-Branch | 分支收集 |
| F009 | core/fxjit/Collector/Collector.vcxproj | M06 | B | J-collector-build | 项目配置 |
| F010 | core/fxjit/Collector/C_f32x1.cpp | M06 | NE | J-C_f32x1 | 标量浮点收集 |
| F011 | core/fxjit/Collector/C_f32x4.cpp | M06 | NE | J-C_f32x4 | 向量浮点收集 |
| F012 | core/fxjit/Collector/C_LazyVar.cpp | M06 | NE | J-C_LazyVar | 延迟变量 |
| F013 | core/fxjit/Collector/C_s16x8.cpp | M06 | NE | J-C_s16x8 | 有符号向量 |
| F014 | core/fxjit/Collector/C_s32x4.cpp | M06 | NE | J-C_s32x4 | 有符号向量 |
| F015 | core/fxjit/Collector/C_u128x1.cpp | M06 | NE | J-C_u128x1 | 无符号向量 |
| F016 | core/fxjit/Collector/C_u16x4.cpp | M06 | NE | J-C_u16x4 | 短向量 |
| F017 | core/fxjit/Collector/C_u16x8.cpp | M06 | NE | J-C_u16x8 | 无符号向量 |
| F018 | core/fxjit/Collector/C_u32.cpp | M06 | NE | J-C_u32 | 无符号标量 |
| F019 | core/fxjit/Collector/C_u32x2.cpp | M06 | NE | J-C_u32x2 | 短向量 |
| F020 | core/fxjit/Collector/C_u32x4.cpp | M06 | NE | J-C_u32x4 | 无符号向量 |
| F021 | core/fxjit/Collector/C_u64.cpp | M06 | NE | J-C_u64 | 宽标量 |
| F022 | core/fxjit/Collector/C_u64x1.cpp | M06 | NE | J-C_u64x1 | 短向量 |
| F023 | core/fxjit/Collector/C_u64x2.cpp | M06 | NE | J-C_u64x2 | 无符号向量 |
| F024 | core/fxjit/Collector/C_u8x16.cpp | M06 | NE | J-C_u8x16 | 字节向量 |
| F025 | core/fxjit/Collector/C_u8x8.cpp | M06 | NE | J-C_u8x8 | 短字节向量 |
| F026 | core/fxjit/Collector/jitteraccess.cpp | M06 | NE | J-access | 收集接口 |
| F027 | core/fxjit/Collector/makefile | M06 | B | J-collector-build | 构建入口 |
| F028 | core/fxjit/Collector/MmValue.cpp | M06 | NE | J-MmValue | MM值表示 |
| F029 | core/fxjit/Collector/precomp.cpp | M06 | NE | J-collector-pch | PCH翻译单元 |
| F030 | core/fxjit/Collector/precomp.h | M06 | NE | J-collector-pch | 包含依赖 |
| F031 | core/fxjit/Collector/PVOID.cpp | M06 | NE | J-PVOID | 指针收集 |
| F032 | core/fxjit/Collector/P_f32x1.cpp | M06 | NE | J-P_f32x1 | 浮点指针 |
| F033 | core/fxjit/Collector/P_f32x4.cpp | M06 | NE | J-P_f32x4 | 向量指针 |
| F034 | core/fxjit/Collector/P_u16.cpp | M06 | NE | J-P_u16 | 字指针 |
| F035 | core/fxjit/Collector/P_u16x8.cpp | M06 | NE | J-P_u16x8 | 向量指针 |
| F036 | core/fxjit/Collector/P_u32.cpp | M06 | NE | J-P_u32 | 标量指针 |
| F037 | core/fxjit/Collector/P_u32x4.cpp | M06 | NE | J-P_u32x4 | 向量指针 |
| F038 | core/fxjit/Collector/XmmValue.cpp | M06 | NE | J-XmmValue | XMM值表示 |

## 枚举证据及计数

- 两原始范围递归枚举maxResults=500；fxjit五子目录，未出现截断提示。
- Collector另逐目录核对maxResults=150：31文件、0子目录。
- 本页38文件=effects5+fxjit根2+Collector31；NE33/B5，0排除。
- 目录不计文件；项目重复Include不增加fileId；构建脚本只登记，不执行。
- 纳入理由是文件级规划标签，不代表已核读实现或来源分类已确认。
- 全部类型/方法/可执行内联、宏、模板、条件分支待第二阶段每小批先枚举；不制造空方法页。
