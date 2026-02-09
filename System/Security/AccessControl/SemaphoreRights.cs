using System;
using System.Runtime.InteropServices;

namespace System.Security.AccessControl
{
	// Token: 0x0200048A RID: 1162
	[Flags]
	[ComVisible(false)]
	public enum SemaphoreRights
	{
		// Token: 0x04002657 RID: 9815
		Modify = 2,
		// Token: 0x04002658 RID: 9816
		Delete = 65536,
		// Token: 0x04002659 RID: 9817
		ReadPermissions = 131072,
		// Token: 0x0400265A RID: 9818
		ChangePermissions = 262144,
		// Token: 0x0400265B RID: 9819
		TakeOwnership = 524288,
		// Token: 0x0400265C RID: 9820
		Synchronize = 1048576,
		// Token: 0x0400265D RID: 9821
		FullControl = 2031619
	}
}
