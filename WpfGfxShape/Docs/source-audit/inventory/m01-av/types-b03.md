# B03 类型与完整文件边界

唯一串行queue-b B03；先清单回读，再首最多3方法静态review。原根S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`。

| fileId | 完整相对路径 | 物理内容与归属 |
|---|---|---|
| F058 | S/SharedState.cpp | 1–346全文读取；SharedState的28个显式方法定义，唯一owner均F058；包含precomp.hpp与SharedState.tmh，不将include展开重复计入 |
| F059 | S/SharedState.h | 1–178全文读取；SharedState声明1个，28个方法声明，零inline体、零本地方法生成宏、零显式析构定义；声明不重计 |

SharedState成员：m_lock(CCriticalSection)、m_uiID(UINT)、m_length/m_position(LONGLONG)、m_width/m_height(UINT)、四bool、两double、三个Optional超时缓存。Optional与锁为外部支持类型，不新增本组owner；隐式特殊成员不伪造显式方法。两文件没有本地#if配置分支或显式inline方法；Init含RRETURN调用，其他方法含CGuard使用，这些不是新增方法定义。SharedState.tmh生成内容及precomp传递配置未展开，宏定义/实际配置/实例可达性仍Unknown，不声明全局配置闭包。

[方法1/2](methods-b03.md) · [方法2/2](methods-b03-002.md) · [精确签名框](../../checklists/m01-av/methods-b03.md)。28唯一方法=28物理定义+28不重计声明。原序分母固定28；构造→Init→读写→超时缓存；无显式释放方法，不能据此确认缺实现。

候选C0=`WpfGfxShape/Code/WpfGfxShape/Core/Av/IndependentMediaIdentity.cs`、`StateThread.cs`，来自queue-b的文件入口，非精确签名映射。每个方法的source=SourceLocated，candidate精确映射=NeedsEvidence；未审项NotReviewed，不能以字段名相似判等价。候选新增方法/支持/配置/双向闭包与父验收Unknown，不勾父项。清单时累计Reviewed349 / known377(349+28)；清单回读后M001独立review已落盘全文回读并勾真实框，当前B03 Reviewed1/28、累计Reviewed350 / known377，余27项NotReviewed，非完整M01分母。Confirmed0、NotImplemented0；执行NotRun。全部13模块第二阶段完成且另获授权前Stage3GlobalLocked；不修复，不修改源码/expected，不整理artifacts。
