using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000081 RID: 129
	[TypeLibType(16)]
	public enum MsoCondition
	{
		// Token: 0x040003EA RID: 1002
		msoConditionFileTypeAllFiles = 1,
		// Token: 0x040003EB RID: 1003
		msoConditionFileTypeOfficeFiles,
		// Token: 0x040003EC RID: 1004
		msoConditionFileTypeWordDocuments,
		// Token: 0x040003ED RID: 1005
		msoConditionFileTypeExcelWorkbooks,
		// Token: 0x040003EE RID: 1006
		msoConditionFileTypePowerPointPresentations,
		// Token: 0x040003EF RID: 1007
		msoConditionFileTypeBinders,
		// Token: 0x040003F0 RID: 1008
		msoConditionFileTypeDatabases,
		// Token: 0x040003F1 RID: 1009
		msoConditionFileTypeTemplates,
		// Token: 0x040003F2 RID: 1010
		msoConditionIncludes,
		// Token: 0x040003F3 RID: 1011
		msoConditionIncludesPhrase,
		// Token: 0x040003F4 RID: 1012
		msoConditionBeginsWith,
		// Token: 0x040003F5 RID: 1013
		msoConditionEndsWith,
		// Token: 0x040003F6 RID: 1014
		msoConditionIncludesNearEachOther,
		// Token: 0x040003F7 RID: 1015
		msoConditionIsExactly,
		// Token: 0x040003F8 RID: 1016
		msoConditionIsNot,
		// Token: 0x040003F9 RID: 1017
		msoConditionYesterday,
		// Token: 0x040003FA RID: 1018
		msoConditionToday,
		// Token: 0x040003FB RID: 1019
		msoConditionTomorrow,
		// Token: 0x040003FC RID: 1020
		msoConditionLastWeek,
		// Token: 0x040003FD RID: 1021
		msoConditionThisWeek,
		// Token: 0x040003FE RID: 1022
		msoConditionNextWeek,
		// Token: 0x040003FF RID: 1023
		msoConditionLastMonth,
		// Token: 0x04000400 RID: 1024
		msoConditionThisMonth,
		// Token: 0x04000401 RID: 1025
		msoConditionNextMonth,
		// Token: 0x04000402 RID: 1026
		msoConditionAnytime,
		// Token: 0x04000403 RID: 1027
		msoConditionAnytimeBetween,
		// Token: 0x04000404 RID: 1028
		msoConditionOn,
		// Token: 0x04000405 RID: 1029
		msoConditionOnOrAfter,
		// Token: 0x04000406 RID: 1030
		msoConditionOnOrBefore,
		// Token: 0x04000407 RID: 1031
		msoConditionInTheNext,
		// Token: 0x04000408 RID: 1032
		msoConditionInTheLast,
		// Token: 0x04000409 RID: 1033
		msoConditionEquals,
		// Token: 0x0400040A RID: 1034
		msoConditionDoesNotEqual,
		// Token: 0x0400040B RID: 1035
		msoConditionAnyNumberBetween,
		// Token: 0x0400040C RID: 1036
		msoConditionAtMost,
		// Token: 0x0400040D RID: 1037
		msoConditionAtLeast,
		// Token: 0x0400040E RID: 1038
		msoConditionMoreThan,
		// Token: 0x0400040F RID: 1039
		msoConditionLessThan,
		// Token: 0x04000410 RID: 1040
		msoConditionIsYes,
		// Token: 0x04000411 RID: 1041
		msoConditionIsNo,
		// Token: 0x04000412 RID: 1042
		msoConditionIncludesFormsOf,
		// Token: 0x04000413 RID: 1043
		msoConditionFreeText,
		// Token: 0x04000414 RID: 1044
		msoConditionFileTypeOutlookItems,
		// Token: 0x04000415 RID: 1045
		msoConditionFileTypeMailItem,
		// Token: 0x04000416 RID: 1046
		msoConditionFileTypeCalendarItem,
		// Token: 0x04000417 RID: 1047
		msoConditionFileTypeContactItem,
		// Token: 0x04000418 RID: 1048
		msoConditionFileTypeNoteItem,
		// Token: 0x04000419 RID: 1049
		msoConditionFileTypeJournalItem,
		// Token: 0x0400041A RID: 1050
		msoConditionFileTypeTaskItem,
		// Token: 0x0400041B RID: 1051
		msoConditionFileTypePhotoDrawFiles,
		// Token: 0x0400041C RID: 1052
		msoConditionFileTypeDataConnectionFiles,
		// Token: 0x0400041D RID: 1053
		msoConditionFileTypePublisherFiles,
		// Token: 0x0400041E RID: 1054
		msoConditionFileTypeProjectFiles,
		// Token: 0x0400041F RID: 1055
		msoConditionFileTypeDocumentImagingFiles,
		// Token: 0x04000420 RID: 1056
		msoConditionFileTypeVisioFiles,
		// Token: 0x04000421 RID: 1057
		msoConditionFileTypeDesignerFiles,
		// Token: 0x04000422 RID: 1058
		msoConditionFileTypeWebPages,
		// Token: 0x04000423 RID: 1059
		msoConditionEqualsLow,
		// Token: 0x04000424 RID: 1060
		msoConditionEqualsNormal,
		// Token: 0x04000425 RID: 1061
		msoConditionEqualsHigh,
		// Token: 0x04000426 RID: 1062
		msoConditionNotEqualToLow,
		// Token: 0x04000427 RID: 1063
		msoConditionNotEqualToNormal,
		// Token: 0x04000428 RID: 1064
		msoConditionNotEqualToHigh,
		// Token: 0x04000429 RID: 1065
		msoConditionEqualsNotStarted,
		// Token: 0x0400042A RID: 1066
		msoConditionEqualsInProgress,
		// Token: 0x0400042B RID: 1067
		msoConditionEqualsCompleted,
		// Token: 0x0400042C RID: 1068
		msoConditionEqualsWaitingForSomeoneElse,
		// Token: 0x0400042D RID: 1069
		msoConditionEqualsDeferred,
		// Token: 0x0400042E RID: 1070
		msoConditionNotEqualToNotStarted,
		// Token: 0x0400042F RID: 1071
		msoConditionNotEqualToInProgress,
		// Token: 0x04000430 RID: 1072
		msoConditionNotEqualToCompleted,
		// Token: 0x04000431 RID: 1073
		msoConditionNotEqualToWaitingForSomeoneElse,
		// Token: 0x04000432 RID: 1074
		msoConditionNotEqualToDeferred
	}
}
