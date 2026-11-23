# M06 物理清单 002：Public

[计划](../../plans/m06-effects/index.md) · [001](files-001.md) · [003](files-003.md)
R=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；下表完整路径相对R。
全部owner=M06、分类NE=NeedsEvidence、枚举FileListed、方法页未建立/Unknown。
全部mapping=NeedsEvidence、review=NotReviewed；纳入声明/内联/布局与来源盘点，无排除。
配对定义见001/003，声明与定义后续用methodId关联不重复计数。

| fileId | 原始物理路径 | owner | 分类 | 唯一组 | 纳入理由 |
|---|---|---|---|---|---|
| F039 | core/fxjit/Public/Branch.h | M06 | NE | J-Branch | 分支接口 |
| F040 | core/fxjit/Public/C_f32x1.h | M06 | NE | J-C_f32x1 | 浮点接口 |
| F041 | core/fxjit/Public/C_f32x4.h | M06 | NE | J-C_f32x4 | 浮点向量接口 |
| F042 | core/fxjit/Public/C_LazyVar.h | M06 | NE | J-C_LazyVar | 延迟变量接口 |
| F043 | core/fxjit/Public/C_s16x8.h | M06 | NE | J-C_s16x8 | 向量接口 |
| F044 | core/fxjit/Public/C_s32.h | M06 | NE | J-C_s32 | 标量/内联待核 |
| F045 | core/fxjit/Public/C_s32x4.h | M06 | NE | J-C_s32x4 | 向量接口 |
| F046 | core/fxjit/Public/C_u128x1.h | M06 | NE | J-C_u128x1 | 向量接口 |
| F047 | core/fxjit/Public/C_u16x4.h | M06 | NE | J-C_u16x4 | 短向量接口 |
| F048 | core/fxjit/Public/C_u16x8.h | M06 | NE | J-C_u16x8 | 向量接口 |
| F049 | core/fxjit/Public/C_u32.h | M06 | NE | J-C_u32 | 标量接口 |
| F050 | core/fxjit/Public/C_u32x2.h | M06 | NE | J-C_u32x2 | 短向量接口 |
| F051 | core/fxjit/Public/C_u32x4.h | M06 | NE | J-C_u32x4 | 向量接口 |
| F052 | core/fxjit/Public/C_u64.h | M06 | NE | J-C_u64 | 宽标量接口 |
| F053 | core/fxjit/Public/C_u64x1.h | M06 | NE | J-C_u64x1 | 短向量接口 |
| F054 | core/fxjit/Public/C_u64x2.h | M06 | NE | J-C_u64x2 | 向量接口 |
| F055 | core/fxjit/Public/C_u8x16.h | M06 | NE | J-C_u8x16 | 字节向量接口 |
| F056 | core/fxjit/Public/C_u8x8.h | M06 | NE | J-C_u8x8 | 短字节向量接口 |
| F057 | core/fxjit/Public/effectparams.h | M06 | NE | P-params | 效果参数布局 |
| F058 | core/fxjit/Public/JitterAccess.h | M06 | NE | J-access | 收集接口 |
| F059 | core/fxjit/Public/JitterSupport.h | M06 | NE | J-support | 支持接口 |
| F060 | core/fxjit/Public/MmValue.h | M06 | NE | J-MmValue | MM值接口 |
| F061 | core/fxjit/Public/Operations.h | M06 | NE | J-operations | 操作定义 |
| F062 | core/fxjit/Public/pshader.h | M06 | NE | P-shader | 像素程序接口 |
| F063 | core/fxjit/Public/public.h | M06 | NE | P-public | 公共聚合 |
| F064 | core/fxjit/Public/PVOID.h | M06 | NE | J-PVOID | 指针接口 |
| F065 | core/fxjit/Public/P_f32x1.h | M06 | NE | J-P_f32x1 | 浮点指针接口 |
| F066 | core/fxjit/Public/P_f32x4.h | M06 | NE | J-P_f32x4 | 向量指针接口 |
| F067 | core/fxjit/Public/P_s32x4.h | M06 | NE | J-P_s32x4 | 指针内联待核 |
| F068 | core/fxjit/Public/P_u128x1.h | M06 | NE | J-P_u128x1 | 指针内联待核 |
| F069 | core/fxjit/Public/P_u16.h | M06 | NE | J-P_u16 | 字指针接口 |
| F070 | core/fxjit/Public/P_u16x4.h | M06 | NE | J-P_u16x4 | 指针内联待核 |
| F071 | core/fxjit/Public/P_u16x8.h | M06 | NE | J-P_u16x8 | 向量指针接口 |
| F072 | core/fxjit/Public/P_u32.h | M06 | NE | J-P_u32 | 标量指针接口 |
| F073 | core/fxjit/Public/P_u32x2.h | M06 | NE | J-P_u32x2 | 指针内联待核 |
| F074 | core/fxjit/Public/P_u32x4.h | M06 | NE | J-P_u32x4 | 向量指针接口 |
| F075 | core/fxjit/Public/P_u64x1.h | M06 | NE | J-P_u64x1 | 指针内联待核 |
| F076 | core/fxjit/Public/P_u64x2.h | M06 | NE | J-P_u64x2 | 指针内联待核 |
| F077 | core/fxjit/Public/P_u8.h | M06 | NE | J-P_u8 | 指针内联待核 |
| F078 | core/fxjit/Public/P_u8x16.h | M06 | NE | J-P_u8x16 | 指针内联待核 |
| F079 | core/fxjit/Public/P_u8x8.h | M06 | NE | J-P_u8x8 | 指针内联待核 |
| F080 | core/fxjit/Public/salextra.h | M06 | NE | J-sal | 注解宏 |
| F081 | core/fxjit/Public/SIMDJit.h | M06 | NE | J-simd | 架构/聚合入口 |
| F082 | core/fxjit/Public/typedefs.h | M06 | NE | J-typedefs | 类型布局 |
| F083 | core/fxjit/Public/Types.h | M06 | NE | J-types | 类型定义 |
| F084 | core/fxjit/Public/Variable.h | M06 | NE | J-variable | 变量接口 |
| F085 | core/fxjit/Public/warpplatform.h | M06 | NE | J-warp | 平台边界 |
| F086 | core/fxjit/Public/XmmValue.h | M06 | NE | J-XmmValue | XMM值接口 |

## 分母与架构

- Public逐目录枚举maxResults=150，无截断，48文件/0子目录；本页F039–F086共48，NE48。
- 实读public.h:1–16及SIMDJit.h:1–64，仅用于包含和条件编译规划。
- SIMDJit.h有WPFGFX_FXJIT_X86、_X86_/_ARM_及else分支；不据头文件推x64运行可用性。
- 头文件单独存在并非零方法；内联、运算符、宏及模板需先识别实际定义再去重。
- PVOID.h物理大写保留，不因SIMDJit.h写PVoid.h而另增文件。
- x86=NotRun、x64=NotRun；ARM64范围NA不是Passed；本页没有方法覆盖结论。
