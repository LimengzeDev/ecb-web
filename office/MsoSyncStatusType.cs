using System;

namespace Microsoft.Office.Core
{
	// Token: 0x020000F7 RID: 247
	public enum MsoSyncStatusType
	{
		// Token: 0x0400067D RID: 1661
		msoSyncStatusNoSharedWorkspace,
		// Token: 0x0400067E RID: 1662
		msoSyncStatusNotRoaming = 0,
		// Token: 0x0400067F RID: 1663
		msoSyncStatusLatest,
		// Token: 0x04000680 RID: 1664
		msoSyncStatusNewerAvailable,
		// Token: 0x04000681 RID: 1665
		msoSyncStatusLocalChanges,
		// Token: 0x04000682 RID: 1666
		msoSyncStatusConflict,
		// Token: 0x04000683 RID: 1667
		msoSyncStatusSuspended,
		// Token: 0x04000684 RID: 1668
		msoSyncStatusError
	}
}
