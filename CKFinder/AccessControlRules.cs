using System;

namespace CKFinder
{
	// Token: 0x02000029 RID: 41
	public enum AccessControlRules
	{
		// Token: 0x0400007F RID: 127
		FolderView = 1,
		// Token: 0x04000080 RID: 128
		FolderCreate,
		// Token: 0x04000081 RID: 129
		FolderRename = 4,
		// Token: 0x04000082 RID: 130
		FolderDelete = 8,
		// Token: 0x04000083 RID: 131
		FileView = 16,
		// Token: 0x04000084 RID: 132
		FileUpload = 32,
		// Token: 0x04000085 RID: 133
		FileRename = 64,
		// Token: 0x04000086 RID: 134
		FileDelete = 128
	}
}
