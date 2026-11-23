# M12 文件清单 001：生成器与辅助源

基准：`src/Microsoft.DotNet.Wpf/src/WpfGfx`（以下路径均相对此根；revision/hash Unknown）。owner=M12；四范围递归目录枚举无截断，完整文件分母122。本页40行；[后页](files-002.md)；[计划](../../plans/m12-generation/index.md)。
每行唯一组=G+fileId数字部分（如F001→G001），不按同名声明/定义合并。分类Tool/Generator为生成器角色，不称其为生成输出；NeedsEvidence/Source只确认源文件角色，未确认手写/第三方来源。
证据R=mcg/main/Resources.rsp:1–61；S=main/SimpleGenerator.rsp:1–14；E=main/Elements.rsp:1–5；P=ProtocolFingerprint.cs:60的Go文本定位。纳入均指后续合同队列；未排除物理行。方法枚举均Incomplete，方法页未建/分母Unknown；mapping=NeedsEvidence、review=NotReviewed、finding=NeedsEvidence、x86/x64=NotRun。

| fileId | 原始物理路径 | owner | 分类/角色 | 纳入理由/证据 | 方法枚举/页 |
|---|---|---|---|---|---|
| F001 | codegen/mcg/generators/AnimatableTemplate.cs | M12 | Tool/Generator | 纳入；R | Incomplete/未建 |
| F002 | codegen/mcg/generators/AnimationBaseTemplate.cs | M12 | Tool/Generator | 纳入；R | Incomplete/未建 |
| F003 | codegen/mcg/generators/AnimationClockResource.cs | M12 | Tool/Generator | 纳入；R | Incomplete/未建 |
| F004 | codegen/mcg/generators/AnimationResourceTemplate.cs | M12 | Tool/Generator | 纳入；R | Incomplete/未建 |
| F005 | codegen/mcg/generators/AnimationTemplate.cs | M12 | Tool/Generator | 纳入；R | Incomplete/未建 |
| F006 | codegen/mcg/generators/AnimationUsingKeyFramesTemplate.cs | M12 | Tool/Generator | 纳入；R | Incomplete/未建 |
| F007 | codegen/mcg/generators/commandprocessmessage.cs | M12 | Tool/Generator | 纳入；R；保留实际大小写 | Incomplete/未建 |
| F008 | codegen/mcg/generators/CommandStructure.cs | M12 | Tool/Generator | 纳入；R | Incomplete/未建 |
| F009 | codegen/mcg/generators/CommandType.cs | M12 | Tool/Generator | 纳入；R | Incomplete/未建 |
| F010 | codegen/mcg/generators/DiscreteKeyFrameTemplate.cs | M12 | Tool/Generator | 纳入；R | Incomplete/未建 |
| F011 | codegen/mcg/generators/DuceResource.cs | M12 | Tool/Generator | 纳入；R | Incomplete/未建 |
| F012 | codegen/mcg/generators/EasingKeyFrameTemplate.cs | M12 | Tool/Generator | 纳入；R | Incomplete/未建 |
| F013 | codegen/mcg/generators/Elements.cs | M12 | Tool/Generator | 纳入；E | Incomplete/未建 |
| F014 | codegen/mcg/generators/FrameworkElementTemplate.cs | M12 | Tool/Generator | 纳入；R | Incomplete/未建 |
| F015 | codegen/mcg/generators/IAnimatableHelper.cs | M12 | Tool/Generator | 纳入；R/E | Incomplete/未建 |
| F016 | codegen/mcg/generators/KeyFrameCollectionTemplate.cs | M12 | Tool/Generator | 纳入；R | Incomplete/未建 |
| F017 | codegen/mcg/generators/KeyFrameTemplate.cs | M12 | Tool/Generator | 纳入；R | Incomplete/未建 |
| F018 | codegen/mcg/generators/LinearKeyFrameTemplate.cs | M12 | Tool/Generator | 纳入；R | Incomplete/未建 |
| F019 | codegen/mcg/generators/ManagedEnum.cs | M12 | Tool/Generator | 纳入；R | Incomplete/未建 |
| F020 | codegen/mcg/generators/ManagedResource.cs | M12 | Tool/Generator | 纳入；R | Incomplete/未建 |
| F021 | codegen/mcg/generators/ManagedStruct.cs | M12 | Tool/Generator | 纳入；R | Incomplete/未建 |
| F022 | codegen/mcg/generators/MilRenderTypesGenerated.cs | M12 | Tool/Generator | 纳入；R及Go:55；不是输出 | Incomplete/未建 |
| F023 | codegen/mcg/generators/MiscDef.cs | M12 | Tool/Generator | 纳入；R | Incomplete/未建 |
| F024 | codegen/mcg/generators/PolySegmentTemplate.cs | M12 | Tool/Generator | 纳入；R | Incomplete/未建 |
| F025 | codegen/mcg/generators/ProtocolFingerprint.cs | M12 | Tool/Generator | 纳入；P；当前rsp未列，适用性待核 | Incomplete/未建 |
| F026 | codegen/mcg/generators/renderdata.cs | M12 | Tool/Generator | 纳入；R；保留实际大小写 | Incomplete/未建 |
| F027 | codegen/mcg/generators/resourcefactory.cs | M12 | Tool/Generator | 纳入；R；保留实际大小写 | Incomplete/未建 |
| F028 | codegen/mcg/generators/ResourceType.cs | M12 | Tool/Generator | 纳入；R | Incomplete/未建 |
| F029 | codegen/mcg/generators/SplineKeyFrameTemplate.cs | M12 | Tool/Generator | 纳入；R | Incomplete/未建 |
| F030 | codegen/mcg/generators/Template.cs | M12 | Tool/Generator | 纳入；R/S；抽象/可执行需分别枚举 | Incomplete/未建 |
| F031 | codegen/mcg/generators/WincodecPrivateGenerated.cs | M12 | Tool/Generator | 纳入；R及Go:55；不是输出 | Incomplete/未建 |
| F032 | codegen/mcg/helpers/CodeGenHelpers.cs | M12 | NeedsEvidence/Source | 纳入；R，来源待核 | Incomplete/未建 |
| F033 | codegen/mcg/helpers/CollectionHelper.cs | M12 | NeedsEvidence/Source | 纳入；R，来源待核 | Incomplete/未建 |
| F034 | codegen/mcg/helpers/EmptyClassHelper.cs | M12 | NeedsEvidence/Source | 纳入；R，来源待核 | Incomplete/未建 |
| F035 | codegen/mcg/helpers/EnumHelper.cs | M12 | NeedsEvidence/Source | 纳入；R，来源待核 | Incomplete/未建 |
| F036 | codegen/mcg/helpers/ManagedStyle.cs | M12 | NeedsEvidence/Source | 纳入；R/S，来源待核 | Incomplete/未建 |
| F037 | codegen/mcg/helpers/PaddedCommand.cs | M12 | NeedsEvidence/Source | 纳入；R，来源待核 | Incomplete/未建 |
| F038 | codegen/mcg/helpers/StringHelpers.cs | M12 | NeedsEvidence/Source | 纳入；R，来源待核 | Incomplete/未建 |
| F039 | codegen/mcg/helpers/StructHelper.cs | M12 | NeedsEvidence/Source | 纳入；R，来源待核 | Incomplete/未建 |
| F040 | codegen/mcg/helpers/Style.cs | M12 | NeedsEvidence/Source | 纳入；R/S，来源待核 | Incomplete/未建 |

本页Tool/Generator31、NeedsEvidence9。无ThirdParty/Handwritten确认；未深读全部实现，不由Go命中推导方法分母。rsp大小写与物理路径差异不产生第二行。
