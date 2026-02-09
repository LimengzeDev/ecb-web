using System;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200005E RID: 94
	public enum WdFieldType
	{
		// Token: 0x0400041D RID: 1053
		wdFieldEmpty = -1,
		// Token: 0x0400041E RID: 1054
		wdFieldRef = 3,
		// Token: 0x0400041F RID: 1055
		wdFieldIndexEntry,
		// Token: 0x04000420 RID: 1056
		wdFieldFootnoteRef,
		// Token: 0x04000421 RID: 1057
		wdFieldSet,
		// Token: 0x04000422 RID: 1058
		wdFieldIf,
		// Token: 0x04000423 RID: 1059
		wdFieldIndex,
		// Token: 0x04000424 RID: 1060
		wdFieldTOCEntry,
		// Token: 0x04000425 RID: 1061
		wdFieldStyleRef,
		// Token: 0x04000426 RID: 1062
		wdFieldRefDoc,
		// Token: 0x04000427 RID: 1063
		wdFieldSequence,
		// Token: 0x04000428 RID: 1064
		wdFieldTOC,
		// Token: 0x04000429 RID: 1065
		wdFieldInfo,
		// Token: 0x0400042A RID: 1066
		wdFieldTitle,
		// Token: 0x0400042B RID: 1067
		wdFieldSubject,
		// Token: 0x0400042C RID: 1068
		wdFieldAuthor,
		// Token: 0x0400042D RID: 1069
		wdFieldKeyWord,
		// Token: 0x0400042E RID: 1070
		wdFieldComments,
		// Token: 0x0400042F RID: 1071
		wdFieldLastSavedBy,
		// Token: 0x04000430 RID: 1072
		wdFieldCreateDate,
		// Token: 0x04000431 RID: 1073
		wdFieldSaveDate,
		// Token: 0x04000432 RID: 1074
		wdFieldPrintDate,
		// Token: 0x04000433 RID: 1075
		wdFieldRevisionNum,
		// Token: 0x04000434 RID: 1076
		wdFieldEditTime,
		// Token: 0x04000435 RID: 1077
		wdFieldNumPages,
		// Token: 0x04000436 RID: 1078
		wdFieldNumWords,
		// Token: 0x04000437 RID: 1079
		wdFieldNumChars,
		// Token: 0x04000438 RID: 1080
		wdFieldFileName,
		// Token: 0x04000439 RID: 1081
		wdFieldTemplate,
		// Token: 0x0400043A RID: 1082
		wdFieldDate,
		// Token: 0x0400043B RID: 1083
		wdFieldTime,
		// Token: 0x0400043C RID: 1084
		wdFieldPage,
		// Token: 0x0400043D RID: 1085
		wdFieldExpression,
		// Token: 0x0400043E RID: 1086
		wdFieldQuote,
		// Token: 0x0400043F RID: 1087
		wdFieldInclude,
		// Token: 0x04000440 RID: 1088
		wdFieldPageRef,
		// Token: 0x04000441 RID: 1089
		wdFieldAsk,
		// Token: 0x04000442 RID: 1090
		wdFieldFillIn,
		// Token: 0x04000443 RID: 1091
		wdFieldData,
		// Token: 0x04000444 RID: 1092
		wdFieldNext,
		// Token: 0x04000445 RID: 1093
		wdFieldNextIf,
		// Token: 0x04000446 RID: 1094
		wdFieldSkipIf,
		// Token: 0x04000447 RID: 1095
		wdFieldMergeRec,
		// Token: 0x04000448 RID: 1096
		wdFieldDDE,
		// Token: 0x04000449 RID: 1097
		wdFieldDDEAuto,
		// Token: 0x0400044A RID: 1098
		wdFieldGlossary,
		// Token: 0x0400044B RID: 1099
		wdFieldPrint,
		// Token: 0x0400044C RID: 1100
		wdFieldFormula,
		// Token: 0x0400044D RID: 1101
		wdFieldGoToButton,
		// Token: 0x0400044E RID: 1102
		wdFieldMacroButton,
		// Token: 0x0400044F RID: 1103
		wdFieldAutoNumOutline,
		// Token: 0x04000450 RID: 1104
		wdFieldAutoNumLegal,
		// Token: 0x04000451 RID: 1105
		wdFieldAutoNum,
		// Token: 0x04000452 RID: 1106
		wdFieldImport,
		// Token: 0x04000453 RID: 1107
		wdFieldLink,
		// Token: 0x04000454 RID: 1108
		wdFieldSymbol,
		// Token: 0x04000455 RID: 1109
		wdFieldEmbed,
		// Token: 0x04000456 RID: 1110
		wdFieldMergeField,
		// Token: 0x04000457 RID: 1111
		wdFieldUserName,
		// Token: 0x04000458 RID: 1112
		wdFieldUserInitials,
		// Token: 0x04000459 RID: 1113
		wdFieldUserAddress,
		// Token: 0x0400045A RID: 1114
		wdFieldBarCode,
		// Token: 0x0400045B RID: 1115
		wdFieldDocVariable,
		// Token: 0x0400045C RID: 1116
		wdFieldSection,
		// Token: 0x0400045D RID: 1117
		wdFieldSectionPages,
		// Token: 0x0400045E RID: 1118
		wdFieldIncludePicture,
		// Token: 0x0400045F RID: 1119
		wdFieldIncludeText,
		// Token: 0x04000460 RID: 1120
		wdFieldFileSize,
		// Token: 0x04000461 RID: 1121
		wdFieldFormTextInput,
		// Token: 0x04000462 RID: 1122
		wdFieldFormCheckBox,
		// Token: 0x04000463 RID: 1123
		wdFieldNoteRef,
		// Token: 0x04000464 RID: 1124
		wdFieldTOA,
		// Token: 0x04000465 RID: 1125
		wdFieldTOAEntry,
		// Token: 0x04000466 RID: 1126
		wdFieldMergeSeq,
		// Token: 0x04000467 RID: 1127
		wdFieldPrivate = 77,
		// Token: 0x04000468 RID: 1128
		wdFieldDatabase,
		// Token: 0x04000469 RID: 1129
		wdFieldAutoText,
		// Token: 0x0400046A RID: 1130
		wdFieldCompare,
		// Token: 0x0400046B RID: 1131
		wdFieldAddin,
		// Token: 0x0400046C RID: 1132
		wdFieldSubscriber,
		// Token: 0x0400046D RID: 1133
		wdFieldFormDropDown,
		// Token: 0x0400046E RID: 1134
		wdFieldAdvance,
		// Token: 0x0400046F RID: 1135
		wdFieldDocProperty,
		// Token: 0x04000470 RID: 1136
		wdFieldOCX = 87,
		// Token: 0x04000471 RID: 1137
		wdFieldHyperlink,
		// Token: 0x04000472 RID: 1138
		wdFieldAutoTextList,
		// Token: 0x04000473 RID: 1139
		wdFieldListNum,
		// Token: 0x04000474 RID: 1140
		wdFieldHTMLActiveX,
		// Token: 0x04000475 RID: 1141
		wdFieldBidiOutline,
		// Token: 0x04000476 RID: 1142
		wdFieldAddressBlock,
		// Token: 0x04000477 RID: 1143
		wdFieldGreetingLine,
		// Token: 0x04000478 RID: 1144
		wdFieldShape
	}
}
