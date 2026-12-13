# M06 P-rdtrans：F127/F128 派生输出缓冲整责

<a id="p-rdtrans-buffer"></a>

[原组](checklist-004.md#p-rdtrans-task) · [P-trans 基类合同](p-trans-review.md#p-trans-review) · [P-shader 对象合同](p-shader-lifetime-review.md#p-shader-lifetime)。F127:26–112 补足实现；F128:15–30 的五项声明与 F127 一一配对，无头内定义或本地预处理分支。项目及包含证据沿用原组，不重复计数。

| 本地定义 | 签名、定义及声明 | 源码合同 |
|---|---|---|
| F127:M001 | `RDPSTrans::RDPSTrans(DWORD* pCode, DWORD dwByteCodeSize, DWORD dwFlags)`，26–34／F128:23 | 先使两个计数为零、缓冲为空，再把三个实参交基类初始化；不接管输入。 |
| F127:M002 | `RDPSTrans::~RDPSTrans()`，44–47／F128:24 | 用数组删除释放当前输出缓冲；与基类的其他拥有字段区分。 |
| F127:M003 | `void RDPSTrans::SetOutputBufferGrowSize(DWORD dwGrowSize)`，57–60／F128:18 | 空实现，不保存增长提示。 |
| F127:M004 | `HRESULT RDPSTrans::GrowOutputBuffer(DWORD dwNewSize)`，70–95／F128:19 | 未超过记录容量则只更新逻辑大小。超过时先更新容量状态，再分配并复制现有内容、替换指针，成功路径最后更新逻辑大小。失败路径不承诺回滚全部字段；替换处的标量删除与析构的数组删除在源码写法不同。只记录本地次序与写法，不据此断言有效分配器、运行后果或缺陷。 |
| F127:M005 | `BYTE* RDPSTrans::GetOutputBufferI()`，105–109／F128:20 | 直接返回缓冲借用，不复制、不转移，不检查翻译状态；基类公开接口另有状态门控。 |

**消费边界。** F125:149–166 的基类记录追加调用三个虚接口并重取地址；F124:181–186 创建派生对象并先核状态，F124:155 删除派生对象。这些边只回链，不借此保证失败恢复、旧地址寿命或分配器配对。

**结转。** 5 个显式定义全部完成本地静态核对；F128 的 5 个声明不计定义，组内定义未展开差集为 0。有效宏、目标绑定、运行寿命与 C3 仍待证；不勾正式门，四格 NotRun，Stage3GlobalLocked。
