# M08 有限文件队列001：H01–H84

[索引](index.md) · [候选键](mapping.md) · [依赖与风险键](dependencies.md) · [续页](queue-002.md)
fileId见清单001–003；Hxx单文件或Hxxa/b一对为该组全部文件，唯一归属M08。
域D设备/资源、T文字、B画刷/色源、P管线/几何、S着色器、R目标/回退、A配置/诊断；域互斥以本表为准。
风险键和候选键共同适用每行。全部NeedsEvidence / NotReviewed / GateClosed，x86=NotRun、x64=NotRun。
方法Unknown / MethodInventoryIncomplete；先完整枚举每组签名/内联/构析/宏/条件变体并去重，再一类或1–5方法；复杂方法单独，大类续拆。
下列为有限文件入口，不是整文件无限审查授权；箭头是未来拆分方向，不代表已核调用顺序。

| 组 | 域 | 候选 | 风险/前置 | 有限拆分方向 |
|---|---|---|---|---|
| H01 | D | C1 | L | 表示→更新→释放 |
| H02 | D | C0 | L | 创建→能力→状态→丢失→释放，各段再拆 |
| H03 | D | C0 | L | 管理表→选择→借还→失效 |
| H04 | P | C5 | G | 布局→提交→边界 |
| H05 | T | C3 | T | bank分配→缓存→失效 |
| H06 | T | C3 | T | 上下文→alpha→绘制→失败 |
| H15 | R | C7 | R | 创建→present→重置→释放 |
| H16 | R | C7 | R | DC获取→传输→归还 |
| H17 | D | C1 | L | 创建→更新→释放 |
| H18 | D | C1 | L | texture/surface桥→引用→失效 |
| H19 | P | C5 | G | 顶点布局→格式→消费者 |
| H20 | D | C1 | L | 显存创建→上传→失效 |
| H21 | P | C5 | G | 延迟状态→边界计算→空输入 |
| H22 | A | C9 | A | 条件→marker进入→退出 |
| H23 | A | CA | A | 聚合→可见性→消费者 |
| H24 | A | CA | A | 资源声明→ID→消费者 |
| H25 | A | CA | A | 配置→宏→导入→项目项 |
| H26 | P | C5 | G | 容量→锁→写入→提交 |
| H27 | B | C4 | B | BitBlt表示→复制→失效 |
| H28 | B | C4 | B | brush状态→实现化→释放 |
| H29 | B | C4 | B | 缓存键→插入→淘汰 |
| H30 | B | C4 | B | 位图表示→区域→上传→释放 |
| H31 | B | C4 | B | box参数→色值→管线绑定 |
| H32 | B | C4 | B | 基类合同→内联→派生边界 |
| H36 | B | C4 | B | 分量表示→绑定→状态 |
| H37 | B | C4 | B | 基础色源→所有权→内联 |
| H38 | B | C4 | B | 常量表示→颜色→绑定 |
| H39 | D | C1 | L | 目标纹理→复制→失效 |
| H40 | D | C1 | L | 纹理池→复用→清理 |
| H41 | B | C4 | B | device bitmap→同步→释放 |
| H42 | R | C7 | R | display目标→绘制→present |
| H43 | S | C6 | S | 固定功能状态→选择→绑定 |
| H44 | A | C9 | A | 显卡表→匹配→版本策略 |
| H45 | S | C6 | S | fragment表示→组合→常量 |
| H46 | R | C7 | R | HWND创建→resize→present |
| H47 | D | C0 | L | 初始化→能力→失败清理 |
| H48 | B | C4 | B | 照明参数→色源→绑定 |
| H49 | B | C4 | B | 线性brush→实现化→释放 |
| H50 | B | C4 | B | 线性色源→采样→常量 |
| H51 | P | C5 | G | 管线表示→操作→执行→清理 |
| H52 | P | C5 | G | builder状态→组装→失败回退 |
| H53 | B | C4 | B | primary合同→内联→消费者 |
| H54 | B | C4 | B | 径向brush→实现化→释放 |
| H55 | B | C4 | B | 径向色源→变换→采样 |
| H56 | P | C5 | G | raster状态→几何→提交 |
| H57 | D | C2 | L | 管理状态→脏位→恢复 |
| H58 | S | C6 | S | shader创建→绑定→释放 |
| H59 | S | C6 | S | builder输入→组装→失败 |
| H60 | S | C6 | S | 缓存键→查找→失效 |
| H61 | S | C6 | S | effect输入→采样→执行 |
| H62 | S | C6 | S | fragment→HLSL→错误 |
| H63 | S | C6 | S | shader管线→常量→执行 |
| H64 | B | C4 | B | solid brush→色值→绑定 |
| H65 | B | C4 | B | solid纹理→上传→释放 |
| H66 | B | C4 | B | solid池→复用→失效 |
| H67 | D | C2 | L | 状态表→比较→设置 |
| H68 | R | C7 | R | surface目标→clip→输出 |
| H69 | R | C7 | R | 目标数据→所有权→失效 |
| H70 | R | C7 | R | 3D回退选择→传输→失败 |
| H71 | B | C4 | B | textured源→坐标→采样 |
| H72 | B | C4 | B | textured brush→实现化→释放 |
| H73 | R | C7 | R | texture目标→分配→绘制→释放 |
| H74 | P | C5 | G | 辅助定义→数值→消费者 |
| H75 | P | C5 | G | vertex容量→写入→提交 |
| H76 | D | C1 | L | 显存管理→淘汰→失效 |
| H77 | D | C4 | L | interop句柄→同步→释放 |
| H78 | A | CA | A | PCH宏→include→消费者 |
| H79 | A | CA | A | 生成输入→中间输出→RC合同 |
| H80 | A | CA | A | shader ID→声明→消费者 |
| H81 | A | CA | A | shader RC→ID→嵌入 |
| H82 | R | C7 | R | 回退选择→软件消费→错误 |
| H83 | P | C5 | G | waffler表示→切分→打包 |
| H84 | A | CA | A | 说明→术语→H83合同，不计方法 |

本页73组133文件，H01–H84中除H07–H14、H33–H35外各一次；60双组+13单组。删除组为本轮已证实悬空路径，不重编号其余ID；见[Part 02](../../inventory/reconciliation/part-02-m05-m08.md)。
建议配置A先行，设备/资源D合同→状态/色源B→管线P/S→文字T/目标R；依赖环先写合同，不扩大批次。
子域文件/组数汇总见index；候选C4中未单独定位的色源仍NeedsEvidence，不推缺实现。
