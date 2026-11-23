# D02 六宏算符公共证据

同一执行者串行；执行批A=M013–M015、批B=M016–M018，各3项；历史methodId F020-M001–M006/B021–B023保留，不另造计数。D02顺序M013–M018仅显示别名。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；C=`WpfGfxShape/Code/WpfGfxShape/`。

## 实际读取及边界

S+core/av/eventproxy.h:1–107，64在public区调用`DECLARE_METERHEAP_ALLOC(ProcessHeap, Mt(CEventProxy))`；cpp:20–32的24为`MtDefine`，不是六算符的另一定义；cpp:132–151的140标量new，149失败清理delete。六实体来自DECLARE宏本身inline定义，未见本调用对应DEFINE_METERHEAP_ALLOC，不虚构DEFINE配对。
S+shared/util/UtilLib/MemUtils.h:20–78、175–255，221–227真实展开；45的WPFAlloc带annotation并调用WPF::Alloc，50的WPFFree调用WPF::Free；244的ProcessHeap为g_pProcessHeap转Heap*。不是CLEAR宏，不能声称分配清零。
S+shared/util/UtilLib/MemUtils.inl:1–110：PERFMETER时25–27向Heap::Alloc传mt/cb，否则75–77只传cb；Free两支43–45/94–96均转Heap::Free。未沿Heap实现/SDK/构建配置穷尽，空指针、零尺寸、失败返回或抛出、底层计量故障与线程安全不能由包装擅定；本体无显式throw/catch/noexcept，不认证运行异常规格。
C+Core/Av/EventProxy.cs:1–100：41托管new，42另分配descriptor，47–49捕获OOM；C+Abi/EventProxyExports.cs:38–75：48分配native identity，63–65异常转码，66–70失败清理。对象、描述符、ABI身份是不同分配域，NativeMemory不自动等价ProcessHeap/Mt。后续释放切片另在方法review补读。

## 共同合同与未决

六个是自定义new/delete（含数组和placement），不是`= default`/`= delete`、禁拷贝或赋值声明；不据同名猜测特殊成员合同。inline只是定义位置；__cdecl/SAL/size_t与x86/x64编译ABI需支持配置另证。包装没有锁、回调或引用计数操作；底层行为不能由此推定。delete算符函数本身只释放存储，不把它当析构函数；new算符本身不构造对象。
宏配置Unknown单列：PERFMETER、DBG、RETAILDEBUGLIB、Mt/SDK注解、异常/new编译选项、WPP/tmh及包含顺序/目标运行时；未知生成数量不填0，不勾D02闭包。
六项均限定Unmapped：上述候选切片不足以建立各类算符的独立对应；不是全仓缺实现或NotImplemented。未证影响为分配域/计量、失败异常和存储所有权兼容；下一静态证据沿Heap实现、真实数组/placement使用、配置及候选分配域补齐，验收待证，不确证缺陷，不新增问题。I002仍NeedsEvidence，宏支持并列挂账，不将其误作已证关闭SEH根因。
x86/x64/托管=NotRun；源码只读，无委派、终端、脚本、执行、构建、测试、expected改动或artifacts整理。
