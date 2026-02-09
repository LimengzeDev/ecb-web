using System;

namespace HYKQ.Model
{
	// Token: 0x02000008 RID: 8
	[Serializable]
	public class UploadFile_Info
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600007B RID: 123 RVA: 0x000028A0 File Offset: 0x00000AA0
		// (set) Token: 0x0600007C RID: 124 RVA: 0x000028B7 File Offset: 0x00000AB7
		public string Name { get; set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600007D RID: 125 RVA: 0x000028C0 File Offset: 0x00000AC0
		// (set) Token: 0x0600007E RID: 126 RVA: 0x000028D7 File Offset: 0x00000AD7
		public string Path { get; set; }
	}
}
