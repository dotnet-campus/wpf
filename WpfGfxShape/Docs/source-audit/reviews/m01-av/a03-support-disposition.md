# A03 四个声明的支持处置

范围：仅queue-a A03 F039/F040的两个跨组inline声明、两个禁复制声明；不增加Reviewed。串行实际核读S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`下MediaInstance.cpp:1–127、MediaInstance.h:1–102和真实queue指定A04的MediaInstance.inl:1–25。revision/hash Unknown。

| 支持键 | 来源与事实 | 唯一归属/处置 |
|---|---|---|
| S01 | h:52–56 `inline CMediaEventProxy& MediaInstance::GetMediaEventProxy(void)`；h:101包含inl；inl:16–24实际同签名函数体 | 声明归F040支持，唯一定义归A04/F041-M002；声明不新增方法分母。链接[A04清单](../../inventory/m01-av/methods-a04.md) |
| S02 | h:58–62 `inline CompositionNotifier& MediaInstance::GetCompositionNotifier(void)`；inl:6–14实际同签名函数体 | 声明归F040支持，唯一定义归A04/F041-M001；不重复计入A03六定义 |
| S03 | h:71 private；h:82–87明确Cannot copy or assign及`MediaInstance::MediaInstance(__in const MediaInstance &)`仅声明 | NonCopyableSupport / DeclarationOnly；F040所有，F039与F041全文均无该函数体；不造可执行方法或Reviewed。本地证据不声称全树/宏配置下绝无外部定义 |
| S04 | h:82–92相同禁复制注释与private范围，`MediaInstance & MediaInstance::operator=(__in const MediaInstance &)`仅声明 | NonCopyableSupport / DeclarationOnly；F040所有；F039/F041无匹配函数体，不计可执行分母，不推NotImplemented |

事实：A03六个显式定义仍6/6 Reviewed；以上四项仅支持分类与跨组去重，不计新审。F040本地显式函数体0，但含宏与inl包含者，不能称完整零方法文件。无需要新增的显式类/方法分支；宏产物未知。

独立待证：DECLARE_COM_BASE、DECLARE_METERHEAP_CLEAR、Mt/生成tmh、DBG/SDK/架构展开，基类/成员寿命，以及候选全量双向映射/CandidateOnly闭包均未取证完成。处置只覆盖四个声明，不关闭上述验收门；不以登记代替补证。下一支持取证为定位宏/生成源及实际配置，核实引用与生命周期链、候选所有入口；未授权运行。置信度：本地声明与定义归属高，全配置闭包Unknown。影响：完整方法分母与模块验收仍Unknown。

[类型页](../../inventory/m01-av/types-a03.md) · [支持框](../../checklists/m01-av/methods-a03.md)。x86/x64/托管NotRun；无修复、源码修改、委派、终端、脚本、构建、测试、运行或artifacts整理。Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权。
