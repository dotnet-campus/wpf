# M01 E06 类型、声明与配置边界

[真实queue E06](../../plans/m01-av/queue-e.md) · [cpp方法](methods-e06-001.md) · [宏方法](methods-e06-002.md) · [签名框](../../checklists/m01-av/methods-e06.md)

S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；C=`WpfGfxShape/Code/WpfGfxShape/`。唯一fileId：M01-F062=`core/av/swmediabuffer.cpp`，1–350已完整分窗读取（1–128、125–250、251–350）；M01-F063=`core/av/swmediabuffer.h`，1–96已完整读取。revision/hash Unknown。
唯一类型 `CSWMFMediaBuffer : public CMFMediaBuffer`；无嵌套类型、模板、自由函数或显式inline体。cpp七个定义；h的DECLARE_METERHEAP_CLEAR(ProcessHeap, Mt(CSWMFMediaBuffer))由S/shared/util/UtilLib/MemUtils.h229–235实际六个inline体展开，归本类F063，不漏计、不重复计模板支持。唯一方法键=物理文件+限定类型+完整签名+条件分支。E06 known13、Reviewed13（余0）；M01 known713、Reviewed713；完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率。

## 去重与声明
- F062七定义依次构造27–45、析构47–61、GetBitmapSource75–124、DoneWithBitmap136–159、Init174–209、CreateCompositionObjects226–270、AliasBitmap281–347；h对应声明不另计。
- `CSWMFMediaBuffer::CSWMFMediaBuffer(__in const CSWMFMediaBuffer &)` 与 `CSWMFMediaBuffer &CSWMFMediaBuffer::operator=(__in const CSWMFMediaBuffer &)` 为private仅声明，未见本组实现，不计可执行体，不推缺实现。
- AliasBitmap声明参数名pBitmap、定义名pClientBitmap，同类型同签名只计一次。继承的COM/锁/长度/基类Init(surface)仍归基类，不在E06重复。
- h宏六体逐一登记于002；CLEAR placement new是memset而非no-op，placement delete仍WPFFree。

## 配置与支持边界
cpp包含precomp.hpp、swmediabuffer.tmh和MtDefine；h含pragma once、MtExtern及meterheap。本地两个文件未见#if架构分支；不代表PCH、SDK、DBG、生成文件、heap/WPP或外部宏配置相同。x86/x64适用ABI、revision/dirty/hash Unknown。宏模板只读取MemUtils.h205–245；未声称外部分配器闭包已审。
TRACEF/IFC/IFCOOM/IGNORE_HR/EXPECT_SUCCESS/RRETURN、SetInterface/ReleaseInterface、CMFMediaBuffer、CClientMemoryBitmap、CGuard与D3D/M08方法均为外部支持，不复制进分母。线程注释与Assert不是运行或并发证明。

## 候选入口与父门
真实queue指定C/Core/Av/MediaFoundationSample.cs及SystemVideoSample.cs；仅文件级入口NeedsEvidence，不自动映射全部原buffer方法。直接创建、内存bitmap、锁/引用/错误的有限窗口已在M001构造、M002析构、M003 GetBitmapSource三个独立shortreport记录并全文回读，见[review索引](../../reviews/m01-av/index.md)；三个N01归[I001](../../issues/m01-av/M01-E06-I001.md) NeedsEvidence、Confirmed0，CandidateOnly不进入原分母。
- [ ] E06-S001 基类初始化、设备/表面创建与最终引用清理闭包（Unknown）。
- [ ] E06-S002 内存bitmap别名、锁配对、尺寸/步长/溢出、失败及线程寿命合同（Unknown）。
- [ ] E06-S003 宏分配器、SDK/PCH/生成/架构配置闭包（Unknown）。
- [ ] E06-S004 逐方法候选映射与CandidateOnly反向覆盖、问题验收（NeedsEvidence）。
- [ ] E06全部方法及组/模块/全局父验收。

M004–M007四份既有报告已全文回读并同步登记，七个cpp方法均Reviewed；仅文档收尾，不重复新审。当前逐方法状态以001/002和签名框、review索引为准。[前三宏报告](../../reviews/m01-av/M01-E06-H001-H003.md)已全文回读，F063-M001–M003已勾并同步inventory；H001–H003-N01归I001 NeedsEvidence、Confirmed0。[后三宏三个独立段](../../reviews/m01-av/M01-E06-H004-H006.md)1–20已全文写后回读，再勾F063-M004–M006并登记inventory，新增Reviewed3、known0；H004数组回收、H005实际memset与H006实际WPFFree合同待证，N01均归I001 NeedsEvidence、Confirmed0。13个已知体Reviewed不等于E06验收完成。下一queue组仅仅读名字，不展开不领取。x86/x64/托管NotRun；不推Equivalent/NotImplemented，不修复，不整理artifacts。Stage3GlobalLocked至全部13模块第二阶段全审完成且另获授权。
