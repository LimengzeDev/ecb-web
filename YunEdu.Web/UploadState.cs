using System;

// Token: 0x0200024A RID: 586
public enum UploadState
{
	// Token: 0x0400206B RID: 8299
	Success,
	// Token: 0x0400206C RID: 8300
	SizeLimitExceed = -1,
	// Token: 0x0400206D RID: 8301
	TypeNotAllow = -2,
	// Token: 0x0400206E RID: 8302
	FileAccessError = -3,
	// Token: 0x0400206F RID: 8303
	NetworkError = -4,
	// Token: 0x04002070 RID: 8304
	Unknown = 1
}
