using System;

namespace YunEdu.SSO
{
	// Token: 0x02000021 RID: 33
	public class TeacherInfoParam
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00002DC8 File Offset: 0x00000FC8
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00002DDF File Offset: 0x00000FDF
		public string appKey { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00002DE8 File Offset: 0x00000FE8
		// (set) Token: 0x060000AD RID: 173 RVA: 0x00002DFF File Offset: 0x00000FFF
		public string appSecret { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00002E08 File Offset: 0x00001008
		// (set) Token: 0x060000AF RID: 175 RVA: 0x00002E1F File Offset: 0x0000101F
		public string ColumnId { get; set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x00002E28 File Offset: 0x00001028
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00002E3F File Offset: 0x0000103F
		public string CurrentPage { get; set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00002E48 File Offset: 0x00001048
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x00002E5F File Offset: 0x0000105F
		public string PageSize { get; set; }
	}
}
