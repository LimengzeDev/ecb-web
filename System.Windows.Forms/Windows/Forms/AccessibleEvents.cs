using System;

namespace System.Windows.Forms
{
	// Token: 0x02000106 RID: 262
	public enum AccessibleEvents
	{
		// Token: 0x04000453 RID: 1107
		SystemSound = 1,
		// Token: 0x04000454 RID: 1108
		SystemAlert,
		// Token: 0x04000455 RID: 1109
		SystemForeground,
		// Token: 0x04000456 RID: 1110
		SystemMenuStart,
		// Token: 0x04000457 RID: 1111
		SystemMenuEnd,
		// Token: 0x04000458 RID: 1112
		SystemMenuPopupStart,
		// Token: 0x04000459 RID: 1113
		SystemMenuPopupEnd,
		// Token: 0x0400045A RID: 1114
		SystemCaptureStart,
		// Token: 0x0400045B RID: 1115
		SystemCaptureEnd,
		// Token: 0x0400045C RID: 1116
		SystemMoveSizeStart,
		// Token: 0x0400045D RID: 1117
		SystemMoveSizeEnd,
		// Token: 0x0400045E RID: 1118
		SystemContextHelpStart,
		// Token: 0x0400045F RID: 1119
		SystemContextHelpEnd,
		// Token: 0x04000460 RID: 1120
		SystemDragDropStart,
		// Token: 0x04000461 RID: 1121
		SystemDragDropEnd,
		// Token: 0x04000462 RID: 1122
		SystemDialogStart,
		// Token: 0x04000463 RID: 1123
		SystemDialogEnd,
		// Token: 0x04000464 RID: 1124
		SystemScrollingStart,
		// Token: 0x04000465 RID: 1125
		SystemScrollingEnd,
		// Token: 0x04000466 RID: 1126
		SystemSwitchStart,
		// Token: 0x04000467 RID: 1127
		SystemSwitchEnd,
		// Token: 0x04000468 RID: 1128
		SystemMinimizeStart,
		// Token: 0x04000469 RID: 1129
		SystemMinimizeEnd,
		// Token: 0x0400046A RID: 1130
		Create = 32768,
		// Token: 0x0400046B RID: 1131
		Destroy,
		// Token: 0x0400046C RID: 1132
		Show,
		// Token: 0x0400046D RID: 1133
		Hide,
		// Token: 0x0400046E RID: 1134
		Reorder,
		// Token: 0x0400046F RID: 1135
		Focus,
		// Token: 0x04000470 RID: 1136
		Selection,
		// Token: 0x04000471 RID: 1137
		SelectionAdd,
		// Token: 0x04000472 RID: 1138
		SelectionRemove,
		// Token: 0x04000473 RID: 1139
		SelectionWithin,
		// Token: 0x04000474 RID: 1140
		StateChange,
		// Token: 0x04000475 RID: 1141
		LocationChange,
		// Token: 0x04000476 RID: 1142
		NameChange,
		// Token: 0x04000477 RID: 1143
		DescriptionChange,
		// Token: 0x04000478 RID: 1144
		ValueChange,
		// Token: 0x04000479 RID: 1145
		ParentChange,
		// Token: 0x0400047A RID: 1146
		HelpChange,
		// Token: 0x0400047B RID: 1147
		DefaultActionChange,
		// Token: 0x0400047C RID: 1148
		AcceleratorChange
	}
}
