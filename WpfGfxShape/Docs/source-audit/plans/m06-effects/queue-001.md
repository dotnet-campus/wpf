# M06 有限队列001：列表、收集器与公共值/指针

[索引](index.md) · [002](queue-002.md) · [候选键](mapping.md) · [依赖](dependencies.md)
文件ID来自三页inventory；每行一个唯一逻辑组，不是整文件审查授权。
统一门：GateClosed；方法Unknown / MethodInventoryIncomplete；mapping=NeedsEvidence、review=NotReviewed、x86/x64=NotRun。
正式分派前每组先全签名/分支/实际定义盘点，再按1类或1–5方法；复杂方法单独，大类续拆。
值/指针对默认拆分顺序：声明/布局及内联→构析/转换→运算/访存→失败/消费者；每一步仍须另分有限小批。
C0等为候选定位键而非已建立方法映射；以下前置均是未来证据，不是已核调用链。

| 顺序/唯一组 | fileId | 域 | 候选键 | 有限拆分方向 | 风险/前置 |
|---|---|---|---|---|---|
| E-build | F003 | E | C0 | 配置→依赖 | 编译项/平台条件先核 |
| E-pch | F004/F005 | E | C0 | 包含→宏/定义 | PCH不默认零方法 |
| E-list | F001/F002 | E | C1 | 布局→构析/QI→添加→读取→资源替换 | COM引用、参数偏移/尺寸、失败回滚；先P-params及M10接口 |
| J-build | F006/F007 | J | C0 | 父导入→include路径 | 仅已读配置，不作构建有效性认证 |
| J-collector-build | F009/F027 | J | C0 | 项目→makefile | 架构/源纳入待核 |
| J-collector-pch | F029/F030 | J | C0 | 包含→宏/定义 | 与Compiler头关系待核 |
| J-typedefs | F082 | J | C0 | 类型宽度→别名 | 指针位宽/ABI；先配置 |
| J-types | F083 | J | C0 | 布局→标志 | 依赖typedefs |
| J-sal | F080 | J | C0 | 注解宏→使用方 | 不能当执行定义自动计数 |
| J-warp | F085 | J | C0 | 平台宏→消费者 | 系统/架构边界 |
| J-support | F059 | J | C2 | 接口→内联/错误 | 外部支持与平台寿命；先类型 |
| J-operations | F061 | J | C2 | 操作定义→消费者 | 操作码/宏去重；先类型 |
| J-variable | F084 | J | C2 | 变量表示→寿命 | SSA/索引合同待证；先操作定义 |
| J-simd | F081 | J | C0 | 架构宏→包含集合 | WPFGFX_FXJIT_X86分支；不可按候选JIT推等价 |
| J-access | F026/F058 | J | C2 | 接口→创建/访问→释放 | 上下文所有权/线程；先support、平台 |
| J-Branch | F008/F039 | J | C2 | 表示→条件/跳转→闭合 | 控制流；先variable/access |
| J-MmValue | F028/F060 | J | C2 | 布局→构析→操作 | MM/x86条件；先simd/types |
| J-XmmValue | F038/F086 | J | C2 | 布局→构析→操作 | SIMD对齐/别名；先simd/types |
| J-C_LazyVar | F012/F042 | J | C2 | 表示→延迟绑定→消费 | 未初始化/寿命；先variable |
| J-C_s32 | F044 | J | C2 | 声明/内联→转换→运算 | 有符号溢出/位宽；先C_u32 |
| J-C_f32x1 | F010/F040 | J | C2 | 按值组默认顺序 | 浮点/NaN/精度；先XmmValue |
| J-C_f32x4 | F011/F041 | J | C2 | 按值组默认顺序 | lane/掩码/浮点；先XmmValue |
| J-C_s16x8 | F013/F043 | J | C2 | 按值组默认顺序 | 符号扩展/饱和；先XmmValue |
| J-C_s32x4 | F014/F045 | J | C2 | 按值组默认顺序 | 有符号lane运算；先XmmValue |
| J-C_u128x1 | F015/F046 | J | C2 | 按值组默认顺序 | 宽值/位操作；先XmmValue |
| J-C_u16x4 | F016/F047 | J | C2 | 按值组默认顺序 | 短向量/架构；先MmValue |
| J-C_u16x8 | F017/F048 | J | C2 | 按值组默认顺序 | lane/截断；先XmmValue |
| J-C_u32 | F018/F049 | J | C2 | 按值组默认顺序 | 标量/移位；先variable |
| J-C_u32x2 | F019/F050 | J | C2 | 按值组默认顺序 | 短向量/架构；先MmValue |
| J-C_u32x4 | F020/F051 | J | C2 | 按值组默认顺序 | lane/移位；先XmmValue |
| J-C_u64 | F021/F052 | J | C2 | 按值组默认顺序 | 非x86分支/位宽；先simd |
| J-C_u64x1 | F022/F053 | J | C2 | 按值组默认顺序 | x86短向量；先MmValue |
| J-C_u64x2 | F023/F054 | J | C2 | 按值组默认顺序 | lane/宽移位；先XmmValue |
| J-C_u8x16 | F024/F055 | J | C2 | 按值组默认顺序 | 字节lane/饱和；先XmmValue |
| J-C_u8x8 | F025/F056 | J | C2 | 按值组默认顺序 | 短字节lane；先MmValue |
| J-PVOID | F031/F064 | J | C2 | 按指针组默认顺序 | 地址/偏移/别名；先types/access |
| J-P_f32x1 | F032/F065 | J | C2 | 按指针组默认顺序 | 浮点访存；先PVOID/C_f32x1 |
| J-P_f32x4 | F033/F066 | J | C2 | 按指针组默认顺序 | 向量对齐；先PVOID/C_f32x4 |
| J-P_s32x4 | F067 | J | C2 | 按指针组默认顺序 | 内联/有符号；先PVOID/C_s32x4 |
| J-P_u128x1 | F068 | J | C2 | 按指针组默认顺序 | 宽访存；先PVOID/C_u128x1 |
| J-P_u16 | F034/F069 | J | C2 | 按指针组默认顺序 | 缩放/越界；先PVOID |
| J-P_u16x4 | F070 | J | C2 | 按指针组默认顺序 | x86/短向量；先PVOID/C_u16x4 |
| J-P_u16x8 | F035/F071 | J | C2 | 按指针组默认顺序 | 向量访存；先PVOID/C_u16x8 |
| J-P_u32 | F036/F072 | J | C2 | 按指针组默认顺序 | 标量寻址；先PVOID/C_u32 |
| J-P_u32x2 | F073 | J | C2 | 按指针组默认顺序 | x86/短向量；先PVOID/C_u32x2 |
| J-P_u32x4 | F037/F074 | J | C2 | 按指针组默认顺序 | 对齐/向量；先PVOID/C_u32x4 |
| J-P_u64x1 | F075 | J | C2 | 按指针组默认顺序 | x86/位宽；先PVOID/C_u64x1 |
| J-P_u64x2 | F076 | J | C2 | 按指针组默认顺序 | 宽访存；先PVOID/C_u64x2 |
| J-P_u8 | F077 | J | C2 | 按指针组默认顺序 | 字节寻址；先PVOID |
| J-P_u8x16 | F078 | J | C2 | 按指针组默认顺序 | 向量字节；先PVOID/C_u8x16 |
| J-P_u8x8 | F079 | J | C2 | 按指针组默认顺序 | x86/字节；先PVOID/C_u8x8 |
| P-params | F057 | P | C3 | 结构→布局→消费者 | 参数/采样布局；与E-list/M03共享 |
| P-public | F063 | P | C0 | 聚合→消费者 | effectparams/pshader包含合同 |

本页53组/85文件（F001–F086除F062）；F062由002页P-shader唯一接收。
J域48组/78文件；E域3组/5文件；本页P域2组/2文件。
顺序是排程建议，不声称文件名所暗示的行为已证；实际调用图需第二阶段补齐。
