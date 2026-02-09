using System;

namespace Microsoft.Office.Core
{
	// Token: 0x020000FB RID: 251
	public enum MsoPermission
	{
		// Token: 0x04000686 RID: 1670
		msoPermissionView = 1,
		// Token: 0x04000687 RID: 1671
		msoPermissionRead = 1,
		// Token: 0x04000688 RID: 1672
		msoPermissionEdit,
		// Token: 0x04000689 RID: 1673
		msoPermissionSave = 4,
		// Token: 0x0400068A RID: 1674
		msoPermissionExtract = 8,
		// Token: 0x0400068B RID: 1675
		msoPermissionChange = 15,
		// Token: 0x0400068C RID: 1676
		msoPermissionPrint,
		// Token: 0x0400068D RID: 1677
		msoPermissionObjModel = 32,
		// Token: 0x0400068E RID: 1678
		msoPermissionFullControl = 64,
		// Token: 0x0400068F RID: 1679
		msoPermissionAllCommon = 127
	}
}
