using System;

namespace XYArea
{
	// Token: 0x02000005 RID: 5
	[Serializable]
	public class TermInfo
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002128 File Offset: 0x00000328
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002130 File Offset: 0x00000330
		public string Id { get; set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002139 File Offset: 0x00000339
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00002141 File Offset: 0x00000341
		public string Name { get; set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001E RID: 30 RVA: 0x0000214A File Offset: 0x0000034A
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002152 File Offset: 0x00000352
		public string SchoolYear { get; set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000020 RID: 32 RVA: 0x0000215B File Offset: 0x0000035B
		// (set) Token: 0x06000021 RID: 33 RVA: 0x00002163 File Offset: 0x00000363
		public bool IsCurrent { get; set; }
	}
}
