# M03 物理文件清单 003

[前页](files-002.md) · [计划](../../plans/m03-resources/index.md)。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/resources/`，路径=S+表中路径。
每行owner=M03、FileLocated、mapping=NeedsEvidence、review=NotReviewed、GateClosed、x86/x64=NotRun。
NE=NeedsEvidence；G=Generated；B=Build。均纳入物理分母，无静默排除；方法页未建，方法分母Unknown。

| fileId | S+实际物理路径 | 分类/纳入理由 |
|---|---|---|
| M03-F142 | radialgradient.cpp | NE/资源实现 |
| M03-F143 | radialgradient.h | NE/声明及可能内联 |
| M03-F144 | rectanglegeometry.cpp | NE/资源实现 |
| M03-F145 | rectanglegeometry.h | NE/声明及可能内联 |
| M03-F146 | renderdata.cpp | NE/资源实现 |
| M03-F147 | renderdata.h | NE/声明及可能内联 |
| M03-F148 | renderdata_generated.cpp | G/自动生成指令句柄处理 |
| M03-F149 | resources.h | NE/资源聚合与可能内联 |
| M03-F150 | resources.vcxproj | B/编译与架构合同 |
| M03-F151 | resources_generated.h | G/自动生成前置声明合同 |
| M03-F152 | rotate.cpp | NE/资源实现 |
| M03-F153 | rotate.h | NE/声明及可能内联 |
| M03-F154 | rotatetransform3d.cpp | NE/资源实现 |
| M03-F155 | rotatetransform3d.h | NE/声明及可能内联 |
| M03-F156 | rotation3d.cpp | NE/资源实现 |
| M03-F157 | rotation3d.h | NE/声明及可能内联 |
| M03-F158 | scale.cpp | NE/资源实现 |
| M03-F159 | scale.h | NE/声明及可能内联 |
| M03-F160 | scaletransform3d.cpp | NE/资源实现 |
| M03-F161 | scaletransform3d.h | NE/声明及可能内联 |
| M03-F162 | ShaderEffect.cpp | NE/资源实现 |
| M03-F163 | ShaderEffect.h | NE/声明及可能内联 |
| M03-F164 | skew.cpp | NE/资源实现 |
| M03-F165 | skew.h | NE/声明及可能内联 |
| M03-F166 | solidcolorbrush.cpp | NE/资源实现 |
| M03-F167 | solidcolorbrush.h | NE/声明及可能内联 |
| M03-F168 | specularmaterial.cpp | NE/资源实现 |
| M03-F169 | specularmaterial.h | NE/声明及可能内联 |
| M03-F170 | spotlight.cpp | NE/资源实现 |
| M03-F171 | spotlight.h | NE/声明及可能内联 |
| M03-F172 | tilebrush.cpp | NE/资源实现 |
| M03-F173 | tilebrush.h | NE/声明及可能内联 |
| M03-F174 | TileBrushUtils.cpp | NE/支持实现 |
| M03-F175 | TileBrushUtils.h | NE/声明及可能内联 |
| M03-F176 | transform.cpp | NE/资源实现 |
| M03-F177 | transform.h | NE/声明及可能内联 |
| M03-F178 | transform3d.cpp | NE/资源实现 |
| M03-F179 | transform3d.h | NE/声明及可能内联 |
| M03-F180 | transform3dgroup.cpp | NE/资源实现 |
| M03-F181 | transform3dgroup.h | NE/声明及可能内联 |
| M03-F182 | transformgroup.cpp | NE/资源实现 |
| M03-F183 | transformgroup.h | NE/声明及可能内联 |
| M03-F184 | translate.cpp | NE/资源实现 |
| M03-F185 | translate.h | NE/声明及可能内联 |
| M03-F186 | translatetransform3d.cpp | NE/资源实现 |
| M03-F187 | translatetransform3d.h | NE/声明及可能内联 |
| M03-F188 | valueres.cpp | NE/资源实现 |
| M03-F189 | valueres.h | NE/声明及可能内联 |
| M03-F190 | VideoDrawing.cpp | NE/资源实现 |
| M03-F191 | VideoDrawing.h | NE/声明及可能内联 |
| M03-F192 | videoslave.cpp | NE/资源实现 |
| M03-F193 | VideoSlave.h | NE/声明及可能内联 |
| M03-F194 | viewport3dvisual.cpp | NE/资源实现 |
| M03-F195 | Viewport3DVisual.h | NE/声明及可能内联 |
| M03-F196 | ViewportAlignedIntermediateRealizer.cpp | NE/资源实现 |
| M03-F197 | ViewportAlignedIntermediateRealizer.h | NE/声明及可能内联 |
| M03-F198 | visual3d.cpp | NE/资源实现 |
| M03-F199 | Visual3D.h | NE/声明及可能内联 |
| M03-F200 | visualbrush.cpp | NE/资源实现 |
| M03-F201 | visualbrush.h | NE/声明及可能内联 |

本页60行：NE=57、Generated=2、Build=1。三页71+70+60=201唯一物理文件。
全模块NE=196、Generated=4、Build=1、Data=0、ThirdParty=0已确认；零表示未有此分类行，不证明NE中绝无第三方/数据合同。
Generated数据布局F038仍为Generated，保留Data合同；预编译头源F134/F135仍为NE支持项，不丢弃、不假定零方法。
