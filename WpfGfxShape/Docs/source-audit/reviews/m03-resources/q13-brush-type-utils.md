# M03/B/Q13 画刷坐标工具证据账

[签名/支持与待证](../../checklists/m03-resources/methods-q13.md) · [队列](../../plans/m03-resources/queue-001.md#L23) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。Owner M03/B/Q13。

<a id="q13-b01"></a>
## B01 — 画刷变换组合（独占）

F024:M001（46–121）可空相对矩阵仅在双轴尺寸均精确非零才换到绝对空间；没有近零运行检查，double 非零不保证降到 float 后仍非零。随后 Append 绝对矩阵，若仅绝对则复制，皆无有效输入则写单位矩阵；候选 `GeneratedImageMask.cs:329–337` 通过 sizing 逆矩阵组合并可能返回不可逆错误，不是原空相对分支。原 `lineargradient.cpp:289`、`radialgradient.cpp:458`、`TileBrushUtils.cpp:156` 为调用点。VOID、本体不分配或接管引用，无锁或设备行为，输入及输出有效性是前提。核都空、仅其一、两者不交换、退化和降精度；实际消费及数值待证。静态 Reviewed。

<a id="q13-b02"></a>
## B02 — 相对变换绝对化（独占）

F024:M002（155–244）用 float 视口宽高比调整交叉项，再补偿相对原点及平移；强制其余项为二维齐次形式。只断言输入 6 个仿射项外的约束并允许 NaN 通过诊断；H/W、W/H 无本地检查，不宣称输入输出可别名。原 B01:86 用非零 double 尺寸筛选，候选 `GeneratedImageMask.cs:329–337` 经逆矩阵拒绝不可逆，未证特殊值等价。无返回状态、引用、锁或设备动作。核异向尺寸、偏移原点、非零交叉项及近零矩形；实际精度和下游待证。静态 Reviewed。

<a id="q13-b03"></a>
## B03 — 相对点和矩形（2 方法）

F024:M003（264–286）按对应轴先将 box 值转 float，再缩放和加原点，不钳在单位矩形内；`lineargradient.cpp:269–270` 与 `radialgradient.cpp:441–444` 消费。M004（305–325）在 double 域转换 XYWH；`basetypes.h:144–161` 检尺寸非负、原点非 NaN，零尺寸不因该检查拒绝；不合条件写 `MilEmptyPointAndSizeD`。`TileBrushUtils.cpp:232,244,248–249` 为实际转换与后查。两体在调用者缓冲原地写，不取得引用、没有 HRESULT、锁或设备调用。候选 `GeneratedImageMask.cs:319–326` 转换后另判空/有效，`TileMappingExports.cs:56` 是相邻缩放边；未证原 sentinel、零及非有限值等价。核越出单位域、零/负尺寸、NaN 及 float/double 各自结果。静态 Reviewed。

<a id="q13-s01"></a>
## S01 — F024 支持

F024:1–45,122–154,245–263,287–304,326–328 为 PCH、计量、注释和分隔；23 行包含 PCH，25 行计量定义，`resources.vcxproj:66` 登记源文件。`AvalonDebugP.h:192,214–235` 开启时注册至 MILRender，关闭时为空；四个本地体不直接分配，不据此推断实际计量消费者。相对先于绝对、宽高及坐标空间约定回连 B01–B03。无额外定义；实际包含及计量配置待证。

<a id="q13-s02"></a>
## S02 — F025 声明与包含

F025:1–55 仅文档、类和四个声明；27–38 两静态成员与 42–52 两自由函数逐项配对 F024。`resources.h:67` 包含小写路径，物理登记保留大小写；不是额外文件或定义。无局部条件、内联或数据方法，调用者合同见 B01–B03。有效包含/目标 ABI 及候选消费待证。

<a id="q13-reconciliation"></a>
## 组末局部对账

[物理 F024/F025](../../inventory/m03-resources/files-001.md#L35) ↔ [队列](../../plans/m03-resources/queue-001.md#L23) ↔ [任务](../../checklists/m03-resources/checklist-001.md#q13-expansion) ↔ [4 签名、2 支持及待证](../../checklists/m03-resources/methods-q13.md)。定义和 S01 分隔覆盖 F024 全段，F025 全归 S02；四声明仅配对。无漏项、重复或未分派本地路径。正式数值、配置和映射保持待证；转 Q14。
