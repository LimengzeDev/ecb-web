using System;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x02000064 RID: 100
	public class Activities
	{
		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x0005FE60 File Offset: 0x0005E060
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x0005FE77 File Offset: 0x0005E077
		public Guid Id { get; set; }

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x0005FE80 File Offset: 0x0005E080
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x0005FE97 File Offset: 0x0005E097
		public string Name { get; set; }

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x0005FEA0 File Offset: 0x0005E0A0
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x0005FEB7 File Offset: 0x0005E0B7
		public string FileName { get; set; }

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x0005FEC0 File Offset: 0x0005E0C0
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x0005FED7 File Offset: 0x0005E0D7
		public string FilePath { get; set; }

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x0005FEE0 File Offset: 0x0005E0E0
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x0005FEF7 File Offset: 0x0005E0F7
		public string FileType { get; set; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x0005FF00 File Offset: 0x0005E100
		// (set) Token: 0x06000440 RID: 1088 RVA: 0x0005FF17 File Offset: 0x0005E117
		public string UploadTime { get; set; }
	}
}
