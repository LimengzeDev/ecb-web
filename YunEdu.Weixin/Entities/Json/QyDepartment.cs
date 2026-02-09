using System;

namespace YunEdu.Weixin.Entities.Json
{
	// Token: 0x0200002C RID: 44
	[Serializable]
	public class QyDepartment
	{
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000131 RID: 305 RVA: 0x0000597F File Offset: 0x00003B7F
		// (set) Token: 0x06000132 RID: 306 RVA: 0x00005987 File Offset: 0x00003B87
		public int id { get; set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00005990 File Offset: 0x00003B90
		// (set) Token: 0x06000134 RID: 308 RVA: 0x00005998 File Offset: 0x00003B98
		public string name { get; set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000135 RID: 309 RVA: 0x000059A1 File Offset: 0x00003BA1
		// (set) Token: 0x06000136 RID: 310 RVA: 0x000059A9 File Offset: 0x00003BA9
		public int parentId { get; set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000137 RID: 311 RVA: 0x000059B2 File Offset: 0x00003BB2
		// (set) Token: 0x06000138 RID: 312 RVA: 0x000059BA File Offset: 0x00003BBA
		public int pId
		{
			get
			{
				return this.parentId;
			}
			set
			{
				this.parentId = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000139 RID: 313 RVA: 0x000059C3 File Offset: 0x00003BC3
		// (set) Token: 0x0600013A RID: 314 RVA: 0x000059CB File Offset: 0x00003BCB
		public int order { get; set; }
	}
}
