using System;

namespace System.Net
{
	// Token: 0x020000EB RID: 235
	public static class WebRequestMethods
	{
		// Token: 0x020006F6 RID: 1782
		public static class Ftp
		{
			// Token: 0x04003080 RID: 12416
			public const string DownloadFile = "RETR";

			// Token: 0x04003081 RID: 12417
			public const string ListDirectory = "NLST";

			// Token: 0x04003082 RID: 12418
			public const string UploadFile = "STOR";

			// Token: 0x04003083 RID: 12419
			public const string DeleteFile = "DELE";

			// Token: 0x04003084 RID: 12420
			public const string AppendFile = "APPE";

			// Token: 0x04003085 RID: 12421
			public const string GetFileSize = "SIZE";

			// Token: 0x04003086 RID: 12422
			public const string UploadFileWithUniqueName = "STOU";

			// Token: 0x04003087 RID: 12423
			public const string MakeDirectory = "MKD";

			// Token: 0x04003088 RID: 12424
			public const string RemoveDirectory = "RMD";

			// Token: 0x04003089 RID: 12425
			public const string ListDirectoryDetails = "LIST";

			// Token: 0x0400308A RID: 12426
			public const string GetDateTimestamp = "MDTM";

			// Token: 0x0400308B RID: 12427
			public const string PrintWorkingDirectory = "PWD";

			// Token: 0x0400308C RID: 12428
			public const string Rename = "RENAME";
		}

		// Token: 0x020006F7 RID: 1783
		public static class Http
		{
			// Token: 0x0400308D RID: 12429
			public const string Get = "GET";

			// Token: 0x0400308E RID: 12430
			public const string Connect = "CONNECT";

			// Token: 0x0400308F RID: 12431
			public const string Head = "HEAD";

			// Token: 0x04003090 RID: 12432
			public const string Put = "PUT";

			// Token: 0x04003091 RID: 12433
			public const string Post = "POST";

			// Token: 0x04003092 RID: 12434
			public const string MkCol = "MKCOL";
		}

		// Token: 0x020006F8 RID: 1784
		public static class File
		{
			// Token: 0x04003093 RID: 12435
			public const string DownloadFile = "GET";

			// Token: 0x04003094 RID: 12436
			public const string UploadFile = "PUT";
		}
	}
}
