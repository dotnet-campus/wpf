# A16-P22–P23 媒体位置与数值控制直接合同

Owner `M10-S2-A16` · [原问题簇](module-issue-reconciliation-a16-d07.md#a16-issues) · [P17 本地对象生产](a16-p17-factory-media-delta.md) · 原包装 [P22](a16-p22-media-position.md)／[P23](a16-p23-media-double.md)。候选 `WpfGfxShape/Code/WpfGfxShape/Core/Av/IndependentMediaIdentity.cs:1228–1232` 将本地媒体槽 6–10 依次接到 Position、Seek、Rate、Volume、Balance。原对端限真实 `CWmpPlayer`；现核直接参数和成功/失败消费者，方法体复用 M01，不审异步后端。

| 原键 | 直接调用、边界与差异 | 静态处置及后续观察 |
|---|---|---|
| `A16:230` GetPosition | `MediaPlayerState.cs:883–892` 用初始化为零的 `ref long`，仅 HRESULT 成功才转 `TimeSpan.FromTicks`（100ns）。[M01-M016](../../reviews/m01-av/M01-A10-M016.md) 原先请求刷新，可失败不写，超时可用缓存；候选本地先清有效槽，再解析身份及状态，读 seek 目标/owner 或结束时长，无同步刷新。空对象短路仍由包装证据覆盖。 | [x] 已核单位、失败槽及成功读值。另行授权后用非零哨兵对照空对象、刷新失败、超时及 seek 中/结束位置；防止把目标或缓存当完成位置。 |
| `A16:241` SetPosition | `MediaPlayerState.cs:874–881` 直接传 `TimeSpan.Ticks`，此处不钳位；[M01-M015](../../reviews/m01-av/M01-A10-M011-M015.md) 原以 64 位 tick 转秒域后提交，候选直接用 100ns 整数，拒负值与超过已知时长的值。排队接纳都不表示已完成定位。 | [x] 已核输入单位、换算层和验证边界；另行授权观察负值、零、时长边界与超界，以及提交后立即读与完成后的读值。 |
| `A16:252` SetRate | `MediaPlayerState.cs:895–904` 拒 NaN 后直接传倍率并检查 HRESULT；`Pause:677–684` 传零。[M01-M008](../../reviews/m01-av/M01-A10-M008.md) 原局部零值排 Pause、非零排 Play，不在该层筛负值或无穷；候选随有源/无源状态区别验证，有源音频限 0/1。原目标先改再提交，不能假设失败回滚。 | [x] 已核直接参数来源、零倍率和准入差异；另行授权对照 0/1、负值与非有限值在有效直接出口、无源/有源条件的 HRESULT 和实际播放状态。 |
| `A16:263` SetVolume | `MediaPlayerState.cs:230–272` 拒 NaN，边界收至 0–1，非静音变更时才调出口、成功后更新缓存；静音路径只缓存。[M01-M011](../../reviews/m01-av/M01-A10-M011-M015.md) 原先量化百分比再校验，目标先写再排队；候选先拒非有限及越界值，保留原 double，已知同步负结果不更新目标，接纳不等于增益已应用。 | [x] 已核托管缓存边界与本地差异；另行授权观察 0、0.004/0.005、1、非法值及提交失败时的增益/缓存，避免把成功接纳当设备生效。 |
| `A16:274` SetBalance | `MediaPlayerState.cs:280–311` 拒 NaN、边界收至 −1–1，变动且 HRESULT 成功才更新缓存。[M01-M012](../../reviews/m01-av/M01-A10-M011-M015.md) 原 `value*100+0.5` 向零截断在提交前，候选接纳时保留 double、音频应用期量化；非零单声道余额可拒绝，不能从公式推硬件效果等价。 | [x] 已核边界、量化时点及失败缓存责任；另行授权观察负端、零、正端及小非零、单/双声道和应用失败，记录 HRESULT、声道增益和可见状态。 |

- [ ] **P22 与 P23 正式验收各留原簇。** 两架构有效导入、ABI/条件分支及表中的实际时序和效果不由源码证实；不为追未知 owner 或媒体管线扩大静态范围。五个原键不增计，四格 `NotRun`，`Stage3=GlobalLocked`。
