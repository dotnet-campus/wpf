# M01 E05 类型、声明与配置边界

[真实queue E05](../../plans/m01-av/queue-e.md) · [方法001](methods-e05-001.md) · [方法002](methods-e05-002.md) · [签名框](../../checklists/m01-av/methods-e05.md)

S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；C=`WpfGfxShape/Code/WpfGfxShape/`。唯一fileId：M01-F031 core/av/hwmediabuffer.cpp 1–521、M01-F032 core/av/hwmediabuffer.h 1–122，均实际完整分窗核读，截断处118及513–521补读。revision/hash Unknown。唯一类型`CHWMFMediaBuffer : public CMFMediaBuffer`（h25–121）；无本地嵌套类型、模板、自由函数或显式inline函数体。

本组唯一方法键=物理文件+限定类型+完整签名+条件分支。cpp九个定义归F031；h29的DECLARE_METERHEAP_CLEAR(ProcessHeap, Mt(CHWMFMediaBuffer))实际展开六个可执行inline运算符，归F032。模板S/shared/util/UtilLib/MemUtils.h229–235已全文核读；不因其他类实例已登记而漏计本类，也不把模板支持重复新增。声明/定义及继承去重后E05 known15、Reviewed0；M01由known685增至700，Reviewed仍685。完整M01方法分母Unknown / MethodInventoryIncomplete，known不是完整分母或覆盖率。

## 定义与声明去重
- F031-M001构造cpp30–56；M002析构58–82；M003 GetBitmapSource95–142；M004 DoneWithBitmap157–165；M005 Init181–255；M006 CreateMixerTexture268–299；M007 CacheTextureOnBitmap316–354；M008 GetSurfaceDescription365–405；M009 CopyBitmap419–519。h对应声明不另计。
- `CHWMFMediaBuffer::CHWMFMediaBuffer(const CHWMFMediaBuffer &)`：h85–87 private仅声明，禁止复制，不虚构函数体。
- `CHWMFMediaBuffer &CHWMFMediaBuffer::operator=(const CHWMFMediaBuffer &)`：h89–92 private仅声明，禁止赋值，不计可执行分母。
- h102 `CopyBitmap(bool fetchData = true)`默认参数只属于声明，不新增重载；cpp421签名只有bool fetchData。
- h28–29六个运算符没有单独显式体，但宏模板确有六体，见002；未实例化本类DECLARE_COM_BASE，不重复计入继承自CMFMediaBuffer的COM/锁/长度/连续性方法。基类Init(IDirect3DSurface9*)与本类Init(void)分别归原owner，不合并重载。

## 字段、配置与外部支持
h77–78 mixer device/texture；h107 mixer surface标为跨媒体/合成线程；h112–115 bitmap、bitmap surface、texture cached与surfaceLocked标为合成线程成员。注释不是并发证明。S/core/av/hwmediabuffer.cpp22–25含precomp.hpp、生成hwmediabuffer.tmh、MtDefine；h21 pragma once、h23 MtExtern与h29 meterheap。这两个文件未见本地#if架构分支；不能推出PCH/SDK/DBG/WPP/heap/链接配置闭包相同，revision、生成文件身份、x86/x64适用ABI待证。C_ASSERT(!RESOURCE_CACHE_SINGLE_THREADED)位于cpp493，记录为配置支持，不计方法。TRACEF/IFC/IFCOOM/IGNORE_HR/EXPECT_SUCCESS/RRETURN、SetInterface/ReleaseInterface、WPFAllocClear/WPFFree、基类与D3D/M08设备/缓存方法均为外部支持，不复制分母，不在本次证明其合同。

## 候选文件级入口（不等于方法映射）
真实queue指定C/Core/Av/IndependentVideoFrameOwner.cs与SystemVideoSample.cs。已定位前者Publish13–33、Acquire35起及Frame11；后者构造10–14、Source16、Acquire19–65、Close67–81、Dispose84。仅作为逐方法后续候选入口，mapping=NeedsEvidence：D3D9 mixer/render device、surface/texture持有、continuity、syncChannel、bitmap交接/锁/失效与HRESULT合同尚未绑定；CandidateOnly方法不挤入原分母，非NotImplemented。未领取任何E05方法审查。

## 支持/验收门
- [ ] E05-S001 M08设备/纹理/表面与基类引用、构造/失败/最终清理闭包（Unknown）。
- [ ] E05-S002 缓存、锁配对、尺寸/步长/容量与跨线程生命周期合同（Unknown）。
- [ ] E05-S003 逐方法候选映射、CandidateOnly反向覆盖与问题证据（NeedsEvidence）。
- [ ] E05-S004 meterheap/SDK/生成/PCH/资源缓存与架构配置闭包（Unknown）。
- [ ] E05全部方法及支持/映射/问题验收、M01及全局父门。

清单兑现回读：methods-e05-001/002与checklists/m01-av/methods-e05已全部实际写入并全文回读，15签名均未勾；模块index已同步写读known700/Reviewed685。不是新增第二份15计数。

本次只展开清单，不能因原体已读即勾Reviewed。x86/x64/托管NotRun；非Equivalent/Confirmed/NotImplemented，不修复。Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。无子委派、终端脚本、运行、源码修改或artifacts整理。下一真实签名为F031-M001构造，先将全部清单落盘回读再有限领取。
