using System;

namespace CKFinder.Connector
{
	// Token: 0x02000004 RID: 4
	public static class Errors
	{
		// Token: 0x0400000F RID: 15
		public const int None = 0;

		// Token: 0x04000010 RID: 16
		public const int CustomError = 1;

		// Token: 0x04000011 RID: 17
		public const int InvalidCommand = 10;

		// Token: 0x04000012 RID: 18
		public const int TypeNotSpecified = 11;

		// Token: 0x04000013 RID: 19
		public const int InvalidType = 12;

		// Token: 0x04000014 RID: 20
		public const int InvalidName = 102;

		// Token: 0x04000015 RID: 21
		public const int Unauthorized = 103;

		// Token: 0x04000016 RID: 22
		public const int AccessDenied = 104;

		// Token: 0x04000017 RID: 23
		public const int InvalidExtension = 105;

		// Token: 0x04000018 RID: 24
		public const int InvalidRequest = 109;

		// Token: 0x04000019 RID: 25
		public const int Unknown = 110;

		// Token: 0x0400001A RID: 26
		public const int AlreadyExist = 115;

		// Token: 0x0400001B RID: 27
		public const int FolderNotFound = 116;

		// Token: 0x0400001C RID: 28
		public const int FileNotFound = 117;

		// Token: 0x0400001D RID: 29
		public const int SourceAndTargetPathEqual = 118;

		// Token: 0x0400001E RID: 30
		public const int UploadedFileRenamed = 201;

		// Token: 0x0400001F RID: 31
		public const int UploadedInvalid = 202;

		// Token: 0x04000020 RID: 32
		public const int UploadedTooBig = 203;

		// Token: 0x04000021 RID: 33
		public const int UploadedCorrupt = 204;

		// Token: 0x04000022 RID: 34
		public const int UploadedNoTmpDir = 205;

		// Token: 0x04000023 RID: 35
		public const int UploadedWrongHtmlFile = 206;

		// Token: 0x04000024 RID: 36
		public const int UploadedInvalidNameRenamed = 207;

		// Token: 0x04000025 RID: 37
		public const int MoveFailed = 300;

		// Token: 0x04000026 RID: 38
		public const int CopyFailed = 301;

		// Token: 0x04000027 RID: 39
		public const int ConnectorDisabled = 500;

		// Token: 0x04000028 RID: 40
		public const int ThumbnailsDisabled = 501;
	}
}
