# M06 C-Coder86：操作数记录与计数状态

<a id="c-coder86-record-review"></a>

[原组](checklist-004.md#c-coder86-next) · [F092](../../inventory/m06-effects/files-003.md#L15)。本批只核共用的操作数描述记录和计数，不解释如何编码。F092:28–34 声明比例符号；49–103 持有基槽、索引槽、比例和 `INT_PTR` 位移。`WarpAssert` 只记为断言，不作为输入验证承诺。

- [x] F092:52 `memptr::memptr(RegGPR base, RegGPR index, Scale32 scale, INT_PTR nDisplacement)`：保存四项，带索引断言。
- [x] F092:60 `memptr::memptr(RegGPR base, RegGPR index, Scale32 scale)`：三项照传，零位移，带索引断言。
- [x] F092:68 `memptr::memptr(RegGPR base, INT_PTR nDisplacement)`：只给基槽与位移，留无索引和默认比例。
- [x] F092:75 `memptr::memptr(void *pBase, RegGPR index, Scale32 scale)`：留无基槽，地址作位移，带索引断言；不解引用。
- [x] F092:83 `memptr::memptr(RegGPR index, Scale32 scale)`：留无基槽、零位移，带索引断言。
- [x] F092:91 `memptr::memptr(void *pData)`：两槽均无，默认比例，地址作位移；不解引用。

三个派生记录没有额外初始化状态；每一行的三个行号按 `dword`／`mmxword`／`xmmword` 排列，对应三个独立构造，正文都只转发给所列 `memptr` 重载。

| 六个参数签名（各派生类型同名构造） | dword | mmxword | xmmword |
|---|---:|---:|---:|
| `(RegGPR, RegGPR, Scale32, INT_PTR)` | [x] 141 | [x] 179 | [x] 216 |
| `(RegGPR, RegGPR, Scale32)` | [x] 144 | [x] 182 | [x] 219 |
| `(RegGPR, INT_PTR)` | [x] 147 | [x] 185 | [x] 222 |
| `(void *, RegGPR, Scale32)` | [x] 150 | [x] 188 | [x] 225 |
| `(RegGPR, Scale32)` | [x] 153 | [x] 191 | [x] 228 |
| `(void *)` | [x] 156 | [x] 194 | [x] 231 |

- [x] F092:536 `CCoder86::CCoder86()`：计数从零起步。
- [x] F092:542 `UINT32 CCoder86::GetCount() const`：返回保存的计数。
- [x] F092:543 `void CCoder86::SetCount(UINT32 uCount)`：仅覆盖计数，不改其它状态，不代表分配了相应空间。字段在 F092:1108–1109。

F109:24、28–29 显示寄存器声明在 F092 之前进入 PCH、上下文声明在其后；F088:42 继承 `CCoder86`，62–65 返回记录类型，未核后端行为。F092:538–541 为纯虚接口，不凭声明造定义。**本批已知和 Reviewed 各净增 27**（6＋18＋3）；未读取完整编码正文，不填其分母，C-Coder86 仍在原组差集。实际配置、ABI、绑定及 C4 待证，正式门不勾。
