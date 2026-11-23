# F12 四定义真实审查框

[完整目录](../../inventory/m01-av/methods-f12.md) · [完整签名短页](../../inventory/m01-av/methods-f12-001.md) · [类型/支持](../../inventory/m01-av/types-f12.md)。source util.inl1–81、util.h1–95已全文核读；已先落盘并全文读取四项未勾框；M001–M004四份独立报告各自写后立即全文回读完成，现仅勾有限静态Reviewed四框。F11声明/引用不重计。

- [x] M01-F071-M001 `inline HRESULT IsSupportedWmpReturn(__in HRESULT hr)`；inl24–39，h26–30；[独立报告](../../reviews/m01-av/M01-F12-M001.md)。
- [x] M01-F071-M002 `inline HRESULT SysAllocStringCheck(__in PCWSTR pszString, __out BSTR *pbstrString)`；inl41–58，h42–47；[独立报告](../../reviews/m01-av/M01-F12-M002.md)。
- [x] M01-F071-M003 `template<class T> void SmartRelease(T **ppInstance)`；inl60–71，h79–83；[独立报告](../../reviews/m01-av/M01-F12-M003.md)。
- [x] M01-F071-M004 `inline D3DFORMAT FormatFromMediaType(__in IMFVideoMediaType *pIVideoMediaType)`；inl73–80，h69–73；[独立报告](../../reviews/m01-av/M01-F12-M004.md)。

## 独立验收门（不随Reviewed勾选）

- [ ] 支持/SDK/SAL/实际配置/模板实例/声明闭包验收：Unknown。
- [ ] candidate逐方法映射及F12问题验收：NeedsEvidence，Confirmed0。
- [ ] F12/M01/全部13模块第二阶段父验收：Unknown。
- [ ] Stage3GlobalLocked：全部13模块第二阶段结束且另获授权前不解锁、不修复。

Reviewed仅有限静态审查；完整分母Unknown / MethodInventoryIncomplete。x86/x64/托管NotRun；无子委派、终端脚本、运行、源码修改或artifacts整理；不推等价、不等价或缺实现。
