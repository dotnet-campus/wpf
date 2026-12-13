# M10 A04 — 编解码器工厂静态收口

[原账](checklist-001.md#a04-task) · [权威账](index.md#a04-closeout) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-a04-closeout-next)。复用[既有对账](a04-codec-factory.md#a04-finite-reconciliation)：两原文件至 EOF，3 个条件定义已有评审；头内只有声明、类型和静态成员，源中两个静态初始化是数据，不新增方法。

**条件接线。** `api.vcxproj:59` 列源，源 :15 消费 PCH，`api_include.h:78` 汇入头。WpfGfx 搜 `COMMENTED_OUT_FOR_DEC_REVERSE_INTEGRATION` 仅命中两原文件的护栏；在该范围未见定义，不能排除外部属性或命令行宏。`common/shared/basetypes.h:141` 为状态类型来源，头 :27–29 的 WINAPI typedef 仅证文本签名。历史移除注释不作有效配置证据。

**装载支持。** `api_codecfactory.cpp:51–59` 的保护范围只含 `LoadLibraryA`，并非 `GetProcAddress` 或后续工厂调用。参数是 DLL 裸文件名，不能把既有记录中的系统组件描述解读为已经限制了解析目录。`common/shared/real.h:1287–1408` 的共享 guard 在 `_X86_` 下清除异常并保存控制字，退场重置 x87 并恢复控制字，不承诺还原寄存器栈或所有浮点环境；非 `_X86_` 该构析不执行这些操作。DBG/NEVER 只作源码条件。共享 guard 不纳入 A04 键。

**候选与正式递延。** 复用 [K2 有界实读](a04-codec-factory.md#a04-codecdll-reviewed)和[I17 激活对照](i17-wic-private-static-closure.md)：候选以局部 COM 激活及 finally 释放服务位图转换，不展示同一条件装载、版本转发或缓存接口的移交合同；不推全候选缺实现。原 A05 未见该缓存成员的证据继续回链而非补造。实际 DLL 解析及寿命、宏有效性和入口绑定、缓存初始化/线程/失败出参及双架构 ABI 归 [A04-NE01](a04-codec-factory.md#a04-ne01)，需授权后核预处理、调用链、实际装载与引用轨迹。

<a id="a04-disposition"></a>
静态父项可结转：两原键及支持均有路径，既有 A04 **3／3**，+0／+0。正式验收未勾，四格 `NotRun`，`Stage3=GlobalLocked`。
