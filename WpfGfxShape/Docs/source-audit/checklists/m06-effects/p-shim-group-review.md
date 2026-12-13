# M06 P-shim：F131 声明、适配条件和直接消费

<a id="p-shim-group"></a>

[原声明及配置](checklist-004.md#p-shim-task) · [原队列](../../plans/m06-effects/queue-002.md#L34) · [C0](../../plans/m06-effects/mapping.md#L10)。F131:1–57 为 3 个对象式宏、1 个诊断指令、1 个包含指令和 2 个外部声明，无函数式宏或本地函数定义。两个别名各有名称保护，接口屏蔽宏在本头无条件定义；不假定有效解析状态。

- **声明合同。** F131:36–40 `extern "C" void* __cdecl memset(_Out_writes_bytes_all_(_Size) void* _Dst, _In_ int _Val, _In_ size_t _Size)`；F131:49–53 `extern "C" void* __cdecl memcpy(_Out_writes_bytes_all_(_Size) void* _Dst, _In_reads_bytes_(_Size) void const* _Src, _In_ size_t _Size)`。两项 SAL 描述返回目的地址及指明的覆盖范围；后者另约定只读源和按字节对应。不把注解当实施保证或重叠合同。
- **直接消费。** 既有 PCH 链回 [P-pch](checklist-004.md#p-pch-task)。[P-macros](p-macros-group-review.md#p-macros-group) 的状态后备、F127:73 的 `XRESULT` 及 F129 两个头声明使用此别名名称；[P-trans](p-trans-review.md#p-trans-review) 的输入副本、记录初始化和工作状态清零，[P-rdtrans](p-rdtrans-buffer-review.md#p-rdtrans-buffer) 的内容复制使用同名内存操作。只确认源文本消费，不断言通过此头绑定哪个 CRT 或内建函数。F082 的保护与诊断状态沿原链，不重审。
- **C0 与差集。** 候选项目使用托管缓冲；例如 `Core/SoftwarePixelShaderProgram.cs:138–141` 的清零和复制是 Span 方法，不是 F131 的 ABI 替代。仓内 F131 本地声明和支持无未展开项，外部实现未审且不属此文件。方法净增 0；实际头解析、宏诊断状态、平台约定、外部绑定及 C0 仍待证，正式门不动。
