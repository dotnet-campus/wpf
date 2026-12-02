# M03/B/Q12 — 限定名索引与分支归属

[任务](checklist-001.md#q12-expansion) · [原队列](../../plans/m03-resources/queue-001.md#L22) · [物理登记](../../inventory/m03-resources/files-001.md#L33) · [唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。本页是取证索引；[逐项签名账](methods-q12.md)记录 F022 35 个键及 F023 14 个键。本页不勾方法、不把登记键数当已核物理分母。

| 物理定义簇 | 已定位入口（物理行） | 核对边界 |
|---|---|---|
| F022 `CBrushRealizer` | 97 CreateResourceRealizer；135/177 CreateImmediateRealizer；212 CreateNullBrush；244 GetOpacityFromRealizedBrush；269/289 构析；308 SetRealizedBrush；369 GetRealizedBrushNoRef；396 FreeRealizationResources；423 RestoreMetaIntermediates；450 ReplaceBrushMetaIntermedateWithInternalIntermediate；498 PutBackBrushMetaIntermediate | 与 F023:40–126 声明比对；101 行无参 const getter 是另一个定义，不与 F022:369 合并。 |
| F022 `CBrushResourceRealizer` | 522/539 构析；560 EnsureRealization；656/676/695 三能力查询；722 FreeRealizationResources；739 GetRealizedEffectsNoRef | 与 F023:143–186 声明配对。 |
| F022 `CImmediateBrushRealizer` | 806/823 构析；838 SetMILBrush；862 SetSolidColorBrush；888/916/949 三能力查询；978 EnsureRealization；1025 RestoreMetaIntermediates；1046 SetEffect；1129 ReplaceEffectMetaIntermedateWithInternalIntermediate；1174 PutBackEffectMetaIntermediate | 与 F023:204–268 声明配对；头内 GetRealizedEffectsNoRef 独立。 |
| F022 自由函数 | 46 `GetAlphaScaleFromEffect`；31 / 1203 `DbgAssertEffectWellKnown` | `DBG` 时 29 行仅声明，1203 定义；非 DBG 31 为空体，两互斥分支归同一签名。67–73 为 alpha helper 内诊断，320–325、341–346、1059–1064、1090–1095 为方法内分支。 |
| F023 宏及支持 | 两派生类分别调用 `DECLARE_METERHEAP_ALLOC`；@F022:25–26 的计量定义与头中声明配对 | 每个类的宏实例分别登记，复用 `MemUtils.h:221–227` 本体不重计；纯虚及配对声明不计。计量/诊断/引用和指针成员须单列支持。 |

F023 的 101、240–246 两内联及 176、207 两 ALLOC 调用已按头文件核对。F022 结构/非限定入口搜索补核了 28–32、1191–1250 互斥分支及两自由函数；接缝和物理分片已补核，见[覆盖及局部对账](../../reviews/m03-resources/q12-coverage.md#q12-reconciliation)；不将索引描述为逐行全文回读。正式门与静态覆盖分别记账。
