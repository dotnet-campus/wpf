# M06 C-Register：枚举赋值与原组对账

<a id="c-register-group"></a>

[既有表示与 17 定义](checklist-003.md#c-register-contract)。这里只核对象元数据，不展开指令、生成或执行。

- [x] F112:176 `CRegID &CRegID::operator=(RegGPR r)`：将枚举值与 GPR 组偏移合成字节并写入 `m_bData`；函数声明返回引用，正文未写返回语句，不承诺返回 `*this`。
- [x] F112:177 `CRegID &CRegID::operator=(RegXMM r)`：同类写入，组为 XMM；同样无返回语句。
- [x] F112:187 `CRegID &CRegID::operator=(RegMMX r)`：只在 F112:184–188 的宏真支出现，写 MMX 组标识，也无返回语句。

F112:179 的整数赋值明确返回 `*this`，不能移绑到上述重载。只记录静态接口与正文差异，不测试、不统计新 Confirmed，也不推定实际调用、宏选支、编译结果或修复。本批 +3，本地 20/20（17 共用、3 真支），显式定义与直接支持差集为零；正式配置、布局、消费者、C4 仍待证。
