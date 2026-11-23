# F11 util.cpp/h 完整签名检查清单

来源[真实queue-f](../../plans/m01-av/queue-f.md)：M01-F069 util.cpp、M01-F070 util.h；唯一物理owner=M01。[完整目录/九声明/宏支持](../../inventory/m01-av/methods-f11.md) · [唯一九定义短页](../../inventory/m01-av/methods-f11-001.md) · [类型配置](../../inventory/m01-av/types-f11.md)。M001–M009独立报告已写入并各自立即全文回读后登记；本次仅新增末四Reviewed，前五不重计；当前唯一数字见[review index](../../reviews/m01-av/index.md)。位置相对src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/。

- [x] M01-F069-M001 `HRESULT GetLastErrorAsFailHR(void)` — cpp37–51；h32–35；有限静态Reviewed；[报告](../../reviews/m01-av/M01-F11-M001.md)。
- [x] M01-F069-M002 `DWORD Win32StatusFromHR(__in HRESULT hr)` — cpp63–83；h37–40；有限静态Reviewed；[报告](../../reviews/m01-av/M01-F11-M002.md)。
- [x] M01-F069-M003 `HRESULT CopyHeapString(__in_opt PCWSTR stringIn, __deref_out PWSTR *pStringOut)` — cpp96–135；h49–53；有限静态Reviewed；[报告](../../reviews/m01-av/M01-F11-M003.md)。
- [x] M01-F069-M004 `MediaDeviceConsumer::MediaDeviceConsumer()` — cpp143–144，类内定义；有限静态Reviewed；[报告](../../reviews/m01-av/M01-F11-M004.md)。
- [x] M01-F069-M005 `MediaDeviceConsumer::~MediaDeviceConsumer()` — cpp146–149，类内定义；有限静态Reviewed；[报告](../../reviews/m01-av/M01-F11-M005.md)。
- [x] M01-F069-M006 `STDMETHOD_(void, MediaDeviceConsumer::SetIDirect3DDevice9)(__in IDirect3DDevice9 *pIDirect3DDevice9)` — cpp151–156，保留原宏式完整签名；有限静态Reviewed；[报告](../../reviews/m01-av/M01-F11-M006.md)。
- [x] M01-F069-M007 `void MediaDeviceConsumer::GetIDirect3DDevice9(__deref_out IDirect3DDevice9 **ppIDirect3DDevice9)` — cpp158–164，类内定义；有限静态Reviewed；[报告](../../reviews/m01-av/M01-F11-M007.md)。
- [x] M01-F069-M008 `void GetUnderlyingDevice(__in CD3DDeviceLevel1 *pCD3DDeviceLevel1, __deref_out IDirect3DDevice9 **ppIDirect3DDevice9)` — cpp168–179；h55–59；有限静态Reviewed；[报告](../../reviews/m01-av/M01-F11-M008.md)。
- [x] M01-F069-M009 `HRESULT ConvertSampleToMediaBuffer(__in IMFSample *pIMFSample, __out CMFMediaBuffer **ppCMFMediaBuffer)` — cpp181–201；h63–67；有限静态Reviewed；[报告](../../reviews/m01-av/M01-F11-M009.md)。

## 独立支持框：不计可执行known，不代替上面方法审查

- [ ] F070九项函数声明闭包：完整签名及逐项定义位置见目录；五项F069，四项F071/F12，重复增量0；验收Unknown。
- [ ] F070 h61 `class CMFMediaBuffer;`前置声明、基类与外部类型支持：Unknown，不复制其他物理owner定义。
- [ ] F070 h75–77 `COUNTOF(x)`表达式宏及ifndef已有定义配置：Unknown。
- [ ] F070 h85–91 `IFCN(expr)`语句宏、hr/Cleanup/FAILED/UNCONDITIONAL_EXPR调用上下文：Unknown。
- [ ] F069 M006 STDMETHOD_ SDK签名展开/SAL/调用约定及四类内inline配置：Unknown。
- [ ] precomp.hpp、util.tmh、pragma once、util.inl包含、WPP/SDK/架构及实际配置闭包：Unknown。
- [ ] M11及其他模块共享接口/错误宏定义物理owner支持：Unknown，仅引用，不在F11重计。
- [ ] candidate逐方法映射及F11-N01–N09问题验收：NeedsEvidence，Confirmed0；已读queue入口与报告列明必要局部，不等于映射验收。
- [ ] F11/M01/全部13模块第二阶段父验收：Unknown，目录数量不作已审或覆盖率。
- [ ] Stage3GlobalLocked：全部13模块第二阶段结束且另获授权前不解锁、不修复。

完整分母Unknown / MethodInventoryIncomplete。F11九体有限静态Reviewed登记完成；下一F12仅名保留、未展开，不指定新方法、不新增known。仅串行静态文档；x86/x64/托管NotRun。无子委派、终端脚本、运行、源码修改或artifacts整理；不推等价、不等价或缺实现。
