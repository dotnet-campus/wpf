# M03/S/Q51 · 三维变换生成成员

[归属与后继](q51-generated-member-map.md)。核 F097:2474–3119；共同合同见[旋转片](q51-rotation-members.md)：先撤旧，有错再撤，均发变更通知；不是事务回滚。下列 `Table` 代指 `__in_ecount(1) CMilSlaveHandleTable* pHandleTable`；命令参数均为 `__in_ecount(1) const` 指针，SAL 以源行为准。

## Q95 · CMilTransform3DGroupDuce（F180/F181）

- [x] F097:M060 `HRESULT ProcessUpdate(Table, const MILCMD_TRANSFORM3DGROUP* pCmd, __in_bcount(cbPayload) LPCVOID pPayload, UINT cbPayload)`（2474–2525）：撤旧后以 ChildrenSize 调 M001/M002 解析 Transform3D 子表，禁止零子句柄，空表可成功；本体不额外要求尾长归零。登记失败按共同清理，不恢复旧表。
- [x] F097:M061 `HRESULT RegisterNotifiers(Table)`（2527–2536）：只按子表登记、传播失败。
- [x] F097:M062 `void UnRegisterNotifiers()`（2538–2548）：有表才逐项撤并释放表，置空、计数归零。
- [x] F097:M063 `CMilSlaveResource* GetResource()`（2550–2553）：借出 this，不 AddRef。

## Q98 · CMilTranslateTransform3DDuce（F186/F187）

- [x] F097:M064 `HRESULT ProcessUpdate(Table, const MILCMD_TRANSLATETRANSFORM3D* pCmd)`（2555–2649）：逐写 offset X/Y/Z，按相同顺序解析各自可空 Double 动画；非零无匹配报 MALFORMEDPACKET；早错不写后轴。
- [x] F097:M065 `HRESULT RegisterNotifiers(Table)`（2651–2662）：X→Y→Z 三槽，首错停。
- [x] F097:M066 `void UnRegisterNotifiers()`（2664–2669）：同序撤三槽。
- [x] F097:M067 `HRESULT SynchronizeAnimatedFields()`（2672–2691）：非空动画才顺次写三轴，GetValue 失败不回滚前轴。

## Q85 · CMilScaleTransform3DDuce（F160/F161）

- [x] F097:M068 `HRESULT ProcessUpdate(Table, const MILCMD_SCALETRANSFORM3D* pCmd)`（2693–2847）：先 scale XYZ 后 center XYZ，逐基值写入后查各自可空 Double 动画，非法非零走共同清理；不钳零/负缩放，不直接合矩阵。
- [x] F097:M069 `HRESULT RegisterNotifiers(Table)`（2849–2863）：scale XYZ→center XYZ，首错停。
- [x] F097:M070 `void UnRegisterNotifiers()`（2865–2873）：同序撤六槽。
- [x] F097:M071 `HRESULT SynchronizeAnimatedFields()`（2876–2907）：按同序读取非空六动画，后项失败不回滚前项。

## Q82 · CMilRotateTransform3DDuce（F154/F155）

- [x] F097:M072 `HRESULT ProcessUpdate(Table, const MILCMD_ROTATETRANSFORM3D* pCmd)`（2909–3023）：先写 center XYZ 并各查可空 Double，最后查可空 Rotation3D；旋转句柄拒绝时中心基值已经写。不求旋转矩阵。
- [x] F097:M073 `HRESULT RegisterNotifiers(Table)`（3025–3037）：先旋转再中心 XYZ，与更新字段次序不同；首错停。
- [x] F097:M074 `void UnRegisterNotifiers()`（3039–3045）：先旋转再中心 XYZ。
- [x] F097:M075 `HRESULT SynchronizeAnimatedFields()`（3048–3067）：只取三个可空中心动画，不读取旋转资源；错误传出且先前写入保留。

## Q56 · CMilMatrixTransform3DDuce（F106/F107）

- [x] F097:M076 `HRESULT ProcessUpdate(Table, const MILCMD_MATRIXTRANSFORM3D* pCmd)`（3069–3104）：仅复制 matrix，再走空通知方法和变更通知；不解析句柄、不验证矩阵内容。
- [x] F097:M077 `HRESULT RegisterNotifiers(Table)`（3106–3113）：无依赖，固定 S_OK。
- [x] F097:M078 `void UnRegisterNotifiers()`（3115–3118）：空本体；无生成同步方法在本片。

候选 `Generated3DResources.cs:229–233,269–271` 先检查固定载荷和依赖再 Commit，不等同先撤后逐项写；组合的实际消费者与子项次序、尾长、错误通知和清理待证。19 个生成定义、0 支持片；五类手写仍留原组，均部分。正式门未勾，四格 NotRun，Stage3GlobalLocked。
