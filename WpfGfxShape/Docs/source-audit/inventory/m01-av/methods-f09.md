# F09 UniqueList 唯一方法目录

依据[types](types-f09.md)及[owner规则](../ownership.md)。S=src/Microsoft.DotNet.Wpf/src/WpfGfx/。已全文读取core/av/UniqueList.cpp1–9、UniqueList.h1–57、UniqueList.inl1–141；读取shared/util/UtilLib/MemUtils.h195–245。唯一可执行目录为[六宏完整签名](methods-f09-001.md)，真实状态以[六框](../../checklists/m01-av/methods-f09.md)为准。

F064 cpp6只有包含，cpp8 MtDefine不是本地方法；不据此推包含树为零。F065 h33生成6个Node分配运算符，调用点owner=M01，宏定义物理owner=M11仅引用，不重计共享定义。模板只按定义签名登记，不按Type实参复制。

## 仅声明交叉定位：增量0，F066/F10独立owner

| F065完整声明签名（均template <typename Type>） | 声明位置 | 定义物理位置及唯一归属 |
|---|---|---|
| `UniqueList<Type>::UniqueList(void)` | h13–15 | F066 inl7–12，F10 |
| `UniqueList<Type>::~UniqueList(void)` | h17–19 | F066 inl14–30，F10 |
| `HRESULT UniqueList<Type>::AddHead(Type instance)` | h21–24 | F066 inl32–73，F10 |
| `bool UniqueList<Type>::Remove(Type instance)` | h26–29 | F066 inl75–109，F10 |
| `UniqueList<Type>::Node::Node(void)` | h35–37 | F066 inl111–119，F10 |
| `bool UniqueList<Type>::IsEmpty(void)` | h42–45 | F066 inl121–129，F10 |
| `typename UniqueList<Type>::Node* UniqueList<Type>::GetHead(void)` | h47–50 | F066 inl131–139，F10 |

以上七体只定位和分配所有权取证，不启动F10审查、不纳入F09 known。字段、基类、隐式特殊成员不造方法键。ListNodeT/List、WPFAlloc/WPFFree、ProcessHeap及Mt配置均支持引用。

[首三宏三个独立段报告](../../reviews/m01-av/M01-F09-M001-M003.md)已登记；[末三宏三个独立段报告](../../reviews/m01-av/M01-F09-M004-M006.md)已按1–20、21–44全文写后回读，再勾真实框并登记唯一库存。当前计数仅见[唯一review index](../../reviews/m01-av/index.md)，本目录不复制动态数。前三宏、F066七体和M11定义不重计。完整分母Unknown / MethodInventoryIncomplete，known不是覆盖率。候选仅queue入口StateThread.cs、CompositionNotifier.cs，必要签名及所有权证据见报告，逐方法映射NeedsEvidence；不推等价、不等价或缺实现。下一仅名F10 / M01-F066 UniqueList.inl，不启动审查。

- [ ] 支持/配置/模板实例/声明闭包验收：Unknown。
- [ ] candidate映射及问题验收：NeedsEvidence，Confirmed0。
- [ ] F09/M01/全13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全13模块第二阶段结束且另获授权前不解锁、不修复。

仅静态文档；x86/x64/托管NotRun。无委派、终端脚本、运行、源码修改或artifacts整理。
