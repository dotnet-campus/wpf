# A05-P19 图形能力查询：有限静态审查

Owner `M10-S2-A05` · [范围](a05-p18-update-display.md#next-scope) · [签名账](checklist-001.md#a05-task) · [权威账](index.md#a05-local) · [动态](../../reviews/m01-av/index.md#m10-a05-p19-next)。

<a id="evidence"></a>

`A05a:202` `STDMETHODIMP_(void) CMILFactory::QueryCurrentGraphicsAccelerationCaps(bool fReturnCommonMinimum, __out_ecount(1) ULONG *pulDisplayUniqueness, __out_ecount(1) MilGraphicsAccelerationCaps *pCaps)`（202–241；A05b:47–51,135）。以 `MIL_THR` 获取显示集；获取与末次更新结果都成功才转发 common 和两个 out。否则将 uniqueness 置零、写入 `GetNoHardwareAccelerationCaps()`，末尾释放显示集。void 本体无显式 out 判空；不能推定降级结构全零或并发状态一致，P17/P18 不重计。

K1 `BitmapRenderTargetExports.cs:39,337–342` 槽 4 以字节转布尔、以 40 字节 span 调用 `Core/ChannelGraphicsCapabilities.cs:15–55`；后者先清目标、初始唯一值零，新取显示集，空或非本地设备时直接返回；正常以首显示设备能力起步，按设备名及尺寸计算唯一值，common 时对选定字段归并最小值，再序列化十个小端字段。没有通过原缓存的末次 HRESULT 决定降级。原降级结构、长度/字段偏移、最小值规则和唯一值语义未证明相同；实际绑定及输出缓冲区合同挂 [A05-NE01](a05-p11-create-factory.md#a05-ne01)。

**+0 定位／+1 有限静态 Reviewed**。原待证、`PendingExpansion`、完整方法分母、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继：`A05a:517` 呈现选择单签名有限审查，限 A05a:517–616、A05b:89–96、K1 映射文件中 HWND/呈现相关的有界查找。OS 版本帮助器和最终消费者不展开为新键。
